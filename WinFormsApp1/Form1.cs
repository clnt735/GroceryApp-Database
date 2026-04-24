namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Please enter username and password!");
                return;
            }

            using (var db = new GroceryDbContext())
            {
                var user = db.UsersT.FirstOrDefault(u => u.UserName == textBox1.Text);

                if (user == null)
                {
                    MessageBox.Show("No users found!");
                }
                else if (user.Password != textBox2.Text)
                {
                    MessageBox.Show("Incorrect Password");
                }
                else
                {
                    Form2 groceryPage = new Form2();
                    groceryPage.Show();
                    this.Hide();
                }
            }
        }
    }
}