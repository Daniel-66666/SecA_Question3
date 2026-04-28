namespace SecA_Question3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblDisplay = new Label();
            btnRemove = new Button();
            btnAdd = new Button();
            txtLanguages = new TextBox();
            lstLanguages = new ListBox();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblDisplay);
            panel1.Controls.Add(btnRemove);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtLanguages);
            panel1.Controls.Add(lstLanguages);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(275, 147);
            panel1.Name = "panel1";
            panel1.Size = new Size(915, 622);
            panel1.TabIndex = 0;
            // 
            // lblDisplay
            // 
            lblDisplay.AutoSize = true;
            lblDisplay.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDisplay.Location = new Point(210, 436);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(68, 30);
            lblDisplay.TabIndex = 5;
            lblDisplay.Text = "label2";
            lblDisplay.Visible = false;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.Red;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = SystemColors.Window;
            btnRemove.Location = new Point(363, 368);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(120, 49);
            btnRemove.TabIndex = 4;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.HotTrack;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Window;
            btnAdd.Location = new Point(210, 368);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(126, 49);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Language";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtLanguages
            // 
            txtLanguages.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLanguages.Location = new Point(210, 324);
            txtLanguages.Name = "txtLanguages";
            txtLanguages.Size = new Size(554, 27);
            txtLanguages.TabIndex = 2;
            txtLanguages.Text = "Enter Programming Language";
            // 
            // lstLanguages
            // 
            lstLanguages.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstLanguages.FormattingEnabled = true;
            lstLanguages.Location = new Point(210, 85);
            lstLanguages.Name = "lstLanguages";
            lstLanguages.Size = new Size(554, 214);
            lstLanguages.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(199, 27);
            label1.Name = "label1";
            label1.Size = new Size(554, 40);
            label1.TabIndex = 0;
            label1.Text = "My Favourite Programming Languages";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1521, 888);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Favourite Programming Languages";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private ListBox lstLanguages;
        private Button btnRemove;
        private Button btnAdd;
        private TextBox txtLanguages;
        private Label lblDisplay;
    }
}
