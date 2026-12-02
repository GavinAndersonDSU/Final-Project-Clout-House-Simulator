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
        public TwoPersonEvent(Participant participantA, Participant participantB, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, value)
        {
            this.ParticipantA = participantA;
            this.ParticipantB = participantB;
            this.Interaction = interaction;
        }

        //methods
        public void UpdateStats(FormCloutHouseSim form)
        {
            //challenge
            if (TraitAffected == 0)
            {
                ParticipantA.ChallengeAbility += Value;
                ParticipantB.ChallengeAbility += Value;
            }
            //strategic
            if (TraitAffected == 1)
            {
                ParticipantA.StrategicAbility += Value;
                ParticipantB.StrategicAbility += Value;
            }
            //social
            if (TraitAffected == 2)
            {
                ParticipantA.SocialAbility += Value;
                ParticipantB.SocialAbility += Value;
            }
            //Relationship
            if(TraitAffected == 3)
            {
                ParticipantA.AddRelationship(ParticipantB.ID, Value);
                ParticipantB.AddRelationship(ParticipantA.ID, Value);
            }

            form.UpdateEventDescription($"{ParticipantA} and {ParticipantB} have {Interaction} in {Room}");
        }
    }
}
