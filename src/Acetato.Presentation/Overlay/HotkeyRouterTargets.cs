using Acetato.Application.Abstractions;
using Acetato.Presentation.Subscription;

namespace Acetato.Presentation.Overlay;

/// <summary>
/// Lo que el enrutador de atajos necesita además de la capa y el broadcaster: la barra
/// plegable (HU-25), la pizarra (HU-35) y el bloqueo sin suscripción (HU-40).
/// </summary>
internal sealed record HotkeyRouterTargets(IToolbarLayout ToolbarLayout, IWhiteboard Whiteboard, SubscriptionLock Access);
