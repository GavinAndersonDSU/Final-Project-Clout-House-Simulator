using System.Xml.Linq;

namespace Final_Project_Clout_House_Simulator
{
    public partial class FormCloutHouseSim : Form
    {
        private House CloutHouse = new House();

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
                    buttonNextEvent.Enabled = true;
                }

            //make the textbox empty
            textBoxRegisterParticipantName.Text = "";
        }
    }
}
