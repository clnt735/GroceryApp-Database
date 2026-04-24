namespace WinFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panel1 = new Panel();
            label2 = new Label();
            txtPrice = new TextBox();
            label30 = new Label();
            label29 = new Label();
            btnDelete = new Button();
            label23 = new Label();
            label28 = new Label();
            label22 = new Label();
            txtProdName = new TextBox();
            btnAdd = new Button();
            label3 = new Label();
            btnEdit = new Button();
            label21 = new Label();
            cboCategory = new ComboBox();
            label1 = new Label();
            btnUpdate = new Button();
            dgvGrocery = new DataGridView();
            panel2 = new Panel();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            label7 = new Label();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            label6 = new Label();
            pictureBox6 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGrocery).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SeaGreen;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtPrice);
            panel1.Controls.Add(label30);
            panel1.Controls.Add(label29);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(label23);
            panel1.Controls.Add(label28);
            panel1.Controls.Add(label22);
            panel1.Controls.Add(txtProdName);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(label21);
            panel1.Controls.Add(cboCategory);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnUpdate);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 451);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(12, 129);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 14;
            label2.Text = "MY LIST";
            label2.Click += label2_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(15, 250);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(102, 23);
            txtPrice.TabIndex = 9;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.ForeColor = SystemColors.ControlLightLight;
            label30.Location = new Point(38, 399);
            label30.Name = "label30";
            label30.Size = new Size(79, 15);
            label30.TabIndex = 6;
            label30.Text = "Shopping List";
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.ForeColor = SystemColors.ControlLightLight;
            label29.Location = new Point(38, 335);
            label29.Name = "label29";
            label29.Size = new Size(76, 15);
            label29.TabIndex = 6;
            label29.Text = "Whole Foods";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(144, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(38, 147);
            label23.Name = "label23";
            label23.Size = new Size(0, 15);
            label23.TabIndex = 6;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.ForeColor = SystemColors.ControlLightLight;
            label28.Location = new Point(38, 370);
            label28.Name = "label28";
            label28.Size = new Size(44, 15);
            label28.TabIndex = 10;
            label28.Text = "Costco";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.ForeColor = SystemColors.ControlLightLight;
            label22.Location = new Point(38, 94);
            label22.Name = "label22";
            label22.Size = new Size(122, 15);
            label22.TabIndex = 7;
            label22.Text = "Upcoming Reminders";
            // 
            // txtProdName
            // 
            txtProdName.Location = new Point(15, 203);
            txtProdName.Name = "txtProdName";
            txtProdName.Size = new Size(102, 23);
            txtProdName.TabIndex = 8;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(144, 163);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(12, 299);
            label3.Name = "label3";
            label3.Size = new Size(136, 25);
            label3.TabIndex = 4;
            label3.Text = "GROCERY LIST";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(144, 192);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.ForeColor = SystemColors.ControlLightLight;
            label21.Location = new Point(38, 58);
            label21.Name = "label21";
            label21.Size = new Size(64, 15);
            label21.TabIndex = 6;
            label21.Text = "Daily Tasks";
            label21.Click += label21_Click;
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(15, 163);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(102, 23);
            cboCategory.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 3;
            label1.Text = "AGENDA";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(144, 221);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgvGrocery
            // 
            dgvGrocery.BackgroundColor = SystemColors.ButtonFace;
            dgvGrocery.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrocery.Location = new Point(542, 85);
            dgvGrocery.Name = "dgvGrocery";
            dgvGrocery.Size = new Size(236, 334);
            dgvGrocery.TabIndex = 6;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLightLight;
            panel2.Controls.Add(label20);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(pictureBox10);
            panel2.Controls.Add(pictureBox9);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(pictureBox8);
            panel2.Controls.Add(pictureBox7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(267, 88);
            panel2.Name = "panel2";
            panel2.Size = new Size(255, 331);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(180, 103);
            label20.Name = "label20";
            label20.Size = new Size(37, 15);
            label20.TabIndex = 12;
            label20.Text = "Bread";
            label20.Click += label20_Click;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(104, 103);
            label19.Name = "label19";
            label19.Size = new Size(42, 15);
            label19.TabIndex = 11;
            label19.Text = "Potato";
            label19.Click += label19_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(28, 100);
            label18.Name = "label18";
            label18.Size = new Size(45, 15);
            label18.TabIndex = 10;
            label18.Text = "Mango";
            // 
            // pictureBox10
            // 
            pictureBox10.BackgroundImage = (Image)resources.GetObject("pictureBox10.BackgroundImage");
            pictureBox10.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox10.Location = new Point(135, 261);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(100, 50);
            pictureBox10.TabIndex = 9;
            pictureBox10.TabStop = false;
            // 
            // pictureBox9
            // 
            pictureBox9.BackgroundImage = (Image)resources.GetObject("pictureBox9.BackgroundImage");
            pictureBox9.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox9.Location = new Point(19, 260);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(98, 50);
            pictureBox9.TabIndex = 8;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox9_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 233);
            label7.Name = "label7";
            label7.Size = new Size(72, 17);
            label7.TabIndex = 7;
            label7.Text = "Categories";
            label7.Click += label7_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.BackgroundImage = (Image)resources.GetObject("pictureBox8.BackgroundImage");
            pictureBox8.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox8.Location = new Point(135, 157);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(98, 50);
            pictureBox8.TabIndex = 6;
            pictureBox8.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackgroundImage = (Image)resources.GetObject("pictureBox7.BackgroundImage");
            pictureBox7.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox7.Location = new Point(19, 157);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(98, 50);
            pictureBox7.TabIndex = 5;
            pictureBox7.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 130);
            label6.Name = "label6";
            label6.Size = new Size(73, 17);
            label6.TabIndex = 4;
            label6.Text = "Inspiration";
            label6.Click += label6_Click;
            // 
            // pictureBox6
            // 
            pictureBox6.BackgroundImage = (Image)resources.GetObject("pictureBox6.BackgroundImage");
            pictureBox6.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox6.Location = new Point(167, 42);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(68, 50);
            pictureBox6.TabIndex = 3;
            pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackgroundImage = (Image)resources.GetObject("pictureBox5.BackgroundImage");
            pictureBox5.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox5.Location = new Point(93, 42);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(68, 50);
            pictureBox5.TabIndex = 2;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImage = (Image)resources.GetObject("pictureBox4.BackgroundImage");
            pictureBox4.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox4.Location = new Point(19, 42);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(68, 50);
            pictureBox4.TabIndex = 1;
            pictureBox4.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 12);
            label5.Name = "label5";
            label5.Size = new Size(63, 17);
            label5.TabIndex = 0;
            label5.Text = "Favorites";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.FlatStyle = FlatStyle.Popup;
            label4.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(267, 49);
            label4.Name = "label4";
            label4.Size = new Size(146, 25);
            label4.TabIndex = 4;
            label4.Text = "Whole Foods";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dgvGrocery);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGrocery).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label3;
        private Panel panel2;
        private Label label4;
        private Label label6;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Label label5;
        private PictureBox pictureBox8;
        private PictureBox pictureBox7;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private Label label7;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label23;
        private Label label22;
        private Label label21;
        private Label label28;
        private Label label30;
        private Label label29;
        private DataGridView dgvGrocery;
        private ComboBox cboCategory;
        private TextBox txtProdName;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label2;
    }
}