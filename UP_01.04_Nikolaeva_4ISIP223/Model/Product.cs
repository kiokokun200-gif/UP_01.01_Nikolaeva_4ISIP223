using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace UP_01._04_Nikolaeva_4ISIP223
{
    public partial class Product
    {
        public BitmapImage ImagePath
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                string fileName = string.IsNullOrEmpty(CoverPath) || !File.Exists(Path.Combine(folder, CoverPath))
                    ? "picture.png"
                    : CoverPath;
                string fullPath = Path.Combine(folder, fileName);

                var bitmap = new BitmapImage();
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                bitmap.Freeze();
                return bitmap;
            }
        }
        public bool DiscountOver15 => Discount > 15;
        public bool IsOutOfStock => QuntityInStock <= 0;
        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => Price - (Price * (Discount / 100m));

    }
}
