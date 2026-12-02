using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class House
    {
        //attributes
        private List<Participant> _participants = new List<Participant>();
        private List<int> _allVotes = new List<int>();
        public int DayNumber;
        //DaySchedule When Event Class is Made

        //constructor

        //methods (also sends in the form as a parameter not have to inherent from it)
        public bool RegisterParticipant(string name, FormCloutHouseSim form)
        {
            var p = new Participant(_participants.Count + 1, name);
            _participants.Add(p);

            //New Material not covered in class, just finds the specific labelParticipant box depending on the ID of the participant to change it's name.
            Label l = (Label)form.Controls.Find($"labelParticipant{p.ID}", true)[0];
            l.Text = p.Name;

            //if we're at max capacity (12), return true!
            if (_participants.Count == 12)
                return true;
            else
                return false;
        }
        public int CountParticipants()
        {
            return _participants.Count;
        }
    }
}
