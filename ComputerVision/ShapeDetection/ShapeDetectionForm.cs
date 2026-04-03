using ComputerVision.Util;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComputerVision.ShapeDetection
{
    public partial class ShapeDetectionForm : Form
    {
        public ShapeDetectionForm()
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

            if (!FileUtil.IsImageFile(filePath)) return;

            using (var img = new Mat(filePath))
            {
                var frame = ProcessImageForShapeDetection(img);

                this.pictureBox1.Image = frame.ToBitmap();
            }
        }

        public Mat ProcessImageForShapeDetection(Mat img)
        {
            using (UMat gray = new UMat())
            using (UMat cannyEdges = new UMat())
            using (Mat triangleRectangleImage = new Mat(img.Size, DepthType.Cv8U, 3)) // 用于描画矩形和三角形
            using (Mat circleImage = new Mat(img.Size, DepthType.Cv8U, 3)) // 用于描画圆形
            using (Mat lineImage = new Mat(img.Size, DepthType.Cv8U, 3)) // 用于描画线条
            {
                // 将图像转为灰度图
                CvInvoke.CvtColor(img, gray, ColorConversion.Bgr2Gray);

                // 滤除噪点
                CvInvoke.GaussianBlur(gray, gray, new Size(3, 3), 1);

                #region 圆形检测

                double cannyThreshold = 180.0;
                double circleAccumulatorThreshold = 120;
                CircleF[] circles = CvInvoke.HoughCircles(gray, HoughModes.Gradient, 2.0, 20.0, cannyThreshold, circleAccumulatorThreshold, 5);

                #endregion

                #region 基于 Canny 算法的边缘检测

                double cannyThresholdLinking = 120.0;
                CvInvoke.Canny(gray, cannyEdges, cannyThreshold, cannyThresholdLinking);
                LineSegment2D[] lines = CvInvoke.HoughLinesP(
                    cannyEdges,
                    1, // 以像素相关单位计量的距离分辨率
                    Math.PI / 45.0, // 以弧度为单位计量的角度分辨率
                    20, // 阈值
                    30, // 最小线宽
                    10); // 线间距

                #endregion

                #region 查找矩形和三角形

                List<Triangle2DF> triangleList = new List<Triangle2DF>();
                List<RotatedRect> boxList = new List<RotatedRect>(); // 矩形框为旋转矩形
                using (VectorOfVectorOfPoint contours = new VectorOfVectorOfPoint())
                {
                    CvInvoke.FindContours(cannyEdges, contours, null, RetrType.List, ChainApproxMethod.ChainApproxSimple);
                    int count = contours.Size;
                    for (int i = 0; i < count; i++)
                    {
                        using (VectorOfPoint contour = contours[i])
                        using (VectorOfPoint approxContour = new VectorOfPoint())
                        {
                            CvInvoke.ApproxPolyDP(contour, approxContour, CvInvoke.ArcLength(contour, true) * 0.05, true);
                            if (CvInvoke.ContourArea(approxContour, false) > 250) // 仅考虑面积大于 250 的轮廓
                            {
                                if (approxContour.Size == 3) // 若轮廓有 3 个顶点，则判定为三角形
                                {
                                    Point[] pts = approxContour.ToArray();
                                    triangleList.Add(new Triangle2DF(pts[0], pts[1], pts[2]));
                                }
                                else if (approxContour.Size == 4) // 若轮廓有 4 个顶点
                                {
                                    #region 判定轮廓中所有内角的角度是否均在 80~100 度范围内

                                    bool isRectangle = true;
                                    Point[] pts = approxContour.ToArray();
                                    LineSegment2D[] edges = PointCollection.PolyLine(pts, true);

                                    for (int j = 0; j < edges.Length; j++)
                                    {
                                        double angle = Math.Abs(edges[(j + 1) % edges.Length].GetExteriorAngleDegree(edges[j]));
                                        if (angle < 80 || angle > 100)
                                        {
                                            isRectangle = false;
                                            break;
                                        }
                                    }

                                    #endregion

                                    if (isRectangle) boxList.Add(CvInvoke.MinAreaRect(approxContour));
                                }
                            }
                        }
                    }
                }

                #endregion

                #region 描画矩形和三角形

                triangleRectangleImage.SetTo(new MCvScalar(0));
                foreach (Triangle2DF triangle in triangleList)
                {
                    CvInvoke.Polylines(triangleRectangleImage, Array.ConvertAll(triangle.GetVertices(), Point.Round), true, new Bgr(Color.DarkBlue).MCvScalar, 2);
                }

                foreach (RotatedRect box in boxList)
                {
                    CvInvoke.Polylines(triangleRectangleImage, Array.ConvertAll(box.GetVertices(), Point.Round), true, new Bgr(Color.DarkOrange).MCvScalar, 2);
                }

                // 在图像周围绘制浅灰色边框
                CvInvoke.Rectangle(triangleRectangleImage,
                    new Rectangle(Point.Empty,
                        new Size(triangleRectangleImage.Width - 1, triangleRectangleImage.Height - 1)),
                    new MCvScalar(120, 120, 120));

                // 绘制标注
                CvInvoke.PutText(triangleRectangleImage, "Triangles and Rectangles", new Point(20, 20), FontFace.HersheyDuplex, 0.5, new MCvScalar(120, 120, 120));

                #endregion

                #region 描画圆形

                circleImage.SetTo(new MCvScalar(0));
                foreach (CircleF circle in circles)
                    CvInvoke.Circle(circleImage, Point.Round(circle.Center), (int)circle.Radius, new Bgr(Color.Brown).MCvScalar, 2);

                // 在图像周围绘制浅灰色边框
                CvInvoke.Rectangle(circleImage, new Rectangle(Point.Empty, new Size(circleImage.Width - 1, circleImage.Height - 1)), new MCvScalar(120, 120, 120));

                // 绘制标注
                CvInvoke.PutText(circleImage, "Circles", new Point(20, 20), FontFace.HersheyDuplex, 0.5, new MCvScalar(120, 120, 120));

                #endregion

                #region 描画线条

                lineImage.SetTo(new MCvScalar(0));
                foreach (LineSegment2D line in lines)
                    CvInvoke.Line(lineImage, line.P1, line.P2, new Bgr(Color.Green).MCvScalar, 2);

                // 在图像周围绘制浅灰色边框
                CvInvoke.Rectangle(lineImage, new Rectangle(Point.Empty, new Size(lineImage.Width - 1, lineImage.Height - 1)), new MCvScalar(120, 120, 120));

                // 绘制标注
                CvInvoke.PutText(lineImage, "Lines", new Point(20, 20), FontFace.HersheyDuplex, 0.5, new MCvScalar(120, 120, 120));

                #endregion

                Mat result = new Mat();
                var row1 = new Mat();
                CvInvoke.HConcat(new Mat[] { img, triangleRectangleImage }, row1);
                var row2 = new Mat();
                CvInvoke.HConcat(new Mat[] { circleImage, lineImage }, row2);
                CvInvoke.VConcat(new Mat[] { row1, row2 }, result);

                return result;
            }
        }
    }
}
