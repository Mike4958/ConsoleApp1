using DeviceControl.Shared;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {

        public static async Task Main(string[] args)
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Hello World!");

            using var shutdown = new CancellationTokenSource();
            Console.CancelKeyPress += (_, eventArgs) =>
            {
                eventArgs.Cancel = true;
                shutdown.Cancel();
                Console.WriteLine("Shutting down...");
            };

            Class1 class1 = null;
            DeviceControlServer controlServer = null;
            Task controlTask = Task.CompletedTask;
            Task floatTask = Task.CompletedTask;

            try
            {
                class1 = new Class1();
                Observe(class1.Initialization);

                controlServer = new DeviceControlServer(new Class1DeviceProperties(class1));
                controlTask = controlServer.RunAsync(shutdown.Token);

#if RASPBERRY
                Console.WriteLine("Waiting 1.5 minutes to allow Wifi Connection");
                //Thread.Sleep(90000);
                await CancellableDelay(TimeSpan.FromSeconds(60), shutdown.Token);
                await CancellableDelay(TimeSpan.FromSeconds(15), shutdown.Token);
#else
                class1.MyTaskDelay = 60;
#endif
                if (shutdown.IsCancellationRequested)
                {
                    return;
                }

                floatTask = class1.FloatSwitchStatusAlertWatch(shutdown.Token);

                while (!shutdown.IsCancellationRequested)
                {
                    try
                    {
                        int iCount = 0;
                        double taskDelay = class1.MyTaskDelay;
                        if (double.IsNaN(taskDelay) || taskDelay < 1)
                        {
                            taskDelay = 1;
                        }

                        while (iCount < taskDelay && !shutdown.IsCancellationRequested)
                        {
                            Console.ForegroundColor = ConsoleColor.White;

                            int step = class1.WhileSpeed;
                            if (step < 1)
                            {
                                step = 1;
                            }

                            if (iCount > int.MaxValue - step)
                            {
                                break;
                            }

                            iCount += step;
                            Console.WriteLine("Main WhileLoop Count = " + iCount.ToString());

#if HOURLYCOUNT && !RASPBERRY
                            Random r = new();
                            int iCount2 = r.Next((int)(taskDelay * (.1)), (int)(taskDelay * (.35)));
                            iCount += r.Next(1, iCount2);
                            await Task.Delay(LoopTiming.DelayForSeconds(iCount2), shutdown.Token);
                            _ = class1.HourlyCount += 1;
#endif
                            await Task.Delay(LoopTiming.DelayForSeconds(step), shutdown.Token);
                        }

                        if (!shutdown.IsCancellationRequested)
                        {
                            class1.SendDeviceToCloudMessages();
                        }
                    }
                    catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Main: " + ex.Message);
                        Debug.WriteLine("Main: " + ex.Message);
                        Console.ResetColor();
                    }
                    finally
                    {
                        Console.WriteLine("Still Running " + DateTime.Now.ToString());
                    }
                }
            }
            catch (OperationCanceledException) when (shutdown.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Main: " + ex.Message);
                Debug.WriteLine("Main: " + ex.Message);
                Console.ResetColor();
            }
            finally
            {
                shutdown.Cancel();
                try
                {
                    await floatTask.WaitAsync(TimeSpan.FromSeconds(5));
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    Console.WriteLine("FloatSwitchStatusAlertWatch ended: " + ex.Message);
                }

                try
                {
                    await controlTask.WaitAsync(TimeSpan.FromSeconds(5));
                }
                catch (Exception)
                {
                }

                if (controlServer != null)
                {
                    await controlServer.DisposeAsync();
                }

                class1?.Dispose();
                Console.WriteLine("Stopped.");
            }
        }

        private static async Task CancellableDelay(TimeSpan delay, CancellationToken cancellationToken)
        {
            try
            {
                await Task.Delay(delay, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
            }
        }

        private static void Observe(Task task)
        {
            if (task == null)
            {
                return;
            }

            _ = task.ContinueWith(
                finished =>
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("InitializeDeviceState: " + finished.Exception?.GetBaseException().Message);
                    Console.ResetColor();
                },
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }

        //   public static IHostBuilder CreateHostBuilder(string[] args) =>
        //Host.CreateDefaultBuilder(args)
        //    .UseSystemd()
        //    .ConfigureServices((hostContext, services) =>
        //    {
        //        services.AddHostedService<Worker>();
        //    });

    }
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

                await Task.Delay(1000, stoppingToken);
            }
        }
    }


}
