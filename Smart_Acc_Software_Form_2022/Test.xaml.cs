using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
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
using CefSharp;

namespace Smart_Acc_Software_Form_2022
{
    /// <summary>
    /// Interaction logic for Test.xaml
    /// </summary>

    public partial class Test : Window
    {
        public ObservableCollection<Tab> Tabs { get; set; }

        public Test()
        {
            InitializeComponent();
            Tabs = new ObservableCollection<Tab>();
            Tabs.CollectionChanged += Tabs_CollectionChanged;
        }

        private void Tabs_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Tab tab in e.NewItems)
                {
                    tab.UrlChanged += Tab_UrlChanged;
                    tab.IsSelected = true;
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Tab tab in e.OldItems)
                {
                    tab.UrlChanged -= Tab_UrlChanged;
                }
            }
        }

        private void Tab_UrlChanged(object sender, EventArgs e)
        {
            Tab tab = sender as Tab;
            tab.Header = tab.Title;
        }

        private void NewTab_Click(object sender, RoutedEventArgs e)
        {
            Tabs.Add(new Tab { Title = "New Tab", Url = "https://www.google.com" });
        }
    }

    public class Tab : INotifyPropertyChanged
    {
        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; OnPropertyChanged("Title"); }
        }

        private string _url;
        public string Url
        {
            get { return _url; }
            set { _url = value; OnPropertyChanged("Url"); }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged("IsSelected"); }
        }

        public string Header { get; internal set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event EventHandler UrlChanged;
    }

}

