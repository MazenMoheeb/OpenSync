using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace OpenSync.Ui
{
    /// <summary>
    /// Interaction logic for UserInterface.xaml
    /// </summary>
    public partial class UserInterface : Window
    {
        private ExternalEvent exEvent;
        private RevitEventHandler handler;
        public UserInterface()
        {
            InitializeComponent();
            handler = new RevitEventHandler();
            exEvent = ExternalEvent.Create(handler);
            Functions.UiFN.LoadFamilies(Main.Doc, BuiltInCategory.OST_Doors).ForEach(x => DoorFamilyComboBox.Items.Add(x));
            Functions.UiFN.LoadFamilies(Main.Doc, BuiltInCategory.OST_Windows).ForEach(x => WindowFamilyComboBox.Items.Add(x));

        }

        private void WindowHeightParamComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //string? WindowWidth = WindowWidthParamComboBox.SelectedItem.ToString();
            //Main.WindowWidthParam = WindowWidth;
        }

        private void Run_Click(object sender, RoutedEventArgs e)
        {
            Main.DoorFamName = DoorFamilyComboBox.Text;
            Main.DoorWidthParam = DoorWidthParamComboBox.Text;
            Main.DoorHeightParam = DoorHeightParamComboBox.Text;

            Main.WindowFamName = WindowFamilyComboBox.Text;
            Main.WindowWidthParam = WindowWidthParamComboBox.Text;
            Main.WindowHeightParam = WindowHeightParamComboBox.Text;
            exEvent.Raise();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DoorFamilyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? selectedFamily = DoorFamilyComboBox.SelectedItem.ToString();
            Main.DoorFamName = selectedFamily;
            DoorWidthParamComboBox.Items.Clear();
            DoorHeightParamComboBox.Items.Clear();

            FamilySymbol? DoorOpeningFam = new FilteredElementCollector(Main.Doc)
                .OfCategory(BuiltInCategory.OST_Doors)
                .WhereElementIsElementType()
                .Cast<FamilySymbol>()
                .FirstOrDefault(x => x.Name.ToUpper() == selectedFamily.ToUpper());

            FamilyInstance? DoorOpeningFamInstance = new FilteredElementCollector(Main.Doc)
                .OfCategory(BuiltInCategory.OST_Doors)
                .WhereElementIsNotElementType()
                .OfType<FamilyInstance>()
                .FirstOrDefault(x => x.Symbol.Id == DoorOpeningFam.Id);

            if (DoorOpeningFamInstance == null)
                return;

            ParameterSet? Parameters = DoorOpeningFamInstance.Parameters;
            foreach (Parameter parameter in Parameters)
            {
                if (parameter == null || parameter.Definition == null || parameter.IsReadOnly)
                    continue;
                string ParmName = parameter.Definition.Name;
                if(ParmName.ToLower().Contains("width"))
                {
                    DoorWidthParamComboBox.Items.Add(ParmName);
                }
                if(ParmName.ToLower().Contains("height"))
                {
                    DoorHeightParamComboBox.Items.Add(ParmName);
                }
            }

        }

        private void WindowFamilyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? selectedFamily = WindowFamilyComboBox.SelectedItem.ToString();
            Main.WindowFamName = selectedFamily;

            WindowWidthParamComboBox.Items.Clear();
            WindowHeightParamComboBox.Items.Clear();

            FamilySymbol? WindowOpeningFam = new FilteredElementCollector(Main.Doc)
                .OfCategory(BuiltInCategory.OST_Windows)
                .WhereElementIsElementType()
                .Cast<FamilySymbol>()
                .FirstOrDefault(x => x.Name.ToUpper() == selectedFamily.ToUpper());

            FamilyInstance? WindowOpeningFamInstance = new FilteredElementCollector(Main.Doc)
                .OfCategory(BuiltInCategory.OST_Windows)
                .WhereElementIsNotElementType()
                .OfType<FamilyInstance>()
                .FirstOrDefault(x => x.Symbol.Id == WindowOpeningFam.Id);

            if (WindowOpeningFamInstance == null)
                return;

            ParameterSet? Parameters = WindowOpeningFamInstance.Parameters;
            foreach (Parameter parameter in Parameters)
            {
                if (parameter == null || parameter.Definition == null || parameter.IsReadOnly)
                    continue;
                string ParmName = parameter.Definition.Name;
                if (ParmName.ToLower().Contains("width"))
                {
                    WindowWidthParamComboBox.Items.Add(ParmName);
                }
                if (ParmName.ToLower().Contains("height"))
                {
                    WindowHeightParamComboBox.Items.Add(ParmName);
                }
            }
        }

        private void DoorWidthParamComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //string? DoorWidth = DoorWidthParamComboBox.SelectedItem.ToString();
            //Main.DoorWidthParam = DoorWidth;
        }

        private void DoorHeightParamComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //string? DoorHeight = DoorHeightParamComboBox.SelectedItem.ToString();
            //Main.DoorHeightParam = DoorHeight;
        }

        private void WindowWidthParamComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //string? WindowWidth = WindowWidthParamComboBox.SelectedItem.ToString();
            //Main.WindowWidthParam = WindowWidth;
        }

    }
}
