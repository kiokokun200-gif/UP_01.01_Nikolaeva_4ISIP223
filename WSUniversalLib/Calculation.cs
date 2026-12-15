using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WSUniversalLib
{
    public class Calculation
    {
        /// <summary>
        /// Рассчитывает итоговое количество условных единиц товара для закупки с учетом скидки, категории и страхового запаса.
        /// </summary>
        /// <param name="categoryId">ID категории товара (1, 2 или 3).</param>
        /// <param name="supplierId">ID поставщика (1 или 2).</param>
        /// <param name="count">Количество товара (больше 0).</param>
        /// <param name="price">Базовая цена товара (больше 0).</param>
        /// <param name="discount">Скидка в процентах (0–99).</param>
        /// <returns>Округленное вверх количество условных единиц или -1 при некорректных данных.</returns>
        public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
        {
            if (count <= 0 || price <= 0 || discount < 0 || discount >= 100)
            {
                return -1;
            }

            double categoryCoefficient;
            switch (categoryId)
            {
                case 1:
                    categoryCoefficient = 1.15;
                    break;
                case 2:
                    categoryCoefficient = 1.4;
                    break;
                case 3:
                    categoryCoefficient = 2.05;
                    break;
                default:
                    return -1; 
            }

            double lossPercentage;
            switch (supplierId)
            {
                case 1:
                    lossPercentage = 0.003; 
                    break;
                case 2:
                    lossPercentage = 0.0012;
                    break;
                default:
                    return -1; 
            }

            double discountedPrice = (double)price * (1.0 - (double)discount / 100.0);
            double baseVolume = count * discountedPrice * categoryCoefficient;

            double totalVolume = baseVolume / (1.0 - lossPercentage);

            return (int)Math.Ceiling(totalVolume);
        }
    }
}

