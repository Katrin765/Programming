using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Создает уникальные идентефикаторы для товаров и покупателей.
    /// </summary>
    public static class IdGenerator
    {
        /// <summary>
        /// Униальный счётчик для id товаров.
        /// </summary>
        private static int _idCounter = 0;
        /// <summary>
        /// Уникальный счётчик для id покупателей.
        /// </summary>
        private static int _customerIdCounter = 0;

        private static int _orderIdCounter = 0;

        /// <summary>
        /// Возращает следующий id товара.
        /// </summary>
        /// <returns>Уникальный id товара.</returns>
        public static int GetNextId()
        {
            return ++_idCounter;
        }
        /// <summary>
        /// Возращает следующий id покупателя.
        /// </summary>
        /// <returns>Уникалтный id покупателя.</returns>
        public static int GetNextCustomerId()
        {
            return ++_customerIdCounter;
        }

        /// <summary>Возвращает следующий Id заказа.</summary>
        public static int GetNextOrderId()
        {
            return ++_orderIdCounter;
        }
    }
}
