using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace RestaurantDemo.Classes
{
    internal class ImageHelper
    {
        public static void SetControlImage(PictureBox picture, string imageName)
        {
            if (picture == null) return;

            Image fallbackImage = Properties.Resources.picture;

            if (string.IsNullOrEmpty(imageName))
            {
                picture.Image = fallbackImage;
                return;
            }
            imageName = imageName.Trim();
            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
            string fullPath = Path.Combine(imagesFolder, imageName);

            if (File.Exists(fullPath))
            {
                try
                {
                    using (var original = Image.FromFile(fullPath))
                    {
                        picture.Image = new Bitmap(original);
                    }
                    return;
                }
                catch { }
            }
            picture.Image = fallbackImage;
        }
    }
}
