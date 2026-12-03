using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    //stores the same information as the Event Class for list making
    public class EventCollection
    {
        public string Interaction;
        public string Room;
        public int TraitAffected;
        public int Value;

        public EventCollection(string interaction, string room, int traitAffected, int value)
        {
            Interaction = interaction;
            Room = room;
            TraitAffected = traitAffected;
            Value = value;
        }
    }
}
