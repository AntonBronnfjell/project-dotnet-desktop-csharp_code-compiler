namespace Compi2
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.menu = new System.Windows.Forms.ToolStrip();
            this.menuAbrir = new System.Windows.Forms.ToolStripButton();
            this.menuGuardar = new System.Windows.Forms.ToolStripButton();
            this.menuCompilar = new System.Windows.Forms.ToolStripButton();
            this.Tokens = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbxCode = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Tokens)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbrir,
            this.menuGuardar,
            this.menuCompilar});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(800, 25);
            this.menu.TabIndex = 0;
            this.menu.Text = "toolStrip1";
            // 
            // menuAbrir
            // 
            this.menuAbrir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.menuAbrir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.menuAbrir.Name = "menuAbrir";
            this.menuAbrir.Size = new System.Drawing.Size(37, 22);
            this.menuAbrir.Text = "Abrir";
            this.menuAbrir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.menuAbrir.Click += new System.EventHandler(this.menuAbrir_Click);
            // 
            // menuGuardar
            // 
            this.menuGuardar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.menuGuardar.Image = ((System.Drawing.Image)(resources.GetObject("menuGuardar.Image")));
            this.menuGuardar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.menuGuardar.Name = "menuGuardar";
            this.menuGuardar.Size = new System.Drawing.Size(53, 22);
            this.menuGuardar.Text = "Guardar";
            this.menuGuardar.Click += new System.EventHandler(this.menuGuardar_Click);
            // 
            // menuCompilar
            // 
            this.menuCompilar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.menuCompilar.Image = ((System.Drawing.Image)(resources.GetObject("menuCompilar.Image")));
            this.menuCompilar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.menuCompilar.Name = "menuCompilar";
            this.menuCompilar.Size = new System.Drawing.Size(44, 22);
            this.menuCompilar.Text = "Correr";
            this.menuCompilar.Click += new System.EventHandler(this.menuCompilar_Click);
            // 
            // Tokens
            // 
            this.Tokens.AllowUserToAddRows = false;
            this.Tokens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.Tokens.BackgroundColor = System.Drawing.SystemColors.ControlText;
            this.Tokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Tokens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column5});
            this.Tokens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Tokens.Location = new System.Drawing.Point(0, 0);
            this.Tokens.Name = "Tokens";
            this.Tokens.ReadOnly = true;
            this.Tokens.Size = new System.Drawing.Size(800, 193);
            this.Tokens.TabIndex = 2;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Token";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Lexema";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Linea";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Indice";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // tbxCode
            // 
            this.tbxCode.BackColor = System.Drawing.SystemColors.Desktop;
            this.tbxCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbxCode.ForeColor = System.Drawing.SystemColors.Window;
            this.tbxCode.Location = new System.Drawing.Point(0, 25);
            this.tbxCode.Name = "tbxCode";
            this.tbxCode.Size = new System.Drawing.Size(800, 232);
            this.tbxCode.TabIndex = 3;
            this.tbxCode.Text = "";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Tokens);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 257);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 193);
            this.panel1.TabIndex = 4;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tbxCode);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menu);
            this.Name = "FrmPrincipal";
            this.Text = " Compilador";
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Tokens)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip menu;
        private System.Windows.Forms.DataGridView Tokens;
        private System.Windows.Forms.ToolStripButton menuAbrir;
        private System.Windows.Forms.ToolStripButton menuGuardar;
        private System.Windows.Forms.ToolStripButton menuCompilar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.RichTextBox tbxCode;
        private System.Windows.Forms.Panel panel1;
    }
}

