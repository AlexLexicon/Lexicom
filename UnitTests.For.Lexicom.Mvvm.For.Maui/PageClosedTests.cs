using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Lexicom.Mvvm;
using Lexicom.Mvvm.Extensions;
using Lexicom.Mvvm.For.Maui;
using Lexicom.Mvvm.For.Maui.Extensions;
using Lexicom.Mvvm.For.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using UnitTests.For.Lexicom.Mvvm.For.Maui.Constructs;

namespace UnitTests.For.Lexicom.Mvvm.For.Maui;

/*
 * these tests run without platform handlers so pages are never 'loaded' and the
 * cleanup runs as soon as the page leaves. waiting for a loaded page to unload
 * before cleaning up can only be checked in a running app.
 */
public class PageClosedTests
{
    [Fact]
    public async Task Popped_Page_Disposes_And_Unregisters_ViewModel()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        Page page = services.GetRequiredService<IViewModelFactory>().CreatePage<PageViewModel>();
        var viewModel = (PageViewModel)page.BindingContext;
        await navigationPage.PushAsync(page);

        //act
        await navigationPage.PopAsync();
        services.GetRequiredService<IMessenger>().Send(new PingMessage());

        //assert
        Assert.Equal(1, viewModel.DisposeCount);
        Assert.Equal(0, viewModel.PingCount);
        Assert.Null(page.BindingContext);
    }

    [Fact]
    public async Task Covered_Page_Is_Not_Disposed_Until_It_Is_Popped()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        var factory = services.GetRequiredService<IViewModelFactory>();
        Page pageA = factory.CreatePage<PageViewModel>();
        Page pageB = factory.CreatePage<PageViewModel>();
        var viewModelA = (PageViewModel)pageA.BindingContext;
        var viewModelB = (PageViewModel)pageB.BindingContext;

        //act
        await navigationPage.PushAsync(pageA);
        await navigationPage.PushAsync(pageB);
        int viewModelADisposeCountWhileCovered = viewModelA.DisposeCount;
        await navigationPage.PopAsync();
        services.GetRequiredService<IMessenger>().Send(new PingMessage());

        //assert
        Assert.Equal(0, viewModelADisposeCountWhileCovered);
        Assert.Equal(0, viewModelA.DisposeCount);
        Assert.Equal(1, viewModelA.PingCount);
        Assert.Same(viewModelA, pageA.BindingContext);
        Assert.Equal(1, viewModelB.DisposeCount);
    }

    [Fact]
    public async Task PopToRoot_Disposes_Every_Removed_Page()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        var factory = services.GetRequiredService<IViewModelFactory>();
        Page pageA = factory.CreatePage<PageViewModel>();
        Page pageB = factory.CreatePage<PageViewModel>();
        var viewModelA = (PageViewModel)pageA.BindingContext;
        var viewModelB = (PageViewModel)pageB.BindingContext;
        await navigationPage.PushAsync(pageA);
        await navigationPage.PushAsync(pageB);

        //act
        await navigationPage.PopToRootAsync();

        //assert
        Assert.Equal(1, viewModelA.DisposeCount);
        Assert.Equal(1, viewModelB.DisposeCount);
    }

    [Fact]
    public async Task RemovePage_Disposes_The_Removed_Page_Only()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        var factory = services.GetRequiredService<IViewModelFactory>();
        Page pageA = factory.CreatePage<PageViewModel>();
        Page pageB = factory.CreatePage<PageViewModel>();
        var viewModelA = (PageViewModel)pageA.BindingContext;
        var viewModelB = (PageViewModel)pageB.BindingContext;
        await navigationPage.PushAsync(pageA);
        await navigationPage.PushAsync(pageB);

        //act
        navigationPage.Navigation.RemovePage(pageA);

        //assert
        Assert.Equal(1, viewModelA.DisposeCount);
        Assert.Equal(0, viewModelB.DisposeCount);
    }

    [Fact]
    public async Task CloseCommand_Disposes_Exactly_Once()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        Page page = services.GetRequiredService<IViewModelFactory>().CreatePage<PageViewModel>();
        var viewModel = (PageViewModel)page.BindingContext;
        await navigationPage.PushAsync(page);

        //act
        await ((IAsyncRelayCommand)viewModel.CloseCommand!).ExecuteAsync(null);

        //assert
        Assert.Equal(1, viewModel.DisposeCount);
        Assert.DoesNotContain(page, navigationPage.Navigation.NavigationStack);
    }

    [Fact]
    public async Task Singleton_And_Opted_Out_ViewModels_Are_Never_Disposed()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        var factory = services.GetRequiredService<IViewModelFactory>();
        Page singletonPage = factory.CreatePage<SingletonPageViewModel>();
        Page optedOutPage = factory.CreatePage<OptedOutPageViewModel>();
        var singletonViewModel = (PageViewModel)singletonPage.BindingContext;
        var optedOutViewModel = (PageViewModel)optedOutPage.BindingContext;

        //act
        await navigationPage.PushAsync(singletonPage);
        await navigationPage.PopAsync();
        await navigationPage.PushAsync(optedOutPage);
        await navigationPage.PopAsync();

        //assert
        Assert.Equal(0, singletonViewModel.DisposeCount);
        Assert.Equal(0, optedOutViewModel.DisposeCount);
        Assert.Same(singletonViewModel, singletonPage.BindingContext);
        Assert.Same(optedOutViewModel, optedOutPage.BindingContext);
    }

    [Fact]
    public async Task Popped_Modal_Page_Is_Disposed()
    {
        //arrange
        var (services, navigationPage) = Arrange();
        _ = new Window(navigationPage);
        Page page = services.GetRequiredService<IViewModelFactory>().CreatePage<PageViewModel>();
        var viewModel = (PageViewModel)page.BindingContext;
        await navigationPage.Navigation.PushModalAsync(page);
        int disposeCountWhileShown = viewModel.DisposeCount;

        //act
        await ((IAsyncRelayCommand)viewModel.CloseCommand!).ExecuteAsync(null);

        //assert
        Assert.Equal(0, disposeCountWhileShown);
        Assert.Equal(1, viewModel.DisposeCount);
        Assert.Empty(navigationPage.Navigation.ModalStack);
    }

    [Fact]
    public void Window_Root_Page_Is_Disposed_When_The_Window_Is_Destroyed()
    {
        //arrange
        var (services, _) = Arrange();
        Page page = services.GetRequiredService<IViewModelFactory>().CreatePage<PageViewModel>();
        var viewModel = (PageViewModel)page.BindingContext;
        var window = new Window(page);

        //act
        ((IWindow)window).Destroying();

        //assert
        Assert.Equal(1, viewModel.DisposeCount);
    }

    [Fact]
    public void Replaced_Window_Page_Is_Disposed()
    {
        //arrange
        var (services, _) = Arrange();
        Page page = services.GetRequiredService<IViewModelFactory>().CreatePage<PageViewModel>();
        var viewModel = (PageViewModel)page.BindingContext;
        var window = new Window(page);

        //act
        window.Page = new ContentPage();

        //assert
        Assert.Equal(1, viewModel.DisposeCount);
    }

    [Fact]
    public void Resolved_Page_Follows_The_ViewModels_Lifetime_Even_When_Set_After_ForPage()
    {
        //arrange
        var (services, _) = Arrange();

        //act
        var transientPage1 = services.GetRequiredService<TestPage>();
        var transientPage2 = services.GetRequiredService<TestPage>();
        var singletonPage1 = services.GetRequiredService<SingletonTestPage>();
        var singletonPage2 = services.GetRequiredService<SingletonTestPage>();

        //assert
        Assert.NotSame(transientPage1, transientPage2);
        Assert.NotSame(transientPage1.BindingContext, transientPage2.BindingContext);
        Assert.Same(singletonPage1, singletonPage2);
    }

    private static (IServiceProvider Services, NavigationPage NavigationPage) Arrange()
    {
        var services = new ServiceCollection();

        services.AddLexicomMvvm(mvvm =>
        {
            //the configure overload of 'AddViewModel' defaults to a singleton lifetime.
            mvvm.AddViewModel<PageViewModel>(vm =>
            {
                vm.ForPage<TestPage>();
                vm.ServiceLifetime = ServiceLifetime.Transient;
            });
            mvvm.AddViewModel<SingletonPageViewModel>(vm =>
            {
                vm.ServiceLifetime = ServiceLifetime.Singleton;
                vm.ForPage<SingletonTestPage>();
            });
            mvvm.AddViewModel<OptedOutPageViewModel>(vm =>
            {
                vm.ServiceLifetime = ServiceLifetime.Transient;
                vm.ForPage<OptedOutTestPage>(isViewModelDisposedWhenClosed: false);
            });
        });

        //a maui app registers logging itself so the tests do the same.
        services.AddLogging();

        //the same registrations as 'AddMvvm' for maui, but with a scheduler that does not need a ui thread.
        services.AddSingleton<IMessengerScheduler, TestMessengerScheduler>();
        services.TryAddSingleton<IPageNavigationAccessor, PageNavigationAccessor>();
        services.Replace(new ServiceDescriptor(typeof(IViewModelFactory), typeof(MauiViewModelFactory), ServiceLifetime.Singleton));

        return (services.BuildServiceProvider(), new NavigationPage(new ContentPage()));
    }
}
