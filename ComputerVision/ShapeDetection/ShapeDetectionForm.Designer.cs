namespace ComputerVision.ShapeDetection
{
    partial class ShapeDetectionForm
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
            FilePathTextBox = new TextBox();
            label1 = new Label();
            button1 = new Button();
            openFileDialog1 = new OpenFileDialog();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // FilePathTextBox
            // 
            FilePathTextBox.Location = new Point(62, 12);
            FilePathTextBox.Name = "FilePathTextBox";
            FilePathTextBox.Size = new Size(371, 23);
            FilePathTextBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 15);
            label1.Name = "label1";
            label1.Size = new Size(34, 17);
            label1.TabIndex = 1;
            label1.Text = "File: ";
            // 
            // button1
            // 
            button1.Location = new Point(439, 12);
            button1.Name = "button1";
            button1.Size = new Size(27, 23);
            button1.TabIndex = 2;
            button1.Text = "...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(33, 59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(712, 398);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // button2
            // 
            button2.Location = new Point(22, 484);
            button2.Name = "button2";
            button2.Size = new Size(111, 28);
            button2.TabIndex = 4;
            button2.Text = "ProcessImage";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ShapeDetectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 524);
            Controls.Add(button2);
            Controls.Add(pictureBox1);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(FilePathTextBox);
            Name = "ShapeDetectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ShapeDetectionForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox FilePathTextBox;
        private Label label1;
        private Button button1;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
        private Button button2;
    }
}