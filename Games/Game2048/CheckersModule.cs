using System.Windows.Controls;
using gamelibrary4.Contracts;

namespace gamelibrary4.Games.Checkers
{
    public class CheckersModule : IGameModule
    {
        public string Key => "checkers";
        public string Title => "Шашки";
        public string Description => "Классические русские шашки 8×8 для двух игроков на одном ПК";
        public string Emoji => "⚫";

        // ⚠️ АДАПТИРУЙ под точную сигнатуру IGameModule.
        // Если интерфейс требует UserControl CreateView() — оставить так.
        // Если требует Func<UserControl> Factory или object CreateView() — заменить.
        public UserControl CreateView() => new CheckersView();
    }
}