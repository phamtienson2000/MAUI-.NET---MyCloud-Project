using System.ComponentModel;
using MauiApp1.SdrDrawerLib;

namespace MauiApp1.ViewModel
{
    /// <summary>
    /// ViewModel for the Page1 view. Implements data binding and drawing capabilities.
    /// </summary>
    /// <return>
    /// This ViewModel manages graph data and parameters, and provides functionality to draw the graph on a canvas.
    /// </return>
    public class Page1ViewModel : BindableObject, IDrawable, INotifyPropertyChanged
    {
        int numTouch;
        public int[][] Vectors
        {
            get => (int[][])GetValue(VectorsProperty);
            set => SetValue(VectorsProperty, value);
        }

        public static BindableProperty VectorsProperty = BindableProperty.Create(nameof(Vectors), typeof(int[][]), typeof(Page1ViewModel));

        public string[] GraphPara
        {
            get => (string[])GetValue(GraphParaProperty);
            set => SetValue(GraphParaProperty, value);
        }

        public static readonly BindableProperty GraphParaProperty = BindableProperty.Create(nameof(GraphPara), typeof(string[]), typeof(Page1ViewModel));

        // Access predefined data from GraphPara
        public float rectangleWidth { get; set; }
        public float rectangleSpacing { get; set; }
        public float widthRequest { get; set; }
        public float heightRequest { get; set; }

        /// <summary>
        /// Draws the graph on the specified canvas within the given rectangular area.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the graph.</param>
        /// <param name="dirtyRect">The area on the canvas to draw the graph.</param>
        /// <return>
        /// This method handles drawing the graph's inner border, axes, titles, and data columns.
        /// It also applies conditional formatting based on the graph parameters and vector data.
        /// </return>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // Check if all needed 7 parameters are assigned
            if (GraphPara != null && GraphPara.Length >= 7)
            {
                string graphName = null;
                int? maxCycles = null;
                int? highlightTouch = null;
                string xAxisTitle = null;
                string yAxisTitle = null;
                int? minRange = null;
                int? maxRange = null;

                // Assign values if corresponding elements in GraphPara are not null or empty
                if (!string.IsNullOrEmpty(GraphPara[0])) graphName = GraphPara[0];
                if (!string.IsNullOrEmpty(GraphPara[1])) maxCycles = int.Parse(GraphPara[1]);
                if (!string.IsNullOrEmpty(GraphPara[2])) highlightTouch = int.Parse(GraphPara[2]);
                if (!string.IsNullOrEmpty(GraphPara[3])) xAxisTitle = GraphPara[3];
                if (!string.IsNullOrEmpty(GraphPara[4])) yAxisTitle = GraphPara[4];
                if (!string.IsNullOrEmpty(GraphPara[5])) minRange = int.Parse(GraphPara[5]);
                if (!string.IsNullOrEmpty(GraphPara[6])) maxRange = int.Parse(GraphPara[6]);

                // Define drawing area
                float left = dirtyRect.Width/2 - widthRequest / 2;
                RectF rectangle = new RectF(left, 0, widthRequest, heightRequest);

                // Assign drawing area to SdrDrawerLib
                SdrDrawable drawable = new SdrDrawable(graphName,maxCycles,highlightTouch,xAxisTitle,yAxisTitle,minRange,maxRange);
                drawable.DrawInnerBorder(canvas, dirtyRect);

                // Draw the axis titles and graph name
                drawable.IRect = rectangle;
                drawable.DrawYAxis(canvas, rectangle);

                // Condition for axises position for better view
                if (widthRequest <=  1250)
                {
                    drawable.DrawXAxisFit(canvas, rectangle);
                    drawable.DrawNameFit(canvas, rectangle);
                }
                else if (widthRequest < 35300)
                {
                    drawable.DrawXAxisExtend(canvas, rectangle);
                    drawable.DrawNameExtend(canvas, rectangle);
                }

                // Assign number of columns
                if (maxCycles <= Vectors.Length)
                {
                    numTouch = maxCycles ?? 0;
                }
                else
                {
                    numTouch = Vectors.Length;
                }

                // Start drawing from the bottom of the canvas
                float canvasHeight = dirtyRect.Height - 100;
                float canvasWidth = dirtyRect.Width;

                // Calculate the horizontal offset to center the drawing
                float x_canvas = (canvasWidth - (Vectors.Length * (rectangleWidth + rectangleSpacing))) / 2;

                // Assign new parameters into SdrDrawer
                drawable.RectangleWidth = rectangleWidth;
                drawable.RectangleSpacing = rectangleSpacing;
                drawable.XCanvas = x_canvas;

                // Define the size of the tick
                float tickWidth = 10; // Width of the tick marks
                float tickSpacing = 50; // Spacing between tick marks

                // Loop through each rectangle
                for (int t = 0; t < numTouch; t++)
                {
                    float x = t * (rectangleWidth + rectangleSpacing) + x_canvas;
                    int maxCellValue = Vectors[t].Max() / 10;
                    
                    drawable.DrawColumnNumber(canvas, dirtyRect, t, x);

                    // Draw highlight of the wanted column
                    if (highlightTouch.HasValue)
                    {
                        if (highlightTouch == t)
                        {
                            drawable.DrawHighlight(canvas, rectangle, maxCellValue);
                        }
                    }

                    // Check if the majority value is less than 500
                    bool majorityLessThan500 = Vectors[t].Count(value => value < 500) > Vectors[t].Length / 2;
                    
                    canvas.FillColor = Colors.DarkBlue;
                    canvas.StrokeSize = 4;

                    if (majorityLessThan500)
                    {
                        float rectangleHeight = 1;
                        foreach (int cell in Vectors[t])
                        {
                            // Condition of min, max value range defined by users
                            if ((cell > minRange && cell < maxRange) || (minRange == null && maxRange == null) || 
                                (minRange == null && cell < maxRange) || (maxRange == null && cell > minRange))

                            {
                                float y = canvasHeight - (cell / 10);

                                // Draw the SDR cell value
                               
                                canvas.FillRectangle(x, y, rectangleWidth, rectangleHeight);
                            }
                        }
                    }

                    else
                    {
                        float rectangleHeight = 2;
                        foreach (int cell in Vectors[t])
                        {
                            if ((cell > minRange && cell < maxRange) || (minRange == null && maxRange == null) || 
                                (minRange == null && cell < maxRange) || (maxRange == null && cell > minRange))
                            {
                                float y = canvasHeight - (cell / 10);

                                // Draw the rectangle
                                canvas.FillRectangle(x, y, rectangleWidth, rectangleHeight);
                            }
                        }
                    }
                    drawable.DrawTickMark(canvas, dirtyRect, maxCellValue, tickWidth, tickSpacing);
                }
            }
        }
    }
}

