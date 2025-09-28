using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace VoThiDiemThuy_1688
{
    public partial class MainWindow : Window
    {
        DataTable DSSach;

        public MainWindow()
        {
            InitializeComponent();
            db = new SQL_SVEntities();

        }
        public void LoadGrid()
        {
            dgSach.ItemsSource = db.SACHes.ToList();
        }
        
    }
}
