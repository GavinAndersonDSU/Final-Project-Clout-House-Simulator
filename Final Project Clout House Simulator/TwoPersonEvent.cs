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

        //constructor
        public TwoPersonEvent(Participant participantA, Participant participantB, string interaction, string room, int traitAffected, int value) : base(interaction, room, traitAffected, value)
        {
            this.ParticipantA = participantA;
            this.ParticipantB = participantB;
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

            form.UpdateEventPictures(ParticipantA.ID, ParticipantB.ID, 0, 0, 0);
            form.UpdateEventDescription($"{ParticipantA.Name} and {ParticipantB.Name} have {Interaction} in {Room}");
        }
    }
}
