//using GalaSoft.MvvmLight.Ioc;
using Azure.Messaging.EventHubs;
//using Azure.Messaging.EventHubs.Consumer;
using Azure.Messaging.EventHubs.Producer;
using Microsoft.Azure.Devices.Client;
using Microsoft.Azure.Devices.Shared;
using Microsoft.Azure.EventGrid;
using Microsoft.Azure.EventGrid.Models;
using DeviceControl.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Device.Gpio;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class Class1 : INotifyPropertyChanged, IDisposable
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly object _settingsLock = new();
        private int _disposed;

        public Task Initialization { get; private set; }

        public Class1()
        {

#if RASPBERRY
            // Create event triggers for DEBUG PI port pins that need to monitored for chnages.
            // These  changes will cause a Event Trigger
            //Gpio.RegisterCallbackForPinValueChangedEvent(ButtonPinNumber, PinEventTypes.Rising, PinChangeEventHandler);
            Console.WriteLine("RELEASE OR RASPBERRY DEBUG COMPLIE");
#else
            Console.WriteLine("DEBUG No GPIO COMPLIE");
#endif
            //Task task = InitializeDeviceState();
            Initialization = InitializeDeviceState();

            // send device connected message
            //Task task1 = SendDeviceToCloudMessagesAsync();
            //    //await _vm.RunSampleAsync();
            //    //await _vm.SendEventsToTopic();

            //receive remote light control events
            //Task task2 = ReceiveCloudToDeviceMessageAsync();

            //Task task3 = FloatSwitchStatusAlertWatch();

        }

        public async Task InitializeDeviceState()
        {
            try
            {
#if RASPBERRY
                try
                {
                    gpioController = new GpioController();
                }
                catch (Exception ex)
                {
                    gpioController = null;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("GPIO unavailable, continuing without pins: " + ex.Message);
                    Debug.WriteLine("GPIO unavailable: " + ex.Message);
                    Console.ResetColor();
                }
#else
                Console.WriteLine("REGULAR COMPLIE");
#endif
                await MyMain();
                MainViewModel();

                Console.WriteLine("InitializeDeviceState: Complete " + DateTime.Now.ToString());
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("InitializeDeviceState: " + ex.Message);
                Debug.WriteLine("InitializeDeviceState: " + ex.Message);
                Console.ResetColor();
            }
        }

        // This Task is never fired when using Device SDK 1.29.0-preview-004
        private async Task OnDesiredPropertyChanged(TwinCollection desiredProperties, object userContext)
        {

            try {
                if (desiredProperties != null)
                {
                    TwinCollection twin2 = new();
                    foreach (KeyValuePair<string, object> prop in desiredProperties)
                    {
                        switch (prop.Key)
                        {
                            case "MyTaskDelay":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : MyTaskDelay Time set to {prop.Value} Seconds");

                                ((Class1)userContext).MyTaskDelay = (desiredProperties[nameof(MyTaskDelay)] != ((Class1)userContext).MyTaskDelay) ? desiredProperties[nameof(MyTaskDelay)] : ((Class1)userContext).MyTaskDelay;
                                twin2[prop.Key] = ((Class1)userContext).MyTaskDelay;

                                break;

                            case "DesiredTimeDelay":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : DesiredTimeDelay Time set to {prop.Value} Minutes");

                                ((Class1)userContext).DesiredTimeDelay = (desiredProperties[nameof(DesiredTimeDelay)] != ((Class1)userContext).DesiredTimeDelay) ? desiredProperties[nameof(DesiredTimeDelay)] : ((Class1)userContext).DesiredTimeDelay;
                                twin2[prop.Key] = ((Class1)userContext).DesiredTimeDelay;

                                break;

                            case "WhileSpeed":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : WhileSpeed Time set to {prop.Value} Seconds");

                                ((Class1)userContext).WhileSpeed = (desiredProperties[nameof(WhileSpeed)] != ((Class1)userContext).WhileSpeed) ? desiredProperties[nameof(WhileSpeed)] : ((Class1)userContext).WhileSpeed;
                                //twin2[prop.Key] = ((Class1)userContext).WhileSpeed;

                                break;

                            case "FloatSpeed":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : FloatSpeed Time set to {prop.Value} Seconds");

                                ((Class1)userContext).FloatSpeed = (desiredProperties[nameof(FloatSpeed)] != ((Class1)userContext).FloatSpeed) ? desiredProperties[nameof(FloatSpeed)] : ((Class1)userContext).FloatSpeed;
                                //twin2[prop.Key] = ((Class1)userContext).FloatSpeed;

                                break;

                            case "SwitchEventAlertTimeDifference":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : SwitchEventAlertTimeDifference Time set to {prop.Value} Minutes");

                                ((Class1)userContext).SwitchEventAlertTimeDifference = (desiredProperties[nameof(SwitchEventAlertTimeDifference)] != ((Class1)userContext).SwitchEventAlertTimeDifference) ? desiredProperties[nameof(SwitchEventAlertTimeDifference)] : ((Class1)userContext).SwitchEventAlertTimeDifference;
                                //twin2[prop.Key] = ((Class1)userContext).SwitchEventAlertTimeDifference;

                                break;

                            case "EnableEmailAlerts":
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"DesiredProperties : EnableEmailAlerts Time set to {prop.Value} True");

                                ((Class1)userContext).EnableEmailAlerts = (desiredProperties[nameof(EnableEmailAlerts)] != ((Class1)userContext).EnableEmailAlerts) ? desiredProperties[nameof(EnableEmailAlerts)] : ((Class1)userContext).EnableEmailAlerts;
                                //twin2[prop.Key] = ((Class1)userContext).EnableEmailAlerts;

                                break;

                            default:
                                //Console.WriteLine("desired property change:");
                                //Console.WriteLine(JsonConvert.SerializeObject(desiredProperties));
                                //Console.WriteLine("Sending current time as reported property");
                                break;
                        }

                    }

                    Console.ResetColor();
                    //if (twin2 is not null) await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2).ConfigureAwait(false);
                    await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2);
                }

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("OnDesiredPropertyChanged: " + ex.Message);
                Debug.WriteLine("OnDesiredPropertyChanged: " + ex.Message);
                Console.ResetColor();
            }

        }
        #region Azure IoT Hub Settings

        /// <summary>
        /// Endpoint of the Event Grid Topic.
        /// Update this with your own endpoint from the Azure Portal.
        /// </summary>
        private const string TOPIC_ENDPOINT = "https://myeventgridtopic1.eastus2-1.eventgrid.azure.net/api/events";

        /// <summary>
        /// Key of the Event Grid Topic.
        /// Update this with your own key from the Azure Portal.
        /// </summary>
        //private readonly string KEY = "pkMsXJVQ9GEYpRybtZ3jdy2mDX431i36SemrXeApk/Y=";

        // TODO: Enter values for <topic-name> and <region>. You can find this topic endpoint value
        // in the "Overview" section in the "Event Grid Topics" blade in Azure Portal.
        private static readonly string topicEndpoint = "https://myeventgridtopic1.eastus2-1.eventgrid.azure.net/api/events";

        // TODO: Enter value for <topic-key>. You can find this in the "Access Keys" section in the
        // "Event Grid Topics" blade in Azure Portal.
        private static readonly string topicKey = "pkMsXJVQ9GEYpRybtZ3jdy2mDX431i36SemrXeApk/Y=";



#if DEVICE1
        private static string DeviceId => "MyAzureID1";
        private static readonly string DeviceKey = "V7IJOmDaf+484mofCeh54QkkySjMaHCwYNwkCwUj2uo=";


#endif

#if DEVICE2
        private static string DeviceId => "MyAzureID2";
        private static readonly string DeviceKey = "ZaF8Ehv4nSW1R5J+/iEX2U/KuQ0JwZVz0jG+y9jcuyE=";


#endif


        private static readonly string IotHubUri = "MyIOTHubFeb2019.azure-devices.net";

        private static readonly DeviceClient myDeviceClient = DeviceClient.Create(IotHubUri, new DeviceAuthenticationWithRegistrySymmetricKey(DeviceId, DeviceKey));
        //EmailDistributionGroup = "eagan_mike@hotmail.com";

        private static readonly TopicCredentials topicCredentials = new(topicKey);
        private static readonly EventGridClient client = new(topicCredentials);

        //private static readonly EventGrid

        #endregion

        private readonly string topicHostname = new Uri(topicEndpoint).Host;

        // connection string to the Event Hubs namespace
        private const string connectionString = "Endpoint=sb://myrasppieventhub.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=robQJ80UX3gkNgw+4UFtATTLAVQU6JOL2/v2vMrSuTY=";

        // name of the event hub
        private const string eventHubName = "myrasppieventhubmessagegrp";

        // number of events to be sent to the event hub
        private const int numOfEvents = 3;

        // The Event Hubs client types are safe to cache and use as a singleton for the lifetime
        // of the application, which is best practice when events are being published or read regularly.
        static EventHubProducerClient producerClient;
        private bool sendEventData = true;

        public enum Days
        {
            Monday = 1,
            Tuesday = 2,
            Wednesday = 3,
            Thursday = 4,
            Friday = 5,
            Saturday = 6,
            Sunday = 7
        }

        public enum HourlyAveragePosition
        {
            HourlyAverage1 = 1,
            HourlyAverage2 = 2,
            HourlyAverage3 = 3,
            HourlyAverage4 = 4,
            HourlyAverage5 = 5,
            HourlyAverage6 = 6,
        }

        private List<HourlyAverageClass> HourlyAverageClasses = new List<HourlyAverageClass>();
        DeviceClient myDeviceClientTEMP;




        public async Task MyMain()
        {
            try
            {
                Twin twin = new();


                List<Days> days = Enum.GetValues(typeof(Days))
                          .Cast<Days>()
                          .ToList();

                //  days.Average(x => x);

                Console.WriteLine(String.Join(Environment.NewLine, days));


                Days[] days2 = (Days[])Enum.GetValues(typeof(Days));
                Console.WriteLine(String.Join(Environment.NewLine, days));

                var days3 = Enum.GetValues(typeof(Days))
                    .Cast<Days>()
                    .Select(d => (d, (int)d))
                    .ToList();

                Console.WriteLine(String.Join(Environment.NewLine, days3));

                Dictionary<string, int> days4 = Enum.GetValues(typeof(Days))
                                    .Cast<Days>()
                                    .ToDictionary(k => k.ToString(), v => (int)v);

                Console.WriteLine(String.Join(Environment.NewLine, days4));

                List<int> grades = new() { 78, 92, 100, 37, 81 };
                double average = grades.Average();
                Console.WriteLine("The average grade is {0}.", average);


                var players = new List<Player> {
                new Player { Name = "Alex", Team = "A", Score = 10 },
                new Player { Name = "Anna", Team = "A", Score = 20 },
                new Player { Name = "Luke", Team = "L", Score = 60 },
                new Player { Name = "Lucy", Team = "L", Score = 40 },
                };

                //players._items[0].Name
                //players._items[0].DayOfWeek
                //players.Single(tmpPlayer => tmpPlayer.Name == "Alex")
                //players.Sum(tmpScrore => tmpScrore.Score)


                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage1", HourlyAverageShiftTime = DateTime.Now });
                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage2", HourlyAverageShiftTime = DateTime.Now });
                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage3", HourlyAverageShiftTime = DateTime.Now });
                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage4", HourlyAverageShiftTime = DateTime.Now });
                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage5", HourlyAverageShiftTime = DateTime.Now });
                HourlyAverageClasses.Add(new HourlyAverageClass() { Name = "HourlyAverage6", HourlyAverageShiftTime = DateTime.Now });


                //List<HourlyAverageClass> HourlyAverageClasses = new List<HourlyAverageClass>();
                //HourlyAverageClasses2 = new List<HourlyAverageClass>();
                string HAC_Name = HourlyAverageClasses.First().Name.ToString();
                //HourlyAverageClasses2.First()
                string v = nameof(HourlyAverageClasses);


                grades.Capacity = 90;
                grades.RemoveAt(0);
                var teamAverageScores =
                    from player in players
                    group player by player.Team into playerGroup
                    select new
                    {
                        Team = playerGroup.Key,
                        AverageScore = playerGroup.Average(x => x.Score),
                    };


                List<double> list = new();

                 //myDeviceClientTEMP = DeviceClient.Create( IotHubUri, new DeviceAuthenticationWithRegistrySymmetricKey(DeviceId, DeviceKey), Microsoft.Azure.Devices.Client.TransportType.Mqtt); //TransportType.Mqtt  or TransportType.Amqp

                // Example --- int me2 = ("5" == "5") ? 1 : 0;
                //Twin twin = myDeviceClient.GetTwinAsync().ConfigureAwait(true);

                Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: Start Big Task Group " + DateTime.Now.ToString());

                //Task.Run(() =>
                //{

                await myDeviceClient.OpenAsync();
                    //Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: OpenAsync " + DateTime.Now.ToString());

                // Create a handler for the direct method call
                await myDeviceClient.SetMethodHandlerAsync("SetMyTaskDelay", SetMyTaskDelay, this);
                    Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: SetMyTaskDelay " + DateTime.Now.ToString());

                // Create a handler for the direct method call
                await myDeviceClient.SetMethodHandlerAsync("SetPin_FloatSwitchIndicatorLedLow", SetPin_FloatSwitchIndicatorLedLow, this);
                    Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: SetPin_FloatSwitchIndicatorLedLow " + DateTime.Now.ToString());

                // Create a handler for the direct method call
                await myDeviceClient.SetMethodHandlerAsync("SetPin_FloatSwitchIndicatorLedMedium", SetPin_FloatSwitchIndicatorLedMedium, this);
                    Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: SetPin_FloatSwitchIndicatorLedMedium " + DateTime.Now.ToString());

                // Create a handler for the direct method call
                await myDeviceClient.SetMethodHandlerAsync("SetPin_FloatSwitchIndicatorLedHigh", SetPin_FloatSwitchIndicatorLedHigh, this);
                    Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: SetPin_FloatSwitchIndicatorLedHigh " + DateTime.Now.ToString());

                    // Create a handler for the direct method call
                    //               await myDeviceClient.SetMethodHandlerAsync("SoundAlarm2", SoundAlarm2, null);


                //});

                Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: Finish Big Task Group " + DateTime.Now.ToString());

                //await myDeviceClient.OpenAsync();

                //Task.Run(async () =>
                //{
                    twin = await myDeviceClient.GetTwinAsync();
                    
                //});

                //Twin twin = new();
                TwinCollection desiredProperties = twin.Properties.Desired;
                //registryManager = RegistryManager.CreateFromConnectionString("HostName=MyIOTHubFeb2019.azure-devices.net;DeviceId=MyAzureID2;SharedAccessKey=ZaF8Ehv4nSW1R5J+/iEX2U/KuQ0JwZVz0jG+y9jcuyE=");
                //registryManager = RegistryManager.CreateFromConnectionString("HostName=MyIOTHubFeb2019.azure-devices.net;SharedAccessKeyName=iothubowner;SharedAccessKey=O61Lh8sR/AKURvN7xo6G05AJzlJsBcG78Fx2TVH8CHY=");
                //HostName=MyIOTHubFeb2019.azure-devices.net;DeviceId=MyAzureID2;SharedAccessKey=ZaF8Ehv4nSW1R5J+/iEX2U/KuQ0JwZVz0jG+y9jcuyE=


                WhileSpeed = twin.Properties.Desired[nameof(WhileSpeed)];
                FloatSpeed = twin.Properties.Desired[nameof(FloatSpeed)];
                SwitchEventAlertTimeDifference = twin.Properties.Desired[nameof(SwitchEventAlertTimeDifference)];
                EnableEmailAlerts = twin.Properties.Desired[nameof(EnableEmailAlerts)];


                //DesiredTimeDelay = twin.Properties.Desired[nameof(DesiredTimeDelay)];
                bool reportedLow = twin.Properties.Reported[nameof(BtnToggleLowIsChecked)];
                bool reportedMiddle = twin.Properties.Reported[nameof(BtnToggleMiddleIsChecked)];
                bool reportedHigh = twin.Properties.Reported[nameof(BtnToggleHighIsChecked)];
                double reportedDelay = twin.Properties.Reported[nameof(MyTaskDelay)];
                lock (_settingsLock)
                {
                    btnToggleLowIsChecked = reportedLow;
                    btnToggleMiddleIsChecked = reportedMiddle;
                    btnToggleHighIsChecked = reportedHigh;
                    myTaskDelay = (reportedDelay < 60) ? 120 : reportedDelay;
                }
                //MyTaskDelay = twin.Properties.Reported[nameof(MyTaskDelay)];

                iHourlyCount = twin.Properties.Reported[nameof(HourlyCount)];
                HourlyAverage1 = twin.Properties.Reported[nameof(HourlyAverage1)];
                HourlyAverage2 = twin.Properties.Reported[nameof(HourlyAverage2)];
                HourlyAverage3 = twin.Properties.Reported[nameof(HourlyAverage3)];
                HourlyAverage4 = twin.Properties.Reported[nameof(HourlyAverage4)];
                HourlyAverage5 = twin.Properties.Reported[nameof(HourlyAverage5)];
                HourlyAverage6 = twin.Properties.Reported[nameof(HourlyAverage6)];

                //registryManager.UpdateTwinAsync("MyAzureID2", twin, "AAAAAAAAAFY=").GetAwaiter();
                // Set reported properties based on actual device settings
                TwinCollection reportedProperties = new();

                //reportedProperties.Contains(nameof(DesiredTimeDelay))
                reportedProperties[nameof(DesiredTimeDelay)] = DesiredTimeDelay;
                reportedProperties[nameof(BtnToggleLowIsChecked)] = BtnToggleLowIsChecked;
                reportedProperties[nameof(BtnToggleMiddleIsChecked)] = BtnToggleMiddleIsChecked;
                reportedProperties[nameof(BtnToggleHighIsChecked)] = BtnToggleHighIsChecked;
                reportedProperties[nameof(HourlyCount)] = 0; //HourlyCount;
                //reportedProperties[nameof(HourlyAverage1)] = 0; //HourlyAverage1;
                //reportedProperties[nameof(HourlyAverage2)] = 0; //HourlyAverage2;
                //reportedProperties[nameof(HourlyAverage3)] = 0; //HourlyAverage3;
                //reportedProperties[nameof(HourlyAverage4)] = 0; //HourlyAverage4;
                //reportedProperties[nameof(HourlyAverage5)] = 0; //HourlyAverage5;
                //reportedProperties[nameof(HourlyAverage6)] = 0; //HourlyAverage6;


                await myDeviceClient.SetDesiredPropertyUpdateCallbackAsync(OnDesiredPropertyChanged, this);
                Console.WriteLine("Sending EventDataBatch: SetMethodHandlerAsync: SetDesiredPropertyUpdateCallbackAsync: OnDesiredPropertyChanged " + DateTime.Now.ToString());

                //Update device twin stored in the cloud
                //await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: reportedProperties);
                //await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: reportedProperties);


                // Create a producer client that you can use to send events to an event hub
                //producerClient = new EventHubBufferedProducerClient(connectionString, eventHubName);
                producerClient = new EventHubProducerClient(connectionString, eventHubName);
                // The failure handler is required and invoked after all allowable
                // retries were applied.

                //producerClient.SendEventBatchFailedAsync += args =>
                //{
                //    Debug.WriteLine($"Publishing failed for { args.EventBatch.Count } events.  Error: '{ args.Exception.Message }'");
                //    return Task.CompletedTask;
                //};

                //// The success handler is optional.

                //producerClient.SendEventBatchSucceededAsync += args =>
                //{
                //    Debug.WriteLine($"{ args.EventBatch.Count } events were published to partition: '{ args.PartitionId }.");
                //    return Task.CompletedTask;
                //};
                List<string> device = new();

                var eventData = new EventData("Hello, Event Hubs!")
                {
                    MessageId = "H1",
                    ContentType = "application/json"
                };

                eventData.Properties.Add("EventType", "com.microsoft.samples.hello-event");
                eventData.Properties.Add("priority", 1);
                eventData.Properties.Add("score", 9.0);

                device.Add("Mobile");

                int partitionId = 0;
                foreach (var eachDevice in device)
                {
                    StringBuilder strBuilder = new();
                    var batchOptions = new CreateBatchOptions()
                    {
                        PartitionId = partitionId.ToString()
                    };
                    using EventDataBatch generateData = await producerClient.CreateBatchAsync(batchOptions);
                    strBuilder.AppendFormat("Search triggered for iPhone 21 from decive {0} ", eachDevice);
                    var eveData = new EventData(Encoding.UTF8.GetBytes(strBuilder.ToString()));
                    // All value should be dynamic  
                    eveData.Properties.Add("UserId", "UserId");
                    eveData.Properties.Add("Location", "Mike Egaan " + DateTime.Now.ToString());
                    eveData.Properties.Add("DeviceType", eachDevice);

                    eveData.Properties.Add("MyTaskDelay", MyTaskDelay);//
                    eveData.Properties.Add("SendEventData", true);
#if RASPBERRY
                    eveData.Properties.Add("NH", PinValueFloatSwitchHigh.ToString());
                    eveData.Properties.Add("NM", PinValueFloatSwitchMedium.ToString());
                    eveData.Properties.Add("NL", PinValueFloatSwitchLow.ToString());
                    eveData.Properties.Add("OH", PinvalueFloatSwitchIndicatorLedLow.ToString());
                    eveData.Properties.Add("OM", PinvalueFloatSwitchIndicatorLedMedium.ToString());
                    eveData.Properties.Add("OL", PinvalueFloatSwitchIndicatorLedHigh.ToString());
#else

                    eveData.Properties.Add("NH", "HIGH");
                    eveData.Properties.Add("NM", "HIGH");
                    eveData.Properties.Add("NL", "HIGH");
                    eveData.Properties.Add("OH", "HIGH");
                    eveData.Properties.Add("OM", "HIGH");
                    eveData.Properties.Add("OL", "HIGH");
#endif
                    generateData.TryAdd(eveData);
                    /////////////////////////////////////////////////////////await producerClient.SendAsync(generateData).ConfigureAwait(false);
                    //Reset partitionId as it can be 0 or 1 as we have define in azure event hub  
                    partitionId++;
                    if (partitionId > 1) partitionId = 0;

                }

                await Task.Delay(1000);
                Console.WriteLine("Sending EventDataBatch " + DateTime.Now.ToString());
                //await producerClient.EnqueueEventAsync(eventData);

                //eventData = new EventData("Goodbye, Event Hubs!")
                //{
                //    MessageId = "G1",
                //    ContentType = "application/json"
                //};

                //eventData.Properties.Add("EventType", "com.microsoft.samples.goodbye-event");
                //eventData.Properties.Add("priority", "17");
                //eventData.Properties.Add("blob", true);

                //await producerClient.EnqueueEventAsync(eventData);
                //await producerClient.SendAsync((IEnumerable<EventData>)eventData);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("MyMain: " + ex.Message);
                Debug.WriteLine("MyMain: " + ex.Message);
                Console.ResetColor();
            }
            finally
            {
               // producerClient.CloseAsync().Wait();
            }


        }

        public void MethodSendEventData(Boolean value)
        {
            SendEventData = value;

        }

        public GpioController gpioController;

        private void WriteIndicatorPin(int pin, PinValue value)
        {
#if RASPBERRY
            GpioController gpio = gpioController;
            if (gpio == null)
            {
                return;
            }

            try
            {
                gpio.Write(pin, value);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("GPIO write: " + ex.Message);
                Console.ResetColor();
            }
#else
            _ = pin;
            _ = value;
#endif
        }

#if RASPBERRY
        //public GpioController Gpio { get; set; } = new GpioController();
#else

#endif

        #region Set_GPIO_PinsNbrs

        private int pin_FloatSwitchLow = 4;
        private int pin_FloatSwitchMedium = 5;
        private int pin_FloatSwitchHigh = 6;
        private int pin_FloatSwitchIndicatorLedLow = 23;
        private int pin_FloatSwitchIndicatorLedMedium = 24;
        private int pin_FloatSwitchIndicatorLedHigh = 25;

        /// <summary>Property - Pin_FloatSwitchHigh is rendered as GPIO Input Pin 
        ///          
        /// <example>
        /// <code>
        /// </code>
        /// <see cref="https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/documentation-comments#code"/>
        /// </example>    
        /// </summary>
        private int Pin_FloatSwitchHigh { get => pin_FloatSwitchHigh; set => pin_FloatSwitchHigh = value; }

        /// <summary>Property - <c>Pin_FloatSwitchHigh</c> is rendered as GPIO Input Pin 
        /// </summary>
        public int Pin_FloatSwitchMedium { get => pin_FloatSwitchMedium; set => pin_FloatSwitchMedium = value; }

        /// <summary>This method changes the point's location by
        ///    the given x- and y-offsets.
        /// <example>For example:
        /// <code>
        ///    Point p = new Point(3,5);
        ///    p.Translate(-1,3);
        /// </code>
        /// results in <c>p</c>'s having the value (2,8).
        /// </example>
        /// </summary>
        /// 
        public int Pin_FloatSwitchLow { get => pin_FloatSwitchLow; set => pin_FloatSwitchLow = value; }
        public int Pin_FloatSwitchIndicatorLedHigh { get => pin_FloatSwitchIndicatorLedHigh; set => pin_FloatSwitchIndicatorLedHigh = value; }
        public int Pin_FloatSwitchIndicatorLedMedium { get => pin_FloatSwitchIndicatorLedMedium; set => pin_FloatSwitchIndicatorLedMedium = value; }
        public int Pin_FloatSwitchIndicatorLedLow { get => pin_FloatSwitchIndicatorLedLow; set => pin_FloatSwitchIndicatorLedLow = value; }

        #endregion

        #region Set_PinvValueProperties
        private PinValue pinValueFloatSwitchLow;
        private PinValue pinValueFloatSwitchMedium;
        private PinValue pinValueFloatSwitchHigh;
        private PinValue pinvalueFloatSwitchIndicatorLedLow;
        private PinValue pinvalueFloatSwitchIndicatorLedMedium;
        private PinValue pinvalueFloatSwitchIndicatorLedHigh;

        public PinValue PinValueFloatSwitchLow { get { return pinValueFloatSwitchLow; } set { pinValueFloatSwitchLow = value; RaisePropertyChanged(); } }
        public PinValue PinValueFloatSwitchMedium { get { return pinValueFloatSwitchMedium; } set { pinValueFloatSwitchMedium = value; RaisePropertyChanged(); } }
        public PinValue PinValueFloatSwitchHigh { get { return pinValueFloatSwitchHigh; } set { pinValueFloatSwitchHigh = value; RaisePropertyChanged(); } }
        public PinValue PinvalueFloatSwitchIndicatorLedLow { get { return pinvalueFloatSwitchIndicatorLedLow; } set { pinvalueFloatSwitchIndicatorLedLow = value; RaisePropertyChanged(); } }
        public PinValue PinvalueFloatSwitchIndicatorLedMedium { get { return pinvalueFloatSwitchIndicatorLedMedium; } set { pinvalueFloatSwitchIndicatorLedMedium = value; RaisePropertyChanged(); } }
        public PinValue PinvalueFloatSwitchIndicatorLedHigh { get { return pinvalueFloatSwitchIndicatorLedHigh; } set { pinvalueFloatSwitchIndicatorLedHigh = value; RaisePropertyChanged(); } }

        #endregion

        private string strFloatSwitchStatusMsg;

        //private readonly int pin_LedPin = 17;
        //private readonly int pin_PIRLedPin = 27;
        //private readonly int pin_PIR_Pin = 16;

        //        private int ledPin;
        //        private int pIR_LedPin;
        //        private int pIR_Pin;

        /// <summary>
        ///     Mike Drives the specified value onto the general purpose I/O (GPIO) pin according
        ///     to the current drive mode for the pin if the pin is configured as an output,
        ///     or updates the latched output value for the pin if the pin is configured as an
        ///     input.
        /// </summary>

        public string StrFloatSwitchStatusMsg { get => strFloatSwitchStatusMsg; set => strFloatSwitchStatusMsg = value; }
        private string GpioMsg { get => gpioMsg; set => gpioMsg = value; }

        #region Display Fields

        #endregion

        private int iHourlyCount = 0;
        private int iHourlyAverage1;
        private int iHourlyAverage2;
        private int iHourlyAverage3;
        private int iHourlyAverage4;
        private int iHourlyAverage5;
        private int iHourlyAverage6;


        public int HourlyCount
        {
            get { return iHourlyCount; }
            set
            {
                iHourlyCount = value; HourlyCountPropertyChanged(DateTime.Now);
            }
        }
        public int HourlyAverage1
        {
            get { return iHourlyAverage1; }
            set { iHourlyAverage1 = value; }
        }
        public int HourlyAverage2
        {
            get { return iHourlyAverage2; }
            set { iHourlyAverage2 = value; }
        }
        public int HourlyAverage3
        {
            get { return iHourlyAverage3; }
            set { iHourlyAverage3 = value; }
        }
        public int HourlyAverage4
        {
            get { return iHourlyAverage4; }
            set { iHourlyAverage4 = value; }
        }
        public int HourlyAverage5
        {
            get { return iHourlyAverage5; }
            set { iHourlyAverage5 = value; }
        }
        public int HourlyAverage6
        {
            get { return iHourlyAverage6; }
            set { iHourlyAverage6 = value; }
        }

        #region btnToggel

        private bool btnToggleHighIsChecked;
        private bool btnToggleMiddleIsChecked;
        private bool btnToggleLowIsChecked;

        public bool BtnToggleHighIsChecked
        {
            get { lock (_settingsLock) { return btnToggleHighIsChecked; } }
            set
            {
                bool changed;
                lock (_settingsLock)
                {
                    changed = btnToggleHighIsChecked != value;
                    if (changed) { btnToggleHighIsChecked = value; }
                }
                if (changed) { RaisePropertyChanged(); }
            }
        }

        public bool BtnToggleMiddleIsChecked
        {
            get { lock (_settingsLock) { return btnToggleMiddleIsChecked; } }
            set
            {
                bool changed;
                lock (_settingsLock)
                {
                    changed = btnToggleMiddleIsChecked != value;
                    if (changed) { btnToggleMiddleIsChecked = value; }
                }
                if (changed) { RaisePropertyChanged(); }
            }
        }

        public bool BtnToggleLowIsChecked
        {
            get { lock (_settingsLock) { return btnToggleLowIsChecked; } }
            set
            {
                bool changed;
                lock (_settingsLock)
                {
                    changed = btnToggleLowIsChecked != value;
                    if (changed) { btnToggleLowIsChecked = value; }
                }
                if (changed) { RaisePropertyChanged(); }
            }
        }

        #endregion

        //private static int ButtonPinNumber;

        #region Miscellaneous

        private bool _isAzureConnected;
        private string _cloudToDeviceLog;

        private string floatSwitchEmailMsg = "";
        private string yesterdayDay;
        private string gpioMsg;

        private string textBlockString;
        private string emailDistributionGroup = "eagan_mike@hotmail.com";

        public bool IsOn { get; set; }

        public bool IsAzureConnected
        {
            get { return _isAzureConnected; }
            set { _isAzureConnected = value; RaisePropertyChanged(); }
        }

        public string CloudToDeviceLog
        {
            get { return _cloudToDeviceLog; }
            set { _cloudToDeviceLog = value; RaisePropertyChanged(); }
        }
        public string TextBlockString
        {
            get { lock (_settingsLock) { return textBlockString; } }
            set { lock (_settingsLock) { textBlockString = value; } RaisePropertyChanged(); }
        }

        /// <summary>
        /// 
        ///     Email Distribution group
        /// </summary>
        public string EmailDistributionGroup
        {
            get { return emailDistributionGroup; }
            set { emailDistributionGroup = value; RaisePropertyChanged(); }
        }

        private double myTaskDelay = 120;
        /// <summary>
        /// 
        ///     Number of Seconds to wait before repeating Condition Test of State
        /// </summary>
        public double MyTaskDelay
        {
            get { lock (_settingsLock) { return myTaskDelay; } }
            set
            {
                bool changed;
                lock (_settingsLock)
                {
                    changed = myTaskDelay != value;
                    if (changed) { myTaskDelay = value; }
                }
                if (changed) { RaisePropertyChanged(); }
            }
        }

        public void MyTaskDelayPropertyChanged([CallerMemberName] string prop = null)
        {
            if (prop != null)
            {
                //Test Comment no meaing at all
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
            }
        }


        private int whileSpeed = 1;
        /// <summary>
        /// 
        ///     Number of Seconds to wait before repeating Condition Test of State
        /// </summary>
        public int WhileSpeed
        {
            get { lock (_settingsLock) { return whileSpeed; } }
            set { lock (_settingsLock) { if (whileSpeed != value) { whileSpeed = value; } } }
        }

        private double floatSpeed = 10;
        /// <summary>
        /// 
        ///     Number of Seconds to wait before repeating Condition Test of State
        /// </summary>
        public double FloatSpeed
        {
            get { lock (_settingsLock) { return floatSpeed; } }
            set { lock (_settingsLock) { if (floatSpeed != value) { floatSpeed = value; } } }
        }

        private Boolean enableEmailAlerts = true;
        /// <summary>
        /// 
        ///     Number of Seconds to wait before repeating Condition Test of State
        /// </summary>
        public Boolean EnableEmailAlerts
        {
            get { lock (_settingsLock) { return enableEmailAlerts; } }
            set { lock (_settingsLock) { if (enableEmailAlerts != value) { enableEmailAlerts = value; } } }
        }

        private double desiredTimeDelay = 60;
        /// <summary>
        /// 
        ///     Number of Seconds to wait before repeating Condition Test of State
        /// </summary>
        public double DesiredTimeDelay
        {
            get { return desiredTimeDelay; }
            set { if (desiredTimeDelay != value) { desiredTimeDelay = value; RaisePropertyChanged(); } }
        }

        public string FloatSwitchEmailMsg
        {
            get { lock (_settingsLock) { return floatSwitchEmailMsg; } }
            set { lock (_settingsLock) { floatSwitchEmailMsg = value; } }
        }

        private string ConsumeFloatSwitchEmailMsg()
        {
            lock (_settingsLock)
            {
                string value = floatSwitchEmailMsg ?? "";
                floatSwitchEmailMsg = "";
                return value;
            }
        }

        public string YesterdayDay
        {
            get { return yesterdayDay; }
            set { yesterdayDay = value; RaisePropertyChanged(); }
        }

        public object TextBlockSlider { get; set; }
        #endregion

        #region switchEventAlerttimeDifference



        private string switchEventAlertTimeDifference = "5";
        private string switchEventAlertTimeDifferenceTop = "5"; //Default Number of minutes to wait before sending Alert email
        private string switchEventAlertTimeDifferenceMiddle = "5"; //Default Number of minutes to wait before sending Alert email
        private string switchEventAlertTimeDifferenceHighErr = "5"; //Default Number of minutes to wait before sending Alert email
        private string switchEventAlertTimeDifferenceHighReset = "5";

        /// <summary>
        /// 
        ///     Number of minutes to wait before sending Alert email
        /// </summary>
        public string SwitchEventAlertTimeDifference
        {
            get { return switchEventAlertTimeDifference; }
            set { switchEventAlertTimeDifference = value; RaisePropertyChanged(); }
        }



        /// <summary>
        /// 
        ///     Number of minutes to wait before sending Alert email
        /// </summary>
        public string SwitchEventAlertTimeDifferenceTop
        {
            get { return switchEventAlertTimeDifferenceTop; }
            set { switchEventAlertTimeDifferenceTop = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 
        ///     Number of minutes to wait before sending Alert email
        /// </summary>
        public string SwitchEventAlertTimeDifferenceMiddle
        {
            get { return switchEventAlertTimeDifferenceMiddle; }
            set { switchEventAlertTimeDifferenceMiddle = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 
        ///     Number of minutes to wait before sending Alert email
        /// </summary>
        public string SwitchEventAlertTimeDifferenceHighErr
        {
            get { return switchEventAlertTimeDifferenceHighErr; }
            set { switchEventAlertTimeDifferenceHighErr = value; RaisePropertyChanged(); }
        }

        /// <summary>
        /// 
        ///     Number of minutes to wait before sending Alert email
        /// </summary>
        public string SwitchEventAlertTimeDifferenceReset
        {
            get { return switchEventAlertTimeDifferenceHighReset; }
            set { switchEventAlertTimeDifferenceHighReset = value; RaisePropertyChanged(); }
        }

        #endregion

        #region alertTriggerd

        //private string alertTriggeredTimeErrLast;
        private string alertTriggeredTimeTop;
        private string alertTriggeredTimeMiddle;
        private string alertTriggeredTimeErr;
        private string alertTriggeredTimeReset;
        private string alertTriggeredTimeTopLast;
        private string alertTriggeredTimeMiddleLast;
        private string alertTriggeredTimeErrLast;
        private string alertTriggeredTimeResetLast;
        //private readonly RegistryManager registryManager;

        //private RegistryManager registryManager;

        public string AlertTriggeredTimeTopLast
        {
            get { return alertTriggeredTimeTopLast; }
            set { alertTriggeredTimeTopLast = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeTop
        {
            get { return alertTriggeredTimeTop; }
            set { alertTriggeredTimeTop = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeMiddleLast
        {
            get { return alertTriggeredTimeMiddleLast; }
            set
            {
                alertTriggeredTimeMiddleLast = value; RaisePropertyChanged();
            }
        }

        public string AlertTriggeredTimeMiddle
        {
            get { return alertTriggeredTimeMiddle; }
            set { alertTriggeredTimeMiddle = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeErrLast
        {
            get { return alertTriggeredTimeErrLast; }
            set { alertTriggeredTimeErrLast = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeErr
        {
            get { return alertTriggeredTimeErr; }
            set { alertTriggeredTimeErr = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeResetLast
        {
            get { return alertTriggeredTimeResetLast; }
            set { alertTriggeredTimeResetLast = value; RaisePropertyChanged(); }
        }

        public string AlertTriggeredTimeReset
        {
            get { return alertTriggeredTimeReset; }
            set { alertTriggeredTimeReset = value; RaisePropertyChanged(); }
        }

        public bool SendEventData { get => sendEventData; set => sendEventData = value; }
        public DateTime LastPointInTime { get => lastPointInTime; private set => lastPointInTime = value; }

        //public MainPage RootPage { get => rootPage; set => rootPage = value; }

        #endregion

        public void MainViewModel()
        {

            //DeviceClient = DeviceClient.Create(IotHubUri, new DeviceAuthenticationWithRegistrySymmetricKey(DeviceId, DeviceKey));
            EmailDistributionGroup = "eagan_mike@hotmail.com";

            //topicCredentials = new TopicCredentials(topicKey);
            //client = new EventGridClient(topicCredentials);

            //            Twin twin = await _moduleClient.GetTwinAsync().ConfigureAwait(false);
            //using (var manager = RegistryManager.CreateFromConnectionString("Your IoT Hub ConnectionString"))
            //{
            //   var twin = await manager.GetTwinAsync("your device id");
            //   twin.Properties.Desired["YourProperty"] = "some value";
            //   await manager.UpdateTwinAsync(twin.DeviceId, twin, twin.ETag);
            //}            
            if (null != gpioController)
            {
                try
                {
                gpioController.OpenPin(Pin_FloatSwitchLow);
                gpioController.SetPinMode(Pin_FloatSwitchLow, PinMode.InputPullUp);
                gpioController.RegisterCallbackForPinValueChangedEvent(Pin_FloatSwitchLow, PinEventTypes.Rising, Pin_FloatSwitchLow_ValueChanged);
                //Pin_FloatSwitchHigh = gpioController.OpenPin(6);
                //Pin_FloatSwitchHigh.SetDriveMode(GpioPinDriveMode.InputPullUp);  // GpioPinDriveMode.InputPullUp
                //Pin_FloatSwitchHigh.DebounceTimeout = TimeSpan.FromSeconds(2);

                gpioController.OpenPin(pin_FloatSwitchIndicatorLedLow);
                gpioController.SetPinMode(pin_FloatSwitchIndicatorLedLow, PinMode.Output);
                gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                gpioController.RegisterCallbackForPinValueChangedEvent(pin_FloatSwitchIndicatorLedLow, PinEventTypes.Rising | PinEventTypes.Falling, Pin_FloatSwitchIndicatorLedLow_ValueChanged);
                //gpioController.RegisterCallbackForPinValueChangedEvent(pin_FloatSwitchIndicatorLedLow, PinEventTypes.Falling, Pin_FloatSwitchIndicatorLedLow_ValueChanged);
                //Pin_FloatSwitchIndicatorLedLow = GpioController.OpenPin(23);
                //Pin_FloatSwitchIndicatorLedLow.SetDriveMode(GpioPinDriveMode.Output);
                //Pin_FloatSwitchIndicatorLedLow.DebounceTimeout = TimeSpan.FromSeconds(1);
                //Pin_FloatSwitchIndicatorLedLow.Write(GpioPinValue.Low);

                gpioController.OpenPin(Pin_FloatSwitchMedium);
                gpioController.SetPinMode(Pin_FloatSwitchMedium, PinMode.InputPullUp);
                gpioController.RegisterCallbackForPinValueChangedEvent(Pin_FloatSwitchMedium, PinEventTypes.Rising, Pin_FloatSwitchMedium_ValueChanged);
                //Pin_FloatSwitchMedium = GpioController.OpenPin(5);
                //Pin_FloatSwitchMedium.SetDriveMode(GpioPinDriveMode.InputPullUp); // GpioPinDriveMode.InputPullUp
                //Pin_FloatSwitchMedium.DebounceTimeout = TimeSpan.FromSeconds(2);

                gpioController.OpenPin(pin_FloatSwitchIndicatorLedMedium);
                gpioController.SetPinMode(pin_FloatSwitchIndicatorLedMedium, PinMode.Output);
                gpioController.Write(pin_FloatSwitchIndicatorLedMedium, PinValue.Low);
                gpioController.RegisterCallbackForPinValueChangedEvent(pin_FloatSwitchIndicatorLedMedium, PinEventTypes.Rising | PinEventTypes.Falling, Pin_FloatSwitchIndicatorLedMedium_ValueChanged);
                //Pin_FloatSwitchIndicatorLedMedium = GpioController.OpenPin(24);
                //Pin_FloatSwitchIndicatorLedMedium.SetDriveMode(GpioPinDriveMode.Output);
                //Pin_FloatSwitchIndicatorLedMedium.DebounceTimeout = TimeSpan.FromSeconds(1);
                //Pin_FloatSwitchIndicatorLedMedium.Write(GpioPinValue.Low);

                gpioController.OpenPin(Pin_FloatSwitchHigh);
                gpioController.SetPinMode(Pin_FloatSwitchHigh, PinMode.InputPullUp);
                gpioController.RegisterCallbackForPinValueChangedEvent(Pin_FloatSwitchHigh, PinEventTypes.Rising, Pin_FloatSwitchHigh_ValueChanged);
                //Pin_FloatSwitchLow = GpioController.OpenPin(4);
                //Pin_FloatSwitchLow.SetDriveMode(GpioPinDriveMode.InputPullUp);  // GpioPinDriveMode.InputPullUp
                //Pin_FloatSwitchLow.DebounceTimeout = TimeSpan.FromSeconds(2);

                gpioController.OpenPin(pin_FloatSwitchIndicatorLedHigh);
                gpioController.SetPinMode(pin_FloatSwitchIndicatorLedHigh, PinMode.Output);
                gpioController.Write(pin_FloatSwitchIndicatorLedHigh, PinValue.Low);
                gpioController.RegisterCallbackForPinValueChangedEvent(pin_FloatSwitchIndicatorLedHigh, PinEventTypes.Rising | PinEventTypes.Falling, Pin_FloatSwitchIndicatorLedHigh_ValueChanged);
                //Pin_FloatSwitchIndicatorLedHigh = GpioController.OpenPin(25);
                //Pin_FloatSwitchIndicatorLedHigh.SetDriveMode(GpioPinDriveMode.Output);
                //Pin_FloatSwitchIndicatorLedHigh.DebounceTimeout = TimeSpan.FromSeconds(1);
                //Pin_FloatSwitchIndicatorLedHigh.Write(GpioPinValue.Low);

                //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                //gpioController.Write(pin_FloatSwitchIndicatorLedMedium, PinValue.Low);
                //gpioController.Write(pin_FloatSwitchIndicatorLedHigh, PinValue.Low);


                gpioController.OpenPin(17);
                gpioController.OpenPin(27);
                gpioController.OpenPin(16);

                gpioController.SetPinMode(17, PinMode.Output);
                //LedPin.SetDriveMode(GpioPinDriveMode.Output);
                //LedPin.DebounceTimeout = TimeSpan.FromSeconds(1);   //NOT Needed When GPIOPinDrive type Output State

                gpioController.SetPinMode(27, PinMode.Output);
                //PIR_LedPin.SetDriveMode(GpioPinDriveMode.Output);
                //PIR_LedPin.DebounceTimeout = TimeSpan.FromSeconds(1);  // NOT Needed When GPIOPinDrive type Output State

                gpioController.SetPinMode(16, PinMode.Output);
                //PIR_Pin.SetDriveMode(GpioPinDriveMode.Input);
                //PIR_Pin.DebounceTimeout = TimeSpan.FromSeconds(1);

                //if (Pin_FloatSwitchHigh) { Pin_FloatSwitchHigh.Write(GpioPinValue.Low)};

                //RunSampleAsync().GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("GPIO setup failed, continuing without pins: " + ex.Message);
                    Debug.WriteLine("GPIO setup failed: " + ex.Message);
                    Console.ResetColor();
                    try { gpioController.Dispose(); } catch (Exception) { }
                    gpioController = null;
                }
            }

            //if (FloatSwitchStatusAlertWatch() == null)
            //{   //This if may not be neeed
            //    var t = FloatSwitchStatusAlertWatch();
            //    t.Start();
            //};

        }

        #region FloatSwitchesValueChanged
        private void Pin_FloatSwitchLow_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {

                // Cool Stuff                    PinValueChangedEventArgs pinValueChangedEventArgs1 = new(pinValueChangedEventArgs.ChangeType,pin_FloatSwitchHigh);
                // Cool Stuff                    Pin_FloatSwitchIndicatorLedLow_ValueChanged(sender, pinValueChangedEventArgs: pinValueChangedEventArgs1);
                PinValueFloatSwitchLow = gpioController.Read(pinValueChangedEventArgs.PinNumber);

                Console.ForegroundColor = (PinValueFloatSwitchLow == PinValue.High) ? ConsoleColor.Green : ConsoleColor.Red;

                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinValueFloatSwitchLow);
                //Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinValueFloatSwitchLow}");

                Console.ResetColor();

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;
                    if (PinValueFloatSwitchLow == PinValue.High)  // ***  Floatswitch Open
                    {
                        gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                        //BtnToggleLowIsChecked = false;
                        //HourlyCount = HourlyCount;

                    }
                    else                                    // *** Floatswitch Closed
                    {
                        //if (BtnToggleLowIsChecked == false)
                        //{
                            gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.High);
                            //BtnToggleLowIsChecked = true;

                            //HourlyCount += 1;
                        //}
                        //gpioController.Write((int)sender, PinValue.High);  // *** Reason Floatswitch Close
                    }
                }
                //SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);
                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();
        }

        private void Pin_FloatSwitchIndicatorLedLow_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {
                PinvalueFloatSwitchIndicatorLedLow = gpioController.Read(pinValueChangedEventArgs.PinNumber);

                Console.ForegroundColor = (PinvalueFloatSwitchIndicatorLedLow == PinValue.Low) ? ConsoleColor.Green : ConsoleColor.Red;


                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinvalueFloatSwitchIndicatorLedLow);
                //Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinvalueFloatSwitchIndicatorLedLow}");

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;

                    if (PinvalueFloatSwitchIndicatorLedLow == PinValue.High)  // ***  Floatswitch Open
                    {
                        //GpioMsg = "PIR_Activated";
                        //PirLEDStatus = true;
                        //BtnToggleLowIsChecked = false;
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                        //gpioController.Write((int)sender, PinValue.Low);   // ***  Reason Floatswitch is Open

                        //if (BtnToggleLowIsChecked == false)
                        //{
                            //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.High);
                            BtnToggleLowIsChecked = true;
                            HourlyCount += 1;
                        //}
                    }
                    else                                    // *** Floatswitch Closed
                    {
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);

                        BtnToggleLowIsChecked = false;
                        HourlyCount = HourlyCount;

                    }
                }
                //await SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);
                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();
        }

        private void Pin_FloatSwitchMedium_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {
                PinValueFloatSwitchMedium = gpioController.Read(pinValueChangedEventArgs.PinNumber);

                Console.ForegroundColor = (PinValueFloatSwitchMedium == PinValue.High) ? ConsoleColor.Green : ConsoleColor.Red;

                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinValueFloatSwitchMedium);
                //Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinValueFloatSwitchMedium}");

                Console.ResetColor();

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;
                    if (PinValueFloatSwitchMedium == PinValue.High)  // ***  Floatswitch Open
                    {
                        //GpioMsg = "PIR_Activated";
                        //PirLEDStatus = true;
                        BtnToggleMiddleIsChecked = false;
                        gpioController.Write(pin_FloatSwitchIndicatorLedMedium, PinValue.Low);
                        //gpioController.Write((int)sender, PinValue.Low);   // ***  Reason Floatswitch is Open
                    }
                    else                                    // *** Floatswitch Closed
                    {
                        BtnToggleMiddleIsChecked = true;
                        gpioController.Write(pin_FloatSwitchIndicatorLedMedium, PinValue.High);
                        //gpioController.Write((int)sender, PinValue.High);  // *** Reason Floatswitch Close
                    }
                }
                //await SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);
                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();

        }

        private void Pin_FloatSwitchIndicatorLedMedium_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {
                PinvalueFloatSwitchIndicatorLedMedium = gpioController.Read(pinValueChangedEventArgs.PinNumber);
                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinvalueFloatSwitchIndicatorLedMedium);
               // Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinvalueFloatSwitchIndicatorLedMedium}");

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;

                    if (PinvalueFloatSwitchIndicatorLedMedium == PinValue.High)  // ***  Floatswitch Open
                    {
                        //GpioMsg = "PIR_Activated";
                        //PirLEDStatus = true;
                        //BtnToggleLowIsChecked = false;
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                        //gpioController.Write((int)sender, PinValue.Low);   // ***  Reason Floatswitch is Open

                    }
                    else                                    // *** Floatswitch Closed
                    {
                        //BtnToggleLowIsChecked = true;
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.High);
                        //gpioController.Write((int)sender, PinValue.High);  // *** Reason Floatswitch Close

                    }
                }
                //await SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);

                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();
        }

        private void Pin_FloatSwitchHigh_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {
                PinValueFloatSwitchHigh = gpioController.Read(pinValueChangedEventArgs.PinNumber);

                Console.ForegroundColor = (PinValueFloatSwitchHigh == PinValue.High) ? ConsoleColor.Green : ConsoleColor.Red;

                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinValueFloatSwitchHigh);
                //Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinValueFloatSwitchHigh}");

                Console.ResetColor();

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;
                    if (PinValueFloatSwitchHigh == PinValue.High)  // ***  Floatswitch Open
                    {

                        //GpioMsg = "PIR_Activated";
                        //PirLEDStatus = true;
                        BtnToggleHighIsChecked = false;
                        gpioController.Write(pin_FloatSwitchIndicatorLedHigh, PinValue.Low);
                        //gpioController.Write((int)sender, PinValue.Low);   // ***  Reason Floatswitch is Open
                    }
                    else                                    // *** Floatswitch Closed
                    {
                        BtnToggleHighIsChecked = true;
                        gpioController.Write(pin_FloatSwitchIndicatorLedHigh, PinValue.High);
                        //gpioController.Write((int)sender, PinValue.High);  // *** Reason Floatswitch Close

                    }
                }
                //await SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);
                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();
        }

        private void Pin_FloatSwitchIndicatorLedHigh_ValueChanged(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            try
            {
                PinvalueFloatSwitchIndicatorLedHigh = gpioController.Read(pinValueChangedEventArgs.PinNumber);
                Console.WriteLine(DateTime.Now + " " + pinValueChangedEventArgs.PinNumber + " pin = " + PinvalueFloatSwitchIndicatorLedHigh);
                //Debug.WriteLine($"{DateTime.Now}  { pinValueChangedEventArgs.PinNumber }  pin = { PinvalueFloatSwitchIndicatorLedHigh}");

                try
                {
                    //PinValue FloatSwitchStatus = sender.Read(); //"Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString()

                    // StrFloatSwitchStatusMsg = "Float Switch High Status: " + FloatSwitchStatus.ToString() + "; Time: " + DateTime.Now.ToString();
                    // TextBlockString = StrFloatSwitchStatusMsg;

                    if (PinvalueFloatSwitchIndicatorLedHigh == PinValue.High)  // ***  Floatswitch Open
                    {
                        //GpioMsg = "PIR_Activated";
                        //PirLEDStatus = true;
                        //BtnToggleLowIsChecked = false;
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.Low);
                        //gpioController.Write((int)sender, PinValue.Low);   // ***  Reason Floatswitch is Open

                    }
                    else                                    // *** Floatswitch Closed
                    {
                        //BtnToggleLowIsChecked = true;
                        //gpioController.Write(pin_FloatSwitchIndicatorLedLow, PinValue.High);
                        //gpioController.Write((int)sender, PinValue.High);  // *** Reason Floatswitch Close

                    }
                }
                //await SendDeviceToCloudMessagesAsync();
                catch (Exception ex)
                {
                    // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                    // () =>
                    // {
                    Debug.WriteLine(ex.Message);
                    // });
                }
            }
            catch (Exception ex)
            {
                // await Windows.ApplicationModel.Core.CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal,
                // () =>
                // {
                Debug.WriteLine(ex.Message);
                // });
            }
            finally
            {
                //Turn the LED Status Light on - we're ready for another picture
                //LightPIR_LED(false);
            }
            //throw new NotImplementedException();
        }

        #endregion

        public async Task FloatSwitchStatusAlertWatch(CancellationToken cancellationToken = default)
        //public void FloatSwitchStatusAlertWatch()
        {
            bool AlertTriggeredReset = false;
            bool AlertTriggeredMiddle = false;
            bool AlertTriggeredTop = false;
            bool AlertTriggeredErr = false;

            //int AlertDailyCounterLow = 0;
            int AlertDailyCounterReset = 0;
            int AlertDailyCounterLow = 0;
            int AlertDailyCounterMiddle = 0;
            int AlertDailyCounterHigh = 0;
            int AlertDailyCounterErr = 0;
            bool isParsable;
            int StrToInt;

            // Define dates.
            DateTime SwitchEventTime;
            DateTime SwitchEventAlertTimeReset = DateTime.Now;
            DateTime SwitchEventAlertTimeTop = DateTime.Now;
            DateTime SwitchEventAlertTimeMiddle = DateTime.Now;
            DateTime SwitchEventAlertTimeErr = DateTime.Now;

            AlertTriggeredTimeReset = "";
            AlertTriggeredTimeMiddle = "";
            AlertTriggeredTimeTop = "";
            AlertTriggeredTimeErr = "";

            switchEventAlertTimeDifferenceTop = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
            switchEventAlertTimeDifferenceMiddle = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
            switchEventAlertTimeDifferenceHighErr = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
            switchEventAlertTimeDifferenceHighReset = SwitchEventAlertTimeDifference;



            while (!cancellationToken.IsCancellationRequested)
            {

                switchEventAlertTimeDifferenceTop = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
                switchEventAlertTimeDifferenceMiddle = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
                switchEventAlertTimeDifferenceHighErr = SwitchEventAlertTimeDifference; //Default Number of minutes to wait before sending Alert email
                switchEventAlertTimeDifferenceHighReset = SwitchEventAlertTimeDifference;

                try
                {
                    SwitchEventTime = DateTime.Now;

                    if (BtnToggleMiddleIsChecked == false & BtnToggleHighIsChecked == false)
                    {
                        // Condition1 is true.
                        // Sub Pump is working

                        StrFloatSwitchStatusMsg = "All Float Switches, Low Time: " + DateTime.Now.ToString();
                        TextBlockString = StrFloatSwitchStatusMsg;

                        if (AlertTriggeredMiddle == true | AlertTriggeredTop == true | AlertTriggeredErr == true)
                        {
                            AlertTriggeredMiddle = false;
                            AlertTriggeredTop = false;
                            AlertTriggeredErr = false;

                            //SwitchEventAlertTimeReset = SwitchEventTime;
                            //if(AlertTriggeredReset == false) { AlertTriggeredTimeResetLast = AlertTriggeredTimeReset; }
                            SwitchEventAlertTimeReset = SwitchEventTime;
                            AlertTriggeredReset = true;
                            AlertTriggeredTimeResetLast = AlertTriggeredTimeReset;
                            AlertDailyCounterReset += 1;

                            AlertTriggeredTimeReset = SwitchEventAlertTimeReset.ToString();

                            await SendEventsToTopic();
                        }
                        else
                        {
                            isParsable = Int32.TryParse(SwitchEventAlertTimeDifferenceReset, out StrToInt);
                            //isParsable = false; // remove this line after interval.minutes is greater than 60 minutes is fighured out

                            if (isParsable)
                            {
                                //SwitchEventAlertTimeMiddle = new DateTime();
                                TimeSpan interval = SwitchEventTime - SwitchEventAlertTimeReset;
                                if (interval.Minutes >= StrToInt)
                                {

                                    // this needs worked when interval.minutes is greater than 60 minutes 
                                    AlertTriggeredReset = false;
                                }
                                else
                                {
                                    AlertTriggeredReset = true;
                                }

                                if (AlertTriggeredReset == false)
                                {
                                    AlertTriggeredReset = true;
                                    SwitchEventAlertTimeReset = SwitchEventTime;
                                    AlertTriggeredTimeResetLast = AlertTriggeredTimeReset;
                                    AlertDailyCounterReset += 1;

                                    AlertTriggeredTimeReset = SwitchEventAlertTimeReset.ToString();
                                    //await SendEventsToTopic();
                                }

                            }
                        }

                    }

                    if (BtnToggleMiddleIsChecked == true & BtnToggleHighIsChecked == false)
                    {
                        // Condition1 is false and Condition2 is true.
                        // Float switch Medium appears to have fault and Float Switch Hign sees potential flooding
                        // Send Alarm - Total Failue

                        StrFloatSwitchStatusMsg = "Float switch Medium appears to indicate potential flooding;  Time: " + DateTime.Now.ToString();
                        TextBlockString = StrFloatSwitchStatusMsg;

                        isParsable = Int32.TryParse(SwitchEventAlertTimeDifferenceMiddle, out StrToInt);
                        if (isParsable)
                        {
                            TimeSpan interval = SwitchEventTime - SwitchEventAlertTimeMiddle;
                            if (interval.Minutes >= StrToInt)
                            {
                                AlertTriggeredMiddle = false;
                            }
                            if (AlertTriggeredMiddle == false)
                            {
                                AlertTriggeredMiddle = true;
                                SwitchEventAlertTimeMiddle = SwitchEventTime;
                                AlertTriggeredTimeMiddleLast = AlertTriggeredTimeMiddle;
                                AlertDailyCounterMiddle += 1;

                                AlertTriggeredTimeMiddle = SwitchEventAlertTimeMiddle.ToString();
                                await SendEventsToTopic();
                            }

                        }
                    }

                    if (BtnToggleMiddleIsChecked == true & BtnToggleHighIsChecked == true)
                    {
                        // Condition1 and Condition2 are false. Condition3 and Condition4 are true.
                        // Float switch Medium indicationg Initial failure
                        // Send Alarm - Initial Failue

                        StrFloatSwitchStatusMsg = "Float switch Medium & High are indicating Major flooding;  Time: " + DateTime.Now.ToString();
                        TextBlockString = StrFloatSwitchStatusMsg;

                        isParsable = Int32.TryParse(SwitchEventAlertTimeDifferenceTop, out StrToInt);
                        if (isParsable)
                        {
                            TimeSpan interval = SwitchEventTime - SwitchEventAlertTimeTop;
                            if (interval.Minutes >= StrToInt)
                            {
                                AlertTriggeredTop = false;
                            }
                            if (AlertTriggeredTop == false)
                            {
                                AlertTriggeredTop = true;
                                SwitchEventAlertTimeTop = SwitchEventTime;
                                AlertTriggeredTimeTopLast = AlertTriggeredTimeTop;
                                AlertDailyCounterHigh += 1;

                                AlertTriggeredTimeTop = SwitchEventAlertTimeTop.ToString();
                                await SendEventsToTopic();
                            }
                        }
                    }

                    if (BtnToggleMiddleIsChecked == false & BtnToggleHighIsChecked == true)
                    {
                        // Condition1, Condition2, and Condition3 are false.
                        StrFloatSwitchStatusMsg = "Not Sure here;  Time: " + DateTime.Now.ToString();
                        TextBlockString = StrFloatSwitchStatusMsg;

                        isParsable = Int32.TryParse(SwitchEventAlertTimeDifferenceHighErr, out StrToInt);
                        if (isParsable)
                        {
                            TimeSpan interval = SwitchEventTime - SwitchEventAlertTimeErr;
                            if (interval.Minutes >= StrToInt)
                            {
                                AlertTriggeredErr = false;
                            }

                            if (AlertTriggeredErr == false)
                            {
                                AlertTriggeredErr = true;
                                SwitchEventAlertTimeErr = SwitchEventTime;
                                AlertTriggeredTimeErrLast = AlertTriggeredTimeErr;
                                AlertDailyCounterErr += 1;

                                AlertTriggeredTimeErr = SwitchEventAlertTimeErr.ToString();
                                await SendEventsToTopic();
                            }
                        }
                    }

                    if (YesterdayDay != SwitchEventTime.Day.ToString() & "8" != SwitchEventTime.Hour.ToString()) // 'Hour' defaults to 24-hour clock0800 AM 
                    {   // Send daily Alert Status Count Email
                        YesterdayDay = SwitchEventTime.Day.ToString();

                        StrFloatSwitchStatusMsg = "Daily Report;  Time: " + DateTime.Now.ToString();
                        TextBlockString = StrFloatSwitchStatusMsg;

                        AlertDailyCounterReset = 0;
                        AlertDailyCounterLow = 0;
                        AlertDailyCounterMiddle = 0;
                        AlertDailyCounterHigh = 0;
                        AlertDailyCounterErr = 0;

                        //await SendEventsToTopic();

                    }

                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("FloatSwitchStatusAlertWatch: " + ex.Message);
                    Debug.WriteLine("FloatSwitchStatusAlertWatch: " + ex.Message);
                    Console.ResetColor();
                }
                finally
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("FloatSwitchStatusAlertWatch - Still Running " + DateTime.Now.ToString());
                    //Task task3 = InitializeDeviceState();

                    // this task runs all the time with Delay as defined below
                    //Thread.Sleep((Int32)(FloatSpeed * 1000));
                    //await Task.Delay((Int32)(MyTaskDelay * 1000));//
                    await Task.Delay(LoopTiming.DelayForSeconds(FloatSpeed), cancellationToken);

                    //tsFloat = Task.Run(() => {
                    //    Task.Delay((int)(WhileSpeed * 1000)).Wait();
                    //});

                    //tsFloat.Wait();

                }
            }
        }

        /// <summary>
        /// Send events to Event Grid Topic.
        /// </summary>
        public async Task SendEventsToTopic()
        {
            try
            {
                string emailMsg = ConsumeFloatSwitchEmailMsg();
                string msgEmailSub = (StrFloatSwitchStatusMsg != null && StrFloatSwitchStatusMsg.Length > 0) ? StrFloatSwitchStatusMsg : "This email is being generated via a Test Event from the application";

                //List<UserDetails> details = new List<UserDetails>();
                List<EventGridEvent> eventsList = new();
                eventsList.Add(new EventGridEvent()
                {

                    Id = Guid.NewGuid().ToString(),
                    EventType = "Subpump.Status.Alert",
                    Data = new ContosoItemReceivedEventData()
                    {
                        Emailbody = DateTime.Now.ToString("HH:mm:ss") + msgEmailSub,
                        Emailsubject = emailMsg.Length > 0 ? emailMsg : "FloatSwitch Status Warning",
                        //emaildistribution = "eagan_mike@hotmail.com; 8124994801@txt.att.net; 8126987932@vtext.net"
                        Emaildistribution = EmailDistributionGroup //"eagan_mike@hotmail.com; 8124994801@txt.att.net"
                    },
                    EventTime = DateTime.Now,
                    Subject = "FloatSwitch",
                    DataVersion = "2.0"
                });

                //userdetails user = new userdetails();
                //details.Add(new userdetails { emailsubject = "FlostSwitch Status Warning", emailbody = FloatSwitchEmailMsg, eventtime = DateTime.Now.ToString() });
                if (EnableEmailAlerts)
                {
                    await client.PublishEventsAsync(topicHostname, eventsList);
                    Console.Write("SendEventsToTopic::Published events to Event Grid topic. " + DateTime.Now.ToString());
                }



                Console.Write(StrFloatSwitchStatusMsg);

                Console.ResetColor();


                //Console.ReadLine();

                //var telemetryDataPoint = new
                //{
                //    emailbody = "This is a message within my Float Switch Email Warning",
                //    emailsubject = "FlostSwitch",
                //    //eventtime = DateTime.Now.ToString()
                //};
                //var messageString = JsonConvert.SerializeObject(telemetryDataPoint);
                //var message = new Message(Encoding.ASCII.GetBytes(messageString));


                //// Create a HTTP client which we will use to post to the Event Grid Topic
                //var httpClient = new HttpClient();

                //// Add key in the request headers
                //httpClient.DefaultRequestHeaders.Add("aeg-sas-key", KEY);

                //// Event grid expects event data as JSON
                ////string json = JsonConvert.SerializeObject(FloatSwitchEmailMsg);

                //// Create request which will be sent to the topic
                ////StringContent content = new StringContent(JsonConvert.SerializeObject(details), Encoding.UTF8, "application/json");
                ////var content = new StringContent(JsonConvert.SerializeObject(telemetryDataPoint), Encoding.UTF8, "application/json");
                //var content = new StringContent(JsonConvert.SerializeObject(telemetryDataPoint), Encoding.UTF8);

                //// Send request
                //Console.WriteLine("Sending event to Event Grid...");
                //HttpResponseMessage result = await httpClient.PostAsync(TOPIC_ENDPOINT, content);

                //// Show result
                //Console.WriteLine($"Event sent with result: {result.ReasonPhrase}");
                //Console.WriteLine();

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("SendEventToTopic: " + ex.Message);
                Debug.WriteLine("SendEventToTopic: " + ex.Message);
                Console.ResetColor();
            }
            finally { }

        }

        #region PropertChangeEvents

        public void RaisePropertyChanged([CallerMemberName] string prop = null)
        {
            try
            {
                if (prop != null)
                {
                    //if (prop == "BtnToggleMiddleIsChecked" || prop == "BtnToggleHighIsChecked" )
                    if (prop == "BtnToggleLowIsChecked" || prop == "BtnToggleMiddleIsChecked" || prop == "BtnToggleHighIsChecked" || prop == "MyTaskDelay")
                    {
                        TwinCollection twin2 = new();

                        switch (prop)
                        {
                            case "BtnToggleLowIsChecked":
                                twin2[nameof(BtnToggleLowIsChecked)] = BtnToggleLowIsChecked;
                                break;

                            case "BtnToggleMiddleIsChecked":
                                twin2[nameof(BtnToggleMiddleIsChecked)] = BtnToggleMiddleIsChecked;
                                break;

                            case "BtnToggleHighIsChecked":
                                twin2[nameof(BtnToggleHighIsChecked)] = BtnToggleHighIsChecked;
                                break;

                            case "MyTaskDelay":
                                twin2[nameof(MyTaskDelay)] = MyTaskDelay;
                                break;

                                //default:
                                //  break;
                        }

                        //Task TaskAwaiter = myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2);
                        Observe(myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2));
                        //tsk1.Wait();

                        //TaskAwaiter.Wait();
                    }
                    //Test Comment no meaing at all
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("RaisePropertyChanged: " + ex.Message);
                Debug.WriteLine("RaisePropertyChanged: " + ex.Message);
                Console.ResetColor();
            }

        }
        public void HourlyCountPropertyChanged(DateTime CurrTime, [CallerMemberName] string prop = null)
        {
            try
            {

                if (prop == "HourlyCount")
                {
                    if (iHourlyCount != 0)
                    {
                        TwinCollection twin2 = new();
                        //twin2.Properties.Reported[nameof(HourlyCount)] = HourlyCount;

                        //Random r = new();
                        // creating object of TimeSpan
                        //TimeSpan ts = new TimeSpan(0, r.Next(0, 72), 0, 0);
                        //TimeSpan ts = new(0, 1, 0, 0);
                        //var Ampm = (CurrTime.Subtract(ts)).ToString("tt");
                        //DateTime PastTime = (CurrTime.Subtract(ts));

                        //LastPointInTime = CurrTime.AddHours(1);
                        // Compare dates
                        //
                        // Compare today to past time
                        //int comparison = CurrTime.CompareTo(LastPointInTime.AddSeconds(15));
                        //CurrTime.AddSeconds(11).CompareTo(LastPointInTime);
                        twin2[nameof(MyTaskDelay)] = MyTaskDelay;
                        twin2[nameof(DesiredTimeDelay)] = DesiredTimeDelay;
                        twin2[nameof(BtnToggleLowIsChecked)] = BtnToggleLowIsChecked;
                        //twin2.Properties.Reported[nameof(BtnToggleMiddleIsChecked)] = BtnToggleMiddleIsChecked;
                        //twin2.Properties.Reported[nameof(BtnToggleHighIsChecked)] = BtnToggleHighIsChecked;

                        string HAC_Name = HourlyAverageClasses.First().Name.ToString();

                        if (DateTime.Compare(DateTime.Now, LastPointInTime.AddMinutes(DesiredTimeDelay)) > 0)
                        {

                            //List<HourlyAverageClass> HourlyAverageClasses2 = new List<HourlyAverageClass>();
                            //HourlyAverageClasses2 = new List<HourlyAverageClass>();
                            //string HAC_Name = HourlyAverageClasses2.First().Name.ToString();
                            //HourlyAverageClasses2.First()
                            //string v = nameof(HourlyAverageClasses2.First().Name);
                            //HourlyAverage6 = iHourlyAverage5;
                            //HourlyAverage5 = iHourlyAverage4;
                            //HourlyAverage4 = iHourlyAverage3;
                            //HourlyAverage3 = iHourlyAverage2;
                            //HourlyAverage2 = iHourlyAverage1;

                            twin2[HAC_Name] = HourlyCount;


                            HourlyAverageClasses.Add(new HourlyAverageClass() { Name = HAC_Name, HourlyAverageShiftTime = DateTime.Now });
                            HourlyAverageClasses.Remove(HourlyAverageClasses.First());

                            //HourlyAverage1 = iHourlyCount;
                            iHourlyCount = 0;
                            LastPointInTime = CurrTime;
                        }

                        twin2[nameof(HourlyCount)] = HourlyCount;
                        //twin2.Properties.Reported[nameof(HourlyAverage2)] = HourlyAverage2;
                        //twin2.Properties.Reported[nameof(HourlyAverage3)] = HourlyAverage3;
                        //twin2.Properties.Reported[nameof(HourlyAverage4)] = HourlyAverage4;
                        //twin2.Properties.Reported[nameof(HourlyAverage5)] = HourlyAverage5;
                        //twin2.Properties.Reported[nameof(HourlyAverage6)] = HourlyAverage6;


                        //Update device twin stored in the cloud
                        Observe(myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2));
                        

                        //Task TaskAwaiter = myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: (TwinCollection)twin2.Properties.Reported);
                        //TaskAwaiter.Wait();

                    }
                }
                if (prop != null)
                {                 //Test Comment no meaing at all
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("HourlyCountPropertyChanged: " + ex.Message);
                Debug.WriteLine("HourlyCountPropertyChanged: " + ex.Message);
                Console.ResetColor();
            }

        }


        private void PinChangeEventHandler(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            Debug.Write($"Interrupt Thread:{Environment.CurrentManagedThreadId}");

            if (pinValueChangedEventArgs.ChangeType == PinEventTypes.Rising)
            {
#if RASPBERRY
                //if (Gpio.Read((int)sender) == PinValue.Low)
                //{
                //    Gpio.Write((int)sender, PinValue.High);
                //    //Gpio..Write(pin, ((ledOn) ? PinValue.High : PinValue.Low));
                //}
                //else
                //{
                //    Gpio.Write((int)sender, PinValue.Low);
                //}
                //Thread.Sleep(1000);  //Provide time for IO status to Change
#endif

            }
            throw new NotImplementedException();
        }

        #endregion

        readonly CancellationTokenSource source = new();
        //private static readonly double s_telemetryInterval;
        private DateTime lastPointInTime = DateTime.Now;

        public void SendDeviceToCloudMessages()
        //public async Task<Task> SendDeviceToCloudMessagesAsync()
        {
            try
            {
                TwinCollection twin2 = new();
#if BUTTONS
                BtnToggleLowIsChecked = !BtnToggleLowIsChecked;
                BtnToggleMiddleIsChecked = !BtnToggleMiddleIsChecked;
                BtnToggleHighIsChecked = !BtnToggleHighIsChecked;
#endif
                twin2[nameof(MyTaskDelay)] = MyTaskDelay;
                twin2[nameof(DesiredTimeDelay)] = DesiredTimeDelay;
                twin2[nameof(BtnToggleLowIsChecked)] = BtnToggleLowIsChecked;
                //twin2.Properties.Reported[nameof(BtnToggleMiddleIsChecked)] = BtnToggleMiddleIsChecked;
                //twin2.Properties.Reported[nameof(BtnToggleHighIsChecked)] = BtnToggleHighIsChecked;

                string HAC_Name = HourlyAverageClasses.First().Name.ToString();

                if (DateTime.Compare(DateTime.Now, LastPointInTime.AddMinutes(DesiredTimeDelay)) > 0)
                {

                    twin2[HAC_Name] = HourlyCount;
                    //Cause Domino chaneg to the HourlyAverage Postions to update - before HourlyCount set to '0'
                    //twin2[nameof(HourlyAverage1)] = HourlyCount;

                    HourlyAverageClasses.Add(new HourlyAverageClass() { Name = HAC_Name, HourlyAverageShiftTime = DateTime.Now });
                    HourlyAverageClasses.Remove(HourlyAverageClasses.First());

                    iHourlyCount = 0;
                    LastPointInTime = DateTime.Now;
                }

                twin2[nameof(HourlyCount)] = HourlyCount;
                //Update device twin stored in the cloud
                //Task TaskAwaiter = myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: (TwinCollection)twin2.Properties.Reported);
                Observe(myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties: twin2));
                

                //TaskAwaiter.Wait();

                //Task task3 = InitializeDeviceState();
                var telemetryDataPoint = new
                {
                    deviceId = DeviceId,
                    message = "Hello  " + DateTime.Now.ToString()
                    //message = GpioMsg
                };

                var messageString = JsonConvert.SerializeObject(telemetryDataPoint);
                using var message = new Microsoft.Azure.Devices.Client.Message(Encoding.ASCII.GetBytes(messageString));

                message.Properties.Add("NH", "HIGH");
                message.Properties.Add("NM", "HIGH");
                message.Properties.Add("NL", "HIGH");
                //message.Properties.Add("OH", "HIGH");
                //message.Properties.Add("OM", "HIGH");
                //message.Properties.Add("OL", "HIGH");

                message.Properties.Add("UserId", "UserId");
                //message.Properties.Add("Location", "Mike Egaan " + DateTime.Now.ToString());

                message.Properties.Add("MyTaskDelay", MyTaskDelay.ToString());//
                message.Properties.Add("SendEventData", true.ToString());

                // Twin twin = await myDeviceClient.GetTwinAsync();
                //twin.Properties.Desired
                //twin.Properties.Desired["mike"] = "Test";

                //RegistryManager registryManager = Microsoft.Azure.Devices.RegistryManager.CreateFromConnectionString(connectionString);
                //registryManager.UpdateTwinAsync()

                //Device device = registryManager.GetDeviceAsync(deviceId).Result;
                //Twin deviceTwin = await registryManager.GetTwinAsync(deviceId);

                //device.Status = DeviceStatus.Enabled;
                //device.ETag = deviceTwin.ETag;
                //Device result = await registryManager.UpdateDeviceAsync(device, true);

                CancellationToken token = source.Token;
                //if (EnableEmailAlerts) await myDeviceClient.SendEventAsync(message, token);

                Debug.WriteLine($"{DateTime.Now} > Sending message: {messageString}");
                Console.WriteLine("SendDeviceToCloudMessagesAsync " + DateTime.Now.ToString());

                //Thread.Sleep((Int32)(1 * 1000));

                //IsAzureConnected = true;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("SendDeviceToCloudMessages: " + ex.Message);
                Debug.WriteLine("SendDeviceToCloudMessages: " + ex.Message);
                Console.ResetColor();
            }
            finally
            {
                Console.ResetColor();
            }

            //return Task.CompletedTask;
        }

        public static async Task RunSampleAsync()
        {
            //        await DeviceClient.SetDesiredPropertyUpdateCallbackAsync(OnDesiredPropertyChanged, null).ConfigureAwait(false);

            Console.WriteLine("Retrieving twin...");
            Twin twin = await myDeviceClient.GetTwinAsync().ConfigureAwait(false);

            Console.WriteLine("\tInitial twin value received:");
            Console.WriteLine($"\t{twin.ToJson()}");

            Console.WriteLine("Sending sample start time as reported property");
            TwinCollection reportedProperties = new();
            reportedProperties["DateTimeLastAppLaunch"] = DateTime.Now;

            await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties);

            Console.WriteLine("Waiting 30 seconds for IoT Hub Twin updates...");
            Console.WriteLine($"Use the IoT Hub Azure Portal to change the Twin desired properties within this time.");


            Thread.Sleep(30 * 1000);
            //await Task.Delay(30 * 1000);
        }

        //IOT Device
        //Process Message On Device
        //Once we have sent our message, we will need to process it on our device.For this, we are going to update the client application of our simulated engine by adding the following method.
        private static async void ReceiveMessageFromCloud(object sender, DoWorkEventArgs e)

        {
            // Continuously wait for messages
            while (true)
            {
                //var message = await client.ReceiveAsync();
                var message = await myDeviceClient.ReceiveAsync();
                // Check if message was received
                if (message == null)
                {
                    continue;
                }
                try
                {
                    if (message.Properties.ContainsKey("StartFans") && message.Properties["StartFans"] == "true")
                    {
                        // This would start the fans
                        Console.WriteLine("Fans started!");
                    }
                    //await client.CompleteAsync(message);
                    await myDeviceClient.CompleteAsync(message);
                }
                catch (Exception)
                {
                    // Send to deadletter
                    await myDeviceClient.RejectAsync(message);
                    //await client.RejectAsync(message);
                }
            }
        }



        public static Task<MethodResponse> SetPin_FloatSwitchIndicatorLedLow(MethodRequest methodRequest, object userContext)
        {
            
            var data = Encoding.UTF8.GetString(methodRequest.Data);

            // Check the payload is a single integer value
            if (Boolean.TryParse(data, out Boolean telemetryIntervalInSeconds))
            {

                ((Class1)userContext).BtnToggleLowIsChecked = telemetryIntervalInSeconds;

                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Green;

                if (telemetryIntervalInSeconds)
                {
#if RASPBERRY  
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedLow, PinValue.High);
#endif
                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedLow set to {telemetryIntervalInSeconds} ON state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedLow set to {telemetryIntervalInSeconds} ON state");
                }
                else
                {
#if RASPBERRY
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedLow, PinValue.Low);
#endif
                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedLow set to {telemetryIntervalInSeconds} OFF state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedLow set to {telemetryIntervalInSeconds} OFF state");
                }

                Console.ResetColor();
                //var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });
                var response = JsonConvert.SerializeObject(new { acknowledged = "BtnToggleLowIsChecked Time set to " + telemetryIntervalInSeconds + " Boolean" });
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));
            }
            else
            {
                // Acknowlege the direct method call with a 400 error message
                string result = "{\"result\":\"Invalid parameter\"}";
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(result), 400));
            }
        }

        public static Task<MethodResponse> SetPin_FloatSwitchIndicatorLedMedium(MethodRequest methodRequest, object userContext)
        {
            var data = Encoding.UTF8.GetString(methodRequest.Data);

            // Check the payload is a single integer value
            if (Boolean.TryParse(data, out Boolean telemetryIntervalInSeconds))
            {
               ((Class1)userContext).BtnToggleMiddleIsChecked = telemetryIntervalInSeconds;
                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Green;

                if (telemetryIntervalInSeconds)
                {
#if RASPBERRY
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedMedium, PinValue.High);
#endif

                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedMedium set to {telemetryIntervalInSeconds} ON state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedMedium set to {telemetryIntervalInSeconds} ON state");
                }
                else
                {
#if RASPBERRY
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedMedium, PinValue.Low);
#endif
                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedMedium set to {telemetryIntervalInSeconds} OFF state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedMedium set to {telemetryIntervalInSeconds} OFF state");
                }

                Console.ResetColor();
                //var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });
                var response = JsonConvert.SerializeObject(new { acknowledged = "pin_FloatSwitchIndicatorLedMedium set to " + telemetryIntervalInSeconds + " Boolean" });
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));
            }
            else
            {
                // Acknowlege the direct method call with a 400 error message
                string result = "{\"result\":\"Invalid parameter\"}";
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(result), 400));
            }
        }
        public static Task<MethodResponse> SetPin_FloatSwitchIndicatorLedHigh(MethodRequest methodRequest, object userContext)
        {
            var data = Encoding.UTF8.GetString(methodRequest.Data);
            // Check the payload is a single integer value
            if (Boolean.TryParse(data, out Boolean telemetryIntervalInSeconds))
            {
                ((Class1)userContext).BtnToggleHighIsChecked = telemetryIntervalInSeconds;

                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Green;

                if (telemetryIntervalInSeconds)
                {
#if RASPBERRY
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedHigh, PinValue.High);
#endif
                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedHigh set to {telemetryIntervalInSeconds} ON state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedHigh set to {telemetryIntervalInSeconds} OON state");
                }
                else
                {
#if RASPBERRY
                    ((Class1)userContext).WriteIndicatorPin(((Class1)userContext).pin_FloatSwitchIndicatorLedHigh, PinValue.Low);
#endif
                    // On a real engine this would sound the alarm as well as show the message
                    Console.WriteLine($"pin_FloatSwitchIndicatorLedHigh set to {telemetryIntervalInSeconds} OFF state");
                    Debug.WriteLine($"pin_FloatSwitchIndicatorLedHigh set to {telemetryIntervalInSeconds} OFF state");
                }

                Console.ResetColor();
                //var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });
                var response = JsonConvert.SerializeObject(new { acknowledged = "pin_FloatSwitchIndicatorLedHigh set to " + telemetryIntervalInSeconds + " Boolean" });
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));
            }
            else
            {
                // Acknowlege the direct method call with a 400 error message
                string result = "{\"result\":\"Invalid parameter\"}";
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(result), 400));
            }
        }

        //IOT Device

        //And in our simulated device, implement the SoundAlarm remote method which is being called.
        public static Task<MethodResponse> SetMyTaskDelay(MethodRequest methodRequest, object userContext)
        {
            var data = Encoding.UTF8.GetString(methodRequest.Data);

            // Check the payload is a single integer value
            if (double.TryParse(data, out double telemetryIntervalInSeconds))
            {

                ((Class1)userContext).MyTaskDelay = telemetryIntervalInSeconds;

                // On a real engine this would sound the alarm as well as show the message
                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"MyTaskDelay Time set to {telemetryIntervalInSeconds} seconds");
                Console.ResetColor();
                Debug.WriteLine($"MyTaskDelay Time set to {telemetryIntervalInSeconds} seconds");

                //var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });
                var response = JsonConvert.SerializeObject(new { acknowledged = "MyTaskDelay Time set to " + telemetryIntervalInSeconds + " seconds" });
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));
            }
            else
            {
                // Acknowlege the direct method call with a 400 error message
                string result = "{\"result\":\"Invalid parameter\"}";
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(result), 400));
            }
        }

        public static Task<MethodResponse> SetDesiredTimeDelay(MethodRequest methodRequest, object userContext)
        {
            var data = Encoding.UTF8.GetString(methodRequest.Data);

            // Check the payload is a double value
            if (double.TryParse(data, out double telemetryIntervalInSeconds))
            {

                ((Class1)userContext).DesiredTimeDelay = telemetryIntervalInSeconds;

                // On a real engine this would sound the alarm as well as show the message
                Console.ForegroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"DesiredTimeDelay Time set to {telemetryIntervalInSeconds} seconds");
                Console.ResetColor();
                Debug.WriteLine($"DesiredTimeDelay Time set to {telemetryIntervalInSeconds} seconds");

                //var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });
                var response = JsonConvert.SerializeObject(new { acknowledged = "DesiredTimeDelay Time set to " + telemetryIntervalInSeconds + " seconds" });
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));
            }
            else
            {
                // Acknowlege the direct method call with a 400 error message
                string result = "{\"result\":\"Invalid parameter\"}";
                return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(result), 400));
            }

        }

        //And in our simulated device, implement the SoundAlarm remote method which is being called.
        private static Task<MethodResponse> SoundAlarm2(MethodRequest methodRequest, object userContext)
        {
            // On a real engine this would sound the alarm as well as show the message
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Alarm sounded with message: {JObject.Parse(methodRequest.DataAsJson).GetValue("message").Value<string>()}! Type yes to acknowledge.");
            Console.ForegroundColor = ConsoleColor.White;

            var response = JsonConvert.SerializeObject(new { acknowledged = Console.ReadLine() == "yes" });

            return Task.FromResult(new MethodResponse(Encoding.UTF8.GetBytes(response), 200));

        }

        public async Task ReceiveCloudToDeviceMessageAsync(CancellationToken cancellationToken = default)
        {
            CloudToDeviceLog = "Receiving events...";
            Debug.WriteLine("\nReceiving cloud to device messages from service");

            //int ButtonPinNumber = 5;
            //int LedPinNumber = 16;

            while (!cancellationToken.IsCancellationRequested)
            {
                //myDeviceClient.GetTwinAsync()
                using Microsoft.Azure.Devices.Client.Message receivedMessage = await myDeviceClient.ReceiveAsync(cancellationToken);
                if (receivedMessage == null) continue;

                //receivedMessage.Properties["MyTestProp"]

                var msg = Encoding.ASCII.GetString(receivedMessage.GetBytes());
                CloudToDeviceLog += "\nReceived message: " + msg;

                if (msg == "on")
                {
#if RASPBERRY
                    //Gpio.Write(pin_LedPin, PinValue.Low);
                    //LedPin.Write(PinValue.Low);
#endif
                }

                if (msg == "off")
                {
#if RASPBERRY
                    //Gpio.Write(pin_LedPin, PinValue.High);
                    //LedPin.Write(PinValue.High);
#endif
                }

                if (msg == "PIR_Activated")
                {
#if RASPBERRY
                    //Gpio.Write(pin_PIR_Pin, PinValue.High);
                    //PIR_Pin.Write(PinValue.High);
#endif
                }

                if (msg == "PIR_Deactivated")
                {
#if RASPBERRY
                    //Gpio.Write(pin_PIR_Pin, PinValue.Low);
                    //PIR_Pin.Write(PinValue.Low);
#endif
                }
                Console.WriteLine("ReceiveCloudToDeviceMessageAsync - Still Running");
                await myDeviceClient.CompleteAsync(receivedMessage);
            }

        }

        ///This captures the "Data" portion of an EventGridEvent on a custom topic
        class ContosoItemReceivedEventData
        {
            private string emailsubject;
            private string emailbody;
            private string emaildistribution1;

            [JsonProperty(PropertyName = "emailbody")]
            public string Emailbody { get => emailbody; set => emailbody = value; }

            [JsonProperty(PropertyName = "emailsubject")]
            public string Emailsubject { get => emailsubject; set => emailsubject = value; }

            [JsonProperty(PropertyName = "emaildistribution")]
            public string Emaildistribution { get => emaildistribution1; set => emaildistribution1 = value; }

        }

        /// Simple business object. A PartId is used to identify the type of part 
        /// but the part name can change. 
        class Userdetails
        {
            private string emailsubject;
            private string emailbody;
            private string eventtime;
            public string Emailsubject { get => emailsubject; set => emailsubject = value; }
            public string Emailbody { get => emailbody; set => emailbody = value; }
            public string Eventtime { get => eventtime; set => eventtime = value; }
        }

        class Player
        {
            public string Name;
            public string Team;
            public int Score;

        };

        class HourlyAverageClass
        {
            public string Name;
            public DateTime HourlyAverageShiftTime;
            //public int Score;

        };

        private static void Observe(Task task)
        {
            if (task == null)
            {
                return;
            }

            _ = task.ContinueWith(
                finished =>
                {
                    string message = finished.Exception?.GetBaseException().Message;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Background task: " + message);
                    Debug.WriteLine("Background task: " + message);
                    Console.ResetColor();
                },
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            try { source.Cancel(); } catch (ObjectDisposedException) { }
            try { source.Dispose(); } catch (ObjectDisposedException) { }

            GpioController gpio = gpioController;
            gpioController = null;
            if (gpio != null)
            {
                try { gpio.Dispose(); } catch (Exception) { }
            }

            EventHubProducerClient producer = producerClient;
            producerClient = null;
            if (producer != null)
            {
                try { producer.DisposeAsync().AsTask().GetAwaiter().GetResult(); } catch (Exception) { }
            }
        }


        //private async Task OnDesiredPropertyChanged(TwinCollection desiredProperties, object userContext)
        //{
        //    Console.WriteLine("\tDesired property changed:");
        //    Console.WriteLine($"\t{desiredProperties.ToJson()}");

        //    Console.WriteLine("\tSending current time as reported property");
        //    TwinCollection reportedProperties = new();
        //    reportedProperties["DateTimeLastDesiredPropertyChangeReceived"] = DateTime.Now;

        //    await myDeviceClient.UpdateReportedPropertiesAsync(reportedProperties).ConfigureAwait(false);
        //}

        //static IList<EventGridEvent> GetEventsList()
        //{
        //    List<EventGridEvent> eventsList = new List<EventGridEvent>();

        //    for (int i = 0; i < 2; i++)
        //    {
        //        eventsList.Add(new EventGridEvent()
        //        {

        //            Id = Guid.NewGuid().ToString(),
        //            EventType = "Contoso.Items.ItemReceived",
        //            Data = new ContosoItemReceivedEventData()
        //            {
        //                emailbody = "Contoso Item SKU #1",
        //                emailsubject = "Email Subject"
        //            },
        //            EventTime = DateTime.Now,
        //            Subject = "Door1",
        //            DataVersion = "2.0"
        //        });
        //    }

        //    return eventsList;
        //}

    }
}

