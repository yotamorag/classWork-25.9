namespace horasha
{
    internal class rectangle:shape
    {
        private double width;
        private double height;
        public double Width
        {
            get { return width; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("width cannot be negitive");
                }
                width = value;
            }
        }
        public double Height
        {
            get { return height; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("width cannot be negitive");
                }
                height = value;
            }
        }
        public rectangle(double width, double height) : base
            {
            Width= width;  
            Height= height;
        }

        public override double CalculateArea()
        {
            return width * height;
        }
        public override double CalculatePerimeter()
        {
            return (width + height)*2;
            
        }
    }
}
