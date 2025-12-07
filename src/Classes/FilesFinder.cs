namespace MusicFounder.src.Classes;

public class FilesFinder
{
    private List<string> FoundFiles;
    private string Extention {  get; }

    public FilesFinder(string extention) 
    {
        FoundFiles = new List<string>();
        Extention = extention;
    }

    public void FoundRecursive(string dirPath)
    {
        if (Directory.Exists(dirPath)) 
        {
            Console.WriteLine($"Осмотр папки {dirPath}");
            FindFiles(dirPath);

            string[] dirs = Directory.GetDirectories(dirPath);
            foreach (string dir in dirs)
                FoundRecursive(dir);
        }
    }
    
    public List<string> GetFoundFiles() 
        => FoundFiles;

    private void FindFiles(string dirPath)
    {
        string[] files = Directory.GetFiles(dirPath);
        foreach (string file in files)
        {
            if (IsOfSearchingExtention(new FileInfo(file)))
                FoundFiles.Add(file);
        }
    }

    private bool IsOfSearchingExtention(FileInfo file) 
        => file.Extension == Extention;
}
