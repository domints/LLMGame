using System.ClientModel;
using LLMTextGame.Windows;
using LLMTextGame;
using LLMTextGame.Config;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Terminal.Gui.App;
using Terminal.Gui.Configuration;
using Terminal.Gui.Views;
using LLMTextGame.LLMServices;
using LLMTextGame.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

ServiceCollection services = new();
services.AddSingleton<IConfiguration>(configuration);

services.AddSingleton<AppState>();

services.RegisterWindows();

services.AddSingleton<PromptManager>();
var openAiConfig = configuration.GetRequiredSection<OpenAIConfig>("OpenAI");
services.AddSingleton(new OpenAI.Chat.ChatClient(openAiConfig.ModelId, new ApiKeyCredential(openAiConfig.ApiKey), new OpenAI.OpenAIClientOptions
{
    Endpoint = new Uri(openAiConfig.Endpoint)
} ).AsIChatClient());
services.AddSingleton<ICampaignInitializer, CampaignInitializer>();
services.AddTransient<IRoomGenerationService, RoomGenerationService>();
services.AddSingleton<ConnectionManager>();
services.AddTransient<IRoomSummarizer, RoomSummarizer>();
services.AddTransient<IRoomSummaryPersister, RoomSummaryPersister>();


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