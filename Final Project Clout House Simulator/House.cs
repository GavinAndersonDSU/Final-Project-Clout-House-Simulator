using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class House
    {
        //Setup for RNG
        Random random = new Random();
        int rand;

        //attributes
        private List<Participant> _participants = new List<Participant>();
        private List<int> _allVotes = new List<int>();
        public int DayNumber;
        private List<EventCollection> _daySchedule = new List<EventCollection>();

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
        //generates a schedule of 10 events
        public void GetNewSchedule()
        {
            for(int i = 0; i<10; i++)
            {
                rand = random.Next(1, 4);
                //solo event
                if(rand == 1)
                {
                    rand = random.Next(0, _soloEvents.Count);
                    _daySchedule.Add(_soloEvents[rand]);

                }
                //duo event
                if (rand == 2)
                {
                    rand = random.Next(0, _twoPersonEvents.Count);
                    _daySchedule.Add(_twoPersonEvents[rand]);
                }
                //group event
                if (rand == 3)
                {
                    rand = random.Next(0, _groupEvents.Count);
                    _daySchedule.Add(_groupEvents[rand]);
                }
            }
        }
        public int CountParticipants()
        {
            return _participants.Count;
        }

        //List of All Events
        //solo
        private List<EventCollection> _soloEvents = new List<EventCollection>()
        {
            new EventCollection("done some physical training", "Game Room", 0, 5),
            new EventCollection("fallen down the stairs and gotten injured", "Basement", 0, -3),
            new EventCollection("read a book about manipulation", "Library", 1, 5),
            new EventCollection("forgot how to think for a moment", "Library", 1, -3),
            new EventCollection("been friendly with all of their housemates", "Lounge", 2, 5),
            new EventCollection("said something borderline racist and dinner", "Dinning Hall", 2, -3)
        };
        //duo
        private List<EventCollection> _twoPersonEvents = new List<EventCollection>()
        {
            new EventCollection("played an exhausting game together", "Game Room", 0, 5),
            new EventCollection("got into a physical altercation", "Ball Room", 0, -3),
            new EventCollection("created a plan together", "Basement", 1, 5),
            new EventCollection("realized their plan to win the game sucks", "Bedroom", 1, -3),
            new EventCollection("chat with their friends together", "Lounge", 2, 5),
            new EventCollection("given people the wrong idea", "Ball Room", 2, -3),
            new EventCollection("a nice chat about their past", "Bedroom", 3, 2),
            new EventCollection("agreed to protect each other in the game", "Basement", 3, 5),
            new EventCollection("made a ride or die pact together", "Game Room", 3, 10),
            new EventCollection("a small disagreement", "Lounge", 3, -1),
            new EventCollection("gotten into a scuttle", "Ball Room", 3, -3),
            new EventCollection("a major long lasting fight", "Bedroom", 3, -7)
        };
        //group
        private List<EventCollection> _groupEvents = new List<EventCollection>()
        {
            new EventCollection("played some playground games inside", "Lounge", 0, 5),
            new EventCollection("flipped a table with them all on it", "Dinning Hall", 0, -3),
            new EventCollection("pulled out a conspiracy board to make a master plan", "Library", 1, 5),
            new EventCollection("all forgoten the objective of the game", "Ball Room", 1, -3),
            new EventCollection("made breakfast for everyone", "Kitchen", 2, 5),
            new EventCollection("done something sneaky together and the others are upset", "Basement", 2, -3),
            new EventCollection("all had a nice chat about their past", "Bedroom", 3, 2),
            new EventCollection("a discussion about how to all make it further in the game together", "Basement", 3, 5),
            new EventCollection("an amazing bonding session lasting through the ages", "Game Room", 3, 10),
            new EventCollection("all have small disagreement", "Lounge", 3, -1),
            new EventCollection("gotten into a scuttle", "Ball Room", 3, -3),
            new EventCollection("a giant group fight that shakes the house", "Ball Room", 3, -7)
        };
    }
}
