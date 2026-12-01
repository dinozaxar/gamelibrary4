using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gamelibrary4.Core
{
    public interface IGameControl
    {
        void StopGame();            // остановка таймеров/сетевых потоков
    }
}
