using System.Security.AccessControl;
using System.Security.Principal;
using Acetato.Infrastructure.Startup;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Xunit;

namespace Acetato.Infrastructure.Tests;

/// <summary>
/// «Abrir al iniciar Windows» (HU-37) sobre una copia de prueba de la lista de arranque,
/// bajo <c>HKCU\Software\Acetato.Tests</c>. Ningún test toca la lista real del equipo.
/// </summary>
public sealed class RegistryStartupRegistrationTests : IDisposable
{
    private const string TestsRoot = @"Software\Acetato.Tests";
    private const string ExePath = @"C:\Program Files\Acetato\Acetato.exe";
    private const string RunKey = @"Microsoft\Windows\CurrentVersion\Run";
    private const string ApprovedKey = @"Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    // Marcas del Administrador de tareas: primer byte 3 deshabilitado, 2 habilitado.
    private static readonly byte[] DisabledMark = [3, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8];
    private static readonly byte[] EnabledMark = [2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

    private readonly string _baseKey = $@"{TestsRoot}\{Guid.NewGuid():N}";
    private readonly RecordingLogger<RegistryStartupRegistration> _logger = new();

    private RegistryStartupRegistration Create(string exePath = ExePath) => new(_baseKey, exePath, _logger);

    private object? ReadValue(string subKey)
    {
        using var key = Registry.CurrentUser.OpenSubKey($@"{_baseKey}\{subKey}");
        return key?.GetValue(RegistryStartupRegistration.ValueName);
    }

    private void WriteValue(string subKey, object value, RegistryValueKind kind)
    {
        using var key = Registry.CurrentUser.CreateSubKey($@"{_baseKey}\{subKey}");
        key.SetValue(RegistryStartupRegistration.ValueName, value, kind);
    }

    [Fact]
    public void Starts_off()
    {
        Create().IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void Enable_writes_the_hidden_command_in_the_run_list()
    {
        Create().TryEnable().Should().BeTrue();

        ReadValue(RunKey).Should().Be($"\"{ExePath}\" --background");
        Create().IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void Disable_removes_it_from_the_run_list()
    {
        var registration = Create();
        registration.TryEnable();

        registration.TryDisable().Should().BeTrue();

        ReadValue(RunKey).Should().BeNull();
        registration.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void Disable_when_never_enabled_is_fine()
    {
        Create().TryDisable().Should().BeTrue();
    }

    [Fact]
    public void Disabled_in_task_manager_counts_as_off()
    {
        var registration = Create();
        registration.TryEnable();

        WriteValue(ApprovedKey, DisabledMark, RegistryValueKind.Binary);

        registration.IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void Enabled_mark_in_task_manager_counts_as_on()
    {
        var registration = Create();
        registration.TryEnable();

        WriteValue(ApprovedKey, EnabledMark, RegistryValueKind.Binary);

        registration.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void Enabling_again_clears_the_task_manager_mark()
    {
        var registration = Create();
        registration.TryEnable();
        WriteValue(ApprovedKey, DisabledMark, RegistryValueKind.Binary);

        registration.TryEnable().Should().BeTrue();

        ReadValue(ApprovedKey).Should().BeNull();
        registration.IsEnabled.Should().BeTrue();
    }

    [Fact]
    public void Refresh_path_fixes_an_old_folder()
    {
        Create(@"D:\Viejo\Acetato.exe").TryEnable();

        Create().RefreshPath();

        ReadValue(RunKey).Should().Be($"\"{ExePath}\" --background");
        _logger.Entries.Should().ContainSingle(e => e.Level == LogLevel.Information);
    }

    [Fact]
    public void Refresh_path_keeps_the_task_manager_choice()
    {
        Create(@"D:\Viejo\Acetato.exe").TryEnable();
        WriteValue(ApprovedKey, DisabledMark, RegistryValueKind.Binary);

        Create().RefreshPath();

        Create().IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void Refresh_path_does_nothing_when_off()
    {
        Create().RefreshPath();

        ReadValue(RunKey).Should().BeNull();
    }

    [Fact]
    public void Refresh_path_with_the_same_folder_writes_nothing()
    {
        Create().TryEnable();

        Create().RefreshPath();

        _logger.Entries.Should().BeEmpty();
    }

    [Fact]
    public void Refused_change_returns_false_and_logs_a_warning()
    {
        WriteValue(RunKey, "otro", RegistryValueKind.String);
        SetWriteDenied(denied: true);
        try
        {
            Create().TryEnable().Should().BeFalse();
        }
        finally
        {
            SetWriteDenied(denied: false);
        }

        _logger.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning);
    }

    // Como una política de la empresa: el usuario no puede escribir en su lista de arranque.
    private void SetWriteDenied(bool denied)
    {
        using var key = Registry.CurrentUser.OpenSubKey(
            $@"{_baseKey}\{RunKey}", RegistryKeyPermissionCheck.ReadWriteSubTree, RegistryRights.ChangePermissions | RegistryRights.ReadKey)!;
        var security = key.GetAccessControl();
        var rule = new RegistryAccessRule(
            WindowsIdentity.GetCurrent().User!, RegistryRights.SetValue, AccessControlType.Deny);
        if (denied)
        {
            security.AddAccessRule(rule);
        }
        else
        {
            security.RemoveAccessRule(rule);
        }

        key.SetAccessControl(security);
    }

    public void Dispose()
    {
        Registry.CurrentUser.DeleteSubKeyTree(_baseKey, throwOnMissingSubKey: false);
        using var root = Registry.CurrentUser.OpenSubKey(TestsRoot);
        if (root is { SubKeyCount: 0, ValueCount: 0 })
        {
            root.Dispose();
            Registry.CurrentUser.DeleteSubKey(TestsRoot, throwOnMissingSubKey: false);
        }
    }
}
