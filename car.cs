using System;

namespace ACCfuelcalc
{
    public class Car
    {
        public string Name { get; set; } = string.Empty;
        // spotřeba uživatel zadává ručně -> přednastavená hodnota není potřeba
        public override string ToString() => Name;
    }
}
