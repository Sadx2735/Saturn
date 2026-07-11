using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace BlackHole {
    public partial class MainWindow : Window {
        public nint pbase;
        public int stride;
        public WriteableBitmap bitmap;
        public Random random;
        
        public double scale = 0.3;
        public double step = 0.1;

        public double angle = 0;
        public double angstep = 10;

        public MainWindow() {
            InitializeComponent();

            bitmap = new WriteableBitmap(800, 600, 96, 96, PixelFormats.Gray8, null);
            stride = bitmap.BackBufferStride;
            pbase = bitmap.BackBuffer;

            random = new Random();
            img.Source = bitmap;

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);

            timer.Tick += (sender, e) => { 
                ClearScreen();
                DrawScene(scale,angle);
                scale += step; angle += angstep;
                if(scale<0||scale>1.5){step*=-1;}
                if(angle<0||angle>180){angstep*=-1;}
            };
            
            timer.Start();
        }

        void ClearScreen() {
            try {
                bitmap.Lock();
                for (int x = 0; x < bitmap.PixelWidth; x++) {
                    for (int y = 0; y < bitmap.PixelHeight; y++) {
                        SetPixel(x, y, 0);
                    }
                }
                bitmap.AddDirtyRect(new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
            }

            finally {
                bitmap.Unlock();
            }
        }
        void DrawScene(double scale, double dg) {
            for (double inc = 0; inc < 70*scale; inc+=0.25) {
                byte color = RadialColor(0, 100, (int)inc);
                DrawEllipse(bitmap.PixelWidth / 2, bitmap.PixelHeight / 2, (int)(100*scale+inc),(int)(40*scale),color,dg,0,360,scale);
            }

            for (double rnow = 0*scale;rnow<80*scale;rnow+=0.25) {
                DrawCircle(bitmap.Width/2, bitmap.PixelHeight/2,rnow,255, scale);
            }

            for (double inc = 0; inc<70 * scale; inc += 0.25){
                byte color = RadialColor(0, 100, (int)inc);
                DrawEllipse(bitmap.PixelWidth / 2, bitmap.PixelHeight / 2, (int)(100*scale+inc),(int)(40*scale),color,dg,0,180,scale);
            }
        }

        void DrawCircle(double cx, double cy, double r, byte color,double scale) {
            try {
                bitmap.Lock();
                for(double degree=0;degree<=360;degree+=0.25) {
                    double rad = (degree * Math.PI) / 180;
                    int xp = (int)Math.Round(cx+(r*Math.Cos(rad)*scale),0);
                    int yp = (int)Math.Round(cy-(r*Math.Sin(rad)*scale),0);
                    SetPixel(xp, yp, color);
                }
                bitmap.AddDirtyRect(new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
            }

            finally {
                bitmap.Unlock();
            }
        }

        void DrawEllipse(int cx,int cy,int a,int b,byte color,double degree,double ds,double de,double scale)
        {
            try {
                bitmap.Lock();
                double ori = (degree * Math.PI) / 180;
                for (double deg = ds; deg < de; deg++) {
                    double rad = deg * Math.PI / 180;
                    int xp = (int)(cx + a * Math.Cos(rad)*scale);
                    int yp = (int)(cy - b * Math.Sin(rad)*scale);
                    //[x' y']=[cos -sin,sin cos]*[x y]
                    int xpr = (int)((xp-cx)*Math.Cos(ori)-(yp-cy)*Math.Sin(ori))+cx+random.Next(0,5);
                    int ypr = (int)((xp-cx)*Math.Sin(ori)+(yp-cy)*Math.Cos(ori))+cy+random.Next(0, 5);
                    SetPixel(xpr, ypr, color);
                }
                bitmap.AddDirtyRect(new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
            }

            finally {
                bitmap.Unlock();
            }
        }

        byte RadialColor(int start,int end,int current) {
            double range = end - start;
            if (range == 0) return 0;
            double prange = (current - start) / range;
            return (byte)(255*prange);
        }

        void SetPixel(int xp, int yp, byte color) {
            if (xp >= 0 && xp < bitmap.PixelWidth && yp >= 0 && yp < bitmap.PixelHeight) {
                unsafe {
                    var ptr = (byte*)pbase + (yp * stride) + xp;
                    *ptr = color;
                }
            }
        }
    }
}