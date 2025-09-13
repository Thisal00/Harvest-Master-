using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Windows.Forms;

namespace Harvest_Master
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            QuestPDF.Settings.License = LicenseType.Community;
            try
            {
                string pngPath = Properties.Settings.Default.Logo1Path;
                string icoPath = Path.Combine(Application.StartupPath, "icon.ico");
                SavePngAsIco(pngPath, icoPath);
                Properties.Settings.Default.IconPath = icoPath;
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred.\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Application.Run(new AdminLogin());
        }
        public static void SavePngAsIco(string pngPath, string icoPath, int size = 32)
        {
            using (Bitmap bmp = new Bitmap(pngPath))
            {
                int max = Math.Max(bmp.Width, bmp.Height);
                Bitmap squareBmp = new Bitmap(max, max, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                using (Graphics g = Graphics.FromImage(squareBmp))
                {
                    g.Clear(System.Drawing.Color.Transparent);
                    int x = (max - bmp.Width) / 2;
                    int y = (max - bmp.Height) / 2;
                    g.DrawImage(bmp, x, y, bmp.Width, bmp.Height);
                }

                Bitmap iconBmp = new Bitmap(squareBmp, new System.Drawing.Size(size, size));

                using (FileStream fs = new FileStream(icoPath, FileMode.Create))
                {
                    BinaryWriter bw = new BinaryWriter(fs);

                    bw.Write((short)0);     
                    bw.Write((short)1);     
                    bw.Write((short)1);  

                    bw.Write((byte)iconBmp.Width);  
                    bw.Write((byte)iconBmp.Height); 
                    bw.Write((byte)0);              
                    bw.Write((byte)0);              
                    bw.Write((short)0);             
                    bw.Write((short)32);            

                    using (MemoryStream ms = new MemoryStream())
                    {
                        iconBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] pngBytes = ms.ToArray();
                        bw.Write(pngBytes.Length); 
                        bw.Write(6 + 16);          
                        bw.Write(pngBytes);        
                    }
                }
            }
        }
    }
    public static class FormHelper
    {
        public static void DisableCloseAndMaximize(Form form)
        {
            form.MaximizeBox = false;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.FormClosing += (sender, e) =>
            {
                e.Cancel = true; 
                form.Hide();     
            };
        }
    }
}
