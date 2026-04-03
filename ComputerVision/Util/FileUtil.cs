using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ComputerVision.Util
{
    public class FileUtil
    {
        private static readonly HashSet<string> ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".jfif", ".pjpeg", ".pjp",
            ".png", ".gif", ".bmp", ".tiff", ".tif",
            ".webp", ".ico", ".svg", ".heic", ".heif",
            ".raw", ".cr2", ".nef", ".arw", ".dng",
        };

        public static bool IsImageFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return false;

            if (!File.Exists(filePath)) return false;

            var extension = Path.GetExtension(filePath);
            return ImageExtensions.Contains(extension);
        }

        public static Image FilePath2Image(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return null;

            return Image.FromFile(filePath);
        }

    }
}
