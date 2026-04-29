namespace TRANSITCORE
{
    partial class UserForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserForm));
            this.PanelRoute = new System.Windows.Forms.Panel();
            this.lblAssignments = new System.Windows.Forms.Label();
            this.pninRoute = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtSearchRoute = new System.Windows.Forms.TextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.dgvAssignation = new System.Windows.Forms.DataGridView();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblRouteDesc = new System.Windows.Forms.Label();
            this.pnRoute = new System.Windows.Forms.Panel();
            this.btnFinalization = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmbRoute = new System.Windows.Forms.ComboBox();
            this.cmbBus = new System.Windows.Forms.ComboBox();
            this.cmbDriver = new System.Windows.Forms.ComboBox();
            this.btnCancelRoute = new System.Windows.Forms.Button();
            this.btnAssignation = new System.Windows.Forms.Button();
            this.lblRoute = new System.Windows.Forms.Label();
            this.lblBus = new System.Windows.Forms.Label();
            this.lblDriverN = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.PanelRoute.SuspendLayout();
            this.pninRoute.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.pnRoute.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelRoute
            // 
            this.PanelRoute.BackColor = System.Drawing.Color.Lavender;
            this.PanelRoute.Controls.Add(this.lblAssignments);
            this.PanelRoute.Controls.Add(this.pninRoute);
            this.PanelRoute.Controls.Add(this.dgvAssignation);
            this.PanelRoute.Controls.Add(this.pictureBox2);
            this.PanelRoute.Controls.Add(this.lblRouteDesc);
            this.PanelRoute.Controls.Add(this.pnRoute);
            this.PanelRoute.Location = new System.Drawing.Point(3, 1);
            this.PanelRoute.Name = "PanelRoute";
            this.PanelRoute.Size = new System.Drawing.Size(1273, 738);
            this.PanelRoute.TabIndex = 7;
            // 
            // lblAssignments
            // 
            this.lblAssignments.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignments.ForeColor = System.Drawing.Color.Navy;
            this.lblAssignments.Location = new System.Drawing.Point(14, 22);
            this.lblAssignments.Name = "lblAssignments";
            this.lblAssignments.Size = new System.Drawing.Size(577, 42);
            this.lblAssignments.TabIndex = 7;
            this.lblAssignments.Text = "ASIGNACIÓN DE AUTOBUSES";
            // 
            // pninRoute
            // 
            this.pninRoute.BackColor = System.Drawing.Color.Gainsboro;
            this.pninRoute.Controls.Add(this.panel2);
            this.pninRoute.Location = new System.Drawing.Point(11, 79);
            this.pninRoute.Name = "pninRoute";
            this.pninRoute.Size = new System.Drawing.Size(989, 42);
            this.pninRoute.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.txtSearchRoute);
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Location = new System.Drawing.Point(651, 6);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(288, 32);
            this.panel2.TabIndex = 3;
            // 
            // txtSearchRoute
            // 
            this.txtSearchRoute.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchRoute.Location = new System.Drawing.Point(43, 7);
            this.txtSearchRoute.Name = "txtSearchRoute";
            this.txtSearchRoute.Size = new System.Drawing.Size(207, 15);
            this.txtSearchRoute.TabIndex = 1;
            this.txtSearchRoute.Tag = "Buscar";
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.White;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(0, 1);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(37, 32);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox3.TabIndex = 0;
            this.pictureBox3.TabStop = false;
            // 
            // dgvAssignation
            // 
            this.dgvAssignation.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssignation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssignation.Location = new System.Drawing.Point(11, 122);
            this.dgvAssignation.Name = "dgvAssignation";
            this.dgvAssignation.RowHeadersWidth = 51;
            this.dgvAssignation.RowTemplate.Height = 24;
            this.dgvAssignation.Size = new System.Drawing.Size(989, 606);
            this.dgvAssignation.TabIndex = 9;
            this.dgvAssignation.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssignation_CellClick);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.MidnightBlue;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1211, 81);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(48, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // lblRouteDesc
            // 
            this.lblRouteDesc.BackColor = System.Drawing.Color.MidnightBlue;
            this.lblRouteDesc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRouteDesc.ForeColor = System.Drawing.Color.White;
            this.lblRouteDesc.Location = new System.Drawing.Point(1006, 77);
            this.lblRouteDesc.Name = "lblRouteDesc";
            this.lblRouteDesc.Size = new System.Drawing.Size(256, 40);
            this.lblRouteDesc.TabIndex = 8;
            this.lblRouteDesc.Text = " Detalles de la Ruta";
            this.lblRouteDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnRoute
            // 
            this.pnRoute.BackColor = System.Drawing.Color.GhostWhite;
            this.pnRoute.Controls.Add(this.btnFinalization);
            this.pnRoute.Controls.Add(this.pictureBox1);
            this.pnRoute.Controls.Add(this.cmbRoute);
            this.pnRoute.Controls.Add(this.cmbBus);
            this.pnRoute.Controls.Add(this.cmbDriver);
            this.pnRoute.Controls.Add(this.btnCancelRoute);
            this.pnRoute.Controls.Add(this.btnAssignation);
            this.pnRoute.Controls.Add(this.lblRoute);
            this.pnRoute.Controls.Add(this.lblBus);
            this.pnRoute.Controls.Add(this.lblDriverN);
            this.pnRoute.Location = new System.Drawing.Point(1006, 120);
            this.pnRoute.Name = "pnRoute";
            this.pnRoute.Size = new System.Drawing.Size(256, 608);
            this.pnRoute.TabIndex = 6;
            // 
            // btnFinalization
            // 
            this.btnFinalization.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnFinalization.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalization.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalization.ForeColor = System.Drawing.Color.White;
            this.btnFinalization.Location = new System.Drawing.Point(25, 533);
            this.btnFinalization.Name = "btnFinalization";
            this.btnFinalization.Size = new System.Drawing.Size(204, 38);
            this.btnFinalization.TabIndex = 27;
            this.btnFinalization.Tag = "Asignar";
            this.btnFinalization.Text = "Finalizar Asignación";
            this.btnFinalization.UseVisualStyleBackColor = false;
            this.btnFinalization.Click += new System.EventHandler(this.btnFinalization_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Lavender;
            this.pictureBox1.Location = new System.Drawing.Point(25, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(213, 215);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // cmbRoute
            // 
            this.cmbRoute.FormattingEnabled = true;
            this.cmbRoute.Location = new System.Drawing.Point(16, 405);
            this.cmbRoute.Name = "cmbRoute";
            this.cmbRoute.Size = new System.Drawing.Size(231, 24);
            this.cmbRoute.TabIndex = 26;
            // 
            // cmbBus
            // 
            this.cmbBus.FormattingEnabled = true;
            this.cmbBus.Location = new System.Drawing.Point(16, 339);
            this.cmbBus.Name = "cmbBus";
            this.cmbBus.Size = new System.Drawing.Size(231, 24);
            this.cmbBus.TabIndex = 25;
            // 
            // cmbDriver
            // 
            this.cmbDriver.FormattingEnabled = true;
            this.cmbDriver.Location = new System.Drawing.Point(16, 278);
            this.cmbDriver.Name = "cmbDriver";
            this.cmbDriver.Size = new System.Drawing.Size(231, 24);
            this.cmbDriver.TabIndex = 24;
            // 
            // btnCancelRoute
            // 
            this.btnCancelRoute.BackColor = System.Drawing.Color.DarkGray;
            this.btnCancelRoute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelRoute.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelRoute.ForeColor = System.Drawing.Color.White;
            this.btnCancelRoute.Location = new System.Drawing.Point(25, 489);
            this.btnCancelRoute.Name = "btnCancelRoute";
            this.btnCancelRoute.Size = new System.Drawing.Size(204, 38);
            this.btnCancelRoute.TabIndex = 18;
            this.btnCancelRoute.Tag = "Cancelar";
            this.btnCancelRoute.Text = "Cancelar";
            this.btnCancelRoute.UseVisualStyleBackColor = false;
            // 
            // btnAssignation
            // 
            this.btnAssignation.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAssignation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssignation.ForeColor = System.Drawing.Color.White;
            this.btnAssignation.Location = new System.Drawing.Point(25, 447);
            this.btnAssignation.Name = "btnAssignation";
            this.btnAssignation.Size = new System.Drawing.Size(204, 36);
            this.btnAssignation.TabIndex = 4;
            this.btnAssignation.Tag = "Asignar";
            this.btnAssignation.Text = "Asignar";
            this.btnAssignation.UseVisualStyleBackColor = false;
            this.btnAssignation.Click += new System.EventHandler(this.btnAssignation_Click);
            // 
            // lblRoute
            // 
            this.lblRoute.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoute.Location = new System.Drawing.Point(12, 374);
            this.lblRoute.Name = "lblRoute";
            this.lblRoute.Size = new System.Drawing.Size(142, 28);
            this.lblRoute.TabIndex = 9;
            this.lblRoute.Text = "Ruta Asignada";
            // 
            // lblBus
            // 
            this.lblBus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBus.Location = new System.Drawing.Point(12, 308);
            this.lblBus.Name = "lblBus";
            this.lblBus.Size = new System.Drawing.Size(111, 28);
            this.lblBus.TabIndex = 7;
            this.lblBus.Text = "Autobús";
            // 
            // lblDriverN
            // 
            this.lblDriverN.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDriverN.Location = new System.Drawing.Point(12, 247);
            this.lblDriverN.Name = "lblDriverN";
            this.lblDriverN.Size = new System.Drawing.Size(217, 28);
            this.lblDriverN.TabIndex = 5;
            this.lblDriverN.Text = "Nombre de Conductor";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // UserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1277, 741);
            this.Controls.Add(this.PanelRoute);
            this.Name = "UserForm";
            this.Text = "User";
            this.Load += new System.EventHandler(this.User_Load);
            this.PanelRoute.ResumeLayout(false);
            this.pninRoute.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.pnRoute.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PanelRoute;
        private System.Windows.Forms.Label lblAssignments;
        private System.Windows.Forms.DataGridView dgvAssignation;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblRouteDesc;
        private System.Windows.Forms.Panel pnRoute;
        private System.Windows.Forms.Button btnCancelRoute;
        private System.Windows.Forms.Button btnAssignation;
        private System.Windows.Forms.Label lblRoute;
        private System.Windows.Forms.Label lblBus;
        private System.Windows.Forms.Label lblDriverN;
        private System.Windows.Forms.ComboBox cmbDriver;
        private System.Windows.Forms.ComboBox cmbBus;
        private System.Windows.Forms.ComboBox cmbRoute;
        private System.Windows.Forms.Panel pninRoute;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtSearchRoute;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnFinalization;
    }
}