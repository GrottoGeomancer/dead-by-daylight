using System.Diagnostics;

namespace DeadbyDaylightCheat.Loader;

internal static class Attach
{
    private const string Process = "dead";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
