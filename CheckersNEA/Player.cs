using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CheckersNEA
{
    /**
     * Player class represents a player in the game of checkers.
     * It contains the player's name and whether they are human or AI.
     */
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

        internal void setName(string newName)
        {
            this.name = newName;
        }

        internal void setIsHuman(bool newValue)
        {
            this.isHuman = newValue;
        }
    }
}
