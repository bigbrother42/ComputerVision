using ComputerVision.Util;
using Emgu.CV;
using Emgu.CV.Cuda;
using Emgu.CV.CvEnum;
using Emgu.CV.Features2D;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerVision.FeatureDetection
{
    public partial class FeatureDetectionForm : Form
    {
        public FeatureDetectionForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var result = this.openFileDialog1.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                this.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                if (FileUtil.IsImageFile(this.openFileDialog1.FileName))
                {
                    this.FilePathTextBox.Text = this.openFileDialog1.FileName;

                    this.pictureBox1.Image = FileUtil.FilePath2Image(this.openFileDialog1.FileName);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var filePath = this.FilePathTextBox.Text;
            var filePath2 = this.FilePathTextBox2.Text;

            if (!FileUtil.IsImageFile(filePath) && !FileUtil.IsImageFile(filePath2)) return;

            using (var img = new Mat(filePath))
            using (var img2 = new Mat(filePath2))
            {
                var res = Draw(img, img2, out long matchTime);
                this.pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                this.pictureBox3.Image = res.ToBitmap();
            }
        }

        public void FindMatch(Mat modelImage, Mat observedImage, out long matchTime, out VectorOfKeyPoint modelKeyPoints, out VectorOfKeyPoint observedKeyPoints, VectorOfVectorOfDMatch matches, out Mat mask, out Mat homography)
        {
            int k = 2;
            double uniquenessThreshold = 0.8;
            int hessianThresh = 300;

            Stopwatch watch;
            homography = null;

            modelKeyPoints = new VectorOfKeyPoint();
            observedKeyPoints = new VectorOfKeyPoint();

            using (UMat uModelImage = new UMat())
            using (UMat uObservedImage = new UMat())
            {
                modelImage.CopyTo(uModelImage);
                observedImage.CopyTo(uObservedImage);

                //var surfCPU = new SURF(hessianThresh);
                //var surfCPU = new ORB(hessianThresh);
                var surfCPU = new SIFT(hessianThresh);
                // 从目标物体图像中提取特征
                UMat modelDescriptors = new UMat();
                surfCPU.DetectAndCompute(uModelImage, null, modelKeyPoints, modelDescriptors, false);

                watch = Stopwatch.StartNew();

                // 从观测图像中提取特征
                UMat observedDescriptors = new UMat();
                surfCPU.DetectAndCompute(uObservedImage, null, observedKeyPoints, observedDescriptors, false);
                BFMatcher matcher = new BFMatcher(DistanceType.L2);
                matcher.Add(modelDescriptors);

                matcher.KnnMatch(observedDescriptors, matches, k, null);
                mask = new Mat(matches.Size, 1, DepthType.Cv8U, 1);
                mask.SetTo(new MCvScalar(255));
                Features2DToolbox.VoteForUniqueness(matches, uniquenessThreshold, mask);

                int nonZeroCount = CvInvoke.CountNonZero(mask);
                if (nonZeroCount >= 4)
                {
                    nonZeroCount = Features2DToolbox.VoteForSizeAndOrientation(modelKeyPoints, observedKeyPoints,
                       matches, mask, 1.5, 20);
                    if (nonZeroCount >= 4)
                        homography = Features2DToolbox.GetHomographyMatrixFromMatchedFeatures(modelKeyPoints,
                           observedKeyPoints, matches, mask, 2);
                }

                watch.Stop();
            }
            matchTime = watch.ElapsedMilliseconds;
        }

        /// <summary>
        /// 绘制模板图像与观测图像，以及匹配到的特征点与单应性投影结果。
        /// </summary>
        /// <param name="modelImage">模板图像</param>
        /// <param name="observedImage">观测图像</param>
        /// <param name="matchTime">输出计算单应性矩阵的总耗时。</param>
        /// <returns>The model image and observed image, the matched features and homography projection.</returns>
        public Mat Draw(Mat modelImage, Mat observedImage, out long matchTime)
        {
            Mat homography;
            VectorOfKeyPoint modelKeyPoints;
            VectorOfKeyPoint observedKeyPoints;
            using (VectorOfVectorOfDMatch matches = new VectorOfVectorOfDMatch())
            {
                Mat mask;
                FindMatch(modelImage, observedImage, out matchTime, out modelKeyPoints, out observedKeyPoints, matches,
                   out mask, out homography);

                // 绘制匹配的关键点
                Mat result = new Mat();
                Features2DToolbox.DrawMatches(modelImage, modelKeyPoints, observedImage, observedKeyPoints,
                   matches, result, new MCvScalar(255, 255, 255), new MCvScalar(255, 255, 255), mask);

                #region draw the projected region on the image

                if (homography != null)
                {
                    // 沿投影后的模板绘制矩形框
                    Rectangle rect = new Rectangle(Point.Empty, modelImage.Size);
                    PointF[] pts = new PointF[]
                    {
                         new PointF(rect.Left, rect.Bottom),
                         new PointF(rect.Right, rect.Bottom),
                         new PointF(rect.Right, rect.Top),
                         new PointF(rect.Left, rect.Top)
                    };
                    pts = CvInvoke.PerspectiveTransform(pts, homography);

                    Point[] points = Array.ConvertAll<PointF, Point>(pts, Point.Round);
                    using (VectorOfPoint vp = new VectorOfPoint(points))
                    {
                        CvInvoke.Polylines(result, vp, true, new MCvScalar(255, 0, 0, 255), 5);
                    }

                }

                #endregion

                return result;

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var result = this.openFileDialog2.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                this.pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                if (FileUtil.IsImageFile(this.openFileDialog2.FileName))
                {
                    this.FilePathTextBox2.Text = this.openFileDialog2.FileName;

                    this.pictureBox2.Image = FileUtil.FilePath2Image(this.openFileDialog2.FileName);
                }
            }
        }
    }
}
