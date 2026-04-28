namespace SecA_Question3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Create a DateTime variable called current and store the current date and time
            DateTime current = DateTime.Now;

            // Get the text entered by the user from the TextBox and store it in language variable
            string language = txtLanguages.Text;

            // Check if the input is empty OR still the default placeholder text
            if ((language == "") || (language == "Enter Programming Language"))
            {
                // Show a message box telling the user to enter a valid programming language
                MessageBox.Show("Please make sure to enter a programming language.");

                // Exit the method so no further code runs
                return;
            }

            // Check if the ListBox already contains the entered language
            if (lstLanguages.Items.Contains(language))
            {
                // Show a message to inform the user that the language already exists
                MessageBox.Show("This language already exists.");

                // Exit the method to prevent adding duplicate
                return;
            }

            // Add the valid language to the ListBox
            lstLanguages.Items.Add(language);

            // Reset the TextBox back to the placeholder text
            txtLanguages.Text = "Enter Programming Language";

            // Make the label visible 
            lblDisplay.Visible = true;

            // Display a message showing what was added and the exact date and time
            lblDisplay.Text = "Added '" + language + "' at " + current.ToString("dd MMMM yyyy HH:mm:ss");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Create a DateTime variable called current and store the current date and time
            DateTime current = DateTime.Now;

            // Get the text entered by the user from the TextBox and store it in language variable
            string language = txtLanguages.Text;

            // Check if the input is empty OR still the default placeholder text
            if ((language == "") || (language == "Enter Programming Language"))
            {
                // Show a message box telling the user to enter a valid programming language
                MessageBox.Show("Please make sure to enter a programming language.");

                // Exit the method so no further code runs
                return;
            }

            // Check if the ListBox contains the entered language
            if (lstLanguages.Items.Contains(language))
            {
                // Remove the specified language from the ListBox
                lstLanguages.Items.Remove(language);

                // Reset the TextBox back to the placeholder text
                txtLanguages.Text = "Enter Programming Language";

                // Make the label visible 
                lblDisplay.Visible = true;

                // Display a message showing what was removed and the exact date and time
                lblDisplay.Text = "Removed '" + language + "' at " + current.ToString("dd MMMM yyyy HH:mm:ss");
            }
            else
            {
                // Show a message to inform the user that the language does not exist in the list
                MessageBox.Show("Language does not exist.");

                // Exit the method
                return;
            }
        }
    }
}
