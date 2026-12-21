using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    internal class Player
    {
        private String name;
        private bool isHuman;

        public Player(String name, bool isHuman)
        {
            this.name = name;
            this.isHuman = isHuman;
        }

        public String getName()
        {
            return name;
        }

        public bool getIsHuman()
        {
            return isHuman;
        }
    }
}
