using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Maui.Deck;
using IVSoftware.OnePage.Portable.Mappable;
namespace IVSoftware.OnePage.Maui.Mappable.Demo;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        this.AttachOnePage();
        HandlerChanged += (sender, e) =>
        {
            var h = opstk.Height;
            opstk.IsVisible = true;
        };
        PropertyChanged += (sender, e) =>
        {
            switch(e.PropertyName)
            {
                case nameof(IsVisible):
                    break;
            }
        };
    }
}
