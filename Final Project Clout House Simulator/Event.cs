using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public abstract class Event
    {
        //attributes
        public string Interaction;
        public string Room;
        public int TraitAffected;
        public int Value;

        //constructor
        public Event(string interaction, string room, int traitAffected, int value)
        {
            this.Interaction = interaction;
            this.Room = room;
            this.TraitAffected = traitAffected;
            this.Value = value;
        }

        //methods
    }
}
