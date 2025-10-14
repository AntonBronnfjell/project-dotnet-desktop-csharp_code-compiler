namespace Compi2
{
    partial class formVarsPost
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
            this.Post = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Var = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.Var)).BeginInit();
            this.SuspendLayout();
            // 
            // Post
            // 
            this.Post.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.Post.ForeColor = System.Drawing.SystemColors.Window;
            this.Post.FormattingEnabled = true;
            this.Post.Location = new System.Drawing.Point(12, 33);
            this.Post.Name = "Post";
            this.Post.Size = new System.Drawing.Size(311, 186);
            this.Post.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Postfijo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tabla de Variables";
            // 
            // Var
            // 
            this.Var.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Var.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Var.Location = new System.Drawing.Point(12, 246);
            this.Var.Name = "Var";
            this.Var.Size = new System.Drawing.Size(591, 163);
            this.Var.TabIndex = 13;
            // 
            // formVarsPost
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(624, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Var);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Post);
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Name = "formVarsPost";
            this.Text = "POST";
            ((System.ComponentModel.ISupportInitialize)(this.Var)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox Post;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView Var;
    }
}