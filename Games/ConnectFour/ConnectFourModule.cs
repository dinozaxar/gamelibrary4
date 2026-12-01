using System.Windows.Controls;
using gamelibrary4.Contracts;

namespace gamelibrary4.Games.ConnectFour
{
    public class ConnectFourModule : IGameModule
    {
        public string Key => "connect4";
        public string Title => "Четыре в ряд";
        public string Description => "Соберите 4 шашки в ряд по горизонтали, вертикали или диагонали";
        public string Emoji => "🔴";   // или "🟡"

        // ⚠️ АДАПТИРУЙ под точную сигнатуру IGameModule (как в CheckersModule).
        public UserControl CreateView() => new ConnectFourView();
    }
}