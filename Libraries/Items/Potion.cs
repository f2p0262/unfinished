using GameApp.Libraries.Abstracts;

namespace GameApp.Libraries.Items
{
    class Potion : GameItem
    {
        public int HealAmount;
        public Potion(String name, int heal) : base(name)
        {
            this.HealAmount = heal;
        }
        public override void UseItem()
        {
            Console.WriteLine("You equiped " + this.Name + ". HP increased by: " + this.HealAmount + "!");
        }
    }
}