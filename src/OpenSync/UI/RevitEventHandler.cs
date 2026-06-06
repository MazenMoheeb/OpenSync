using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;

namespace OpenSync.Ui
{
    internal class RevitEventHandler : IExternalEventHandler
    {
        public void Execute(UIApplication app)
        {
                Main.Opening();
        }

        public string GetName()
        {
            return "OpenSync Event Handler";
        }
    }
}
