namespace Предприятие_Мозайка
{
    partial class Materials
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
            MaterialPanel = new Panel();
            vScrollBar1 = new VScrollBar();
            MaterialPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MaterialPanel
            // 
            MaterialPanel.Controls.Add(vScrollBar1);
            MaterialPanel.Location = new Point(12, 12);
            MaterialPanel.Name = "MaterialPanel";
            MaterialPanel.Size = new Size(776, 426);
            MaterialPanel.TabIndex = 0;
            // 
            // vScrollBar1
            // 
            vScrollBar1.Location = new Point(759, 0);
            vScrollBar1.Name = "vScrollBar1";
            vScrollBar1.Size = new Size(17, 429);
            vScrollBar1.TabIndex = 0;
            // 
            // Materials
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(MaterialPanel);
            Name = "Materials";
            ShowIcon = false;
            Text = "Материалы";
            MaterialPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel MaterialPanel;
        private VScrollBar vScrollBar1;
    }
}