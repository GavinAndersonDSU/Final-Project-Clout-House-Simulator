using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    internal class SoloEvent : Event
    {
        //attributes
        public Participant Participant;
        //used for description
        public string Trait = "";
        public string Sign = "";

        //constructor
        public SoloEvent(Participant participant, string interaction, string room, int traitAffected, int value) : base(interaction, room, traitAffected, value)
        {
            this.Participant = participant;
        }

        //methods
        //updates stats and descriptions for solo events
        public void UpdateStats(FormCloutHouseSim form)
        {
            //challenge
            if (TraitAffected == 0)
            {
                Participant.ChallengeAbility += Value;
            }
            //strategic
            if (TraitAffected == 1)
            {
                Participant.StrategicAbility += Value;
            }
            //social
            if (TraitAffected == 2)
            {
                Participant.SocialAbility += Value;
            }

            form.UpdateEventPictures(Participant.ID, 0, 0, 0, 0);
            form.UpdateEventDescription($"{Participant.Name} has {Interaction} in {Room}");
        }
    }
}