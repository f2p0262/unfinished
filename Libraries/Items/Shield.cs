using GameApp.Libraries.Abstracts;

namespace GameApp.Libraries.Items
{
    class Shield : GameItem
    {
        public int Defense;
        public Shield(String name, int defense) : base(name)
        {
            this.Defense = defense;
        }
        public override void UseItem()
        {
            Console.WriteLine("You equiped " + this.Name + ". Defense increased by: " + this.Defense);
        }
    }
}