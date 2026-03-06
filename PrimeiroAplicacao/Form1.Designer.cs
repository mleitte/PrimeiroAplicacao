namespace PrimeiroAplicacao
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
            label1 = new Label();
            textBoxName = new TextBox();
            buttonShowName = new Button();
            textBoxFile = new TextBox();
            buttonloadfile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 0;
            label1.Text = "Digite Seu Nome: ";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(120, 6);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(185, 23);
            textBoxName.TabIndex = 1;
            // 
            // buttonShowName
            // 
            buttonShowName.Location = new Point(311, 6);
            buttonShowName.Name = "buttonShowName";
            buttonShowName.Size = new Size(75, 23);
            buttonShowName.TabIndex = 2;
            buttonShowName.Text = "OK ";
            buttonShowName.UseVisualStyleBackColor = true;
            buttonShowName.Click += buttonShowName_Click;
            // 
            // textBoxFile
            // 
            textBoxFile.Location = new Point(120, 35);
            textBoxFile.Multiline = true;
            textBoxFile.Name = "textBoxFile";
            textBoxFile.Size = new Size(185, 179);
            textBoxFile.TabIndex = 3;
            // 
            // buttonloadfile
            // 
            buttonloadfile.Location = new Point(311, 35);
            buttonloadfile.Name = "buttonloadfile";
            buttonloadfile.Size = new Size(75, 23);
            buttonloadfile.TabIndex = 4;
            buttonloadfile.Text = "Carregar";
            buttonloadfile.UseVisualStyleBackColor = true;
            buttonloadfile.Click += buttonloadfile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 486);
            Controls.Add(buttonloadfile);
            Controls.Add(textBoxFile);
            Controls.Add(buttonShowName);
            Controls.Add(textBoxName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxName;
        private Button buttonShowName;
        private TextBox textBoxFile;
        private Button buttonloadfile;
    }
}
