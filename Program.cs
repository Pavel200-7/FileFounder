using MusicFounder.src.Classes;
using System.CommandLine;

Option<string> searchDirrectory = new("--searchDirrectory", "--sd")
{
    Description = "Папка, в которой будет идти поиск."
};

Option<string> targetExtention = new("--targetExtention", "--te")
{
    Description = "Расширение, по которому искать файлы.",
};

Option<string> targetDirrectory = new("--targetDirrectory", "--td")
{
    Description = "Папка, в которую будут скопированы файлы.",
};



RootCommand rootCommand = new("Sample app for System.CommandLine");

Command findCommand = new("find", "найти файлы.")
        {
            searchDirrectory,
            targetExtention,
            targetDirrectory
        };
rootCommand.Subcommands.Add(findCommand);

findCommand.SetAction(parseResult =>
{

    Configuration configuration = new Configuration(
    searchDir: parseResult.GetValue(searchDirrectory),
    targetExtention: parseResult.GetValue(targetExtention),
    targetDir: parseResult.GetValue(targetDirrectory));

    MusicCopyService service = new MusicCopyService(configuration);
    service.Run();
});

return rootCommand.Parse(args).Invoke();