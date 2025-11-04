using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Emgu.CV.CvEnum;

namespace procImagen
{

    internal class ArchivoVideo
    {
        public Bitmap Bitmap;
        public VideoCapture video = null;
        public Image<Bgr, Byte> frame;
        public double duracion;
        public double cantFrame;

        public bool isVideoLoad = false, isPlay = false;
        public int filterName { get; set; }

        PictureBox imgOriginal;
        PictureBox imgFinal;

        public ArchivoVideo(string file, PictureBox picOriginal, PictureBox picFinal)
        {
            video = new VideoCapture(file);
            video.QueryFrame(); // Ayuda a obtener los frames.

            Mat m = new Mat();
            video.Read(m);

            // Convierte el Mat en un Image<Bgr, byte>
            frame = m.ToImage<Bgr, byte>();
            frame = frame.Resize(picOriginal.Width, picOriginal.Height, Inter.Cubic); // Redimensiona al tamaño del PictureBox.

            // Asigna la imagen al PictureBox
            picOriginal.Image = frame.ToBitmap();

            // Obtén la duración y el número de frames
            duracion = video.Get(CapProp.FrameCount);
            cantFrame = video.Get(CapProp.PosFrames);

            imgOriginal = picOriginal;
            imgFinal = picFinal;
        }
        public ArchivoVideo()
        {

        }

        private void aplicaFiltro()
        {
            switch (filterName)
            {

                case 0:
                    {
                        ApplySobelFilter();
                    }
                    break;

                case 1: 
                    {
                        ApplyInvertFilter();
                    }
                    break;

                case 2: 
                    {
                        ApplyGradientMapFilter();
                    }
                    break;

                case 3: // Filtro 
                    {
                        ApplyPosterizationFilter(8);
                    }
                    break;

                case 4: // Filtro 
                    {
                        ApplyRelieveFilter();
                    }
                    break;

                case 5: // Filtro 
                    {
                        ApplySolFilter();
                    }
                    break;

                case 6: 
                    {
                        ApplyMosaicFilter(10);
                    }
                    break;
                case 7: 
                    {
                        ApplyTermicFilter();
                    }
                    break;

                case 8:
                    {
                        ApplyUmbralFilter(128);
                    }
                    break;

                case 9: // Filtro 
                    {
                        ApplyTonoFilter(10);
                    }
                    break;

                default:
                    MessageBox.Show("Selecciona una opcion dispobnible");
                    break;
            }
        }

        public void reproducir(object sender, EventArgs e)
        {
            // Verificar si hay un video cargado y si se está reproduciendo
            if (video != null && isPlay)
            {
                // Leer un cuadro (frame) del video
                Mat m = new Mat();
                video.Read(m);

                // Verificar si se pudo leer un nuevo cuadro
                if (!m.IsEmpty)
                {
                    // Crear una nueva imagen (frame) a partir del cuadro leído

                    frame = m.ToImage<Bgr, byte>();

                    // Redimensionar la imagen para que se ajuste al PictureBox
                    frame.Resize(imgOriginal.Width, imgOriginal.Height, Inter.Cubic);

                    // Actualizar la variable cantFrame con el número de cuadro actual

                    cantFrame = video.Get(CapProp.PosFrames);
                }
                else
                {
                    // Si no se puede leer un nuevo cuadro, detener la reproducción
                    isPlay = false;
                    return;
                }
            }

            // Verificar si hay un video cargado
            if (video != null)
            {

                // Mostrar el cuadro filtrado en el PictureBox
                imgOriginal.Image = frame.ToBitmap();
                aplicaFiltro();
            }
        }
        private void ApplySobelFilter()
        {
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            // Crear las máscaras de Sobel
            float[][] sobelX = new float[][]
            {
    new float[] { -1, 0, 1 },
    new float[] { -2, 0, 2 },
    new float[] { -1, 0, 1 }
            };

            float[][] sobelY = new float[][]
            {
    new float[] { -1, -2, -1 },
    new float[] { 0, 0, 0 },
    new float[] { 1, 2, 1 }
            };

            // Crear un mapa de intensidades en escala de grises
            Bitmap grayscaleImage = new Bitmap(img.Width, img.Height);
            for (int y = 0; y < img.Height; y++)
            {
                for (int x = 0; x < img.Width; x++)
                {
                    Color pixelColor = ((Bitmap)img).GetPixel(x, y);
                    int gray = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
                    grayscaleImage.SetPixel(x, y, Color.FromArgb(gray, gray, gray));
                }
            }

            // Procesar Sobel
            for (int y = 1; y < img.Height - 1; y++)
            {
                for (int x = 1; x < img.Width - 1; x++)
                {
                    float pixelX = 0, pixelY = 0;

                    // Aplicar máscaras de Sobel
                    for (int ky = -1; ky <= 1; ky++)
                    {
                        for (int kx = -1; kx <= 1; kx++)
                        {
                            int gray = grayscaleImage.GetPixel(x + kx, y + ky).R;
                            pixelX += sobelX[ky + 1][kx + 1] * gray;
                            pixelY += sobelY[ky + 1][kx + 1] * gray;
                        }
                    }

                    // Magnitud del gradiente
                    int gradient = (int)Math.Sqrt((pixelX * pixelX) + (pixelY * pixelY));
                    gradient = Math.Clamp(gradient, 0, 255);

                    bmpResult.SetPixel(x, y, Color.FromArgb(gradient, gradient, gradient));
                }
            }

            imgFinal.Image = bmpResult;

        }

      private void ApplyInvertFilter()
{
    Image img = frame.ToBitmap(); // Convertir el frame a Bitmap
    Bitmap bmpResult = new Bitmap(img.Width, img.Height);

    // Crear los atributos de la imagen y la matriz de colores para invertir los colores
    ImageAttributes imgAttributes = new ImageAttributes();
    ColorMatrix cmInvert = new ColorMatrix(new float[][]
    {
        new float[] {-1,  0,  0,  0,  0}, // Invertir canal rojo
        new float[] { 0, -1,  0,  0,  0}, // Invertir canal verde
        new float[] { 0,  0, -1,  0,  0}, // Invertir canal azul
        new float[] { 0,  0,  0,  1,  0}, // Mantener el canal alfa
        new float[] { 0,  0,  0,  0,  1}  // No ajustar el brillo
    });
    imgAttributes.SetColorMatrix(cmInvert);

    // Usar Graphics para aplicar la matriz de colores sobre el Bitmap
    using (Graphics gr = Graphics.FromImage(bmpResult))
    {
        gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                     0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttributes);
    }

    // Mostrar la imagen procesada
    imgFinal.Image = bmpResult;
}


        private void ApplyGradientMapFilter()
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            // Crear los atributos de la imagen y la matriz de colores para el gradiente
            ImageAttributes imgAttributes = new ImageAttributes();

            // Crear el ColorMatrix para el gradiente
            Color startColor = Color.Black; // Color inicial del gradiente
            Color endColor = Color.Red;    // Color final del gradiente

            float rRange = (endColor.R - startColor.R) / 255f;
            float gRange = (endColor.G - startColor.G) / 255f;
            float bRange = (endColor.B - startColor.B) / 255f;

            // Matriz para mapear escala de grises a gradiente
            ColorMatrix cmGradient = new ColorMatrix(new float[][]
            {
        new float[] { rRange, 0, 0, 0, 0 },
        new float[] { 0, gRange, 0, 0, 0 },
        new float[] { 0, 0, bRange, 0, 0 },
        new float[] { 0, 0, 0, 1, 0 },
        new float[] { startColor.R / 255f, startColor.G / 255f, startColor.B / 255f, 0, 1 }
            });

            imgAttributes.SetColorMatrix(cmGradient);

            // Usar Graphics para aplicar la matriz de colores sobre el Bitmap
            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                             0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttributes);
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }

        private void ApplyPosterizationFilter(int levels)
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            // Crear los atributos de la imagen y la matriz de colores para la posterización
            ImageAttributes imgAttributes = new ImageAttributes();

            float step = 1f / levels; // Tamaño del paso para la posterización
            float offset = step / 2f;

            // Crear la matriz de colores para la posterización
            ColorMatrix cmPosterization = new ColorMatrix(new float[][]
            {
        new float[] { step, 0, 0, 0, 0 },
        new float[] { 0, step, 0, 0, 0 },
        new float[] { 0, 0, step, 0, 0 },
        new float[] { 0, 0, 0, 1, 0 },
        new float[] { offset, offset, offset, 0, 1 }
            });

            imgAttributes.SetColorMatrix(cmPosterization);

            // Usar Graphics para aplicar la matriz de colores sobre el Bitmap
            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                             0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttributes);
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }
        private void ApplyRelieveFilter()
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            // Crear los atributos de la imagen y la matriz de colores para el relieve
            ImageAttributes imgAttributes = new ImageAttributes();

            // Crear la matriz de convolución para el relieve
            ColorMatrix cmRelieve = new ColorMatrix(new float[][]
            {
        new float[] { 1, 0, 0, 0, 0 },
        new float[] { 0, 1, 0, 0, 0 },
        new float[] { 0, 0, 1, 0, 0 },
        new float[] { 0, 0, 0, 1, 0 },
        new float[] { 0.5f, 0.5f, 0.5f, 0, 1 }
            });

            imgAttributes.SetColorMatrix(cmRelieve);

            // Usar Graphics para aplicar la matriz de colores sobre el Bitmap
            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                             0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttributes);
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }
        private void ApplySolFilter()
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            // Crear los atributos de la imagen y la matriz de colores para la solarización
            ImageAttributes imgAttributes = new ImageAttributes();

            // Definir el umbral para la solarización
            float threshold = 0.5f;

            // Crear la matriz de colores para la solarización
            ColorMatrix cmSolarize = new ColorMatrix(new float[][]
            {
        new float[] { -1, 0, 0, 0, 0 },
        new float[] { 0, -1, 0, 0, 0 },
        new float[] { 0, 0, -1, 0, 0 },
        new float[] { 0, 0, 0, 1, 0 },
        new float[] { threshold, threshold, threshold, 0, 1 }
            });

            imgAttributes.SetColorMatrix(cmSolarize);

            // Usar Graphics para aplicar la matriz de colores sobre el Bitmap
            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                gr.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height),
                             0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imgAttributes);
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }
        private void ApplyMosaicFilter(int blockSize)
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                for (int y = 0; y < img.Height; y += blockSize)
                {
                    for (int x = 0; x < img.Width; x += blockSize)
                    {
                        // Obtener un promedio del color en el bloque
                        Color avgColor = GetAverageColor(img, x, y, blockSize);

                        // Dibujar un rectángulo relleno con el color promedio
                        using (SolidBrush brush = new SolidBrush(avgColor))
                        {
                            gr.FillRectangle(brush, x, y, blockSize, blockSize);
                        }
                    }
                }
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }

        private Color GetAverageColor(Image img, int startX, int startY, int blockSize)
        {
            Bitmap bmp = (Bitmap)img;
            int endX = Math.Min(startX + blockSize, bmp.Width);
            int endY = Math.Min(startY + blockSize, bmp.Height);

            int totalR = 0, totalG = 0, totalB = 0, pixelCount = 0;

            for (int y = startY; y < endY; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    totalR += pixel.R;
                    totalG += pixel.G;
                    totalB += pixel.B;
                    pixelCount++;
                }
            }

            return Color.FromArgb(totalR / pixelCount, totalG / pixelCount, totalB / pixelCount);
        }
        private void ApplyTermicFilter()
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                for (int y = 0; y < img.Height; y++)
                {
                    for (int x = 0; x < img.Width; x++)
                    {
                        Color pixel = ((Bitmap)img).GetPixel(x, y);

                        // Convertir el color a escala de grises
                        int intensity = (int)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);

                        // Mapear la intensidad a la paleta térmica
                        Color thermalColor = MapIntensityToTermicColor(intensity);

                        // Dibujar el píxel en el resultado
                        using (SolidBrush brush = new SolidBrush(thermalColor))
                        {
                            gr.FillRectangle(brush, x, y, 1, 1);
                        }
                    }
                }
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }
        private void ApplyUmbralFilter(int threshold)
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                for (int y = 0; y < img.Height; y++)
                {
                    for (int x = 0; x < img.Width; x++)
                    {
                        Color pixel = ((Bitmap)img).GetPixel(x, y);

                        // Convertir el píxel a escala de grises
                        int intensity = (int)(0.299 * pixel.R + 0.587 * pixel.G + 0.114 * pixel.B);

                        // Determinar el color en base al umbral
                        Color newColor = intensity >= threshold ? Color.White : Color.Black;

                        // Dibujar el píxel en el resultado
                        using (SolidBrush brush = new SolidBrush(newColor))
                        {
                            gr.FillRectangle(brush, x, y, 1, 1);
                        }
                    }
                }
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }
        private Color MapIntensityToTermicColor(int intensity)
        {
            if (intensity < 64)
            {
                return Color.FromArgb(0, 0, 255 - intensity * 4); // Azul oscuro a azul claro
            }
            else if (intensity < 128)
            {
                return Color.FromArgb(0, (intensity - 64) * 4, 255); // Azul claro a cian
            }
            else if (intensity < 192)
            {
                return Color.FromArgb((intensity - 128) * 4, 255, 255 - (intensity - 128) * 4); // Cian a amarillo
            }
            else
            {
                return Color.FromArgb(255, 255 - (intensity - 192) * 4, 0); // Amarillo a rojo
            }
        }


        private void ApplyTonoFilter(int dotSize)
        {
            // Convertir el frame a Bitmap
            Image img = frame.ToBitmap();
            Bitmap bmpResult = new Bitmap(img.Width, img.Height);

            using (Graphics gr = Graphics.FromImage(bmpResult))
            {
                gr.Clear(Color.White); // Fondo blanco para el efecto de semitono

                for (int y = 0; y < img.Height; y += dotSize)
                {
                    for (int x = 0; x < img.Width; x += dotSize)
                    {
                        // Obtener el color promedio en el área
                        Color avgColor = GetAverageColor(img, x, y, dotSize);

                        // Convertir a escala de grises
                        int grayscale = (avgColor.R + avgColor.G + avgColor.B) / 3;

                        // Determinar el radio del punto
                        float radius = (1 - (grayscale / 255f)) * (dotSize / 2f);

                        // Dibujar el círculo
                        gr.FillEllipse(
                            new SolidBrush(Color.Black),
                            x + (dotSize / 2f) - radius,
                            y + (dotSize / 2f) - radius,
                            radius * 2,
                            radius * 2
                        );
                    }
                }
            }

            // Mostrar la imagen procesada
            imgFinal.Image = bmpResult;
        }


    }

}
