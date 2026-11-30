using System.ClientModel;
using LLMTextGame;
using LLMTextGame.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OpenAI;
using Terminal.Gui.App;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

ServiceCollection services = new();
services.AddSingleton<IConfiguration>(configuration);

services.AddSingleton<AppState>();

var openAiConfig = configuration.GetRequiredSection<OpenAIConfig>("OpenAI");
OpenAIClient conn = new OpenAIClient(new ApiKeyCredential(openAiConfig.ApiKey), new OpenAIClientOptions()
{
    Endpoint = new Uri(openAiConfig.Endpoint)
});
conn.GetChatClient(openAiConfig.ModelId);

services.AddSingleton(conn);
var provider = services.BuildServiceProvider();

using IApplication app = Application.Create();
app.Init();

