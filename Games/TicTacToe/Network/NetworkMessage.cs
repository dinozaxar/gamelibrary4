using System.Text.Json;

namespace gamelibrary4.Games.TicTacToe.Network
{
    public class NetworkMessage
    {
        public string Type { get; set; } = "";

        public int X { get; set; } = -1;
        public int Y { get; set; } = -1;

        public string Board { get; set; } = "";
        public string Turn { get; set; } = "";
        public string Result { get; set; } = "";
        public string Text { get; set; } = "";

        // ↓ НОВОЕ: размер поля (3/4/5). Используется в handshake и rematch.
        public int BoardSize { get; set; } = 3;

        // ↓ НОВОЕ: кто начинает следующую партию ("X" или "O"). Для реванша.
        public string FirstTurn { get; set; } = "";

        public string ToJson() => JsonSerializer.Serialize(this);

        public static NetworkMessage FromJson(string json)
            => JsonSerializer.Deserialize<NetworkMessage>(json) ?? new NetworkMessage();
    }
}