using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    internal class TwoPersonEvent : Event
    {
        //attributes
        public Participant ParticipantA;
        public Participant ParticipantB;
        public string Interaction;

        //constructor
        public TwoPersonEvent(Participant participantA, Participant participantB, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, isPositive, value)
        {
            this.ParticipantA = participantA;
            this.ParticipantB = participantB;
            this.Interaction = interaction;
        }

        //methods
    }
}
