namespace F1Predict.Api.Authentication;

public class JwtOptions
{
    public string Issuer { get; set; } = "f1-predict";
    public string Audience { get; set; } = "f1-predict-api";
    public string Key { get; set; } = "";
    public int AccessTokenMinutes { get; set; } = 1440;
}

public class TelegramAuthOptions
{
    public string BotToken { get; set; } = "";
    public int MaxAuthAgeSeconds { get; set; } = 600;
}

public class VkAuthOptions
{
    public string ClientId { get; set; } = "";
    public string RedirectUri { get; set; } = "";
}

public class AuthOptions
{
    /// <summary>
    /// Администраторы в формате "Telegram:123456789" или "Vk:987654"
    /// </summary>
    public List<string> Admins { get; set; } = [];
}