using ComputerVision.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using System.Drawing.Imaging;

namespace ComputerVision.ImageCompression
{
    public partial class ImageCompressionForm : Form
    {
        public ImageCompressionForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var result = this.openFileDialog1.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                //.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                if (FileUtil.IsImageFile(this.openFileDialog1.FileName))
                {
                    this.FilePathTextBox.Text = this.openFileDialog1.FileName;

                    //this.pictureBox1.Image = FileUtil.FilePath2Image(this.openFileDialog1.FileName);
                    
                }
            }
        }
    }
}
