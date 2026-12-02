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
        //used for description
        public string Trait = "";
        public string Sign = "";

        //constructor
        public SoloEvent(Participant participant, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, isPositive, value)
        {
            this.Participant = participant;
            this.Interaction = interaction;
        }

        //methods
        //updates stats and descriptions for solo events
        public void UpdateStats(FormCloutHouseSim form)
        {
            //challenge
            if (TraitAffected == 0)
            {
                if(IsPositive)
                    Participant.ChallengeAbility += Value;
                else
                    Participant.ChallengeAbility -= Value;
            }
            //strategic
            if (TraitAffected == 1)
            {
                if (IsPositive)
                    Participant.StrategicAbility += Value;
                else
                    Participant.StrategicAbility -= Value;
            }
            //social
            if (TraitAffected == 2)
            {
                if (IsPositive)
                    Participant.SocialAbility += Value;
                else
                    Participant.SocialAbility -= Value;
            }
            form.UpdateEventDescription($"{Participant} has {Interaction} in {Room}");
        }
    }
}