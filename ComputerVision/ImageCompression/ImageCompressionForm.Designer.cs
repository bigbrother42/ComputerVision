namespace ComputerVision.ImageCompression
{
    partial class ImageCompressionForm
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
            button1 = new Button();
            label1 = new Label();
            FilePathTextBox = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(434, 12);
            button1.Name = "button1";
            button1.Size = new Size(27, 23);
            button1.TabIndex = 5;
            button1.Text = "...";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 15);
            label1.Name = "label1";
            label1.Size = new Size(34, 17);
            label1.TabIndex = 4;
            label1.Text = "File: ";
            // 
            // FilePathTextBox
            // 
            FilePathTextBox.Location = new Point(57, 12);
            FilePathTextBox.Name = "FilePathTextBox";
            FilePathTextBox.Size = new Size(371, 23);
            FilePathTextBox.TabIndex = 3;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // button2
            // 
            button2.Location = new Point(476, 9);
            button2.Name = "button2";
            button2.Size = new Size(111, 28);
            button2.TabIndex = 6;
            button2.Text = "CompressImage";
            button2.UseVisualStyleBackColor = true;
            // 
            // ImageCompressionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(FilePathTextBox);
            Name = "ImageCompressionForm";
            Text = "ImageCompressionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox FilePathTextBox;
        private OpenFileDialog openFileDialog1;
        private Button button2;
    }
}