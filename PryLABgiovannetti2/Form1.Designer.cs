namespace PryLABgiovannetti2
{
    partial class frmVector
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grbListadoDatos = new System.Windows.Forms.GroupBox();
            this.grbDatos = new System.Windows.Forms.GroupBox();
            this.lblMes = new System.Windows.Forms.Label();
            this.lblImporte = new System.Windows.Forms.Label();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.txtImporte = new System.Windows.Forms.TextBox();
            this.brnCargar = new System.Windows.Forms.Button();
            this.btnListarWhile = new System.Windows.Forms.Button();
            this.btnListarFor = new System.Windows.Forms.Button();
            this.dgvListado = new System.Windows.Forms.DataGridView();
            this.colMes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImporte = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grbListadoDatos.SuspendLayout();
            this.grbDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).BeginInit();
            this.SuspendLayout();
            // 
            // grbListadoDatos
            // 
            this.grbListadoDatos.Controls.Add(this.dgvListado);
            this.grbListadoDatos.Controls.Add(this.btnListarFor);
            this.grbListadoDatos.Controls.Add(this.btnListarWhile);
            this.grbListadoDatos.Location = new System.Drawing.Point(25, 249);
            this.grbListadoDatos.Name = "grbListadoDatos";
            this.grbListadoDatos.Size = new System.Drawing.Size(367, 233);
            this.grbListadoDatos.TabIndex = 1;
            this.grbListadoDatos.TabStop = false;
            this.grbListadoDatos.Text = "Listado De Datos";
            // 
            // grbDatos
            // 
            this.grbDatos.Controls.Add(this.brnCargar);
            this.grbDatos.Controls.Add(this.txtImporte);
            this.grbDatos.Controls.Add(this.cmbMes);
            this.grbDatos.Controls.Add(this.lblImporte);
            this.grbDatos.Controls.Add(this.lblMes);
            this.grbDatos.Location = new System.Drawing.Point(25, 53);
            this.grbDatos.Name = "grbDatos";
            this.grbDatos.Size = new System.Drawing.Size(367, 155);
            this.grbDatos.TabIndex = 2;
            this.grbDatos.TabStop = false;
            this.grbDatos.Text = "Carga De Datos";
            // 
            // lblMes
            // 
            this.lblMes.AutoSize = true;
            this.lblMes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMes.Location = new System.Drawing.Point(47, 37);
            this.lblMes.Name = "lblMes";
            this.lblMes.Size = new System.Drawing.Size(40, 16);
            this.lblMes.TabIndex = 0;
            this.lblMes.Text = "Mes:";
            // 
            // lblImporte
            // 
            this.lblImporte.AutoSize = true;
            this.lblImporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporte.Location = new System.Drawing.Point(47, 81);
            this.lblImporte.Name = "lblImporte";
            this.lblImporte.Size = new System.Drawing.Size(63, 16);
            this.lblImporte.TabIndex = 1;
            this.lblImporte.Text = "Importe:";
            // 
            // cmbMes
            // 
            this.cmbMes.FormattingEnabled = true;
            this.cmbMes.Location = new System.Drawing.Point(228, 37);
            this.cmbMes.Name = "cmbMes";
            this.cmbMes.Size = new System.Drawing.Size(121, 21);
            this.cmbMes.TabIndex = 2;
            // 
            // txtImporte
            // 
            this.txtImporte.Location = new System.Drawing.Point(228, 81);
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(121, 20);
            this.txtImporte.TabIndex = 3;
            // 
            // brnCargar
            // 
            this.brnCargar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brnCargar.Location = new System.Drawing.Point(260, 107);
            this.brnCargar.Name = "brnCargar";
            this.brnCargar.Size = new System.Drawing.Size(89, 33);
            this.brnCargar.TabIndex = 4;
            this.brnCargar.Text = "Cargar";
            this.brnCargar.UseVisualStyleBackColor = true;
            this.brnCargar.Click += new System.EventHandler(this.brnCargar_Click);
            // 
            // btnListarWhile
            // 
            this.btnListarWhile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListarWhile.Location = new System.Drawing.Point(159, 175);
            this.btnListarWhile.Name = "btnListarWhile";
            this.btnListarWhile.Size = new System.Drawing.Size(136, 31);
            this.btnListarWhile.TabIndex = 0;
            this.btnListarWhile.Text = "Listar con While";
            this.btnListarWhile.UseVisualStyleBackColor = true;
            this.btnListarWhile.Click += new System.EventHandler(this.btnListarWhile_Click);
            // 
            // btnListarFor
            // 
            this.btnListarFor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListarFor.Location = new System.Drawing.Point(19, 175);
            this.btnListarFor.Name = "btnListarFor";
            this.btnListarFor.Size = new System.Drawing.Size(113, 31);
            this.btnListarFor.TabIndex = 1;
            this.btnListarFor.Text = "Listar con For";
            this.btnListarFor.UseVisualStyleBackColor = true;
            this.btnListarFor.Click += new System.EventHandler(this.btnListarFor_Click);
            // 
            // dgvListado
            // 
            this.dgvListado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMes,
            this.colImporte});
            this.dgvListado.Location = new System.Drawing.Point(6, 19);
            this.dgvListado.Name = "dgvListado";
            this.dgvListado.Size = new System.Drawing.Size(343, 150);
            this.dgvListado.TabIndex = 2;
            // 
            // colMes
            // 
            this.colMes.HeaderText = "Mes";
            this.colMes.Name = "colMes";
            this.colMes.Width = 150;
            // 
            // colImporte
            // 
            this.colImporte.HeaderText = "importe";
            this.colImporte.Name = "colImporte";
            this.colImporte.Width = 150;
            // 
            // frmVector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 503);
            this.Controls.Add(this.grbDatos);
            this.Controls.Add(this.grbListadoDatos);
            this.Name = "frmVector";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vector tipo Caracter";
            this.Load += new System.EventHandler(this.frmVector_Load);
            this.grbListadoDatos.ResumeLayout(false);
            this.grbDatos.ResumeLayout(false);
            this.grbDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grbListadoDatos;
        private System.Windows.Forms.GroupBox grbDatos;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.ComboBox cmbMes;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Label lblMes;
        private System.Windows.Forms.Button brnCargar;
        private System.Windows.Forms.Button btnListarFor;
        private System.Windows.Forms.Button btnListarWhile;
        private System.Windows.Forms.DataGridView dgvListado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImporte;
    }
}

