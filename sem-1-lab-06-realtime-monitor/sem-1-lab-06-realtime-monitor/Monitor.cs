public class Monitor
{
    public const int HistorySize = 20;
    public const int GraphWidth = 20;

    public static int RoundToInt(double value)
    {
        return (int)(value + 0.5);
    }

    public static void AddMeasurement(int[] history, int value)
    {
        for (var i = 0; i < history.Length - 1; i++)
        {
            history[i] = history[i + 1];
        }

        history[history.Length - 1] = value;
    }

    public static string RenderGraph(int[] values)
    {
        var filled = values[values.Length - 1] * GraphWidth / 100;
        var graph = "";
        for (var i = 0; i < GraphWidth; i++)
        {
            if (i < filled)
            {
                graph += "#";
            }
            else
            {
                graph += ".";
            }
        }

        return graph;
    }
}