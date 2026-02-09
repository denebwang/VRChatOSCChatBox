using System.Net;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LucHeart.CoreOSC;
using Microsoft.Extensions.Configuration;
using VRChatOSCChatBox.Configs;
using VRChatOSCChatBox.Resources;
using VRChatOSCChatBox.Utilities;

namespace VRChatOSCChatBox.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public string WindowTitle { get; } = Localization.Window_Title;
    [ObservableProperty] public partial string Text { get; set; } = "";
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendOnEnterCommand), nameof(SendOnCtrlEnterCommand))]
    public partial bool UseCtrlEnter { get; set; } = true;
    public string VersionInfo { get; }
    
    private readonly IOscSender oscSender;

    public MainWindowViewModel(IConfiguration config, ApplicationMetadata metadata)
    {
        var oscConfig = config.GetOrCreate<OscConfig>("Osc");
        oscSender = new OscSender(new IPEndPoint(IPAddress.Parse(oscConfig.HostAddress), oscConfig.Port));
        var version = metadata.Version?.ToString() ?? "unknown";
        var buildDate = metadata.BuildDate ?? "unknown";
        VersionInfo = $"v{version} | {buildDate}";
    }

    [RelayCommand]
    private async Task SendOsc()
    {
        var message = new OscMessage("/chatbox/input", Text, true);
        await oscSender.SendAsync(message);
        Text = string.Empty;
    }

    private bool CanSendOnEnter() => !UseCtrlEnter;

    [RelayCommand(CanExecute = nameof(CanSendOnEnter))]
    private Task SendOnEnter() => SendOsc();

    private bool CanSendOnCtrlEnter() => UseCtrlEnter;

    [RelayCommand(CanExecute = nameof(CanSendOnCtrlEnter))]
    private Task SendOnCtrlEnter() => SendOsc();
}
