using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace OpenSync.Functions
{
    public static class Creation
    {
        /// <summary>
        /// Creates an opening in the host wall(s)
        /// at the specified center point using the provided family symbol.
        /// The opening's width and height are set based on predefined parameters.
        /// If multiple host walls are provided, the same opening will be created in each wall at the same location.
        /// </summary>
        /// <param name="OpeningCenter">The center point where the opening will be placed.</param>
        /// <param name="HostWalls">A collection of walls in which the opening will be created.</param>
        /// <param name="OpeningFam">The family symbol representing the opening to be created.</param>
        /// <returns>The last created family instance of the opening.</returns>
        public static FamilyInstance CreateOpening(XYZ OpeningCenter, IEnumerable<Wall> HostWalls, FamilySymbol OpeningFam,string OpenWidth, string OpenHeight)
        {
            FamilyInstance? Open = null;
            foreach (var wall in HostWalls)
            {
                Open = Main.Doc.Create.NewFamilyInstance(OpeningCenter, OpeningFam, wall, StructuralType.NonStructural);
                Open.LookupParameter(OpenWidth).Set(Main.OpeningWidth);
                Open.LookupParameter(OpenHeight).Set(Main.OpeningHeight);

            }
            return Open;
        }

    }
}
