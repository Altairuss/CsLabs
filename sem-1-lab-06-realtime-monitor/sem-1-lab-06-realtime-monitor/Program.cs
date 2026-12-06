namespace sem_1_lab_06_realtime_monitor
{
    public class Program
    {
        private static int[] _cpuHistory = new int[Monitor.HistorySize];
        private static int[] _ramHistory = new int[Monitor.HistorySize];
        private static int[] _temperatureHistory = new int[Monitor.HistorySize];

        public static void Main()
        {
            LoadMeasurements("measurements.txt");

            var monitor = new ServerMonitor();
            monitor.DataReceived += OnDataReceived;
            monitor.Start();

            Console.ReadLine();

            monitor.Stop();
            Console.WriteLine("Мониторинг остановлен");
        }

        private static void OnDataReceived(double cpu, double ram, double temperature)
        {
            Monitor.AddMeasurement(_cpuHistory, Monitor.RoundToInt(cpu));
            Monitor.AddMeasurement(_ramHistory, Monitor.RoundToInt(ram));
            Monitor.AddMeasurement(_temperatureHistory, Monitor.RoundToInt(temperature));

            Console.Clear();
            PrintGraph("CPU ", _cpuHistory, "%");
            PrintGraph("RAM ", _ramHistory, "%");
            PrintGraph("TEMP", _temperatureHistory, " °C");
            Console.WriteLine("Для завершения нажмите Enter");
        }

        private static void LoadMeasurements(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {path} не найден");
                return;
            }

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split('|');
                Monitor.AddMeasurement(_cpuHistory, int.Parse(parts[0]));
                Monitor.AddMeasurement(_ramHistory, int.Parse(parts[1]));
                Monitor.AddMeasurement(_temperatureHistory, int.Parse(parts[2]));
            }
        }

        private static void PrintGraph(string name, int[] history, string unit)
        {
            var current = history[history.Length - 1];
            Console.WriteLine($"{name} {Monitor.RenderGraph(history)} {current}{unit}");
        }
    }
}