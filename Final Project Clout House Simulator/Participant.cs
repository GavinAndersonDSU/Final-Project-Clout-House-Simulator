using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class Participant
    {
        //attributes
        public int ID { get; private set; }
        public string Name { get; set; }
        public double SocialAbility;
        public double StrategicAbility;
        public double ChallengeAbility;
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
    }
}
