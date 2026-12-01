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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using Autodesk.Revit.DB;


namespace RAA_Level2
{
    /// <summary>
    /// Interaction logic for Window.xaml
    /// </summary>
    public partial class MyForm2 : Window
    {
        
        public MyForm2(Document doc, List<string> ListBoxItems)
        {
            InitializeComponent();
            
            foreach(string item in ListBoxItems)
            {
                lbxText.Items.Add(item);
            }
            cmbbx.Items.Add("This is my First Combo Box");
            cmbbx.SelectedIndex = 0;
        }
        public string GetSelectedComboboxItem()
        {
            return cmbbx.SelectedItem.ToString();
        }

        public List<string> GetSelectedListBoxItems()
        {
            List<string> returnList = new List<string>();
            foreach(var item in lbxText.SelectedItems)
            {
                returnList.Add(item.ToString());

            }
            return returnList;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        { 
            //TaskDialog.Show("Test", "Operation is Cancelled");
            this.DialogResult = false;
            this.Close();
        }

      
    }

}
