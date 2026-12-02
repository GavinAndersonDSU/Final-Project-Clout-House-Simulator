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
        public string Interaction;

        //constructor
        //3 member group
        public GroupEvent(Participant a, Participant b, Participant c, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, isPositive, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
            this.Interaction = interaction;
        }
        //4 member group
        public GroupEvent(Participant a, Participant b, Participant c, Participant d, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, isPositive, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
            _participants.Add(d);
            this.Interaction = interaction;
        }
        //5 member ground
        public GroupEvent(Participant a, Participant b, Participant c, Participant d, Participant e, string interaction, string room, int traitAffected, bool isPositive, int value) : base(room, traitAffected, isPositive, value)
        {
            _participants.Add(a);
            _participants.Add(b);
            _participants.Add(c);
            _participants.Add(d);
            _participants.Add(e);
            this.Interaction = interaction;
        }

        //methods
    }
}
