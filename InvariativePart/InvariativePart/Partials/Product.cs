using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace InvariativePart.Models
{
    using System;
    using System.Collections.Generic;
    using System.Windows;

    public partial class Product
    {
        public string RowColor
        {
            get
            {
                if (Amount == 0)
                    return "lightblue";
                else if (Discount >= 15)
                    return "#2E8B57";
                else return "#FFFFFF";
            }
        }

        public Visibility PriceVisibility
        {
            get
            {
                if (Discount >= 15)
                    return Visibility.Collapsed;
                else return Visibility.Visible;
            }
        }

        public Visibility DiscountPriceVisibility
        {
            get
            {
                if (Discount >= 15) 
                    return Visibility.Visible;
                else return Visibility.Collapsed;
            }
        }

        public decimal? DiscountPrice
        {
            get
            {
                return Price - (Price * Discount / 100);
            }
        }

        public string ImageFullPath
        {
            get
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var defaultImage = Path.Combine(basePath, "Resources", "picture.png");

                if (string.IsNullOrWhiteSpace(Image))
                    return defaultImage;

                var imagePaht = Path.Combine(basePath, "Resources", Image);
                if (!File.Exists(imagePaht))
                    return defaultImage;

                return imagePaht;
            }
        }

        public string FullName
        {
            get
            {
                return $"{Category.Name} | {Name}";
            }
        }
    }
}
