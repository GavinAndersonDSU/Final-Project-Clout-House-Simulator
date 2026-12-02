using System;
using System.Collections.Generic;
using System.Text;

namespace Final_Project_Clout_House_Simulator
{
    public class Relationship
    {
        //attributes
        public int RelationshipWith;
        public double Value;

        //constructor
        public Relationship(int relationshipWith, double value)
        {
            this.RelationshipWith = relationshipWith;
            this.Value = value;
        }

        //methods
    }
}
