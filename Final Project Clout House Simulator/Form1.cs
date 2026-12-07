using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Final_Project_Clout_House_Simulator
{
    public partial class FormCloutHouseSim : Form
    {
        private House CloutHouse = new House();
        private bool EventsOver = false;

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
        }

        private void buttonFinish_Click(object sender, EventArgs e)
        {
            //gets count of participants in house
            int NumOfParticipants = CloutHouse.CountParticipants();
            if (NumOfParticipants >= 3)
            {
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
            if (CloutHouse.NextEvent(this) && EventsOver == false)
            {
                EventsOver = true;
            }
            if (EventsOver)
            {
                buttonNextEvent.Enabled = false;
                int WinnerID = CloutHouse.GetChallengeWinner();
                Participant p = CloutHouse.SearchParticipant(WinnerID);
                var winEvent = new SoloEvent(p, "won the immunity challenge and cannot be voted out this round", "", 0, 0);
                winEvent.UpdateStats(this);
            }
        }
    }
}
