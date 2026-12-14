using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class Participant
    {
        //Setup for RNG
        Random random = new Random();
        int rand;

        //attributes
        public int ID { get; private set; }
        public string Name { get; set; }
        public double SocialAbility = 0;
        public double StrategicAbility = 0;
        public double ChallengeAbility = 0;
        private List<Relationship> _relationships = new List<Relationship>();

        //constructor
        public Participant(int id, string name)
        {
            this.ID = id;
            this.Name = name;
        }

        //methods
        public void AddRelationship(int relationshipWith, double value)
        {
            var r = new Relationship(relationshipWith, value);
            _relationships.Add(r);
        }
        //gets the current relationship with a contestant by condensing all of their relationships with that person into 1 and returning the value
        public double GetRelationshipTotal(int id)
        {
            double Total = 0;

            for (int i = _relationships.Count - 1; i >= 0; i--)
            {
                if (_relationships[i].RelationshipWith == id)
                {
                    Total += _relationships[i].Value;
                    _relationships.RemoveAt(i);
                }
            }

            AddRelationship(id, Total);

            return Total;
        }
        public int GetRandomVote(List<Participant> participants, int immuneParticipant)
        {
            int i = 0;
            int[] ParticipantIDs = new int[participants.Count];
            double[] ParticipantRelationship = new double[participants.Count];
            double Highest;
            double HighestVotePts = -1;
            int Vote = -1;
            //Gets all initial participant IDs that are still in the game
            foreach (Participant p in participants)
            {
                ParticipantIDs[i] = p.ID;
                ParticipantRelationship[i] = GetRelationshipTotal(p.ID);
                i++;
            }
            //Finds the Highest relationship value
            Highest = ParticipantRelationship[0];
            for(int j = 1; j<ParticipantRelationship.Length; j++)
            {
                if (ParticipantRelationship[j] > Highest)
                    Highest = ParticipantRelationship[j];
            }
            //Decreases everyone's relationship value by the Highest (making every number negative) and makes it positive
            for (int k = 0; k < ParticipantRelationship.Length; k++)
            {
                ParticipantRelationship[k] = Highest - ParticipantRelationship[k] + 1;
            }
            //Compares all of the relationships to a vote
            for(int l = 0; l < ParticipantRelationship.Length; l++)
            {
                if (ParticipantIDs[l] != immuneParticipant && ParticipantIDs[l] != ID)
                {
                    rand = random.Next(0, (int)Math.Round(ParticipantRelationship[l]) + 1);
                    if (rand > HighestVotePts)
                    {
                        HighestVotePts = rand;
                        Vote = ParticipantIDs[l];
                    }
                    //tie breaker
                    else if (rand == HighestVotePts)
                    {
                        rand = random.Next(0, 2);
                        if (rand == 1)
                            Vote = ParticipantIDs[l];
                    }
                }
            }
            //returns the vote it got
            return Vote;
        }
    }
}
