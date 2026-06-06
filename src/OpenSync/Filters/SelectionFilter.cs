using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace OpenSync.Functions
{
    /// <summary>
    /// Allow Only Revit Link Instances to be selected. 
    /// This filter is used to ensure that users can only select linked models when prompted for selection,
    /// preventing accidental selection of other elements in the host model.
    /// </summary>
    public class SelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            return elem is RevitLinkInstance;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return true;
        }

    }
}
