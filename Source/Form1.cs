using System;
using System.Windows.Forms;

namespace EthernetSensor {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) {
            try {
                PapouchSensorTmeHttp sensor = new PapouchSensorTmeHttp(textBoxUrl.Text);
                float t = sensor.ReadSample();
                var txt = $"{t:N0}°C, {t:N1}°C";
                
                temperatureLabel.Text = txt;
                
                Console.WriteLine(txt);
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e) {
            try {
                var sensor = new PapouchSensorTmeTcp(textBoxHost.Text, (int)numericUpDownPort.Value);
                resultTextBox.Text = "";
                float t = sensor.ReadSample();
                var txt = $"{t:N0}°C, {t:N1}°C";
                resultTextBox.Text = txt;
                temperatureLabel.Text = txt;
                
                Console.WriteLine(txt);
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}