using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintoDaConfianca
{
    public class LabirintoDaConfianca
    {
        public static void Main()
        {
            Console.CursorVisible = false;
            GameManager.Instance.Start();
        }
    }
}
