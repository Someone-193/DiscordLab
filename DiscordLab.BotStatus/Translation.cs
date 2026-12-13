namespace DiscordLab.BotStatus;

public class Translation
{
    public string EmptyContent { get; set; } = "0/{maxplayers}. Twilordium {twil_curr} {twil_mult}";

    public string NormalContent { get; set; } = "{playercountnonpcs}/{maxplayers}. Twilordium {twil_curr} {twil_mult}";
}