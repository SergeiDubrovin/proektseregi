using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Igra
{
    public abstract class Characters
    {
        public int Health { get; protected set; }
        public int BaseDamage { get; protected set; }

        public abstract string ClassName { get; }

        public virtual int Attack()
        {
            return BaseDamage;
        }

        public abstract string SpecialAbility();

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health < 0) Health = 0;
        }

        public void ReadFromLine(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length != 4)
                throw new FormatException("ожидается формат \"класс, хп, урон, параметр\"");

            if (!int.TryParse(parts[1].Trim(), out int health) ||
                !int.TryParse(parts[2].Trim(), out int damage))
                throw new FormatException("хп и урон должны быть целыми числами");

            Health = health;
            BaseDamage = damage;
            ReadSpecialParameter(parts[3].Trim());
        }

        protected abstract void ReadSpecialParameter(string value);

        public static Characters CreateFromLine(string line)
        {
            string type = line.Split(',')[0].Trim();
            Characters character;

            switch (type.ToLower())
            {
                case "swordsman":
                    character = new Swordsman();
                    break;
                case "archer":
                    character = new Archer();
                    break;
                case "mage":
                    character = new Mage();
                    break;
                default:
                    throw new FormatException($"неизвестный класс \"{type}\"");
            }

            character.ReadFromLine(line);
            return character;
        }

        public static List<Characters> LoadFromFile(string path, List<string> errors)
        {
            List<Characters> result = new List<Characters>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                try
                {
                    result.Add(CreateFromLine(lines[i]));
                }
                catch (FormatException ex)
                {
                    errors.Add($"Строка {i + 1}: {ex.Message}, пропущена.");
                }
            }

            return result;
        }

        public override string ToString()
        {
            return $"{ClassName}: HP = {Health}, базовый урон = {BaseDamage}, урон атаки = {Attack()}";
        }
    }
    public class Swordsman : Characters
    {
        public int Strength { get; private set; }

        public override string ClassName => "Swordsman";

        protected override void ReadSpecialParameter(string value)
        {
            if (!int.TryParse(value, out int strength))
                throw new FormatException("сила должна быть целым числом");
            Strength = strength;
        }

        public override int Attack()
        {
            return BaseDamage + Strength;
        }

        public override string SpecialAbility()
        {
            return $"Удар щитом: оглушает противника (сила {Strength})";
        }
    }

    public class Archer : Characters
    {
        public double RangeCoefficient { get; private set; }

        public override string ClassName => "Archer";

        protected override void ReadSpecialParameter(string value)
        {
            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double coef))
                throw new FormatException("коэффициент дальности должен быть числом (дробная часть через точку)");
            RangeCoefficient = coef;
        }

        public override int Attack()
        {
            return (int)(BaseDamage * RangeCoefficient);
        }

        public override string SpecialAbility()
        {
            return $"Меткий выстрел: коэффициент дальности {RangeCoefficient}";
        }
    }

    public class Mage : Characters
    {
        private const int SpellCost = 20;

        public int Mana { get; private set; }

        public override string ClassName => "Mage";

        protected override void ReadSpecialParameter(string value)
        {
            if (!int.TryParse(value, out int mana))
                throw new FormatException("мана должна быть целым числом");
            Mana = mana;
        }

        public override int Attack()
        {
            return BaseDamage * 2;
        }

        public override string SpecialAbility()
        {
            return $"Огненный шар: мана {Mana}, хватит на {Mana / SpellCost} заклинаний";
        }
    }
}