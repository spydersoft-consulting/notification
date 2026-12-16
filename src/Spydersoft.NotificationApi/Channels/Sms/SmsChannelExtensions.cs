namespace Spydersoft.NotificationApi.Channels.Sms;

public static class SmsChannelExtensions
{
    /// <summary>
    /// Registers the SMS sender. The real Twilio gateway is used only when Twilio credentials are
    /// configured; the in-memory fake is used only in Development. Elsewhere without credentials the
    /// SMS sender is not registered, so the router skips SMS.
    /// </summary>
    public static IServiceCollection AddSmsChannel(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<TwilioOptions>(configuration.GetSection(TwilioOptions.SectionName));

        var twilio = configuration.GetSection(TwilioOptions.SectionName).Get<TwilioOptions>();
        if (twilio?.IsConfigured == true)
        {
            services.AddSingleton<ITwilioGateway, TwilioGateway>();
        }
        else if (environment.IsDevelopment())
        {
            services.AddSingleton<ITwilioGateway, FakeTwilioGateway>();
        }
        else
        {
            return services;
        }

        services.AddScoped<INotificationChannelSender, SmsChannelSender>();
        return services;
    }
}
