using GameApp.Libraries.Abstracts;

namespace GameApp.Libraries.Interfaces
{
    class MagicBag : GameItem, IBag
    {
        public GameItem[] Items;
        public int MaxCapacity;
        public MagicBag(String name, int MaxCapacity) : base(name)
        {
            this.MaxCapacity = MaxCapacity;
            Items = new GameItem[this.MaxCapacity];
        }

        public void AddItem(GameItem item)
        {
            this.Items.Append(item);
        }

        public GameItem GetItem()
        {
            throw new NotImplementedException();
        }
        public override void UseItem()
        {
            Console.WriteLine("You have these: ");
            this.PrintItems();
        }

        private void PrintItems()
        {
            for (int i = 0; i < this.MaxCapacity; i++)
            {
                if (this.Items[i] != null)
                {
                    Console.WriteLine("Item:" + (i+1) + " " + this.Items[i].Name);
                }
                
            }
        }

    }
}