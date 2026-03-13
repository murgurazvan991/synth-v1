namespace synth_v1
{
    partial class Synth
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
            this.trkbrOctave = new System.Windows.Forms.TrackBar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblOctave = new System.Windows.Forms.Label();
            this.cbPresets = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCreatePreset = new System.Windows.Forms.Button();
            this.oscilator3 = new synth_v1.Oscilator();
            this.oscilator2 = new synth_v1.Oscilator();
            this.oscilator1 = new synth_v1.Oscilator();
            ((System.ComponentModel.ISupportInitialize)(this.trkbrOctave)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // trkbrOctave
            // 
            this.trkbrOctave.Location = new System.Drawing.Point(6, 15);
            this.trkbrOctave.Maximum = 8;
            this.trkbrOctave.Name = "trkbrOctave";
            this.trkbrOctave.Size = new System.Drawing.Size(145, 45);
            this.trkbrOctave.TabIndex = 2;
            this.trkbrOctave.Scroll += new System.EventHandler(this.trkbrOctave_Scroll);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.groupBox1.Controls.Add(this.lblOctave);
            this.groupBox1.Controls.Add(this.trkbrOctave);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(322, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 66);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Octave control";
            // 
            // lblOctave
            // 
            this.lblOctave.AutoSize = true;
            this.lblOctave.Location = new System.Drawing.Point(157, 19);
            this.lblOctave.Name = "lblOctave";
            this.lblOctave.Size = new System.Drawing.Size(54, 13);
            this.lblOctave.TabIndex = 3;
            this.lblOctave.Text = "Octave: 4";
            // 
            // cbPresets
            // 
            this.cbPresets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(92)))));
            this.cbPresets.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.cbPresets.FormattingEnabled = true;
            this.cbPresets.Location = new System.Drawing.Point(6, 38);
            this.cbPresets.Name = "cbPresets";
            this.cbPresets.Size = new System.Drawing.Size(205, 21);
            this.cbPresets.TabIndex = 6;
            this.cbPresets.SelectedIndexChanged += new System.EventHandler(this.cbPresets_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(6, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 17);
            this.label1.TabIndex = 7;
            this.label1.Text = "Choose preset:";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.groupBox2.Controls.Add(this.txtName);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.btnCreatePreset);
            this.groupBox2.Controls.Add(this.cbPresets);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(322, 83);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(217, 173);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Presets";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(92)))));
            this.txtName.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtName.Location = new System.Drawing.Point(50, 110);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(161, 20);
            this.txtName.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.label3.Location = new System.Drawing.Point(6, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(6, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 17);
            this.label2.TabIndex = 9;
            this.label2.Text = "Add new preset:";
            // 
            // btnCreatePreset
            // 
            this.btnCreatePreset.BackColor = System.Drawing.Color.SlateGray;
            this.btnCreatePreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatePreset.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCreatePreset.Location = new System.Drawing.Point(6, 136);
            this.btnCreatePreset.Name = "btnCreatePreset";
            this.btnCreatePreset.Size = new System.Drawing.Size(205, 29);
            this.btnCreatePreset.TabIndex = 8;
            this.btnCreatePreset.Text = "Add";
            this.btnCreatePreset.UseVisualStyleBackColor = false;
            this.btnCreatePreset.Click += new System.EventHandler(this.btnCreatePreset_Click);
            // 
            // oscilator3
            // 
            this.oscilator3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.oscilator3.ForeColor = System.Drawing.Color.White;
            this.oscilator3.Location = new System.Drawing.Point(9, 242);
            this.oscilator3.Name = "oscilator3";
            this.oscilator3.Size = new System.Drawing.Size(300, 110);
            this.oscilator3.TabIndex = 5;
            this.oscilator3.TabStop = false;
            this.oscilator3.Text = "Ooscilator 3";
            this.oscilator3.WaveForm = synth_v1.WaveForm.Sine;
            // 
            // oscilator2
            // 
            this.oscilator2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.oscilator2.ForeColor = System.Drawing.Color.White;
            this.oscilator2.Location = new System.Drawing.Point(9, 126);
            this.oscilator2.Name = "oscilator2";
            this.oscilator2.Size = new System.Drawing.Size(300, 110);
            this.oscilator2.TabIndex = 4;
            this.oscilator2.TabStop = false;
            this.oscilator2.Text = "Oscilator 2";
            this.oscilator2.WaveForm = synth_v1.WaveForm.Sine;
            // 
            // oscilator1
            // 
            this.oscilator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.oscilator1.ForeColor = System.Drawing.Color.White;
            this.oscilator1.Location = new System.Drawing.Point(9, 10);
            this.oscilator1.Name = "oscilator1";
            this.oscilator1.Size = new System.Drawing.Size(300, 110);
            this.oscilator1.TabIndex = 0;
            this.oscilator1.TabStop = false;
            this.oscilator1.Text = "Oscilator 1";
            this.oscilator1.WaveForm = synth_v1.WaveForm.Sine;
            // 
            // Synth
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(51)))), ((int)(((byte)(59)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(552, 362);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.oscilator3);
            this.Controls.Add(this.oscilator2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.oscilator1);
            this.KeyPreview = true;
            this.Name = "Synth";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Synth";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Synth_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.trkbrOctave)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Oscilator oscilator1;
        private System.Windows.Forms.TrackBar trkbrOctave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblOctave;
        private Oscilator oscilator2;
        private Oscilator oscilator3;
        private System.Windows.Forms.ComboBox cbPresets;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCreatePreset;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
    }
}

