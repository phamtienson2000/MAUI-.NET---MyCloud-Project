using System.ComponentModel;
using Font = Microsoft.Maui.Graphics.Font;

namespace AppSDR.SdrDrawerLib

        {
        /// <summary>
        /// Represents a custom drawable object for rendering SDR graphics using .NET MAUI canvas.
        /// </summary>
        public class SdrDrawable : BindableObject, IDrawable, INotifyPropertyChanged
        {
            /// <summary>
            /// Gets or sets the drawing rectangle area.
            /// </summary>
            public RectF IRect { get; set; }

            /// <summary>
            /// Gets or sets the name of the graph.
            /// </summary>
            public string GraphName { get; set; }

            /// <summary>
            /// Gets or sets the maximum number of cycles to display.
            /// </summary>
            public int? MaxCycles { get; set; }

            /// <summary>
            /// Gets or sets the index of the touched column to highlight.
            /// </summary>
            public int? HighlightTouch { get; set; }

            /// <summary>
            /// Gets or sets the title for the X-axis.
            /// </summary>
            public string XAxisTitle { get; set; }

            /// <summary>
            /// Gets or sets the title for the Y-axis.
            /// </summary>
            public string YAxisTitle { get; set; }

            /// <summary>
            /// Gets or sets the minimum value of the graph range.
            /// </summary>
            public int? MinRange { get; set; }

            /// <summary>
            /// Gets or sets the maximum value of the graph range.
            /// </summary>
            public int? MaxRange { get; set; }

            /// <summary>
            /// Gets or sets the width of each rectangle cell.
            /// </summary>
            public float RectangleWidth { get; set; }

            /// <summary>
            /// Gets or sets the spacing between rectangle cells.
            /// </summary>
            public float RectangleSpacing { get; set; }

            /// <summary>
            /// Gets or sets the canvas X offset.
            /// </summary>
            public float XCanvas { get; set; }


            /// <summary>
            /// Constructor to initialize the properties
            /// Initializes a new instance of the <see cref="SdrDrawable"/> class with graph parameters.
            /// </summary>
            public SdrDrawable(string graphName, int? maxCycles, int? highlightTouch, string xAxisTitle, string yAxisTitle, int? minRange, int? maxRange)
            {
                GraphName = graphName;
                MaxCycles = maxCycles;
                HighlightTouch = highlightTouch;
                XAxisTitle = xAxisTitle;
                YAxisTitle = yAxisTitle;
                MinRange = minRange;
                MaxRange = maxRange;
            }
            /// <summary>
            /// Fills the background with white smoke color inside the drawing rectangle.
            /// </summary>
            public void DrawInnerBorder(ICanvas canvas, RectF dirtyRect)
            {
                canvas.FillColor = Colors.WhiteSmoke;
                canvas.FillRectangle(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height);
            }

            /// <summary>
            /// Draws the X-axis title centered within the given rectangle.
            /// </summary>
            public void DrawXAxisFit(ICanvas canvas, RectF IRect)
            {
                canvas.FontColor = Colors.Gray;
                float FontSize = 20;
                canvas.FontSize = FontSize;

                // Calculate text width and height using a rough estimate based on the font size
                float TextWidth = XAxisTitle.Length * FontSize * 0.8f; // Roughly estimate text width based on the number of characters
                float TextHeight = FontSize * 1.2f; // Roughly estimate text height based on font size

                float TextX = IRect.X + (IRect.Width - TextWidth) / 2;
                float TextY = IRect.Height - 30;

                canvas.DrawString($" {XAxisTitle}", TextX, TextY, TextWidth, TextHeight, HorizontalAlignment.Center, VerticalAlignment.Bottom);
            }

            /// <summary>
            /// Draws the X-axis title aligned from the left side.
            /// </summary>
            public void DrawXAxisExtend(ICanvas canvas, RectF IRect)
            {
                canvas.FontColor = Colors.Gray;
                float FontSize = 20;
                canvas.FontSize = FontSize;

                // Calculate text width and height using a rough estimate based on the font size
                float TextWidth = XAxisTitle.Length * FontSize * 0.8f; // Roughly estimate text width based on the number of characters
                float TextHeight = FontSize * 1.2f; // Roughly estimate text height based on font size

                float TextX = 0;
                float TextY = IRect.Height - 30;

                canvas.DrawString($" {XAxisTitle}", TextX, TextY, TextWidth, TextHeight, HorizontalAlignment.Center, VerticalAlignment.Bottom);
            }

            /// <summary>
            /// Draws the Y-axis title rotated vertically.
            /// </summary>
            public void DrawYAxis(ICanvas canvas, RectF IRect)
            {
                canvas.SaveState();

                canvas.FontColor = Colors.Gray;
                float FontSize = 20;
                canvas.FontSize = FontSize;

                // Calculate text width and height using a rough estimate based on the font size
                float TextWidth = XAxisTitle.Length * FontSize * 0.8f;
                float TextHeight = FontSize * 1.2f;

                // Define x,y position of yAxisTitle
                float TextX = IRect.X + 20;
                float TextY = IRect.Height / 2;

                canvas.Rotate(-90, TextX, TextY); // Rotate the canvas by -90 degrees
                canvas.DrawString($" {YAxisTitle}", TextX, TextY, TextWidth, TextHeight, HorizontalAlignment.Left, VerticalAlignment.Center);
                canvas.RestoreState();
            }

            /// <summary>
            /// Draws the graph name centered at the top of the rectangle (fit mode).
            /// </summary>
            public void DrawNameFit(ICanvas canvas, RectF IRect)
            {
                canvas.FontColor = Colors.Black;
                float fontSize = 20;
                canvas.FontSize = fontSize;
                canvas.Font = Font.DefaultBold;

                // Calculate text width and height using a rough estimate based on the font size
                float textWidth = GraphName.Length * fontSize * 0.8f;
                float textHeight = fontSize * 1.2f;

                // Define x,y position of GraphName
                float textX = IRect.X + (IRect.Width - textWidth) / 2;
                float textY = IRect.Y + 20;

                canvas.DrawString($" {GraphName}", textX, textY, textWidth, textHeight, HorizontalAlignment.Center, VerticalAlignment.Top);
            }

            /// <summary>
            /// Draws the graph name aligned in "extended" mode on the canvas.
            /// </summary>
            public void DrawNameExtend(ICanvas canvas, RectF IRect)
            {
                canvas.FontColor = Colors.Black;
                float fontSize = 20;
                canvas.FontSize = fontSize;
                canvas.Font = Font.DefaultBold;

                // Calculate text width and height using a rough estimate based on the font size
                float textWidth = GraphName.Length * fontSize * 0.8f;
                float textHeight = fontSize * 1.2f;

                // Define x,y position of GraphName
                float textX = textWidth;
                float textY = IRect.Y + 20;

                canvas.DrawString($" {GraphName}", textX, textY, textWidth, textHeight, HorizontalAlignment.Center, VerticalAlignment.Top);
            }

            /// <summary>
            /// Draws a highlighted rectangle around the specified column index.
            /// </summary>
            public void DrawHighlight(ICanvas canvas, RectF IRect, int maxCellValue)
            {
                canvas.StrokeColor = Colors.Red;
                canvas.StrokeSize = 2;

                // Define start x,y position of highlight
                float y_highlight = IRect.Height - maxCellValue - 110;
                float x_highlight = ((HighlightTouch ?? 0)) * (RectangleWidth + RectangleSpacing) + XCanvas;

                canvas.DrawRoundedRectangle(x_highlight, y_highlight, RectangleWidth + 2, maxCellValue + 20, 5);
            }

            /// <summary>
            /// Draws the column number label below a specified position.
            /// </summary>
            public void DrawColumnNumber(ICanvas canvas, RectF dirtyRect, int column, float X)
            {
                // Start drawing from the bottom of the canvas
                float canvasHeight = dirtyRect.Height - 90;

                canvas.Font = Font.DefaultBold;
                canvas.FontSize = 9;
                canvas.DrawString($" {column}", X, canvasHeight + 15, RectangleWidth, 30, HorizontalAlignment.Left, VerticalAlignment.Bottom);
            }

            /// <summary>
            /// Draws tick marks and their corresponding values on the left axis.
            /// </summary>
            public void DrawTickMark(ICanvas canvas, RectF dirtyRect, int maxCellValue, float tickWidth, float tickSpacing)
            {
                // Draw tick marks on the left side
                float tickStartX = XCanvas - tickWidth; // X-coordinate of the tick marks
                int numberOfTicks = (int)(maxCellValue / tickSpacing);
                float canvasHeight = dirtyRect.Height - 100;

                // Loop through each cell in the current rectangle
                canvas.StrokeColor = Colors.Green;
                for (int i = 0; i <= numberOfTicks; i++)
                {
                    // Calculate the y-coordinate for the current tick mark
                    float tickY = canvasHeight - (i * tickSpacing);

                    // Calculate the value associated with the current tick mark
                    // Adjusted calculation to start from 0
                    float tickValue = 10 * i * tickSpacing;

                    // Draw the tick mark
                    canvas.DrawLine(tickStartX, tickY, tickStartX + tickWidth, tickY);
                    DrawTickLabel(canvas, tickValue, tickStartX, tickY);
                }
            }

            /// <summary>
            /// Draws the numeric label for a tick mark at a given position.
            /// </summary>
            public void DrawTickLabel(ICanvas canvas, float tickValue, float tickStartX, float tickY)
            {
                // Draw the text label for the current tick mark
                canvas.FontSize = 10;
                canvas.FontColor = Colors.Black;
                canvas.DrawString(tickValue.ToString(), tickStartX - 30, tickY - 5, 50, 50, HorizontalAlignment.Left, VerticalAlignment.Top);
            }

            /// <summary>
            /// Draws the main content of the SDR chart.
            /// </summary>
            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                // Basic drawing function when called Draw
                DrawInnerBorder(canvas, dirtyRect);
                DrawNameFit(canvas, dirtyRect);
                DrawXAxisExtend(canvas, IRect);
                DrawYAxis(canvas, IRect);
                DrawNameFit(canvas, IRect);
                DrawNameExtend(canvas, IRect);
            }
        }
    }
