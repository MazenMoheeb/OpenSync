using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;

namespace OpenSync.Functions
{
    internal class UiFN
    {
        public static List<string> LoadFamilies(Document doc,BuiltInCategory Cat)
        {
            List<string> Families = new List<string>();

            var symbols = new FilteredElementCollector(doc)
                .OfCategory(Cat)
                .WhereElementIsElementType()
                .OfType<FamilySymbol>();

            foreach (var sym in symbols)
            {
                Families.Add(sym.Name);
            }
            return Families;
        }
    }
}
