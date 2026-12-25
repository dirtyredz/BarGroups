using System;
using System.Collections.Generic;
using System.Globalization;

namespace BarGroups.Core
{
    public static class GroupAppearance
    {
        public const string DefaultIcon = "Flag";
        public static readonly IReadOnlyList<string> Keys = Array.AsReadOnly(new[]
        {
            "Swords", "Hammer", "Pickaxe", "Leaf", "Medical", "Shield", "Bow", "Flask",
            "Paw", "Pot", "Crate", "Book", "Star", "Skull", "Moon", DefaultIcon
        });

        public static string Resolve(string key)
        {
            foreach (string known in Keys)
                if (known == key) return key;
            return null;
        }

        public static string Initial(string name) => string.IsNullOrWhiteSpace(name)
            ? "?" : StringInfo.GetNextTextElement(name.TrimStart()).ToUpper();

        public static int Swatch(int index) => Math.Abs(index % 8);
    }
}
