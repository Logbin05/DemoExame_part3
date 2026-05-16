using InvariativePart.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace InvariativePart
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static FullDemo5Entities db = new FullDemo5Entities();
        public static MainWindow instince;
        public static User LoggedUser;
    }
}
