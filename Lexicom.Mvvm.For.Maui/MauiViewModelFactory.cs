using System.Diagnostics;
using CommunityToolkit.Mvvm.Messaging;
using Lexicom.Mvvm.Exceptions;

namespace Lexicom.Mvvm.For.Maui;

/// <exception cref="ArgumentNullException"/>
public class MauiViewModelFactory(IServiceProvider serviceProvider, IEnumerable<IMessenger> messengers) : ViewModelFactory(serviceProvider, messengers)
{
    public override TViewModel Create<TViewModel>()
    {
        return CreateViewModelAndTryCouplePage<TViewModel>(out _);
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="SingletonViewModelAlreadyExistsException"/>
    public override TViewModel Create<TViewModel, TModel>(TModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        TViewModel viewModel = base.Create<TViewModel, TModel>(model);

        TryCouplePage(viewModel, out _);

        return viewModel;
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="SingletonViewModelAlreadyExistsException"/>
    public override TViewModel Create<TViewModel, TModel1, TModel2>(TModel1 model1, TModel2 model2)
    {
        ArgumentNullException.ThrowIfNull(model1);
        ArgumentNullException.ThrowIfNull(model2);

        TViewModel viewModel = base.Create<TViewModel, TModel1, TModel2>(model1, model2);

        TryCouplePage(viewModel, out _);

        return viewModel;
    }
    /// <exception cref="ArgumentNullException"/>
    /// <exception cref="SingletonViewModelAlreadyExistsException"/>
    public override TViewModel Create<TViewModel, TModel1, TModel2, TModel3>(TModel1 model1, TModel2 model2, TModel3 model3)
    {
        ArgumentNullException.ThrowIfNull(model1);
        ArgumentNullException.ThrowIfNull(model2);
        ArgumentNullException.ThrowIfNull(model3);

        TViewModel viewModel = base.Create<TViewModel, TModel1, TModel2, TModel3>(model1, model2, model3);

        TryCouplePage(viewModel, out _);

        return viewModel;
    }

    public virtual TViewModel CreateViewModelAndTryCouplePage<TViewModel>(out Page? page) where TViewModel : notnull
    {
        TViewModel viewModel = base.Create<TViewModel>();

        TryCouplePage(viewModel, out page);

        return viewModel;
    }

    /// <exception cref="ArgumentNullException"/>
    protected virtual bool TryCouplePage<TViewModel>(TViewModel viewModel, out Page? page) where TViewModel : notnull
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        var viewModelPageCoupler = _serviceProvider.GetService<IViewModelPageCoupler<TViewModel>>();

        if (viewModelPageCoupler is not null)
        {
            object createdPossiblePage = ActivatorUtilities.CreateInstance(_serviceProvider, viewModelPageCoupler.PageType);

            if (createdPossiblePage is not Page createdPage)
            {
                throw new UnreachableException($"The page type '{viewModelPageCoupler.PageType?.Name ?? "null"}' is not of the type '{nameof(Page)}' but that shouldn't be possible.");
            }

            page = createdPage;

            viewModelPageCoupler.Couple(viewModel, page);

            return true;
        }

        page = null;

        return false;
    }
}
