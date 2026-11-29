using FredrikHr.MicrosoftFlightSimulator.SimConnectSdk.ReleaseNotesCrawler.CommandLine;

var cliCommand = CliCommandDefinition.Instance.RootCommand;
await cliCommand.Parse(args).InvokeAsync()
    .ConfigureAwait(continueOnCapturedContext: false);
