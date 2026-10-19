using System;

namespace Pis1laba
{
    public class Warehouse : StockItem
    {
        public string Address { get; set; }
        public int Capacity { get; set; }
        public int Occupied { get; private set; }

        public Warehouse(string name, string address, int capacity)
            : base(name)
        {
            Address = address;
            Capacity = capacity;
            Occupied = 0;
        }

        public int FreeSpace
        {
            get { return Capacity - Occupied; }
        }

        public bool TryStore(int quantity)
        {
            if (quantity <= 0 || quantity > FreeSpace)
                return false;

            Occupied += quantity;
            return true;
        }

        public override string GetInfo()
        {
            return $"Склад: {Name} ({Address}), занято {Occupied}/{Capacity}, свободно {FreeSpace}";
        }
    }
}