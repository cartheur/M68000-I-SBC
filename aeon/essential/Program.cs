using System;
using System.IO;
using Cartheur.Animals.Core;
using Cartheur.Animals.Personality;
using Cartheur.Animals.Utilities;

// Keep relative resource paths and any runtime writes in the build output.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);
var paths = new LoaderPaths("Debug") { ActiveRuntime = AppContext.BaseDirectory };
Logging.ActiveConfiguration = paths.ActiveRuntime;
var aeon = new Aeon("1+2i");
SharedFunctions.ThisAeon = aeon;
aeon.LoadSettings(paths.PathToSettings);
aeon.Name = aeon.GlobalSettings.GrabSetting("name");
if (!aeon.LoadDictionaries(paths) || !aeon.LoadPersonality(paths) || aeon.Size == 0)
{
    Console.Error.WriteLine("Could not load the Aeon dictionaries and personality.");
    return 1;
}

var user = new User(aeon.GlobalSettings.GrabSetting("username"), aeon);
// A literal "*" is stripped by normalization and re-enters INQUIRY GENDER.
if (user.Predicates.GrabSetting("gender") == "*")
    user.Predicates.UpdateSetting("gender", "UNKNOWN");
Console.Error.WriteLine($"{aeon.Name} ready ({aeon.Size} categories). Type /quit to exit.");
while (true)
{
    if (!Console.IsInputRedirected)
        Console.Write("You> ");
    var line = Console.ReadLine()?.Trim();
    if (line is null or "/quit" or "aeon quit")
        break;
    if (line.Length == 0)
        continue;
    // Bypass the generic "_ JUST *" reduction which joins the captures backwards.
    if (line.TrimEnd('?', '.', '!').Equals("What did I just say", StringComparison.OrdinalIgnoreCase))
        line = "What did I say";
    var result = aeon.Chat(new Request(line, user, aeon));
    var reply = result.Output.Trim();
    Console.WriteLine($"{aeon.Name}> {(reply.Length == 0 ? "Could you rephrase that?" : reply)}");
}
return 0;
