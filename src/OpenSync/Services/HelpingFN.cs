using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

namespace OpenSync.Functions
{
    public static class HelpingFN
    {
        public static RevitLinkInstance? LinkedD { get; set; }
        /// <summary>
        /// Get Linked Model Instance from user selection. The method will prompt the user to select a link instance in the model.
        /// </summary>
        /// <returns></returns>
        private static RevitLinkInstance GetLink()
        {
            RevitLinkInstance? LinkedModel = Main.Doc
                .GetElement(Main.UiDoc.Selection
                .PickObject(ObjectType.Element, new SelectionFilter(), "Select Target Link"))
         as RevitLinkInstance;
            LinkedD = LinkedModel;
            return LinkedD;
        }
        /// <summary>
        /// Get Linked Model Document. This method retrieves the document of the linked model,
        /// which allows access to its elements and properties. It uses the GetLink() method
        /// to first obtain the linked model instance and then calls GetLinkDocument() to get the associated document.
        /// </summary>
        /// <returns></returns>
        private static Document GetLinkDoc()
        {
            RevitLinkInstance LinkedModel = GetLink();
            Document LinkedDoc = LinkedModel.GetLinkDocument();
            return LinkedDoc;
        }
        /// <summary>
        /// Get Linked Model Elements by Category Filter.
        /// This method allows you to retrieve elements from the linked model based on a specified category filter.
        /// </summary>
        /// <param name="Filter">The category filter to apply to the linked model elements.</param>
        /// <returns>A filtered element collector containing the elements that match the specified filter.</returns>
        public static FilteredElementCollector GetLinkElements(ElementMulticategoryFilter Filter)
        {
            FilteredElementCollector Colector = new FilteredElementCollector(GetLinkDoc())
                .WherePasses(Filter)
                .WhereElementIsNotElementType();
            return Colector;
        }
        /// <summary>
        /// Get Max Solid from Linked Model Element.
        /// This method retrieves the geometry of a specified element from the linked model
        /// and identifies the solid with the maximum volume.
        /// </summary>
        /// <param name="Ele">The element from which to retrieve the maximum solid.</param>
        /// <returns>A list of solids, with the maximum solid included.</returns>
        public static Solid GeMaxSolid(Element Ele)
        {
            Options opt = new Options();
            opt.DetailLevel = ViewDetailLevel.Fine;
            opt.ComputeReferences = false;
            GeometryElement EleGeo = Ele.get_Geometry(opt);
            double VolTemp;
            double Vol = 0;
            Solid? MaxSolid = null;
            if (EleGeo == null) return MaxSolid;
            foreach (GeometryObject obj in EleGeo)
            {

                if (obj is Solid s && s.Volume > 0.0001) MaxSolid = s;
                else if (obj is GeometryInstance geoInst)
                {
                    GeometryElement symbolGeo = geoInst.GetInstanceGeometry();
                    foreach (GeometryObject sObj in symbolGeo)
                    {
                        if (sObj is Solid sol && sol.Volume > 0.01)
                        {
                            VolTemp = sol.Volume;
                            if (VolTemp > Vol)
                            {
                                Vol = VolTemp;
                                MaxSolid = sol;
                            }
                        }
                    }
                }
            }
            return MaxSolid;
        }


    }
}
