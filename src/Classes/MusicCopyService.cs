namespace MusicFounder.src.Classes;

public class MusicCopyService
{
    private Configuration configuration {  get; }
    private FilesFinder _filesFinder { get; }
    private FilesCopyer _filesCopyer { get; }

    public MusicCopyService(Configuration configuration)
    {
        this.configuration = configuration;
        _filesFinder = new FilesFinder(configuration.TargetExtention);
        _filesCopyer = new();
    }

    public void Run()
    {
        _filesFinder.FoundRecursive(configuration.SearchDir);
        List<string> files = _filesFinder.GetFoundFiles();

        Console.WriteLine($"Были найдены файлы в количестве: {files.Count}.");

        foreach (string file in files)
        {
            _filesCopyer.Copy(file, configuration.TargetDir);
        }

        Console.WriteLine($"Все файлы успешно выгружены в папку {configuration.TargetDir}");

    }
}
