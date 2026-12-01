using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LizPetRescue
{
    public partial class Form1 : Form
    {
        // array: the three kittens available for adoption
        Kitten[] kittens = new Kitten[3];

        // list: the kittens the user is interested in
        List<Kitten> interestedKittens = new List<Kitten>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                kittens[0] = new Kitten("Olive", "3 mo", Gender.Female, "Domestic Shorthair", "Sweet, good with kids");
                kittens[1] = new Kitten("Milo", "4 mo", Gender.Male, "Tabby Mix", "Playful, loves feather wands");
                kittens[2] = new Kitten("Cleo", "5 mo", Gender.Female, "Calico", "Curious explorer, gentle");

                lblOliveName.Text = kittens[0].Name;
                lblMiloName.Text = kittens[1].Name;
                lblCleoName.Text = kittens[2].Name;

                lblOliveDetails.Text = GetDetails(kittens[0]);
                lblMiloDetails.Text = GetDetails(kittens[1]);
                lblCleoDetails.Text = GetDetails(kittens[2]);

                // database: creates the database file and table if they don't exist yet
                using var db = new AdoptionContext();
                db.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnOlive_Click(object sender, EventArgs e)
        {
            try
            {
                ToggleInterest(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnMilo_Click(object sender, EventArgs e)
        {
            try
            {
                ToggleInterest(1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCleo_Click(object sender, EventArgs e)
        {
            try
            {
                ToggleInterest(2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstInterested.SelectedIndex == -1)
                {
                    MessageBox.Show("Select a pet in the list to remove.");
                }
                else
                {
                    interestedKittens.RemoveAt(lstInterested.SelectedIndex);
                    UpdateScreen();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (interestedKittens.Count == 0)
                {
                    MessageBox.Show("Select at least one pet.");
                    return;
                }

                if (txtName.Text == "")
                {
                    MessageBox.Show("Please enter your full name.");
                    return;
                }

                int age = int.Parse(txtAge.Text);
                if (age < 18)
                {
                    MessageBox.Show("Adopters must be 18 or older.");
                    return;
                }

                string petNames = "";
                foreach (Kitten kitten in interestedKittens)
                {
                    petNames += kitten.Name + "  ";
                }

                // database: saves the inquiry as a new row
                using var db = new AdoptionContext();
                db.Inquiries.Add(new Inquiry
                {
                    Name = txtName.Text,
                    Age = age,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    Address = txtAddress.Text,
                    Pets = petNames.Trim()
                });
                db.SaveChanges();

                MessageBox.Show("Thank you for your interest, " + txtName.Text + "!\n\nPets: " + petNames + "\n\nWe will be in touch.");

                interestedKittens.Clear();
                UpdateScreen();
                txtName.Clear();
                txtAge.Clear();
                txtPhone.Clear();
                txtEmail.Clear();
                txtAddress.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please check your entries. Age must be a number.\n\n" + ex.Message);
            }
        }

        // database: reads all saved inquiries and shows them
        private void btnViewInquiries_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new AdoptionContext();
                List<Inquiry> inquiries = db.Inquiries.ToList();

                if (inquiries.Count == 0)
                {
                    MessageBox.Show("No inquiries have been saved yet.");
                    return;
                }

                string message = "";
                foreach (Inquiry inquiry in inquiries)
                {
                    message += $"{inquiry.Id}. {inquiry.Name}, age {inquiry.Age} - Pets: {inquiry.Pets}\n";
                }

                MessageBox.Show(message, "Saved Inquiries");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("All pets are spayed/neutered, microchipped, and up to date on core vaccinations.\n" +
                                "Adoption fee: $125\n\n" +
                                "- Bring a valid photo ID.\n" +
                                "- All household members should meet the pet prior to adoption.\n" +
                                "- We recommend a secure carrier to take your new friend home.\n" +
                                "- Adopters must be 18+ and able to provide a stable home.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblOliveDetails_Click(object sender, EventArgs e)
        {

        }

        // Shows the details box when the mouse moves onto a photo
        private void picOlive_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                lblOliveDetails.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void picMilo_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                lblMiloDetails.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void picCleo_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                lblCleoDetails.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Hides the details box when the mouse moves off of it
        private void lblOliveDetails_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                lblOliveDetails.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblMiloDetails_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                lblMiloDetails.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblCleoDetails_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                lblCleoDetails.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Adds the kitten to the list, or removes it if it is already there
        private void ToggleInterest(int index)
        {
            if (interestedKittens.Contains(kittens[index]))
            {
                interestedKittens.Remove(kittens[index]);
            }
            else
            {
                interestedKittens.Add(kittens[index]);
            }

            UpdateScreen();
        }

        // Refreshes the list box and the text on the three cat buttons
        private void UpdateScreen()
        {
            lstInterested.Items.Clear();
            foreach (Kitten kitten in interestedKittens)
            {
                lstInterested.Items.Add(kitten.Name);
            }

            if (interestedKittens.Contains(kittens[0]))
                btnOlive.Text = "I'm not interested";
            else
                btnOlive.Text = "I'm interested";

            if (interestedKittens.Contains(kittens[1]))
                btnMilo.Text = "I'm not interested";
            else
                btnMilo.Text = "I'm interested";

            if (interestedKittens.Contains(kittens[2]))
                btnCleo.Text = "I'm not interested";
            else
                btnCleo.Text = "I'm interested";
        }

        private string GetDetails(Kitten kitten)
        {
            return "Age: " + kitten.Age + "\nGender: " + kitten.Sex + "\nBreed: " + kitten.Breed + "\nNotes: " + kitten.Notes;
        }
    }
}