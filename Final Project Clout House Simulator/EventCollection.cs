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
        //0 = solo, 1 = duo, 2 = group
        public int Trait;

        public EventCollection(int trait, string interaction, string room, int traitAffected, int value)
        {
            this.Trait = trait;
            this.Interaction = interaction;
            this.Room = room;
            this.TraitAffected = traitAffected;
            this.Value = value;
        }
    }
}
