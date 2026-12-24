using Android.App;
using Android.Runtime;
using Microsoft.Extensions.DependencyInjection;
using MvvmCross.AdvancedRecyclerView;
using MvvmCross.DependencyInjection;
using MvvmCross.Platforms.Android.Hosting;
using MvvmCross.Platforms.Android.Views;
using Sample.Android.Adapters.Expandable;
using Sample.Android.Adapters.SimpleList;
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

        // The classes that strings.xml names. Trimming and NativeAOT can't see those names.
        MvxAdvancedRecyclerViewTypeRegistry.Register<SimpleListUniqueIdProvider>();
        MvxAdvancedRecyclerViewTypeRegistry.Register<SimpleListSwipeableTemplate>();
        MvxAdvancedRecyclerViewTypeRegistry.Register<SampleGroupedDataConverter>();
        MvxAdvancedRecyclerViewTypeRegistry.Register<SampleExpandableTemplateSelector>();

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
