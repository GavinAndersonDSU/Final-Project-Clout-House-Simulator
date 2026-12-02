using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public abstract class Event
    {
        //attributes
        public string Room;
        public int TraitAffected;
        public bool IsPositive;
        public int Value;

        //constructor
        public Event(string room, int traitAffected, bool isPositive, int value)
        {
            this.Room = room;
            this.TraitAffected = traitAffected;
            this.IsPositive = isPositive;
            this.Value = value;
        }

        //methods
    }
}
