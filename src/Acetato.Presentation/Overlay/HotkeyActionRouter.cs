using System.Windows.Threading;
using Acetato.Application.Abstractions;
using Acetato.Application.Overlay;
using Acetato.Domain;
using Acetato.Presentation.Subscription;

namespace Acetato.Presentation.Overlay;

/// <summary>
/// Enruta cada <see cref="HotkeyAction"/> a su manejador y lo marshala al hilo
/// de UI (los eventos del servicio de atajos llegan en su hilo de bombeo). El
/// mapeo es un diccionario para escalar a N atajos sin un switch que dispararía
/// la complejidad permitida. Las acciones de dibujo van por el
/// <see cref="OverlayBroadcaster"/>, que las reparte entre las panes (HU-09). Sin
/// suscripción (HU-40), cualquier atajo abre la ventanita y no hace nada más.
/// </summary>
internal sealed class HotkeyActionRouter
{
    private readonly Dispatcher _dispatcher;
    private readonly SubscriptionLock _access;
    private readonly Dictionary<HotkeyAction, Action> _handlers;

    public HotkeyActionRouter(
        IOverlayController controller,
        OverlayBroadcaster broadcaster,
        HotkeyRouterTargets targets,
        Dispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(targets);
        _dispatcher = dispatcher;
        _access = targets.Access;
        _handlers = BuildHandlers(controller, broadcaster);
        _handlers[HotkeyAction.CycleWhiteboard] = targets.Whiteboard.Cycle;
        _handlers[HotkeyAction.ToggleToolbarCollapsed] = () => ToggleToolbar(controller, targets.ToolbarLayout);
    }

    /// <summary>Manejador del evento <c>ActionRequested</c> del servicio de atajos.</summary>
    public void Handle(object? sender, HotkeyActionEventArgs e)
    {
        if (_handlers.TryGetValue(e.Action, out var handler))
        {
            // El bloqueo se mira en el hilo de la interfaz, donde cambia.
            _ = _dispatcher.BeginInvoke(() => _access.Run(handler));
        }
    }

    private static Dictionary<HotkeyAction, Action> BuildHandlers(IOverlayController controller, OverlayBroadcaster broadcaster) => new()
    {
        [HotkeyAction.Toggle] = controller.Toggle,
        [HotkeyAction.DrawingModeToggle] = () => controller.SetDrawingMode(!controller.IsDrawingMode),
        [HotkeyAction.Clear] = broadcaster.Clear,
        [HotkeyAction.ColorRed] = () => broadcaster.SelectColor(TintaColor.Red),
        [HotkeyAction.ColorBlue] = () => broadcaster.SelectColor(TintaColor.Blue),
        [HotkeyAction.ColorYellow] = () => broadcaster.SelectColor(TintaColor.Yellow),
        [HotkeyAction.ColorGreen] = () => broadcaster.SelectColor(TintaColor.Green),
        [HotkeyAction.ColorWhite] = () => broadcaster.SelectColor(TintaColor.White),
        [HotkeyAction.ColorBlack] = () => broadcaster.SelectColor(TintaColor.Black),
        [HotkeyAction.ColorGradient] = broadcaster.SelectGradient,
        [HotkeyAction.Undo] = broadcaster.Undo,
        [HotkeyAction.CycleTool] = broadcaster.CycleTool,
        [HotkeyAction.Capture] = broadcaster.LaunchScreenClip,
        [HotkeyAction.SelectTextTool] = () => broadcaster.SelectTool(ToolKind.Text),
        [HotkeyAction.SelectLaserTool] = () => broadcaster.SelectTool(ToolKind.Laser),
        [HotkeyAction.SelectMoveTool] = () => broadcaster.SelectTool(ToolKind.Move),
        [HotkeyAction.SelectPencilTool] = () => broadcaster.SelectTool(ToolKind.Pencil),
        [HotkeyAction.SelectHighlighterTool] = () => broadcaster.SelectTool(ToolKind.Highlighter),
        [HotkeyAction.SelectEraserTool] = () => broadcaster.SelectTool(ToolKind.Eraser),
        [HotkeyAction.SelectLineTool] = () => broadcaster.SelectTool(ToolKind.Line),
        [HotkeyAction.SelectArrowTool] = () => broadcaster.SelectTool(ToolKind.Arrow),
        [HotkeyAction.SelectRectangleTool] = () => broadcaster.SelectTool(ToolKind.Rectangle),
        [HotkeyAction.SelectEllipseTool] = () => broadcaster.SelectTool(ToolKind.Ellipse),
        [HotkeyAction.ThicknessUp] = broadcaster.IncreaseThickness,
        [HotkeyAction.ThicknessDown] = broadcaster.DecreaseThickness,
        [HotkeyAction.EnterPointerMode] = () => EnterPointerMode(controller, broadcaster),
        [HotkeyAction.DeleteSelection] = broadcaster.DeleteSelection,
    };

    // Plegar barra (HU-25): con la capa oculta la barra no se ve, así que no hace nada.
    private static void ToggleToolbar(IOverlayController controller, IToolbarLayout toolbarLayout)
    {
        if (controller.IsVisible)
        {
            toolbarLayout.ToggleCollapsed();
        }
    }

    // Esc (HU-24): con un texto en edición solo lo confirma; si no, sale del dibujo.
    private static void EnterPointerMode(IOverlayController controller, OverlayBroadcaster broadcaster)
    {
        if (!broadcaster.TryCommitText())
        {
            controller.SetDrawingMode(false);
        }
    }
}
