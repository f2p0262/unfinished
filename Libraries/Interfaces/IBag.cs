using GameApp.Libraries.Abstracts;

namespace GameApp.Libraries.Interfaces
{
    public interface IGameItem
    {
        void UseItem();
        GameItem GetItem();
    }
}