using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Timers;

namespace DataImport
{
    public partial class AlertService : ServiceBase
    {
        private static Timer timer;

        public AlertService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            timer = new Timer(60000); // 60000 milliseconds = 1 minute
            timer.Elapsed += TimerElapsed;
            timer.Start();
        }

        protected override void OnStop()
        {
            timer.Stop();
            timer.Dispose();
        }

        private static void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            //do the do
        }

        private static void LogToEventViewer(string message)
        {
            string source = "Advatek - Alert Service";
            string logName = "Application";

            if (!EventLog.SourceExists(source))
            {
                EventLog.CreateEventSource(source, logName);
            }

            EventLog.WriteEntry(source, message, EventLogEntryType.Information);
        }
    }
}