namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUsePair = new System.Windows.Forms.Button();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.gridFavorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridFavorites)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(74)))), ((int)(((byte)(122)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(680, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnUsePair
            //
            this.btnUsePair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUsePair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(112)))), ((int)(((byte)(172)))));
            this.btnUsePair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsePair.FlatAppearance.BorderSize = 0;
            this.btnUsePair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsePair.ForeColor = System.Drawing.Color.White;
            this.btnUsePair.Location = new System.Drawing.Point(510, 76);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new System.Drawing.Size(200, 36);
            this.btnUsePair.TabIndex = 1;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.UseVisualStyleBackColor = false;
            this.btnUsePair.Click += new System.EventHandler(this.btnUsePair_Click);
            //
            // btnDeleteSelected
            //
            this.btnDeleteSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(112)))), ((int)(((byte)(172)))));
            this.btnDeleteSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelected.Location = new System.Drawing.Point(300, 76);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(200, 36);
            this.btnDeleteSelected.TabIndex = 2;
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
            //
            // gridFavorites
            //
            this.gridFavorites.AllowUserToAddRows = false;
            this.gridFavorites.AllowUserToDeleteRows = false;
            this.gridFavorites.AllowUserToResizeRows = false;
            this.gridFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.gridFavorites.Location = new System.Drawing.Point(30, 126);
            this.gridFavorites.MultiSelect = false;
            this.gridFavorites.Name = "gridFavorites";
            this.gridFavorites.ReadOnly = true;
            this.gridFavorites.RowHeadersVisible = false;
            this.gridFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridFavorites.Size = new System.Drawing.Size(680, 360);
            this.gridFavorites.TabIndex = 3;
            this.gridFavorites.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridFavorites_CellDoubleClick);
            //
            // colFrom
            //
            this.colFrom.DataPropertyName = "Item1";
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            //
            // colTo
            //
            this.colTo.DataPropertyName = "Item2";
            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(98)))), ((int)(((byte)(110)))));
            this.lblHint.Location = new System.Drawing.Point(30, 498);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(680, 30);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FavoritesForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(740, 600);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.gridFavorites);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.lblTitle);
            this.Name = "FavoritesForm";
            this.Text = "المفضلة";
            ((System.ComponentModel.ISupportInitialize)(this.gridFavorites)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnUsePair;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.DataGridView gridFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Label lblHint;
    }
}
