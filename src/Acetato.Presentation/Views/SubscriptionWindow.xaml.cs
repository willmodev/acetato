using System.Windows;

namespace Acetato.Presentation.Views;

/// <summary>
/// Ventanita de suscripción (HU-40). La abre <c>SubscriptionWindowLauncher</c> con su
/// ViewModel. El code-behind solo llama a InitializeComponent (MVVM estricto).
/// </summary>
public partial class SubscriptionWindow : Window
{
    public SubscriptionWindow()
    {
        InitializeComponent();
    }
}
