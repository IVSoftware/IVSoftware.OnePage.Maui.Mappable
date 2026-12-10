using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Foundation;

namespace IVSoftware.OnePage.Maui.Mappable.Demo
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
