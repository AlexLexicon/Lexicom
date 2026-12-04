using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Lexicom.Mvvm;
using Microsoft.Maui.Controls;

namespace UnitTests.For.Lexicom.Mvvm.For.Maui.Constructs;

public class PingMessage
{
}

public class PageViewModel : ObservableObject, IDisposable, IRecipient<PingMessage>, ICloseableViewModel
{
    public int DisposeCount { get; private set; }
    public int PingCount { get; private set; }
    public ICommand? CloseCommand { get; set; }

    public void Dispose()
    {
        DisposeCount++;
    }

    public void Receive(PingMessage message)
    {
        PingCount++;
    }
}
public class SingletonPageViewModel : PageViewModel
{
}
public class OptedOutPageViewModel : PageViewModel
{
}

public class TestPage : ContentPage
{
}
public class SingletonTestPage : ContentPage
{
}
public class OptedOutTestPage : ContentPage
{
}
