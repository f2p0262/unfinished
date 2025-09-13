using System.Numerics;
using GameApp.Libraries.Abstracts;
using GameApp.Libraries.Items;

namespace GameApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            GameItem smallHeal = new Potion("Small Heal", 20);
            GameItem biglHeal = new Potion("Big Heal", 50);

            GameItem commonShield = new Shield("Common Shield", 20);
            GameItem epicShield = new Potion("Epic Shield", 120);

            commonShield.ShowInfo();
            commonShield.UseItem();

            epicShield.ShowInfo();
            epicShield.UseItem();

            smallHeal.ShowInfo();
            smallHeal.UseItem();

            biglHeal.ShowInfo();
            biglHeal.UseItem();
        }
    }
}