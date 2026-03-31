namespace dierarts11._1.forms
{
    partial class behandelingen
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.overzichtBtn = new System.Windows.Forms.Button();
            this.terugbtn = new System.Windows.Forms.Button();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 37;
            this.listBox1.Location = new System.Drawing.Point(11, 8);
            this.listBox1.Margin = new System.Windows.Forms.Padding(2);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(604, 559);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // overzichtBtn
            // 
            this.overzichtBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.overzichtBtn.Location = new System.Drawing.Point(9, 571);
            this.overzichtBtn.Margin = new System.Windows.Forms.Padding(2);
            this.overzichtBtn.Name = "overzichtBtn";
            this.overzichtBtn.Size = new System.Drawing.Size(604, 127);
            this.overzichtBtn.TabIndex = 1;
            this.overzichtBtn.Text = "overzicht";
            this.overzichtBtn.UseVisualStyleBackColor = true;
            this.overzichtBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // terugbtn
            // 
            this.terugbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.terugbtn.Location = new System.Drawing.Point(618, 9);
            this.terugbtn.Margin = new System.Windows.Forms.Padding(2);
            this.terugbtn.Name = "terugbtn";
            this.terugbtn.Size = new System.Drawing.Size(175, 47);
            this.terugbtn.TabIndex = 4;
            this.terugbtn.Text = "terug";
            this.terugbtn.UseVisualStyleBackColor = true;
            this.terugbtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // listBox2
            // 
            this.listBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox2.FormattingEnabled = true;
            this.listBox2.ItemHeight = 32;
            this.listBox2.Location = new System.Drawing.Point(618, 61);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(1105, 612);
            this.listBox2.TabIndex = 5;
            // 
            // behandelingen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1726, 706);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.terugbtn);
            this.Controls.Add(this.overzichtBtn);
            this.Controls.Add(this.listBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "behandelingen";
            this.Text = "behandelingen";
            this.Load += new System.EventHandler(this.behandelingen_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button overzichtBtn;
        private System.Windows.Forms.Button terugbtn;
        private System.Windows.Forms.ListBox listBox2;
    }
}