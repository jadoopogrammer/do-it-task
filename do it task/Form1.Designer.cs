namespace do_it_task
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
            panelTop = new Panel();
            btnClear = new Button();
            btnSalesPerCategory = new Button();
            btnSalesPerCustomer = new Button();
            btnNoPurchases = new Button();
            btnViewPurchases = new Button();
            dataGridView1 = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(btnClear);
            panelTop.Controls.Add(btnSalesPerCategory);
            panelTop.Controls.Add(btnSalesPerCustomer);
            panelTop.Controls.Add(btnNoPurchases);
            panelTop.Controls.Add(btnViewPurchases);
            panelTop.Location = new Point(21, 12);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(743, 67);
            panelTop.TabIndex = 0;
            panelTop.Paint += panelTop_Paint;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(564, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 49);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSalesPerCategory
            // 
            btnSalesPerCategory.Location = new Point(402, 3);
            btnSalesPerCategory.Name = "btnSalesPerCategory";
            btnSalesPerCategory.Size = new Size(114, 49);
            btnSalesPerCategory.TabIndex = 3;
            btnSalesPerCategory.Text = "Sales Count Per Category";
            btnSalesPerCategory.UseVisualStyleBackColor = true;
            btnSalesPerCategory.Click += btnSalesPerCategory_Click;
            // 
            // btnSalesPerCustomer
            // 
            btnSalesPerCustomer.Location = new Point(264, 3);
            btnSalesPerCustomer.Name = "btnSalesPerCustomer";
            btnSalesPerCustomer.Size = new Size(108, 49);
            btnSalesPerCustomer.TabIndex = 2;
            btnSalesPerCustomer.Text = "Sales Per Customer";
            btnSalesPerCustomer.UseVisualStyleBackColor = true;
            btnSalesPerCustomer.Click += btnSalesPerCustomer_Click;
            // 
            // btnNoPurchases
            // 
            btnNoPurchases.Location = new Point(137, 3);
            btnNoPurchases.Name = "btnNoPurchases";
            btnNoPurchases.Size = new Size(93, 49);
            btnNoPurchases.TabIndex = 1;
            btnNoPurchases.Text = "Customer No Purchase";
            btnNoPurchases.UseVisualStyleBackColor = true;
            btnNoPurchases.Click += btnNoPurchases_Click;
            // 
            // btnViewPurchases
            // 
            btnViewPurchases.Location = new Point(17, 2);
            btnViewPurchases.Name = "btnViewPurchases";
            btnViewPurchases.Size = new Size(95, 50);
            btnViewPurchases.TabIndex = 0;
            btnViewPurchases.Text = "View Purchases";
            btnViewPurchases.UseVisualStyleBackColor = true;
            btnViewPurchases.Click += btnViewPurchases_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(89, 120);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(483, 214);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(panelTop);
            Name = "Form1";
            Text = "Form1";
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button btnClear;
        private Button btnSalesPerCategory;
        private Button btnSalesPerCustomer;
        private Button btnNoPurchases;
        private Button btnViewPurchases;
        private DataGridView dataGridView1;
    }
}
