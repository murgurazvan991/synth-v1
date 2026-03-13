using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Data.SqlClient;

namespace synth_v1
{
    public partial class Synth : Form
    {
        public string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\SynthDb.mdf;Integrated Security=True";
        private const int SAMPLE_RATE = 44100;
        private const short BITS_PER_SAMPLE = 16;
        private int octave = 4;


        public Synth()
        {
            InitializeComponent();
            trkbrOctave.Value = octave;
            PopulateComboBoxPresets();
        }

        private void PopulateComboBoxPresets()
        {
            cbPresets.Items.Clear();
            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            string query = "SELECT Name FROM Presets";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                cbPresets.Items.Add(dr["Name"].ToString());
            }

            con.Close();
            dr.Close();
            con.Dispose();
            cmd.Dispose();
            
        }

        private void Synth_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtName.Focused || cbPresets.Focused)
                return;
            IEnumerable<Oscilator> oscilators = this.Controls.OfType<Oscilator>().Where(o => o.On);
            int oscCount = oscilators.Count();
            short[] wave = new short[SAMPLE_RATE];
            byte[] binaryWave = new byte[SAMPLE_RATE * sizeof(short)];
            float frequency = 261F;
            frequency = GetFrequencyByKeyPressed(e);

            GenerateWaveForm(oscilators, oscCount, wave, frequency);
            ConvertToWAV(wave, binaryWave);

        }

        private static void ConvertToWAV(short[] wave, byte[] binaryWave)
        {
            Buffer.BlockCopy(wave, 0, binaryWave, 0, wave.Length * sizeof(short));
            MemoryStream memoryStream = new MemoryStream();
            BinaryWriter bw = new BinaryWriter(memoryStream);
            short blockAlign = BITS_PER_SAMPLE / 8;
            int subChunckTwoSize = SAMPLE_RATE * blockAlign;
            bw.Write(new[] { 'R', 'I', 'F', 'F' });
            bw.Write(36 + subChunckTwoSize);
            bw.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SAMPLE_RATE);
            bw.Write(SAMPLE_RATE * blockAlign);
            bw.Write(blockAlign);
            bw.Write(BITS_PER_SAMPLE);
            bw.Write(new[] { 'd', 'a', 't', 'a' });
            bw.Write(subChunckTwoSize);
            bw.Write(binaryWave);

            memoryStream.Position = 0;
            new SoundPlayer(memoryStream).Play();


            bw.Close();
            bw.Dispose();
            memoryStream.Close();
            memoryStream.Dispose();
        }

        private static void GenerateWaveForm(IEnumerable<Oscilator> oscilators, int oscCount, short[] wave, float frequency)
        {
            if (frequency != 0)
                foreach (Oscilator osc in oscilators)
                {
                    int samplesPerWavelength = (int)(SAMPLE_RATE / frequency);
                    short ampStep = (short)((short.MaxValue * 2) / samplesPerWavelength), tempSample;
                    Random random = new Random();
                    float volume = osc.Volume;
                    switch (osc.WaveForm)
                    {
                        case WaveForm.Sine:
                            for (int i = 0; i < SAMPLE_RATE; ++i)
                                wave[i] += Convert.ToInt16((short.MaxValue * Math.
                                    Sin(((Math.PI * 2 * frequency) / SAMPLE_RATE) * i)) / oscCount * volume);
                            break;
                        case WaveForm.Square:
                            for (int i = 0; i < SAMPLE_RATE; ++i)
                                wave[i] += Convert.ToInt16((short.MaxValue * Math.Sign(Math.
                                    Sin(((Math.PI * 2 * frequency) / SAMPLE_RATE) * i))) / oscCount * volume);
                            break;
                        case WaveForm.Saw:
                            for (int i = 0; i < SAMPLE_RATE; ++i)
                            {
                                tempSample = -short.MaxValue;
                                for (int j = 0; j < samplesPerWavelength && i < SAMPLE_RATE; ++j)
                                {
                                    tempSample += ampStep;
                                    wave[i++] += Convert.ToInt16(tempSample / oscCount * volume);
                                }
                                i--;
                            }
                            break;
                        case WaveForm.Triangle:
                            tempSample = -short.MaxValue;
                            for (int i = 0; i < SAMPLE_RATE; ++i)
                            {
                                if (Math.Abs(tempSample + ampStep) > short.MaxValue)
                                {
                                    ampStep = (short)-ampStep;
                                }
                                tempSample += ampStep;
                                wave[i] += Convert.ToInt16(tempSample / oscCount * volume);
                            }
                            break;
                        case WaveForm.Noise:
                            for (int i = 0; i < SAMPLE_RATE; ++i)
                                wave[i] += Convert.ToInt16(random.Next(-short.MaxValue, short.MaxValue) / oscCount * volume);
                            break;
                    }
                }
        }

        private float GetFrequencyByKeyPressed(KeyEventArgs e)
        {
            float frequency;
            switch (e.KeyCode)
            {
                case Keys.Z:
                    frequency = 16.35160f * (float)Math.Pow(2, octave);
                    break;
                case Keys.S:
                    frequency = 17.32391f * (float)Math.Pow(2, octave);
                    break;
                case Keys.X:
                    frequency = 18.35405f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D:
                    frequency = 19.44544f * (float)Math.Pow(2, octave);
                    break;
                case Keys.C:
                    frequency = 20.60172f * (float)Math.Pow(2, octave);
                    break;
                case Keys.V:
                    frequency = 21.82676f * (float)Math.Pow(2, octave);
                    break;
                case Keys.G:
                    frequency = 23.12465f * (float)Math.Pow(2, octave);
                    break;
                case Keys.B:
                    frequency = 24.49971f * (float)Math.Pow(2, octave);
                    break;
                case Keys.H:
                    frequency = 25.95654f * (float)Math.Pow(2, octave);
                    break;
                case Keys.N:
                    frequency = 27.50000f * (float)Math.Pow(2, octave);
                    break;
                case Keys.J:
                    frequency = 29.13524f * (float)Math.Pow(2, octave);
                    break;
                case Keys.M:
                    frequency = 30.86771f * (float)Math.Pow(2, octave);
                    break;
                case Keys.Oemcomma:
                    frequency = 32.70320f * (float)Math.Pow(2, octave);
                    break;

                case Keys.Q:
                    frequency = 32.70320f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D2:
                    frequency = 34.64783f * (float)Math.Pow(2, octave);
                    break;
                case Keys.W:
                    frequency = 36.70810f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D3:
                    frequency = 38.89087f * (float)Math.Pow(2, octave);
                    break;
                case Keys.E:
                    frequency = 41.20344f * (float)Math.Pow(2, octave);
                    break;
                case Keys.R:
                    frequency = 43.65353f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D5:
                    frequency = 46.24930f * (float)Math.Pow(2, octave);
                    break;
                case Keys.T:
                    frequency = 48.99943f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D6:
                    frequency = 51.91309f * (float)Math.Pow(2, octave);
                    break;
                case Keys.Y:
                    frequency = 55f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D7:
                    frequency = 58.27047f * (float)Math.Pow(2, octave);
                    break;
                case Keys.U:
                    frequency = 61.73541f * (float)Math.Pow(2, octave);
                    break;
                case Keys.I:
                    frequency = 65.40639f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D9:
                    frequency = 69.29566f * (float)Math.Pow(2, octave);
                    break;
                case Keys.O:
                    frequency = 73.41619f * (float)Math.Pow(2, octave);
                    break;
                case Keys.D0:
                    frequency = 77.78175f * (float)Math.Pow(2, octave);
                    break;
                case Keys.P:
                    frequency = 82.40689f * (float)Math.Pow(2, octave);
                    break;
                default:
                    frequency = 0;
                    break;
            }
            
            return frequency;
        }

        private void trkbrOctave_Scroll(object sender, EventArgs e)
        {
            octave = trkbrOctave.Value;
            lblOctave.Text = "Octave: " + octave;
        }

        private void cbPresets_SelectedIndexChanged(object sender, EventArgs e)
        {
            string name = cbPresets.SelectedItem.ToString();

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            string query = "SELECT Osc1_Enabled, Osc1_Shape, Osc1_Volume, " +
                "Osc2_Enabled, Osc2_Shape, Osc2_Volume, " +
                "Osc3_Enabled, Osc3_Shape, Osc3_Volume " +
                "FROM Presets WHERE Name = @name";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", name);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ((CheckBox)oscilator1.Controls["chkBxOscilatorOn"]).Checked = Convert.ToBoolean(dr["Osc1_Enabled"]);
                oscilator1.WaveForm = (WaveForm)Enum.Parse(typeof(WaveForm), dr["Osc1_Shape"].ToString());
                ((TrackBar)oscilator1.Controls["trkBarVolume"]).Value = Convert.ToInt32(dr["Osc1_Volume"].ToString());
                string form1 = oscilator1.WaveForm.ToString();
                oscilator1.SelectButton(oscilator1.Controls[form1] as Button);

                ((CheckBox)oscilator2.Controls["chkBxOscilatorOn"]).Checked = Convert.ToBoolean(dr["Osc2_Enabled"]);
                oscilator2.WaveForm = (WaveForm)Enum.Parse(typeof(WaveForm), dr["Osc2_Shape"].ToString());
                ((TrackBar)oscilator2.Controls["trkBarVolume"]).Value = Convert.ToInt32(dr["Osc2_Volume"].ToString());
                string form2 = oscilator2.WaveForm.ToString();
                oscilator2.SelectButton(oscilator2.Controls[form2] as Button);

                ((CheckBox)oscilator3.Controls["chkBxOscilatorOn"]).Checked = Convert.ToBoolean(dr["Osc3_Enabled"]);
                oscilator3.WaveForm = (WaveForm)Enum.Parse(typeof(WaveForm), dr["Osc3_Shape"].ToString());
                ((TrackBar)oscilator3.Controls["trkBarVolume"]).Value = Convert.ToInt32(dr["Osc3_Volume"].ToString());
                string form3 = oscilator3.WaveForm.ToString();
                oscilator3.SelectButton(oscilator3.Controls[form3] as Button);
            }

            con.Close();
            dr.Close();
            con.Dispose();
            cmd.Dispose();
        }

        private void btnCreatePreset_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            bool oscEnabled1 = ((CheckBox)oscilator1.Controls["chkBxOscilatorOn"]).Checked;
            bool oscEnabled2 = ((CheckBox)oscilator2.Controls["chkBxOscilatorOn"]).Checked;
            bool oscEnabled3 = ((CheckBox)oscilator3.Controls["chkBxOscilatorOn"]).Checked;
            string oscShape1 = oscilator1.WaveForm.ToString();
            string oscShape2 = oscilator2.WaveForm.ToString();
            string oscShape3 = oscilator3.WaveForm.ToString();
            int oscVolume1 = ((TrackBar)oscilator1.Controls["trkBarVolume"]).Value;
            int oscVolume2 = ((TrackBar)oscilator2.Controls["trkBarVolume"]).Value;
            int oscVolume3 = ((TrackBar)oscilator3.Controls["trkBarVolume"]).Value;

            SqlConnection con = new SqlConnection(connStr);
            con.Open();
            string query = "INSERT INTO Presets (Name, Osc1_Enabled, Osc1_Shape, Osc1_Volume, Osc2_Enabled, Osc2_Shape, Osc2_Volume, Osc3_Enabled, Osc3_Shape, Osc3_Volume) " +
                "VALUES (@name, @oscEnabled1, @oscShape1, @oscVolume1, @oscEnabled2, @oscShape2, @oscVolume2, @oscEnabled3, @oscShape3, @oscVolume3)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@oscEnabled1", oscEnabled1);
            cmd.Parameters.AddWithValue("@oscShape1", oscShape1);
            cmd.Parameters.AddWithValue("@oscVolume1", oscVolume1);
            cmd.Parameters.AddWithValue("@oscEnabled2", oscEnabled2);
            cmd.Parameters.AddWithValue("@oscShape2", oscShape2);
            cmd.Parameters.AddWithValue("@oscVolume2", oscVolume2);
            cmd.Parameters.AddWithValue("@oscEnabled3", oscEnabled3);
            cmd.Parameters.AddWithValue("@oscShape3", oscShape3);
            cmd.Parameters.AddWithValue("@oscVolume3", oscVolume3);

            cmd.ExecuteNonQuery();

            con.Close();
            con.Dispose();
            cmd.Dispose();

            PopulateComboBoxPresets();
        }

    }

    public enum WaveForm
    {
        Sine, Square, Saw, Triangle, Noise
    }
}
