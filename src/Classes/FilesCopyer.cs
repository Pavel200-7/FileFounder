using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicFounder.src.Classes;

public class FilesCopyer
{
    public void Copy(string from, string to)
    {
        FileInfo file = new FileInfo(from);
        string newPath = $"{to}\\{file.Name}";
        file.CopyTo(newPath, true);
    }
}
