namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        GroceryDbContext db = new GroceryDbContext();
        int selectedProductId = 0;

        public Form2()
        {
            InitializeComponent();
        }

        // ---- KEEP ALL ORIGINAL EMPTY METHODS ----
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged_1(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void pictureBox9_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }
        private void checkBox4_CheckedChanged(object sender, EventArgs e) { }
        private void label20_Click(object sender, EventArgs e) { }
        private void label19_Click(object sender, EventArgs e) { }
        private void label21_Click(object sender, EventArgs e) { }
        private void label25_Click(object sender, EventArgs e) { }
        private void label27_Click(object sender, EventArgs e) { }
        private void label21_Click_1(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }

        // ---- DUPLICATES (keep empty, required by designer) ----
        private void btnAdd_Click_1(object sender, EventArgs e) { }
        private void btnEdit_Click_1(object sender, EventArgs e) { }
        private void btnUpdate_Click_1(object sender, EventArgs e) { }
        private void btnDelete_Click_1(object sender, EventArgs e) { }

        // ---- FORM LOAD ----
        private void Form2_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadGroceries();
        }

        private void LoadCategories()
        {
            cboCategory.DataSource = db.CategoryT.ToList();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
        }

        private void LoadGroceries()
        {
            var items = db.GroceryItemT.ToList();
            var categories = db.CategoryT.ToList();

            var result = items.Select(g => new
            {
                g.ProductId,
                g.ProdName,
                g.Price,
                Category = categories.FirstOrDefault(c => c.CategoryId == g.CategoryId)?.CategoryName
            }).ToList();

            dgvGrocery.DataSource = result;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtProdName.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }
            var item = new GroceryItemT
            {
                ProdName = txtProdName.Text,
                Price = decimal.Parse(txtPrice.Text),
                CategoryId = (int)cboCategory.SelectedValue
            };
            db.GroceryItemT.Add(item);
            db.SaveChanges();
            LoadGroceries();
            ClearFields();
            MessageBox.Show("Item added!");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvGrocery.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to edit!");
                return;
            }
            selectedProductId = (int)dgvGrocery.SelectedRows[0].Cells["ProductId"].Value;
            var item = db.GroceryItemT.Find(selectedProductId);
            txtProdName.Text = item.ProdName;
            txtPrice.Text = item.Price.ToString();
            cboCategory.SelectedValue = item.CategoryId;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please click Edit first to select an item!");
                return;
            }
            var item = db.GroceryItemT.Find(selectedProductId);
            item.ProdName = txtProdName.Text;
            item.Price = decimal.Parse(txtPrice.Text);
            item.CategoryId = (int)cboCategory.SelectedValue;
            db.SaveChanges();
            LoadGroceries();
            ClearFields();
            selectedProductId = 0;
            MessageBox.Show("Item updated!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGrocery.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to delete!");
                return;
            }
            int id = (int)dgvGrocery.SelectedRows[0].Cells["ProductId"].Value;
            var item = db.GroceryItemT.Find(id);
            db.GroceryItemT.Remove(item);
            db.SaveChanges();
            LoadGroceries();
            MessageBox.Show("Item deleted!");
        }

        private void ClearFields()
        {
            txtProdName.Text = "";
            txtPrice.Text = "";
        }
    }
}