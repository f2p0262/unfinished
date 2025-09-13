using GameApp.Libraries.Interfaces;

namespace GameApp.Libraries.Abstracts
{
    abstract class GameItem : IGameItem
    {
        public String Name;

        public GameItem(String name)
        {
            this.Name = name;
        }

        public void ShowInfo()
        {
            Console.WriteLine("Item: " + this.Name);
        }
        public abstract void UseItem();
    }
}