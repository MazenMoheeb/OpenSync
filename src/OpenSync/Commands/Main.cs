
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OpenSync.Functions;
using OpenSync.Ui;

namespace OpenSync
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public static UIDocument? UiDoc { get; set; }
        public static Document? Doc { get; set; }
        public static double OpeningHeight { get; set; }
        public static double OpeningWidth { get; set; }
        //User Inputs
        public static string WindowFamName { get; set; }
        public static string WindowWidthParam { get; set; }
        public static string WindowHeightParam { get; set; }
        public static string DoorFamName { get; set; }
        public static string DoorWidthParam { get; set; }
        public static string DoorHeightParam { get; set; }



        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UiDoc = commandData.Application.ActiveUIDocument;
            Doc = UiDoc.Document;
            UserInterface window = new UserInterface();
            window.Show(); // Modeless
            return Result.Succeeded;
        }
        public static void Opening()
        {
            XYZ CenterPoint = new XYZ();

            ElementMulticategoryFilter Filter = new ElementMulticategoryFilter(new List<BuiltInCategory> { BuiltInCategory.OST_Doors, BuiltInCategory.OST_Windows });


            FamilySymbol? WindowOpeningFam = new FilteredElementCollector(Main.Doc)
                            .OfCategory(BuiltInCategory.OST_Windows)
                            .WhereElementIsElementType()
                            .Cast<FamilySymbol>()
                            .FirstOrDefault(x => x.Name.ToUpper() == WindowFamName.ToUpper());

            FamilySymbol? DoorOpeningFam = new FilteredElementCollector(Main.Doc)
                            .OfCategory(BuiltInCategory.OST_Doors)
                            .WhereElementIsElementType()
                            .Cast<FamilySymbol>()
                            .FirstOrDefault(x => x.Name.ToUpper() == DoorFamName.ToUpper());

            if (DoorOpeningFam == null || WindowOpeningFam == null)
            {
                TaskDialog.Show("Error", "Opening family not found.");
            }
            else
            {

                FilteredElementCollector Elements = HelpingFN.GetLinkElements(Filter);
                double offset = UnitUtils.ConvertToInternalUnits(300, UnitTypeId.Millimeters);
                using (Transaction t = new Transaction(Doc, "Create Opening"))
                {
                    t.Start();
                    if (!DoorOpeningFam.IsActive)
                    {
                        DoorOpeningFam.Activate();
                    }
                    if (!WindowOpeningFam.IsActive)
                    {
                        WindowOpeningFam.Activate();
                    }
                    foreach (var Element in Elements)
                    {
                        OpeningHeight = ((Element as FamilyInstance)
                            .Symbol
                            .get_Parameter(BuiltInParameter.FAMILY_ROUGH_HEIGHT_PARAM) ??
                            Element.get_Parameter(BuiltInParameter.FURNITURE_HEIGHT))
                            .AsDouble();

                        OpeningWidth = ((Element as FamilyInstance)
                            .Symbol
                            .get_Parameter(BuiltInParameter.FAMILY_ROUGH_WIDTH_PARAM) ??
                            Element.get_Parameter(BuiltInParameter.DOOR_WIDTH))
                            .AsDouble();

                        Solid MaxSolid = HelpingFN.GeMaxSolid(Element);
                        LocationPoint? dl = Element.Location as LocationPoint;
                        if (MaxSolid != null)
                        {
                            CenterPoint = MaxSolid.ComputeCentroid();
                            CenterPoint = new XYZ(CenterPoint.X, CenterPoint.Y, dl.Point.Z);

                        }

                        Outline outline = new Outline(CenterPoint - new XYZ(offset, offset, offset), CenterPoint + new XYZ(offset, offset, offset));
                        BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(outline);
                        IEnumerable<Wall> HostWalls = new FilteredElementCollector(Doc)
                            .OfCategory(BuiltInCategory.OST_Walls)
                            .WhereElementIsNotElementType()
                            .WherePasses(filter)
                            .OfType<Wall>();
                        try
                        {
                            FamilyInstance Opening = Creation.CreateOpening(CenterPoint,
                                HostWalls,
                                Element.Category.Id.Value == (int)BuiltInCategory.OST_Doors ? DoorOpeningFam : WindowOpeningFam,
                                Element.Category.Id.Value == (int)BuiltInCategory.OST_Doors ? DoorWidthParam : WindowWidthParam,
                                Element.Category.Id.Value == (int)BuiltInCategory.OST_Doors ? DoorHeightParam : WindowHeightParam); //RV24+


                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    t.Commit();
                }
            }

        }
    }

}
