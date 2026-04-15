using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantDemo.Classes
{
    internal class ValidationManager
    {
        public static bool AreFieldsEmpty(params string[] fields)
        {
            return fields.Any(string.IsNullOrWhiteSpace);
        }

        public static bool ValidationHelper(params string[] fields)
        {
            if (AreFieldsEmpty(fields))
            {
                MessageManager.ShowErrorMessage("Пожалуйста, заполните все поля!");
                return true;
            }
            return false;
        }
    }
}
