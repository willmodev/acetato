using System.Windows.Controls;
using System.Windows.Threading;
using Acetato.Application.Abstractions;
using Acetato.Application.Drawing;
using Acetato.Application.Overlay;
using Acetato.Presentation.Behaviors;
using Acetato.Presentation.Overlay;
using Acetato.Presentation.Subscription;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Acetato.Presentation.Tests;

/// <summary>
/// Enrutado de atajos: el router marshala la acción al hilo de UI. El recorte
/// abre la herramienta del sistema (HU-23), Esc sale del modo dibujo (HU-24) y
/// «Plegar barra» pliega la barra solo con la capa visible (HU-25).
/// </summary>
public sealed class HotkeyActionRouterTests
{
    [Fact]
    public void Capture_launches_the_screen_clip()
    {
        var screenClip = Substitute.For<IScreenClipLauncher>();

        WpfTestHost.Run(() => Route(HotkeyAction.Capture, screenClip, Substitute.For<IOverlayController>()));

        screenClip.Received(1).Launch();
    }

    [Fact]
    public void The_highlighter_shortcut_selects_the_highlighter_tool()
    {
        var settings = Substitute.For<IDrawingSettings>();
        var controller = Substitute.For<IOverlayController>();

        WpfTestHost.Run(() =>
        {
            var broadcaster = new OverlayBroadcaster(
                Substitute.For<IOverlayCanvasProvider>(),
                Substitute.For<ICursorPositionProvider>(),
                settings,
                new ScreenClipServices(Substitute.For<IScreenClipLauncher>(), NullLogger<OverlayBroadcaster>.Instance, Substitute.For<IWhiteboard>()),
                controller);
            var dispatcher = Dispatcher.CurrentDispatcher;
            var router = new HotkeyActionRouter(controller, broadcaster, Targets(), dispatcher);

            router.Handle(null, new HotkeyActionEventArgs(HotkeyAction.SelectHighlighterTool));
            dispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
            return true;
        });

        settings.Received(1).SelectTool(Domain.ToolKind.Highlighter);
    }

    [Fact]
    public void The_whiteboard_shortcut_cycles_the_whiteboard()
    {
        var whiteboard = Substitute.For<IWhiteboard>();
        var controller = Substitute.For<IOverlayController>();

        WpfTestHost.Run(() =>
        {
            var broadcaster = new OverlayBroadcaster(
                Substitute.For<IOverlayCanvasProvider>(),
                Substitute.For<ICursorPositionProvider>(),
                Substitute.For<IDrawingSettings>(),
                new ScreenClipServices(Substitute.For<IScreenClipLauncher>(), NullLogger<OverlayBroadcaster>.Instance, whiteboard),
                controller);
            var dispatcher = Dispatcher.CurrentDispatcher;
            var router = new HotkeyActionRouter(controller, broadcaster, Targets(whiteboard: whiteboard), dispatcher);

            router.Handle(null, new HotkeyActionEventArgs(HotkeyAction.CycleWhiteboard));
            dispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
            return true;
        });

        whiteboard.Received(1).Cycle();
    }

    [Fact]
    public void Esc_leaves_drawing_mode()
    {
        var controller = Substitute.For<IOverlayController>();

        WpfTestHost.Run(() => Route(HotkeyAction.EnterPointerMode, Substitute.For<IScreenClipLauncher>(), controller));

        controller.Received(1).SetDrawingMode(false);
    }

    [Fact]
    public void Esc_while_editing_a_text_only_commits_it()
    {
        var controller = Substitute.For<IOverlayController>();
        var canvas = Substitute.For<IOverlayCanvas>();
        canvas.TryCommitText().Returns(true);
        var canvases = Substitute.For<IOverlayCanvasProvider>();
        canvases.Canvases.Returns([canvas]);

        WpfTestHost.Run(() => Route(HotkeyAction.EnterPointerMode, Substitute.For<IScreenClipLauncher>(), controller, canvases));

        canvas.Received(1).TryCommitText();
        controller.DidNotReceive().SetDrawingMode(Arg.Any<bool>());
    }

    [Fact]
    public void Fold_bar_toggles_the_bar_while_the_layer_is_visible()
    {
        var controller = Substitute.For<IOverlayController>();
        controller.IsVisible.Returns(true);
        var layout = Substitute.For<IToolbarLayout>();

        WpfTestHost.Run(() => Route(HotkeyAction.ToggleToolbarCollapsed, Substitute.For<IScreenClipLauncher>(), controller, targets: Targets(layout)));

        layout.Received(1).ToggleCollapsed();
    }

    [Fact]
    public void Fold_bar_does_nothing_while_the_layer_is_hidden()
    {
        var controller = Substitute.For<IOverlayController>();
        controller.IsVisible.Returns(false);
        var layout = Substitute.For<IToolbarLayout>();

        WpfTestHost.Run(() => Route(HotkeyAction.ToggleToolbarCollapsed, Substitute.For<IScreenClipLauncher>(), controller, targets: Targets(layout)));

        layout.DidNotReceive().ToggleCollapsed();
    }

    [Fact]
    public void Committing_on_a_canvas_without_text_does_nothing()
    {
        var committed = WpfTestHost.Run(() => TextAnnotationBehavior.TryCommit(new InkCanvas()));

        committed.Should().BeFalse();
    }

    [Fact]
    public void Without_subscription_a_shortcut_only_opens_the_window()
    {
        var screenClip = Substitute.For<IScreenClipLauncher>();
        var controller = Substitute.For<IOverlayController>();
        var prompt = Substitute.For<ISubscriptionPrompt>();

        WpfTestHost.Run(() => Route(HotkeyAction.Capture, screenClip, controller, targets: Targets(access: TestSubscription.Locked(prompt: prompt))));

        screenClip.DidNotReceive().Launch();
        prompt.Received(1).Open();
    }

    [Fact]
    public void Without_subscription_the_toggle_shortcut_does_not_show_the_layer()
    {
        var controller = Substitute.For<IOverlayController>();

        WpfTestHost.Run(() => Route(HotkeyAction.Toggle, Substitute.For<IScreenClipLauncher>(), controller, targets: Targets(access: TestSubscription.Locked(controller))));

        controller.DidNotReceive().Toggle();
    }

    // Enruta la acción y vacía la cola del dispatcher para que corra el manejador.
    private static bool Route(
        HotkeyAction action,
        IScreenClipLauncher screenClip,
        IOverlayController controller,
        IOverlayCanvasProvider? canvases = null,
        HotkeyRouterTargets? targets = null)
    {
        var broadcaster = new OverlayBroadcaster(
            canvases ?? Substitute.For<IOverlayCanvasProvider>(),
            Substitute.For<ICursorPositionProvider>(),
            Substitute.For<IDrawingSettings>(),
            new ScreenClipServices(screenClip, NullLogger<OverlayBroadcaster>.Instance, Substitute.For<IWhiteboard>()),
            controller);
        var dispatcher = Dispatcher.CurrentDispatcher;
        var router = new HotkeyActionRouter(controller, broadcaster, targets ?? Targets(), dispatcher);

        router.Handle(null, new HotkeyActionEventArgs(action));
        dispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);
        return true;
    }

    // Lo demás que pide el enrutador: por defecto, de mentira y con la suscripción activa.
    private static HotkeyRouterTargets Targets(
        IToolbarLayout? layout = null,
        IWhiteboard? whiteboard = null,
        SubscriptionLock? access = null) =>
        new(layout ?? Substitute.For<IToolbarLayout>(), whiteboard ?? Substitute.For<IWhiteboard>(), access ?? TestSubscription.Unlocked());
}
