using Chatbot.VIAAPPIA.Application.Service;
using Chatbot.VIAAPPIA.Infrastructure.Repository;
using ChatBot.VIAAPPIA.Core.Interface;
using ChatBot.VIAAPPIA.Infrastructure.ExternalService;
using Kria.Srv.ChatBot;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddTransient<IKcorRepository, KcorRepository>();

builder.Services.AddScoped<ProcessarMensagensCCOService>();

builder.Services.AddHttpClient<IMessagingService, SerbetMessagingService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["SerbetApi:BaseUrl"] ?? "https://api.pedagiobr.com");
    client.DefaultRequestHeaders.Add("key", builder.Configuration["SerbetApi:ApiKey"]);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
