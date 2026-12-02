using System.Windows.Media;
using Acetato.Application.Abstractions;
using Acetato.Application.Drawing;
using Acetato.Application.Overlay;
using Acetato.Domain;
using Acetato.Presentation.Resources;
using Acetato.Presentation.Settings;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Acetato.Presentation.ViewModels;

/// <summary>
/// ViewModel de la barra flotante (HU-10). Las acciones de dibujo (limpiar,
/// deshacer, recortar) van por el <see cref="OverlayBroadcaster"/>, que las
/// reparte entre las panes de cada monitor (HU-09); color/grosor/herramienta van
/// por el estado compartido. Refleja el estado activo (tinta/grosor) para
/// resaltarlo con el acento. Gestiona los popovers y el cierre. Cada botón
/// tiene un tooltip con su nombre y, si su acción tiene atajo, la combinación
/// vigente (HU-22). El botón Puntero (HU-24) sale del modo dibujo sin ocultar
/// nada; elegir una herramienta vuelve a él. El ojo (HU-25) pliega la barra a
/// asa, separador y ojo sin tocar el dibujo. El code-behind solo llama a
/// InitializeComponent.
/// </summary>
public sealed partial class ToolbarViewModel : ObservableObject, IDisposable
{
    private readonly IDrawingSettings _settings;
    private readonly IOverlayController _controller;
    private readonly OverlayBroadcaster _broadcaster;
    private readonly SettingsWindowLauncher _settingsLauncher;
    private readonly IToolbarLayout _layout;
    private readonly IWhiteboard _whiteboard;

    /// <summary>Pincel de la tinta activa, o el degradado de muestra (para el botón de color de la barra).</summary>
    [ObservableProperty]
    private Brush _activeInkBrush = Brushes.Transparent;

    /// <summary>Indica si el popover de tintas está abierto.</summary>
    [ObservableProperty]
    private bool _isInkPopoverOpen;

    /// <summary>Indica si el popover de grosor está abierto.</summary>
    [ObservableProperty]
    private bool _isThicknessPopoverOpen;

    /// <summary>Indica si la capa deja pasar los clics (modo puntero, HU-24).</summary>
    [ObservableProperty]
    private bool _isPointerMode;

    /// <summary>
    /// Relleno de la hoja en el icono de la pizarra (HU-35): transparente si está apagada,
    /// <c>Board.White</c> si es blanca y <c>Board.Black</c> si es negra.
    /// </summary>
    [ObservableProperty]
    private Brush _whiteboardFill = Brushes.Transparent;

    /// <summary>Indica si la barra está plegada a asa, separador y ojo (HU-25).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CollapseHint), nameof(EyeGlyph))]
    private bool _isCollapsed;

    public ToolbarViewModel(
        OverlayBroadcaster broadcaster,
        IDrawingSettings settings,
        IOverlayController controller,
        ToolbarChrome chrome,
        WelcomeCardViewModel welcome)
    {
        ArgumentNullException.ThrowIfNull(chrome);
        Welcome = welcome;
        _broadcaster = broadcaster;
        _settingsLauncher = chrome.SettingsLauncher;
        _layout = chrome.Layout;
        _whiteboard = chrome.Whiteboard;
        _settings = settings;
        _controller = controller;
        DragHandler = chrome.DragHandler;
        Swatches = InkSwatchFactory.Create();
        Thicknesses = BuildThicknesses();
        var shortcuts = chrome.Shortcuts;
        Tools = BuildTools(shortcuts);
        PointerHint = shortcuts.Hint("Toolbar.Pointer", HotkeyAction.EnterPointerMode);
        MoveHint = shortcuts.Hint("Toolbar.MoveBar");
        HideBarHint = shortcuts.Hint("Toolbar.HideBar", HotkeyAction.ToggleToolbarCollapsed);
        ShowBarHint = shortcuts.Hint("Toolbar.ShowBar", HotkeyAction.ToggleToolbarCollapsed);
        ColorHint = shortcuts.Hint("Toolbar.Color");
        ThicknessHint = shortcuts.Hint("Toolbar.Thickness");
        UndoHint = shortcuts.Hint("Toolbar.Undo", HotkeyAction.Undo);
        ClearHint = shortcuts.Hint("Toolbar.Clear", HotkeyAction.Clear);
        CaptureHint = shortcuts.Hint("Toolbar.Capture", HotkeyAction.Capture);
        WhiteboardHint = shortcuts.Hint("Toolbar.Whiteboard", HotkeyAction.CycleWhiteboard);
        SettingsHint = shortcuts.Hint("Toolbar.Settings");
        CloseHint = shortcuts.Hint("Toolbar.Close", HotkeyAction.Toggle);
        _settings.Changed += OnSettingsChanged;
        _controller.StateChanged += OnOverlayStateChanged;
        _layout.Changed += OnLayoutChanged;
        _whiteboard.Changed += OnWhiteboardChanged;
        SyncMode();
        SyncCollapsed();
        SyncWhiteboard();
    }

    /// <summary>Inicia el arrastre nativo de la ventana desde el grip.</summary>
    public IWindowDragHandler DragHandler { get; }

    /// <summary>La tarjeta de bienvenida bajo la barra (HU-38).</summary>
    public WelcomeCardViewModel Welcome { get; }

    /// <summary>Tooltip del grip de arrastre.</summary>
    public ShortcutHint MoveHint { get; }

    /// <summary>Tooltip del ojo con la barra desplegada (HU-25).</summary>
    public ShortcutHint HideBarHint { get; }

    /// <summary>Tooltip del ojo con la barra plegada (HU-25).</summary>
    public ShortcutHint ShowBarHint { get; }

    /// <summary>Tooltip vigente del ojo: nombra la acción que hará el clic.</summary>
    public ShortcutHint CollapseHint => IsCollapsed ? ShowBarHint : HideBarHint;

    /// <summary>Icono del ojo: muestra el estado de la barra (abierto o tachado).</summary>
    public Geometry EyeGlyph => Glyph(IsCollapsed ? "Icon.EyeOff" : "Icon.Eye");

    /// <summary>Tooltip del botón Puntero (HU-24).</summary>
    public ShortcutHint PointerHint { get; }

    /// <summary>Tooltip del botón de tinta.</summary>
    public ShortcutHint ColorHint { get; }

    /// <summary>Tooltip del botón de grosor.</summary>
    public ShortcutHint ThicknessHint { get; }

    /// <summary>Tooltip de Deshacer, con su atajo.</summary>
    public ShortcutHint UndoHint { get; }

    /// <summary>Tooltip del botón que borra todos los trazos, con su atajo.</summary>
    public ShortcutHint ClearHint { get; }

    /// <summary>Tooltip de Recortar, con su atajo.</summary>
    public ShortcutHint CaptureHint { get; }

    /// <summary>Tooltip de la Pizarra, con su atajo (HU-35).</summary>
    public ShortcutHint WhiteboardHint { get; }

    /// <summary>Tooltip de Ajustes.</summary>
    public ShortcutHint SettingsHint { get; }

    /// <summary>Tooltip de Cerrar, con el atajo de Mostrar/ocultar (hace lo mismo).</summary>
    public ShortcutHint CloseHint { get; }

    /// <summary>Las 6 tintas del popover de color y, al final, la muestra del modo Degradado.</summary>
    public IReadOnlyList<InkSwatchItem> Swatches { get; }

    /// <summary>Los pasos de grosor del popover.</summary>
    public IReadOnlyList<ThicknessItem> Thicknesses { get; }

    /// <summary>Las herramientas de la barra (HU-11).</summary>
    public IReadOnlyList<ToolItem> Tools { get; }

    /// <summary>Abre o cierra el popover de tintas (cierra el de grosor).</summary>
    [RelayCommand]
    private void ToggleInkPopover()
    {
        IsThicknessPopoverOpen = false;
        IsInkPopoverOpen = !IsInkPopoverOpen;
    }

    /// <summary>Abre o cierra el popover de grosor (cierra el de tintas).</summary>
    [RelayCommand]
    private void ToggleThicknessPopover()
    {
        IsInkPopoverOpen = false;
        IsThicknessPopoverOpen = !IsThicknessPopoverOpen;
    }

    /// <summary>
    /// Elige una tinta sólida o el modo Degradado y cierra el popover (HU-05/HU-19).
    /// </summary>
    [RelayCommand]
    private void PickSwatch(InkSwatchItem swatch)
    {
        if (swatch.Color is { } color)
        {
            _settings.SelectColor(color);
        }
        else
        {
            _settings.SelectGradient();
        }

        IsInkPopoverOpen = false;
    }

    /// <summary>Elige un grosor por índice y cierra el popover (HU-06/HU-10).</summary>
    [RelayCommand]
    private void PickThickness(int index)
    {
        _settings.SelectThickness(index);
        IsThicknessPopoverOpen = false;
    }

    /// <summary>
    /// Selecciona la herramienta activa (HU-11). Desde el modo puntero vuelve
    /// además al modo dibujo (HU-24).
    /// </summary>
    [RelayCommand]
    private void PickTool(ToolKind tool)
    {
        _settings.SelectTool(tool);
        if (!_controller.IsDrawingMode)
        {
            _controller.SetDrawingMode(true);
        }
    }

    /// <summary>
    /// Sale del modo dibujo: los clics pasan a las ventanas de abajo y la barra
    /// y los trazos siguen visibles (HU-24). En modo puntero no hace nada.
    /// </summary>
    [RelayCommand]
    private void EnterPointerMode()
    {
        if (_controller.IsDrawingMode)
        {
            _controller.SetDrawingMode(false);
        }
    }

    /// <summary>Pliega o despliega la barra (HU-25). No cambia el modo ni la herramienta.</summary>
    [RelayCommand]
    private void ToggleCollapsed() => _layout.ToggleCollapsed();

    /// <summary>Deshace el último trazo de la pantalla bajo el cursor (HU-07/HU-09).</summary>
    [RelayCommand]
    private void Undo() => _broadcaster.Undo();

    /// <summary>Borra los trazos de todas las pantallas (HU-04/HU-09).</summary>
    [RelayCommand]
    private void Clear() => _broadcaster.Clear();

    /// <summary>Abre el recorte de pantalla de Windows (HU-23).</summary>
    [RelayCommand]
    private void Capture() => _broadcaster.LaunchScreenClip();

    /// <summary>
    /// Recorre la pizarra: apagada, blanca, negra (HU-35). Desde el modo puntero vuelve además al
    /// modo dibujo, como las herramientas; si la pizarra ya estaba prendida (el recorte la deja así),
    /// solo se vuelve a dibujar sobre ella sin cambiar su color.
    /// </summary>
    [RelayCommand]
    private void ToggleWhiteboard()
    {
        if (!_controller.IsDrawingMode)
        {
            _controller.SetDrawingMode(true);
            if (_whiteboard.Mode != WhiteboardMode.Off)
            {
                return;
            }
        }

        _whiteboard.Cycle();
    }

    /// <summary>Abre la ventana Ajustes (HU-21).</summary>
    [RelayCommand]
    private void OpenSettings() => _settingsLauncher.Open();

    /// <summary>Oculta el overlay y la barra (botón Cerrar).</summary>
    [RelayCommand]
    private void Close() => _controller.Toggle();

    private static List<ThicknessItem> BuildThicknesses()
    {
        var items = new List<ThicknessItem>(ThicknessScale.Steps.Count);
        for (int index = ThicknessScale.MinIndex; index <= ThicknessScale.MaxIndex; index++)
        {
            items.Add(new ThicknessItem(index, 6d + (index * 4d)));
        }

        return items;
    }

    // Herramientas de dibujo de la barra con el atajo que las elige (HU-22). El
    // Puntero no es una herramienta (HU-24): es un botón aparte, antes de estas.
    private static List<ToolItem> BuildTools(ToolbarShortcuts shortcuts) =>
    [
        new(ToolKind.Move, shortcuts.Hint("Tool.Move", HotkeyAction.SelectMoveTool), Glyph("Icon.Move"), true),
        new(ToolKind.Pencil, shortcuts.Hint("Tool.Pencil", HotkeyAction.SelectPencilTool), Glyph("Icon.Pencil"), true),
        new(ToolKind.Highlighter, shortcuts.Hint("Tool.Highlighter", HotkeyAction.SelectHighlighterTool), Glyph("Icon.Highlighter"), true),
        new(ToolKind.Laser, shortcuts.Hint("Tool.Laser", HotkeyAction.SelectLaserTool), Glyph("Icon.Laser"), true),
        new(ToolKind.Eraser, shortcuts.Hint("Tool.Eraser", HotkeyAction.SelectEraserTool), Glyph("Icon.Eraser"), true),
        new(ToolKind.Line, shortcuts.Hint("Tool.Line", HotkeyAction.SelectLineTool), Glyph("Icon.Line"), true),
        new(ToolKind.Arrow, shortcuts.Hint("Tool.Arrow", HotkeyAction.SelectArrowTool), Glyph("Icon.Arrow"), true),
        new(ToolKind.Rectangle, shortcuts.Hint("Tool.Rectangle", HotkeyAction.SelectRectangleTool), Glyph("Icon.Rectangle"), true),
        new(ToolKind.Ellipse, shortcuts.Hint("Tool.Ellipse", HotkeyAction.SelectEllipseTool), Glyph("Icon.Ellipse"), true),
        new(ToolKind.Text, shortcuts.Hint("Tool.Text", HotkeyAction.SelectTextTool), Glyph("Icon.Text"), true),
    ];

    // Resuelve la geometría del icono desde los recursos (igual que las tintas).
    private static Geometry Glyph(string key) => Resource<Geometry>(key);

    private static T Resource<T>(string key) => (T)System.Windows.Application.Current.Resources[key];

    private void OnSettingsChanged(object? sender, EventArgs e) => SyncActiveState();

    private void OnOverlayStateChanged(object? sender, EventArgs e) => SyncMode();

    private void OnLayoutChanged(object? sender, EventArgs e) => SyncCollapsed();

    private void OnWhiteboardChanged(object? sender, EventArgs e) => SyncWhiteboard();

    // El icono de la pizarra enseña su hoja: sin relleno si está apagada, blanca o negra (HU-35).
    private void SyncWhiteboard() => WhiteboardFill = _whiteboard.Mode switch
    {
        WhiteboardMode.White => Resource<Brush>("Board.White"),
        WhiteboardMode.Black => Resource<Brush>("Board.Black"),
        _ => Brushes.Transparent,
    };

    // Refleja el modo de la capa; al pasar a puntero se cierran los popovers.
    private void SyncMode()
    {
        IsPointerMode = !_controller.IsDrawingMode;
        if (IsPointerMode)
        {
            ClosePopovers();
        }

        SyncActiveState();
    }

    // Refleja el estado plegado (HU-25); al plegar se cierran los popovers.
    private void SyncCollapsed()
    {
        IsCollapsed = _layout.IsCollapsed;
        if (IsCollapsed)
        {
            ClosePopovers();
        }
    }

    private void ClosePopovers()
    {
        IsInkPopoverOpen = false;
        IsThicknessPopoverOpen = false;
    }

    private void SyncActiveState()
    {
        // Con Tintas degradadas, las muestras y el botón Color enseñan el par (HU-27).
        ActiveInkBrush = _settings.IsGradient
            ? InkSwatchFactory.GradientSample
            : InkSwatchFactory.FillFor(_settings.Color, _settings.InkPairsEnabled);
        foreach (var swatch in Swatches)
        {
            swatch.IsSelected = IsActive(swatch);
            if (swatch.Color is { } color)
            {
                swatch.Fill = InkSwatchFactory.FillFor(color, _settings.InkPairsEnabled);
            }
        }

        foreach (var step in Thicknesses)
        {
            step.IsSelected = step.Index == _settings.ThicknessIndex;
        }

        foreach (var tool in Tools)
        {
            // En modo puntero no se resalta ninguna herramienta (HU-24).
            tool.IsSelected = !IsPointerMode && tool.Kind == _settings.SelectedTool;
        }
    }

    // La muestra de degradado está activa con el modo; una tinta, solo fuera del modo.
    private bool IsActive(InkSwatchItem swatch) =>
        swatch.IsGradient ? _settings.IsGradient : !_settings.IsGradient && swatch.Color == _settings.Color;

    public void Dispose()
    {
        _settings.Changed -= OnSettingsChanged;
        _controller.StateChanged -= OnOverlayStateChanged;
        _layout.Changed -= OnLayoutChanged;
        _whiteboard.Changed -= OnWhiteboardChanged;
    }
}
