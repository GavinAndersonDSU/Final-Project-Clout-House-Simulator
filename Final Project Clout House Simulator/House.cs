using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Reflection;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class House
    {
        //Setup for RNG
        Random random = new Random();
        int rand, randa, randb, randc, randd;

        //attributes
        private List<Participant> _participants = new List<Participant>();
        private List<int> _allVotes = new List<int>();
        public int DayNumber;
        private List<EventCollection> _daySchedule = new List<EventCollection>();
        public int ImmuneContestant = 0;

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
        public int GetChallengeWinner()
        {
            int i = 0;
            int[] ParticipantIDs = new int[_participants.Count];
            double[] ParticipantChallengeScores = new double[_participants.Count];
            double Lowest;
            double HighestVotePts = -1;
            int Winner;
            //Gets all initial participant IDs that are still in the game
            foreach (Participant p in _participants)
            {
                ParticipantIDs[i] = p.ID;
                ParticipantChallengeScores[i] = p.ChallengeAbility;
                i++;
            }
            Winner = ParticipantIDs[0];
            //Finds the lowest relationship value
            Lowest = ParticipantChallengeScores[0];
            for (int j = 1; j < ParticipantChallengeScores.Length; j++)
            {
                if (ParticipantChallengeScores[j] < Lowest)
                    Lowest = ParticipantChallengeScores[j];
            }
            //Increases everyone's challenge value by the lowest
            for (int k = 0; k < ParticipantChallengeScores.Length; k++)
                ParticipantChallengeScores[k] = ParticipantChallengeScores[k] - Lowest + 1;
            //Compares all of the challenge values to winner
            for (int l = 0; l < ParticipantChallengeScores.Length; l++)
            {
                rand = random.Next(0, (int)Math.Round(ParticipantChallengeScores[l]) + 1);
                if (rand > HighestVotePts)
                {
                    HighestVotePts = rand;
                    Winner = ParticipantIDs[l];
                }
                //tie breaker
                else if (rand == HighestVotePts)
                {
                    rand = random.Next(0, 2);
                    if (rand == 1)
                        Winner = ParticipantIDs[l];
                }
            }
            //returns winner and sets the immune contestant to the winner
            ImmuneContestant = Winner;
            return Winner;
        }
        public int[] EliminationCeremony(FormCloutHouseSim form)
        {
            //The + 1 is the player with the most votes
            int[] Votes = new int[_participants.Count + 1];
            int[] VoteCount = new int[_participants.Count];
            int HighestVotes = -1;
            //gets a random vote from every player
            for (int i=0; i < _participants.Count; i++)
            {
                Votes[i] = _participants[i].GetRandomVote(_participants, ImmuneContestant);
            }
            //Counts the votes
            for (int j = 0; j < _participants.Count; j++)
            {
                for (int k = 0; k < _participants.Count; k++)
                {
                    if (Votes[j] == _participants[k].ID)
                        VoteCount[k]++;
                }
            }
            //Figures out who has the most votes
            for (int i = 0; i < VoteCount.Length; i++)
            {
                if (VoteCount[i] > HighestVotes)
                {
                    HighestVotes = VoteCount[i];
                    Votes[_participants.Count] = _participants[i].ID;
                }
            }
            //Checks for ties
            int TiedParticipants = 0;

            for (int i = 0; i < VoteCount.Length; i++)
            {
                if (VoteCount[i] == HighestVotes)
                    TiedParticipants++;
            }
            //Checks if there was a tie and sets votes to -1 if there was
            if (TiedParticipants > 1)
                Votes[_participants.Count] = -1;
            return Votes;
        }
        public bool NextEvent(FormCloutHouseSim form)
        {
            //solo
            if (_daySchedule[0].Trait == 0)
            {
                rand = random.Next(0, _participants.Count);

                var e = new SoloEvent(_participants[rand], _daySchedule[0].Interaction, _daySchedule[0].Room, _daySchedule[0].TraitAffected, _daySchedule[0].Value);
                e.UpdateStats(form);
            }
            //duo
            if (_daySchedule[0].Trait == 1)
            {
                rand = random.Next(0, _participants.Count);
                randa = random.Next(0, _participants.Count);
                while(randa == rand)
                    randa = random.Next(0, _participants.Count);

                var e = new TwoPersonEvent(_participants[rand], _participants[randa], _daySchedule[0].Interaction, _daySchedule[0].Room, _daySchedule[0].TraitAffected, _daySchedule[0].Value);
                e.UpdateStats(form);
            }
            //group
            if (_daySchedule[0].Trait == 2)
            {
                int groupSize = 0;
                if (_participants.Count >= 6)
                    groupSize = random.Next(3, 6);
                else if (_participants.Count == 5)
                    groupSize = 4;
                else if (_participants.Count == 4)
                    groupSize = 3;
                if (groupSize == 3)
                {
                    rand = random.Next(0, _participants.Count);
                    randa = random.Next(0, _participants.Count);
                    randb = random.Next(0, _participants.Count);

                    while (randa == rand)
                        randa = random.Next(0, _participants.Count);
                    while (randb == rand || randb == randa)
                        randb = random.Next(0, _participants.Count);

                    var e = new GroupEvent(_participants[rand], _participants[randa], _participants[randb], _daySchedule[0].Interaction, _daySchedule[0].Room, _daySchedule[0].TraitAffected, _daySchedule[0].Value);
                    e.UpdateStats(form);
                }
                if (groupSize == 4)
                {
                    rand = random.Next(0, _participants.Count);
                    randa = random.Next(0, _participants.Count);
                    randb = random.Next(0, _participants.Count);
                    randc = random.Next(0, _participants.Count);

                    while (randa == rand)
                        randa = random.Next(0, _participants.Count);
                    while (randb == rand || randb == randa)
                        randb = random.Next(0, _participants.Count);
                    while (randc == rand || randc == randa || randc == randb)
                        randc = random.Next(0, _participants.Count);

                    var e = new GroupEvent(_participants[rand], _participants[randa], _participants[randb], _participants[randc], _daySchedule[0].Interaction, _daySchedule[0].Room, _daySchedule[0].TraitAffected, _daySchedule[0].Value);
                    e.UpdateStats(form);
                }
                if (groupSize == 5)
                {
                    rand = random.Next(0, _participants.Count);
                    randa = random.Next(0, _participants.Count);
                    randb = random.Next(0, _participants.Count);
                    randc = random.Next(0, _participants.Count);
                    randd = random.Next(0, _participants.Count);

                    while (randa == rand)
                        randa = random.Next(0, _participants.Count);
                    while (randb == rand || randb == randa)
                        randb = random.Next(0, _participants.Count);
                    while (randc == rand || randc == randa || randc == randb)
                        randc = random.Next(0, _participants.Count);
                    while (randd == rand || randd == randa || randd == randb || randd == randc)
                        randd = random.Next(0, _participants.Count);

                    var e = new GroupEvent(_participants[rand], _participants[randa], _participants[randb], _participants[randc], _participants[randd], _daySchedule[0].Interaction, _daySchedule[0].Room, _daySchedule[0].TraitAffected, _daySchedule[0].Value);
                    e.UpdateStats(form);
                }
            }
            _daySchedule.RemoveAt(0);

            if (_daySchedule.Count == 0)
                return true;
            else
                return false;
        }
        //generates a schedule of 10 events
        public void GetNewSchedule()
        {
            for(int i = 0; i<10; i++)
            {
                if(_participants.Count >= 4)
                    rand = random.Next(1, 4);
                else
                    rand = random.Next(1, 3);
                //solo event
                if (rand == 1)
                {
                    rand = random.Next(0, _soloEvents.Count);
                    _daySchedule.Add(_soloEvents[rand]);

                }
                //duo event
                else if (rand == 2)
                {
                    rand = random.Next(0, _twoPersonEvents.Count);
                    _daySchedule.Add(_twoPersonEvents[rand]);
                }
                //group event
                else if (rand == 3)
                {
                    rand = random.Next(0, _groupEvents.Count);
                    _daySchedule.Add(_groupEvents[rand]);
                }
            }
        }
        //Performs the effect of the social stat
        public void SocialEffects()
        {
            double Highest = _participants[0].SocialAbility;
            foreach (Participant p in _participants)
            {
                if (p.SocialAbility > Highest)
                    Highest = p.SocialAbility;
            }
            foreach (Participant p in _participants)
            {
                double Difference = Highest - p.SocialAbility;
                int Points = 0;

                if (Difference == 0)
                    Points = 3;
                else if (Difference <= 10)
                    Points = 2;
                else if (Difference <= 25)
                    Points = 1;
                foreach (Participant p2 in _participants)
                {
                    if (p2.ID != p.ID)
                        p2.AddRelationship(p.ID, Points);
                }
            }
        }
        //Performs the effect of the strategic stat
        public void StragicEffects()
        {
            double Highest = _participants[0].StrategicAbility;
            foreach (Participant p in _participants)
            {
                if (p.StrategicAbility > Highest)
                    Highest = p.StrategicAbility;
            }
            foreach (Participant p in _participants)
            {
                double Difference = Highest - p.StrategicAbility;
                int Points = 0;

                if (Difference == 0)
                    Points = 5;
                else if (Difference <= 3)
                    Points = 3;
                else if (Difference <= 10)
                    Points = 1;
                foreach (Participant p2 in _participants)
                {
                    if (p2.ID != p.ID)
                        p2.AddRelationship(p.ID, Points);
                }
            }
        }
        //Counts the Participants
        public int CountParticipants()
        {
            return _participants.Count;
        }
        //Returns participant by their ID
        public Participant SearchParticipant(int id)
        {
            foreach (Participant p in _participants)
            {
                if (p.ID == id)
                    return p;
            }
            //Don't think this should ever trigger, but here to stop warnings.
            return _participants[0];
        }
        //Gets a random contestant
        public int GetRandomParticipantID()
        {
            int rand = random.Next(0, _participants.Count);
            return _participants[rand].ID;
        }
        public void RemoveContestant(int id)
        {
            Participant p = SearchParticipant(id);
            _participants.Remove(p);
        }
        //returns the participants
        public List<Participant> GetParticipants()
        {
            return _participants;
        }
        //List of All Events
        //solo
        private List<EventCollection> _soloEvents = new List<EventCollection>()
        {
            new EventCollection(0, "done some physical training", "Game Room", 0, 5),
            new EventCollection(0, "fallen down the stairs and gotten injured", "Basement", 0, -3),
            new EventCollection(0, "read a book about manipulation", "Library", 1, 5),
            new EventCollection(0, "forgot how to think for a moment", "Library", 1, -3),
            new EventCollection(0, "been friendly with all of their housemates", "Lounge", 2, 5),
            new EventCollection(0, "said something borderline racist at dinner", "Dinning Hall", 2, -3)
        };
        //duo
        private List<EventCollection> _twoPersonEvents = new List<EventCollection>()
        {
            new EventCollection(1, "played an exhausting game together", "Game Room", 0, 5),
            new EventCollection(1, "got into a physical altercation", "Ball Room", 0, -3),
            new EventCollection(1, "created a plan together", "Basement", 1, 5),
            new EventCollection(1, "realized their plan to win the game sucks", "Bedroom", 1, -3),
            new EventCollection(1, "chat with their friends together", "Lounge", 2, 5),
            new EventCollection(1, "given people the wrong idea", "Ball Room", 2, -3),
            new EventCollection(1, "a nice chat about their past", "Bedroom", 3, 2),
            new EventCollection(1, "agreed to protect each other in the game", "Basement", 3, 5),
            new EventCollection(1, "made a ride or die pact together", "Game Room", 3, 10),
            new EventCollection(1, "a small disagreement", "Lounge", 3, -1),
            new EventCollection(1, "gotten into a scuttle", "Ball Room", 3, -3),
            new EventCollection(1, "a major long lasting fight", "Bedroom", 3, -7)
        };
        //group
        private List<EventCollection> _groupEvents = new List<EventCollection>()
        {
            new EventCollection(2, "played some playground games inside", "Lounge", 0, 5),
            new EventCollection(2, "flipped a table with them all on it", "Dining Hall", 0, -3),
            new EventCollection(2, "pulled out a conspiracy board to make a master plan", "Library", 1, 5),
            new EventCollection(2, "all forgoten the objective of the game", "Ball Room", 1, -3),
            new EventCollection(2, "made breakfast for everyone", "Kitchen", 2, 5),
            new EventCollection(2, "done something sneaky together and the others are upset", "Basement", 2, -3),
            new EventCollection(2, "all had a nice chat about their past", "Bedroom", 3, 2),
            new EventCollection(2, "a discussion about how to all make it further in the game together", "Basement", 3, 5),
            new EventCollection(2, "an amazing bonding session lasting through the ages", "Game Room", 3, 10),
            new EventCollection(2, "all have small disagreement", "Lounge", 3, -1),
            new EventCollection(2, "gotten into a scuttle", "Ball Room", 3, -3),
            new EventCollection(2, "a giant group fight that shakes the house", "Ball Room", 3, -7)
        };
    }
}
