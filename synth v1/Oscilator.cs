using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Security.Cryptography;

namespace synth_v1
{
    public class Oscilator : GroupBox
    {
        public Color activeBtnColor = Color.SteelBlue;
        public Color backColor = Color.SlateGray;
        public string mainFont = "Microsoft Sans Serif";

        public Oscilator()
        {
            this.Controls.Add(new Button()
            {
                Name = "Sine",
                Location = new Point(10, 15),
                Text = "Sine",
                BackColor = activeBtnColor,
            });
            this.Controls.Add(new Button()
            {
                Name = "Square",
                Location = new Point(85, 15),
                Text = "Square",
                BackColor = backColor,
            });
            this.Controls.Add(new Button()
            {
                Name = "Saw",
                Location = new Point(160, 15),
                Text = "Saw",
                BackColor = backColor,
            });
            this.Controls.Add(new Button()
            {
                Name = "Triangle",
                Location = new Point(10, 60),
                Text = "Triangle",
                BackColor = backColor,
            });
            this.Controls.Add(new Button()
            {
                Name = "Noise",
                Location = new Point(85, 60),
                Text = "Noise",
                BackColor = backColor,
            });
            
            foreach (Control control in this.Controls)
            {
                control.Size = new Size(70, 40);
                control.Font = new Font(mainFont, 10f);
                control.Click += WaveButton_Click;
            }

            this.Controls.Add(new CheckBox()
            {
                Name = "chkBxOscilatorOn",
                Location = new Point(240, 10),
                Size = new Size(50, 40),
                Text = "ON",
                Checked = true,
                Font = new Font(mainFont, 10f),
            });

            this.Controls.Add(new TrackBar()
            {
                Name = "trkBarVolume",
                Location = new Point(160, 60),
                Maximum  = 10,
                Value = 10,
                Size = new Size(130, 15),
            });
        }

        public WaveForm WaveForm { get; set; }
        public bool On => ((CheckBox)this.Controls["chkBxOscilatorOn"]).Checked;

        public float Volume => (((TrackBar)this.Controls["trkBarVolume"]).Value / 10f);

        private void WaveButton_Click (object sender, EventArgs e)
        {
            Button button = (Button)sender;
            SelectButton(button);
        }

        public void SelectButton(Button button)
        {
            this.WaveForm = (WaveForm)Enum.Parse(typeof(WaveForm), button.Name);
            foreach (Button btn in this.Controls.OfType<Button>())
            {
                btn.BackColor = backColor;
            }
            button.BackColor = activeBtnColor;
        }
    }
}
