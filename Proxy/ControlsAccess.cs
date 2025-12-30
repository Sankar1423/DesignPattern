using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Proxy
{
    //Real object created only when needed
    public class ImageProxy : IImage
    {
        private RealImage _realImage;
        private readonly string _fileName;

        public ImageProxy(string fileName)
        {
            _fileName = fileName;
        }

        public void Display()
        {
            // Lazy loading
            if (_realImage == null)
            {
                _realImage = new RealImage(_fileName);
            }

            _realImage.Display();
        }
    }

}
