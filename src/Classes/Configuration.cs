using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicFounder.src.Classes;

public class Configuration
{
    public Configuration(string searchDir, string targetExtention, string targetDir)
    {
        SearchDir = searchDir;
        TargetExtention = targetExtention;
        TargetDir = targetDir;
    }

    public string SearchDir { get; }
    public string TargetExtention { get; }
    public string TargetDir { get; }
}
