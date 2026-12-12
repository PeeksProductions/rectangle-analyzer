using Rectangles.Core.Models;

namespace Rectangles.Core.Services;

public static class RectangleAnalyzer
{
    public static bool Contains(Rectangle outerRectangle, Rectangle innerRectangle)
    {
        return innerRectangle.Left      >= outerRectangle.Left
            && innerRectangle.Right     <= outerRectangle.Right
            && innerRectangle.Top       <= outerRectangle.Top
            && innerRectangle.Bottom    >= outerRectangle.Bottom;
    }
}