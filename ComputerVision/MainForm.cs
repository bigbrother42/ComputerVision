using ComputerVision.FeatureDetection;
using ComputerVision.ImageCompression;
using ComputerVision.ShapeDetection;

namespace ComputerVision
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new ShapeDetectionForm();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var form = new FeatureDetectionForm();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var form = new ImageCompressionForm();
            form.ShowDialog();
        }
    }
}
