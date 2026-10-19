using System;

namespace Pis1laba
{
    public abstract class StockItem
    {
        public string Name { get; set; }

        protected StockItem(string name)
        {
            Name = name;
        }

        public virtual string GetInfo()
        {
            return $"Объект склада: {Name}";
        }

        public override string ToString()
        {
            return GetInfo();
        }
    }
}