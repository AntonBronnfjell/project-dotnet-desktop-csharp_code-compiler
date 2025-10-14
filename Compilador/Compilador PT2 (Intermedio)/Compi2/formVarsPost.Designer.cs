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
            this.Variable = new System.Windows.Forms.DataGridView();
            this.Intermedio = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Variable)).BeginInit();
            this.SuspendLayout();
            // 
            // Post
            // 
            this.Post.BackColor = System.Drawing.SystemColors.MenuText;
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
            this.label4.Location = new System.Drawing.Point(9, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Postfijo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tabla de Variables";
            this.label3.Visible = false;
            // 
            // Variable
            // 
            this.Variable.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Variable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Variable.Location = new System.Drawing.Point(12, 246);
            this.Variable.Name = "Variable";
            this.Variable.Size = new System.Drawing.Size(640, 163);
            this.Variable.TabIndex = 13;
            this.Variable.Visible = false;
            // 
            // Intermedio
            // 
            this.Intermedio.BackColor = System.Drawing.SystemColors.MenuText;
            this.Intermedio.ForeColor = System.Drawing.SystemColors.Window;
            this.Intermedio.FormattingEnabled = true;
            this.Intermedio.Location = new System.Drawing.Point(341, 33);
            this.Intermedio.Name = "Intermedio";
            this.Intermedio.Size = new System.Drawing.Size(311, 186);
            this.Intermedio.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(338, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 16;
            this.label1.Text = "Inter";
            // 
            // formVarsPost
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(664, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Intermedio);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Variable);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Post);
            this.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Name = "formVarsPost";
            this.Text = "POST E INTER";
            ((System.ComponentModel.ISupportInitialize)(this.Variable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox Post;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView Variable;
        private System.Windows.Forms.ListBox Intermedio;
        private System.Windows.Forms.Label label1;
    }
}