using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_01._04_Nikolaeva_4ISIP223
{
    public partial class Product
    {
        public bool DiscountOver15 => Discount > 15;
        public bool IsOutOfStock => QuantityStock <= 0;
        public bool HasDiscount => Discount > 0;

        public decimal FinalPrice => Price - (Price * (Discount / 100));

    }
}
