using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SitioWeb.Utils
{
    public class FileHelpers
    {
        public static void SaveJson<T>(string folder, string fileName, T obj)
        {
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(obj, options));
        }
    }
}
