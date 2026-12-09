using DeviceControl.Shared;

namespace InterfaceApp1
{
    internal static class Program
    {
        public static async Task Main(string[] args)
        {
            using var shutdown = new CancellationTokenSource();
            Console.CancelKeyPress += (_, eventArgs) =>
            {
                eventArgs.Cancel = true;
                shutdown.Cancel();
            };

            await using var client = new DeviceControlClient();
            PropertySnapshot? snapshot = null;
            string? status = null;
            bool connected = false;

            while (!shutdown.IsCancellationRequested)
            {
                ControlResponse current;
                try
                {
                    current = await client.GetAsync(shutdown.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                if (current.State != null)
                {
                    snapshot = current.State;
                }

                connected = current.Ok;
                if (status == null && !current.Ok)
                {
                    status = current.Error;
                }

                Draw(snapshot, connected, status);
                status = null;

                Console.Write("> ");
                string? line;
                try
                {
                    line = Console.ReadLine();
                }
                catch (IOException)
                {
                    break;
                }

                if (line == null || IsQuit(line))
                {
                    break;
                }

                if (IsRefresh(line))
                {
                    continue;
                }

                if (!TryParseChoice(line, out int index))
                {
                    status = "Enter a number from 1 to 9, R to refresh, or Q to quit.";
                    continue;
                }

                string property = DevicePropertyNames.All[index];
                Draw(snapshot, connected, "Editing " + property + ".");
                Console.WriteLine("New value for " + property + " (" + Hint(property) + ").");
                Console.WriteLine(DevicePropertyNames.IsText(property)
                    ? "Press Enter to clear it, or type cancel to leave it unchanged."
                    : "Press Enter to leave it unchanged.");
                Console.Write("value> ");
                string? rawValue;
                try
                {
                    rawValue = Console.ReadLine();
                }
                catch (IOException)
                {
                    break;
                }

                if (rawValue == null || IsQuit(rawValue))
                {
                    break;
                }

                if (rawValue.Trim().Equals("cancel", StringComparison.OrdinalIgnoreCase))
                {
                    status = "Change cancelled.";
                    continue;
                }

                if (!DevicePropertyNames.IsText(property) && string.IsNullOrWhiteSpace(rawValue))
                {
                    status = "Change cancelled.";
                    continue;
                }

                if (!DevicePropertyValidator.TryCanonicalize(property, rawValue, out _, out string validationError))
                {
                    status = validationError;
                    continue;
                }

                ControlResponse updated;
                try
                {
                    updated = await client.SetAsync(property, rawValue, shutdown.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                if (updated.State != null)
                {
                    snapshot = updated.State;
                }

                connected = updated.Ok;
                status = updated.Ok
                    ? "Updated " + property + ". ConsoleApp1 is using the new value."
                    : updated.Error;
            }

            Console.WriteLine("InterfaceApp1 stopped.");
        }

        private static void Draw(PropertySnapshot? snapshot, bool connected, string? status)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                Console.WriteLine();
                Console.WriteLine(new string('=', 64));
            }

            Console.WriteLine("InterfaceApp1");
            Console.WriteLine("ConsoleApp1 live properties");
            Console.WriteLine(connected
                ? "Connection: connected"
                : "Connection: waiting for ConsoleApp1");
            Console.WriteLine("Pipe: " + DeviceControlProtocol.PipeName);
            if (!string.IsNullOrWhiteSpace(status))
            {
                Console.ForegroundColor = connected ? ConsoleColor.Green : ConsoleColor.Yellow;
                Console.WriteLine(status);
                Console.ResetColor();
            }

            Console.WriteLine();
            for (int i = 0; i < DevicePropertyNames.All.Count; i++)
            {
                string name = DevicePropertyNames.All[i];
                string display = snapshot == null ? "(unavailable)" : snapshot.Format(name);
                Console.WriteLine(" " + (i + 1) + "  " + name.PadRight(28) + display);
            }

            Console.WriteLine();
            Console.WriteLine("Enter 1-9 to change a property, R to refresh, or Q to quit.");
        }

        private static string Hint(string propertyName)
        {
            switch (DevicePropertyNames.Canonical(propertyName))
            {
                case DevicePropertyNames.WhileSpeed:
                    return "whole number of seconds from 1 to 3600";
                case DevicePropertyNames.FloatSpeed:
                    return "seconds from 0.05 to 3600";
                case DevicePropertyNames.MyTaskDelay:
                    return "seconds from 1 to 86400";
                case DevicePropertyNames.FloatSwitchEmailMsg:
                    return "email subject, up to 500 characters";
                case DevicePropertyNames.TextBlockString:
                    return "status text, up to 500 characters";
                default:
                    return "true/false, yes/no, on/off, or 1/0";
            }
        }

        private static bool TryParseChoice(string line, out int index)
        {
            index = -1;
            if (!int.TryParse(line.Trim(), out int choice))
            {
                return false;
            }

            if (choice < 1 || choice > DevicePropertyNames.All.Count)
            {
                return false;
            }

            index = choice - 1;
            return true;
        }

        private static bool IsQuit(string line)
        {
            string text = line.Trim();
            return text.Equals("q", StringComparison.OrdinalIgnoreCase)
                || text.Equals("quit", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRefresh(string line)
        {
            string text = line.Trim();
            return text.Length == 0
                || text.Equals("r", StringComparison.OrdinalIgnoreCase)
                || text.Equals("refresh", StringComparison.OrdinalIgnoreCase);
        }
    }
}
