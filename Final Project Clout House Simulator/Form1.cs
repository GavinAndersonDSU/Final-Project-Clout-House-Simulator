using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Final_Project_Clout_House_Simulator
{
    public partial class FormCloutHouseSim : Form
    {
        private House CloutHouse = new House();
        private bool EventsOver = false;
        public int[] Votes = new int[0];
        public int i = 1;
        public int f = 1;
        public int ties = 0;
        public bool HideVotes = false;
        public int WinnerID;
        public int FinalVote;

        public FormCloutHouseSim()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //picture default set up
            //events
            pictureBoxEventOG.Image = imageListPfps.Images[0];
            pictureBoxEventInt1.Image = imageListPfps.Images[0];
            pictureBoxEventInt2.Image = imageListPfps.Images[0];
            pictureBoxEventInt3.Image = imageListPfps.Images[0];
            pictureBoxEventInt4.Image = imageListPfps.Images[0];
            //memory wall
            pictureBoxParticipant1.Image = imageListPfps.Images[1];
            pictureBoxParticipant2.Image = imageListPfps.Images[2];
            pictureBoxParticipant3.Image = imageListPfps.Images[3];
            pictureBoxParticipant4.Image = imageListPfps.Images[4];
            pictureBoxParticipant5.Image = imageListPfps.Images[5];
            pictureBoxParticipant6.Image = imageListPfps.Images[6];
            pictureBoxParticipant7.Image = imageListPfps.Images[7];
            pictureBoxParticipant8.Image = imageListPfps.Images[8];
            pictureBoxParticipant9.Image = imageListPfps.Images[9];
            pictureBoxParticipant10.Image = imageListPfps.Images[10];
            pictureBoxParticipant11.Image = imageListPfps.Images[11];
            pictureBoxParticipant12.Image = imageListPfps.Images[12];
            //votes
            pictureBoxVote1.Image = imageListPfps.Images[0];
            pictureBoxVote2.Image = imageListPfps.Images[0];
            pictureBoxVote3.Image = imageListPfps.Images[0];
            pictureBoxVote4.Image = imageListPfps.Images[0];
            pictureBoxVote5.Image = imageListPfps.Images[0];
            pictureBoxVote6.Image = imageListPfps.Images[0];
            pictureBoxVote7.Image = imageListPfps.Images[0];
            pictureBoxVote8.Image = imageListPfps.Images[0];
            pictureBoxVote9.Image = imageListPfps.Images[0];
            pictureBoxVote10.Image = imageListPfps.Images[0];
            pictureBoxVote11.Image = imageListPfps.Images[0];
            pictureBoxVote12.Image = imageListPfps.Images[0];

            //Sets Placeholder text to Name...
            textBoxRegisterParticipantName.PlaceholderText = "Name...";

            //disabled the Next Event and Next Vote Buttons by Default
            buttonNextEvent.Enabled = false;
            buttonNextVote.Enabled = false;
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            //gets the text in the get name box
            var text = textBoxRegisterParticipantName.Text;

            //If textbox has text, add input to next contestant in order on the screen. If adds the 12 contestant, disable the add contestant button.
            if (!string.IsNullOrEmpty(text))
                if (CloutHouse.RegisterParticipant(textBoxRegisterParticipantName.Text, this))
                {
                    //disables the register button and enables the nextevent button
                    buttonRegister.Enabled = false;
                    buttonFinish.Enabled = false;
                    buttonNextEvent.Enabled = true;
                    //starts day 1
                    CloutHouse.GetNewSchedule();
                    CloutHouse.NextEvent(this);
                }
            //make the textbox empty
            textBoxRegisterParticipantName.Text = "";
            //gets count of participants in house
            int NumOfParticipants = CloutHouse.CountParticipants();
            //if that many are in, enable the finish button
            if (NumOfParticipants >= 3 && NumOfParticipants < 12)
            {
                buttonFinish.Enabled = true;
            }
        }

        private void buttonFinish_Click(object sender, EventArgs e)
        {
            //gets count of participants in house
            int NumOfParticipants = CloutHouse.CountParticipants();
            //updates buttons
            buttonRegister.Enabled = false;
            buttonFinish.Enabled = false;
            buttonNextEvent.Enabled = true;
            //starts day 1
            CloutHouse.GetNewSchedule();
            CloutHouse.NextEvent(this);

            //sets all non-player icons to the default
            for (int i = 0; i < 12 - NumOfParticipants; i++)
            {
                PictureBox pb = (PictureBox)this.Controls.Find($"pictureBoxParticipant{12 - i}", true)[0];
                pb.Image = imageListPfps.Images[0];
            }
        }
        //updates event description
        public void UpdateEventDescription(string description)
        {
            labelEventDescription.Text = description;
        }
        //updates picture on events (0 means empty)
        public void UpdateEventPictures(int participantAID, int participantBID, int participantCID, int participantDID, int participantEID)
        {
            pictureBoxEventOG.Image = imageListPfps.Images[participantAID];
            pictureBoxEventInt1.Image = imageListPfps.Images[participantBID];
            pictureBoxEventInt2.Image = imageListPfps.Images[participantCID];
            pictureBoxEventInt3.Image = imageListPfps.Images[participantDID];
            pictureBoxEventInt4.Image = imageListPfps.Images[participantEID];
        }

        private void buttonNextEvent_Click(object sender, EventArgs e)
        {
            //Checks if There is a Next Event and Has gone past the events over screen
            if (CloutHouse.NextEvent(this) && EventsOver == false)
            {
                EventsOver = true;
            }
            //Checks if Events over has gone past
            if (EventsOver)
            {
                buttonNextEvent.Enabled = false;
                buttonNextVote.Enabled = true;
                int WinnerID = CloutHouse.GetChallengeWinner();
                Participant p = CloutHouse.SearchParticipant(WinnerID);
                var winEvent = new SoloEvent(p, "won the immunity challenge and cannot be voted out this round", "", 0, 0);
                winEvent.UpdateStats(this);
                CloutHouse.StragicEffects();
                CloutHouse.SocialEffects();
                Votes = CloutHouse.EliminationCeremony(this);
            }
        }
        //Functions for next vote click, reveals one vote at a time
        private void buttonNextVote_Click(object sender, EventArgs e)
        {
            if (HideVotes)
            {
                pictureBoxVote1.Image = imageListPfps.Images[0];
                pictureBoxVote2.Image = imageListPfps.Images[0];
                pictureBoxVote3.Image = imageListPfps.Images[0];
                pictureBoxVote4.Image = imageListPfps.Images[0];
                pictureBoxVote5.Image = imageListPfps.Images[0];
                pictureBoxVote6.Image = imageListPfps.Images[0];
                pictureBoxVote7.Image = imageListPfps.Images[0];
                pictureBoxVote8.Image = imageListPfps.Images[0];
                pictureBoxVote9.Image = imageListPfps.Images[0];
                pictureBoxVote10.Image = imageListPfps.Images[0];
                pictureBoxVote11.Image = imageListPfps.Images[0];
                pictureBoxVote12.Image = imageListPfps.Images[0];
                HideVotes = false;
            }
            //Shows one vote at a time
            PictureBox pb = (PictureBox)this.Controls.Find($"pictureBoxVote{i}", true)[0];
            pb.Image = imageListPfps.Images[Votes[i - 1]];
            labelVotes.Text = $"Vote {i}: {CloutHouse.SearchParticipant(Votes[i - 1]).Name}";
            //Boelans for when all votes have breen read, first one is if someone has most ammount of votes
            if (i == CloutHouse.CountParticipants() && Votes[CloutHouse.CountParticipants()] != -1)
            {
                buttonNextEvent.Enabled = true;
                buttonNextVote.Enabled = false;
                var winEvent = new SoloEvent(CloutHouse.SearchParticipant(Votes[i]), "recieved the most votes and is eliminated", "", 0, 0);
                CloutHouse.RemoveContestant(Votes[i]);
                EventsOver = false;
                PictureBox pb2 = (PictureBox)this.Controls.Find($"pictureBoxParticipant{Votes[i]}", true)[0];
                pb2.Image = imageListPfps.Images[0];
                winEvent.UpdateStats(this);
                if (CloutHouse.CountParticipants() > 3)
                {
                    CloutHouse.GetNewSchedule();
                }
                else
                {
                    buttonNextEvent.Enabled = false;
                    buttonNextVote.Enabled = false;
                    buttonFinale.Enabled = true;
                }
                ties = 0;
                i = 0;
                HideVotes = true;
            }
            //If someone doesn't have the most ammount of votes and first tie
            else if (i == CloutHouse.CountParticipants() && ties == 0)
            {
                Votes = CloutHouse.EliminationCeremony(this);
                i = 0;
                ties++;
                HideVotes = true;
            }
            //Second tie
            else if (i == CloutHouse.CountParticipants() && ties != 0)
            {
                buttonNextEvent.Enabled = true;
                buttonNextVote.Enabled = false;
                int ID = CloutHouse.GetRandomParticipantID();
                var winEvent = new SoloEvent(CloutHouse.SearchParticipant(ID), "has been randomly eliminated after the votes tied twic", "", 0, 0);
                CloutHouse.RemoveContestant(ID);
                EventsOver = false;
                PictureBox pb2 = (PictureBox)this.Controls.Find($"pictureBoxParticipant{ID}", true)[0];
                pb2.Image = imageListPfps.Images[0];
                winEvent.UpdateStats(this);
                if (CloutHouse.CountParticipants() > 3)
                {
                    CloutHouse.GetNewSchedule();
                }
                else
                {
                    buttonNextEvent.Enabled = false;
                    buttonNextVote.Enabled = false;
                    buttonFinale.Enabled = true;
                }
                ties = 0;
                i = 0;
                HideVotes = true;
            }
            i++;
        }
        //FOR THE FINALE BUTTON!!! For some reason even though it's named right in the form, it won't let me change this name, but it wors so it works.
        private void button2_Click(object sender, EventArgs e)
        {
            //Winner of final challenge
            if(f == 1)
            {
                WinnerID = CloutHouse.GetChallengeWinner();
                Participant p = CloutHouse.SearchParticipant(WinnerID);
                var winEvent = new SoloEvent(p, "won the final immunity challenge and now gets the only vote this round", "", 0, 0);
                winEvent.UpdateStats(this);
            }
            //The vote ceremony
            if(f == 2)
            {
                Participant p = CloutHouse.SearchParticipant(WinnerID);
                pictureBoxVote1.Image = imageListPfps.Images[0];
                pictureBoxVote2.Image = imageListPfps.Images[0];
                pictureBoxVote3.Image = imageListPfps.Images[0];
                pictureBoxVote4.Image = imageListPfps.Images[0];
                pictureBoxVote5.Image = imageListPfps.Images[0];
                pictureBoxVote6.Image = imageListPfps.Images[0];
                pictureBoxVote7.Image = imageListPfps.Images[0];
                pictureBoxVote8.Image = imageListPfps.Images[0];
                pictureBoxVote9.Image = imageListPfps.Images[0];
                pictureBoxVote10.Image = imageListPfps.Images[0];
                pictureBoxVote11.Image = imageListPfps.Images[0];
                pictureBoxVote12.Image = imageListPfps.Images[0];
                int vote = p.GetRandomVote(CloutHouse.GetParticipants(), p.ID);
                pictureBoxVote1.Image = imageListPfps.Images[vote];
                Participant d = CloutHouse.SearchParticipant(vote);
                PictureBox pb = (PictureBox)this.Controls.Find($"pictureBoxParticipant{d.ID}", true)[0];
                pb.Image = imageListPfps.Images[0];
                FinalVote = d.GetRandomVote(CloutHouse.GetParticipants(), d.ID);
                pictureBoxVote1.Image = imageListPfps.Images[d.ID];
                pictureBoxEventOG.Image = imageListPfps.Images[d.ID];
                labelVotes.Text = $"{d.Name}, has been eliminated from the Clout House, and will now vote for the winner";
                labelEventDescription.Text = $"{d.Name} picks the winner of the clout house to be...";
                CloutHouse.RemoveContestant(d.ID);
            }
            //The final vote
            if(f == 3)
            {
                Participant? w = null;
                foreach(Participant p in CloutHouse.GetParticipants())
                {
                    if (p.ID != FinalVote)
                        w = p;
                }
                if(w != null)
                    pictureBoxEventOG.Image = imageListPfps.Images[w.ID];
                if (w != null)
                    labelEventDescription.Text = $"{w.Name}, CONGRATULATIONS YOU HAVE WON!";
                buttonFinale.Enabled = false;
            }
            f++;
        }
    }
}
