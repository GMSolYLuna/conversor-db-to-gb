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
using System.Drawing;

namespace EntityLayer
{
    public class MergeEL
    {
        private Bitmap image;
        private int width;
        private int height;
        private (int, int) maximumWidth;
        private (int, int) maximumHeight;
        private Point pivot;
        private (int, int) realRider;
        private ImportedImage importedImageNormal;
        private ImportedImage importedImageL;

        public MergeEL() { }

        public MergeEL(ImportedImage importedImageNormal, ImportedImage importedImageL) {
            this.ImportedImageNormal = importedImageNormal;
            this.ImportedImageL = importedImageL;
        }
        public MergeEL(Bitmap image, int width, int height, (int, int) maximumWidth, (int, int) maximumHeight, Point pivot, (int, int) realRider, ImportedImage importedImageNormal)
        {
            this.Image = image;
            this.Width = width;
            this.Height = height;
            this.MaximumWidth = maximumWidth;
            this.MaximumHeight = maximumHeight;
            this.Pivot = pivot;
            this.RealRider = realRider;
            this.ImportedImageNormal = importedImageNormal;
        }
        public MergeEL(Bitmap image, int width, int height, (int, int) maximumWidth, (int, int) maximumHeight, Point pivot, (int, int) realRider, ImportedImage importedImageNormal, ImportedImage importedImageL)
        {
            this.Image = image;
            this.Width = width;
            this.Height = height;
            this.MaximumWidth = maximumWidth;
            this.MaximumHeight = maximumHeight;
            this.Pivot = pivot;
            this.RealRider = realRider;
            this.ImportedImageNormal = importedImageNormal;
            this.ImportedImageL = importedImageL;
        }

        public Bitmap Image { get => Image1; set => Image1 = value; }
        public int Width { get => Width1; set => Width1 = value; }
        public int Height { get => Height1; set => Height1 = value; }
        public (int, int) MaximumWidth { get => MaximumWidth1; set => MaximumWidth1 = value; }
        public (int, int) MaximumHeight { get => MaximumHeight1; set => MaximumHeight1 = value; }
        public Point Pivot { get => Pivot1; set => Pivot1 = value; }
        public (int, int) RealRider { get => RealRider1; set => RealRider1 = value; }
        public ImportedImage ImportedImageNormal { get => ImportedImageNormal1; set => ImportedImageNormal1 = value; }
        public ImportedImage ImportedImageL { get => ImportedImageL1; set => ImportedImageL1 = value; }
        public Bitmap Image1 { get => image; set => image = value; }
        public int Width1 { get => width; set => width = value; }
        public int Height1 { get => height; set => height = value; }
        public (int, int) MaximumWidth1 { get => maximumWidth; set => maximumWidth = value; }
        public (int, int) MaximumHeight1 { get => maximumHeight; set => maximumHeight = value; }
        public Point Pivot1 { get => pivot; set => pivot = value; }
        public (int, int) RealRider1 { get => realRider; set => realRider = value; }
        public ImportedImage ImportedImageNormal1 { get => importedImageNormal; set => importedImageNormal = value; }
        public ImportedImage ImportedImageL1 { get => importedImageL; set => importedImageL = value; }
    }
}
