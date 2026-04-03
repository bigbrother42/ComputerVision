namespace ComputerVision.FeatureDetection
{
    partial class FeatureDetectionForm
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
            button2 = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            label1 = new Label();
            FilePathTextBox = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            pictureBox2 = new PictureBox();
            FilePathTextBox2 = new TextBox();
            button3 = new Button();
            openFileDialog2 = new OpenFileDialog();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(18, 719);
            button2.Name = "button2";
            button2.Size = new Size(111, 28);
            button2.TabIndex = 9;
            button2.Text = "ProcessImage";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(58, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(276, 195);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(320, 14);
            button1.Name = "button1";
            button1.Size = new Size(27, 23);
            button1.TabIndex = 7;
            button1.Text = "...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 17);
            label1.Name = "label1";
            label1.Size = new Size(34, 17);
            label1.TabIndex = 6;
            label1.Text = "File: ";
            // 
            // FilePathTextBox
            // 
            FilePathTextBox.Location = new Point(58, 14);
            FilePathTextBox.Name = "FilePathTextBox";
            FilePathTextBox.Size = new Size(247, 23);
            FilePathTextBox.TabIndex = 5;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(709, 54);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(272, 195);
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // FilePathTextBox2
            // 
            FilePathTextBox2.Location = new Point(709, 14);
            FilePathTextBox2.Name = "FilePathTextBox2";
            FilePathTextBox2.Size = new Size(247, 23);
            FilePathTextBox2.TabIndex = 11;
            // 
            // button3
            // 
            button3.Location = new Point(972, 14);
            button3.Name = "button3";
            button3.Size = new Size(27, 23);
            button3.TabIndex = 12;
            button3.Text = "...";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog1";
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(29, 262);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(1037, 451);
            pictureBox3.TabIndex = 13;
            pictureBox3.TabStop = false;
            // 
            // FeatureDetectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 759);
            Controls.Add(pictureBox3);
            Controls.Add(button3);
            Controls.Add(FilePathTextBox2);
            Controls.Add(pictureBox2);
            Controls.Add(button2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(FilePathTextBox);
            Name = "FeatureDetectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FeatureDetectionForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private PictureBox pictureBox1;
        private Button button1;
        private Label label1;
        private TextBox FilePathTextBox;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox2;
        private TextBox FilePathTextBox2;
        private Button button3;
        private OpenFileDialog openFileDialog2;
        private PictureBox pictureBox3;
    }
}