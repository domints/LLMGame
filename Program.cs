using System.ClientModel;
using LLMTextGame.Windows;
using LLMTextGame;
using LLMTextGame.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenAI;
using Terminal.Gui.App;
using Terminal.Gui.Configuration;
using Terminal.Gui.Views;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

ServiceCollection services = new();
services.AddSingleton<IConfiguration>(configuration);

services.AddSingleton<AppState>();

services.RegisterWindows();

var openAiConfig = configuration.GetRequiredSection<OpenAIConfig>("OpenAI");
OpenAIClient conn = new OpenAIClient(new ApiKeyCredential(openAiConfig.ApiKey), new OpenAIClientOptions()
{
    Endpoint = new Uri(openAiConfig.Endpoint)
});
conn.GetChatClient(openAiConfig.ModelId);

services.AddSingleton(conn);
var provider = services.BuildServiceProvider();
TextFieldSettings.Current = TextFieldSettings.Default with { DefaultCursorStyle = Terminal.Gui.Drivers.CursorStyle.BlinkingBlock };
using IApplication app = Application.Create();
app.Init();
var appState = provider.GetRequiredService<AppState>();
appState.NextWindow = typeof(SelectCampaignWindow);
while (appState.NextWindow != null)
{
    var nextWindow = provider.GetRequiredService(appState.NextWindow) as Window;
    app.Run(nextWindow!);
}