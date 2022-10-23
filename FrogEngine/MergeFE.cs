/* 
 * Copyright (C) 2021, Wilmer A.D.A <wilmer.delgadoalama09@gmail.com>
 * This file is part of Frog Engine.
 * Frog Engine is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of the License, or(at your option) any later version.
 * 
 * Frog Engine is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty
 * of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License along with OpenBound. If not, see http://www.gnu.org/licenses/.
 */

using Openbound;
using EntityLayer;
using System.Drawing;

namespace FrogEngine
{
    public class MergeFE
    {
        public MergeEL Blend(MergeEL mergeEL)
        {
            ImportedImage importedImageNormal = mergeEL.ImportedImageNormal;

            int width = importedImageNormal.BitmapImage.Width;
            int height = importedImageNormal.BitmapImage.Height;
            (int, int) maximumWidth = (0, 0);
            (int, int) maximumHeight = (0, 0);
            Point pivot = new Point(importedImageNormal.Pivot.Item1, importedImageNormal.Pivot.Item2);
            Bitmap image = importedImageNormal.BitmapImage;
            (int, int) realRider = importedImageNormal.RiderOffset;

            MergeEL merge = new MergeEL(image, width, height, maximumWidth, maximumHeight, pivot, realRider, importedImageNormal);
            return merge;
        }
        public MergeEL Blend(MergeEL mergeEL, int entity)
        {
            ImportedImage importedImageNormal = mergeEL.ImportedImageNormal;
            ImportedImage importedImageL = mergeEL.ImportedImageL;

            int widthLeft = CalculateWidthLeft(importedImageNormal, importedImageL);
            int widthRight = CalculateWidthRight(importedImageNormal, importedImageL);
            int heightUp = CalculateHeightUp(importedImageNormal, importedImageL);
            int heightDown = calculateHeightDown(importedImageNormal, importedImageL);
            int px = CalculatePX(widthLeft);
            int py = CalculatePY(heightUp);


            int width = CalculateWidth(widthLeft, widthRight);
            int height = CalculateHeight(heightUp, heightDown);
            (int, int) maximumWidth = (widthLeft, widthRight);
            (int, int) maximumHeight = (heightUp, heightDown);
            Point pivot = new Point(px, py);
            Bitmap image = DrawImage(widthLeft, heightUp, importedImageNormal, importedImageL, width, height, entity);
            (int, int) realRider = CalculateRealRider(importedImageNormal, widthLeft, heightUp);

            MergeEL merge = new MergeEL(image, width, height, maximumWidth, maximumHeight, pivot, realRider, importedImageNormal, importedImageL);
            return merge;
        }
        private static int CalculateWidthLeft(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            int pointNormalPX = importedImageNormal.Pivot.Item1;
            int pointLPX = importedImageL.Pivot.Item1;

            int widthLeft = 0;
            widthLeft = pointNormalPX < widthLeft ? pointNormalPX : widthLeft;
            widthLeft = pointLPX < widthLeft ? pointLPX : widthLeft;
            return widthLeft;
        }
        private static int CalculateHeightUp(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            int pointNormalPY = importedImageNormal.Pivot.Item2;
            int pointLPY = importedImageL.Pivot.Item2;

            int heightUp = 0;
            heightUp = pointNormalPY < heightUp ? pointNormalPY : heightUp;
            heightUp = pointLPY < heightUp ? pointLPY : heightUp;
            return heightUp;
        }
        private static int CalculateWidthRight(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            int restWidthNormal = importedImageNormal.BitmapImage.Width + importedImageNormal.Pivot.Item1;
            int restWidthL = importedImageL.BitmapImage.Width + importedImageL.Pivot.Item1;

            int widthRight = 0;
            widthRight = restWidthNormal > widthRight ? restWidthNormal : widthRight;
            widthRight = restWidthL > widthRight ? restWidthL : widthRight;
            return widthRight;
        }
        private static int calculateHeightDown(ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            
            int restHeightNormal = importedImageNormal.BitmapImage.Height + importedImageNormal.Pivot.Item2;
            int restHeightL = importedImageL.BitmapImage.Height + importedImageL.Pivot.Item2;
            
            int heightDown = 0;
            heightDown = restHeightNormal > heightDown ? restHeightNormal : heightDown;
            heightDown = restHeightL > heightDown ? restHeightL : heightDown;
            return heightDown;
        }
        private static int CalculateWidth(int widthLeft, int widthRight)
        {
            int width = (widthLeft * -1) + widthRight;
            return width;
        }
        private static int CalculateHeight(int heightUp, int heightDown)
        {
            int height = (heightUp * -1) + heightDown;
            return height;
        }
        private static int CalculatePX(int widthLeft)
        {
            int px = widthLeft * -1;
            return px;
        }
        private static int CalculatePY(int heightUp)
        {
            int py = heightUp * -1;
            return py;
        }
        private static (int, int) CalculateRealRider(ImportedImage importedImageNormal, int widthLeft, int heightUp)
        {
            int x = importedImageNormal.RiderOffset.Item1 + ((widthLeft * -1) + importedImageNormal.Pivot.Item1);
            int y = importedImageNormal.RiderOffset.Item2 + ((heightUp * -1) + importedImageNormal.Pivot.Item2);
            return (x, y);
        }
        private static Bitmap DrawImage(int widthLeft, int heightUp, ImportedImage importedImageNormal, ImportedImage importedImageL, int width, int height, int entity)
        {
            widthLeft *= -1;
            heightUp *= -1;

            Point pointImageNormal = new Point((widthLeft + importedImageNormal.Pivot.Item1), (heightUp + importedImageNormal.Pivot.Item2));
            Point pointImageL = new Point(widthLeft + importedImageL.Pivot.Item1, heightUp + importedImageL.Pivot.Item2);

            Bitmap outputImage = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics graphics = Graphics.FromImage(outputImage))
            {
                if (entity == 0)
                {
                    graphics.DrawImage(
                    importedImageNormal.BitmapImage,
                    new Rectangle(pointImageNormal, importedImageNormal.BitmapImage.Size),
                    new Rectangle(new Point(), importedImageNormal.BitmapImage.Size),
                    GraphicsUnit.Pixel);
                    graphics.DrawImage(
                        importedImageL.BitmapImage,
                        new Rectangle(pointImageL, importedImageL.BitmapImage.Size),
                        new Rectangle(new Point(), importedImageL.BitmapImage.Size),
                        GraphicsUnit.Pixel);
                }
                else
                {
                    graphics.DrawImage(
                        importedImageL.BitmapImage,
                        new Rectangle(pointImageL, importedImageL.BitmapImage.Size),
                        new Rectangle(new Point(), importedImageL.BitmapImage.Size),
                        GraphicsUnit.Pixel);
                    graphics.DrawImage(
                    importedImageNormal.BitmapImage,
                    new Rectangle(pointImageNormal, importedImageNormal.BitmapImage.Size),
                    new Rectangle(new Point(), importedImageNormal.BitmapImage.Size),
                    GraphicsUnit.Pixel);
                }
                
            }
            return outputImage;
        }
    }
}
