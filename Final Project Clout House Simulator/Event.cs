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
        public int Value;

        //constructor
        public Event(string room, int traitAffected, int value)
        {
            this.Room = room;
            this.TraitAffected = traitAffected;
            this.Value = value;
        }

        //methods
    }
}
