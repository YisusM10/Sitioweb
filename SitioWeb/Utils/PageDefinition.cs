using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SitioWeb.Utils
{
    public class PageDefinition
    {
        public string TemplatePath { get; set; } 
        public string OutputPath { get; set; } 
        public string CssFile { get; set; } 
        public object Model { get; set; } 
    }

}

