using System;

namespace Pis1laba
{
    public class Supplier : StockItem
    {
        public string Country { get; set; }
        public string ContactPhone { get; set; }
        public int Rating { get; set; }

        public Supplier(string name, string country, string contactPhone, int rating)
            : base(name)
        {
            Country = country;
            ContactPhone = contactPhone;
            Rating = rating;
        }

        public bool IsReliable()
        {
            return Rating >= 7;
        }

        public override string GetInfo()
        {
            return $"Поставщик: {Name} ({Country}), тел: {ContactPhone}, " +
                   $"рейтинг: {Rating}/10, надёжный: {IsReliable()}";
        }
    }
}