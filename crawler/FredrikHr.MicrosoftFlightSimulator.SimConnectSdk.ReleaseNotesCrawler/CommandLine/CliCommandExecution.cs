using System.CommandLine.Hosting;

namespace FredrikHr.MicrosoftFlightSimulator.SimConnectSdk.ReleaseNotesCrawler.CommandLine;

[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Performance",
    "CA1812: Avoid uninstantiated internal classes",
    Justification = nameof(Microsoft.Extensions.Hosting))]
internal sealed class CliCommandExecution(
    MsfsDocsReleaseNotesProvider releaseNotesProvider,
    MsfsDocsReleaseNotesEmitter releaseNotesEmitter) :
    IHostedCommandExecution
{
    public async Task<int> InvokeAsync(CancellationToken cancelToken = default)
    {
        Dictionary<Version, string> releseNotesVersions = await releaseNotesProvider
            .GetReleaseNotesAllVersionsAsync(cancelToken)
            .ConfigureAwait(continueOnCapturedContext: false);
        await releaseNotesEmitter.EmitAllAsync(releseNotesVersions)
            .ConfigureAwait(continueOnCapturedContext: false);

        return 0;
    }
}
