using System.Linq;
using Content.Server._RMC14.Announce;
using Content.Server.Administration;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._RMC14.Xenonids;

[AdminCommand(AdminFlags.Fun)]
public sealed class XenoAnnounceCommand : IConsoleCommand
{
    public string Command => "xenoannounce";
    public string Description => "Announces a message to all xenos or a specific hive.";
    public string Help => $"Usage: {Command} [hive:EntityUid] message";

    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        var xenoAnnounce = IoCManager.Resolve<IEntityManager>().System<XenoAnnounceSystem>();

        if (args.Length == 0)
        {
            shell.WriteError("Usage: xenoannounce [hive:EntityUid] message");
            return;
        }

        if (args[0].StartsWith("hive:", StringComparison.OrdinalIgnoreCase))
        {
            var hiveIdString = args[0]["hive:".Length..];

            if (!int.TryParse(hiveIdString, out var hiveId))
            {
                shell.WriteError("Invalid hive EntityUid.");
                return;
            }

            if (args.Length < 2)
            {
                shell.WriteError("You must provide a message.");
                return;
            }

            var hiveUid = new EntityUid(hiveId);

            xenoAnnounce.AnnounceQueenMotherToHive(
                hiveUid,
                string.Join(" ", args.Skip(1)));

            return;
        }

        xenoAnnounce.AnnounceQueenMother(string.Join(" ", args));
    }
}
