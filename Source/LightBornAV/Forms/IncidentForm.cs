using System;
using System.Media;
using System.Windows.Forms;


namespace LightBorn.Forms
{
    public partial class IncidentForm : MetroFramework.Forms.MetroForm
    {
        private static readonly SoundPlayer alertPlayer = new SoundPlayer(Properties.Resources.alert);

        public IncidentForm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
        }


        public static DialogResult AlertIncident(string title, string content, bool buttons = true)
        {
            DialogResult result = DialogResult.None;
            IncidentForm f = new IncidentForm();

            f.metroLabelIncidentText.Text = content;
            f.Text = "LightBorn :: " + title;

            if (buttons)
            {
                f.metroButtonIncidentBlock.Click += (sender, e) =>
                {
                    result = DialogResult.Abort;
                    f.Close();
                };

                f.metroButtonIncidentIgnore.Click += (sender, e) =>
                {
                    result = DialogResult.Ignore;
                    f.Close();
                };
            }
            else
            {
                f.metroPanelButtons.Visible = false;
            }


            alertPlayer.Play();
            f.ShowDialog();

            return result;
        }
    }
}
