using BasAutomation.Core.Contracts;

namespace MyAddin.Implementation;

public class AppConfig : IApplicationDataPath
{
    public string AppDataFolder { get; set; }
}