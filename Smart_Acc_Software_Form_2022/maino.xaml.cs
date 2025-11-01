using EasyTabs;
using Syncfusion.Windows.Tools.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;



namespace Smart_Acc_Software_Form_2022
{
    /// <summary>
    /// Interaction logic for maino.xaml
    /// </summary>
    public partial class Maino : Window
    {
        public  Maino()
        {
            InitializeComponent();


            //Page11 page11 = new Page11();
            //Frame frame = new Frame();
            //frame.Content = page11;
            //TabItemExt tabItem = new TabItemExt
            //{
            //    Name = "mainpage",
            //    Content = frame,
            //    IsSelected = true ,
            //    Header = "main page" ,
            //    CanClose = true ,
                
            //};
             

        }

        private void btnAddTab_Click(object sender, RoutedEventArgs e)
        {
            TabItem tab = new TabItem();
            tab.Header = "New Tab";
            tab.Content = new TextBlock() { Text = "New Tab Content" };
            tabControl.Items.Add(tab);
            tabControl.SelectedItem = tab;
        }

        private void tabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            foreach (TabItem item in e.RemovedItems)
            {
                System.Windows.Controls.Button closeButton = GetCloseButton(item);
                closeButton.Click -= CloseButton_Click;
            }

            foreach (TabItem item in e.AddedItems)
            {
                System.Windows.Controls.Button closeButton = GetCloseButton(item);
                closeButton.Click += CloseButton_Click;
            }
        }

        private System.Windows.Controls.Button GetCloseButton(TabItem item)
        {
            DependencyObject dependencyObject = item as DependencyObject;
            while (dependencyObject != null)
            {
                dependencyObject = VisualTreeHelper.GetChild(dependencyObject, 0);
                if (dependencyObject is System.Windows.Controls.Button)
                {
                    System.Windows.Controls.Button closeButton = (System.Windows.Controls.Button)dependencyObject;
                    if (closeButton.Name == "PART_Close")
                        return closeButton;
                }
            }

            return null;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            TabItem tab = (sender as FrameworkElement).DataContext as TabItem;
            if (tab != null)
                tabControl.Items.Remove(tab);
        }







        public void OpenForm(string name)
        {
            var ins = Assembly.GetExecutingAssembly().GetTypes().FirstOrDefault(x => x.Name == name);
            if (ins != null)
            {
                var frm = Activator.CreateInstance(ins) as Window;
                var newtab = Activator.CreateInstance<TabItemExt>();
                newtab.Name = frm.Name;
                newtab.Content = frm.Content;
                newtab.IsSelected = true;
                newtab.Header = frm.Title;

                
               // MainTabControl.Items.Add(newtab);
            }
            
        }

        //private void MIAddBranch_Click(object sender, RoutedEventArgs e)
        //{
        //    UserControl1 userControl1 = new UserControl1();
        //    TabItemExt tabItem = new TabItemExt
        //    {
        //        Name = "mainpage",
        //        Content = userControl1,
        //        IsSelected = true,
        //        Header = "user control",
        //        CanClose = true,

        //    };
        //    MainTabControl.Items.Add(tabItem);
        //}

        

    }

        













        /*
        public override TitleBarTab CreateTab()
        {
            return new TitleBarTab(this)
            {
                Content = new Form
                {
                    Text = "New Tab"
                }
            };
        }
        */
    
}
