using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    public class Player
    {
        public static readonly int MAX_NAME_LENGTH = 16;
       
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

        internal void setName(string v)
        {
            throw new NotImplementedException();
        }

        internal void setIsHuman(bool v)
        {
            throw new NotImplementedException();
        }
    }
}
