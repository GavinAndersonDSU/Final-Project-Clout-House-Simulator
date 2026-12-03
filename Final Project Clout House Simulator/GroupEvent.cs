using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    internal class GroupEvent : Event
    {
        //attributes
        private List<Participant> _participants = new List<Participant>();

        //constructor
        //3 member group
        public GroupEvent(Participant a, Participant b, Participant c, string interaction, string room, int traitAffected, int value) : base(interaction, room, traitAffected, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
        }
        //4 member group
        public GroupEvent(Participant a, Participant b, Participant c, Participant d, string interaction, string room, int traitAffected, int value) : base(interaction, room, traitAffected, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
            _participants.Add(d);
        }
        //5 member ground
        public GroupEvent(Participant a, Participant b, Participant c, Participant d, Participant e, string interaction, string room, int traitAffected, int value) : base(interaction, room, traitAffected, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
            _participants.Add(d);
            _participants.Add(e);
        }

        //methods
        public void UpdateStats(FormCloutHouseSim form)
        {
            //challenge
            if (TraitAffected == 0)
            {
                foreach(Participant p in _participants)
                {
                    p.ChallengeAbility += Value;
                }
            }
            //strategic
            if (TraitAffected == 1)
            {
                foreach (Participant p in _participants)
                {
                    p.StrategicAbility += Value;
                }
            }
            //social
            if (TraitAffected == 2)
            {
                foreach (Participant p in _participants)
                {
                    p.SocialAbility += Value;
                }
            }
            //Relationship
            if (TraitAffected == 3)
            {
                for(int i = 0; i < _participants.Count; i++)
                {
                    for(int j = 0; j < _participants.Count; j++)
                    {
                        if(i != j)
                            _participants[i].AddRelationship(_participants[j].ID, Value);
                    }
                }
            }

            if (_participants.Count == 3)
            {
                form.UpdateEventPictures(_participants[0].ID, _participants[1].ID, _participants[2].ID, 0, 0);
                form.UpdateEventDescription($"{_participants[0].Name}, {_participants[1].Name} and {_participants[2].Name} have {Interaction} in {Room}");
            }
            if (_participants.Count == 4)
            {
                form.UpdateEventPictures(_participants[0].ID, _participants[1].ID, _participants[2].ID, _participants[3].ID, 0);
                form.UpdateEventDescription($"{_participants[0].Name}, {_participants[1].Name}, {_participants[2].Name} and {_participants[3].Name} have {Interaction} in {Room}");
            }
            if (_participants.Count == 5)
            {
                form.UpdateEventPictures(_participants[0].ID, _participants[1].ID, _participants[2].ID, _participants[3].ID, _participants[4].ID);
                form.UpdateEventDescription($"{_participants[0].Name}, {_participants[1].Name}, {_participants[2].Name}, {_participants[3].Name} and {_participants[4].Name} have {Interaction} in {Room}");
            }
        }
    }
}
