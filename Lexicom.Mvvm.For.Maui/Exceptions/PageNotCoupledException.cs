using Lexicom.Mvvm.For.Maui.Extensions;

namespace Lexicom.Mvvm.For.Maui.Exceptions;

public class PageNotCoupledException(Type? viewModelType) : Exception($"The view model '{viewModelType?.FullName ?? "null"}' does not have a page coupled to it. Make sure you are calling '{nameof(IViewModelServiceBuilder)}.{nameof(ViewModelServiceBuilderExtensions.ForPage)}()' when registering the view model.")
{
}
