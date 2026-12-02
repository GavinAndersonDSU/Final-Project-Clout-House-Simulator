using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    internal class SoloEvent : Event
    {
        //attributes
        public Participant Participant;
        public string Interaction;

        //constructor
        public SoloEvent(Participant participant, string interaction, string room, int traitAffected, bool isPositive) : base(room, traitAffected, isPositive)
        {
            this.Participant = participant;
            this.Interaction = interaction;
        }

        //methods
    }
}
