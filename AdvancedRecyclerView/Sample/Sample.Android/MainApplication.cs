using Android.App;
using Android.Runtime;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.DependencyInjection;
using MvvmCross.Platforms.Android.Hosting;
using MvvmCross.Platforms.Android.Views;
using Sample.Core.ViewModels;

namespace Sample.Android;

[Application]
public class MainApplication : MvxAndroidApplication
{
    public MainApplication(IntPtr javaReference, JniHandleOwnership transfer)
        : base(javaReference, transfer)
    {
    }

    public override void OnCreate()
    {
        base.OnCreate();

        MvxAndroidHostBuilder.CreateBuilder(this)
            .StartWith<MainViewModel>()
            .ConfigureServices(services =>
            {
                services.AddLogging();
                services.AddMvxBindings(_ => { });
                services.AddMvxViewModels(typeof(MainViewModel).Assembly);
                services.AddMvxAndroidViews(typeof(MainApplication).Assembly);
            })
            .Build()
            .Start()
            .GetAwaiter()
            .GetResult();
    }
}
