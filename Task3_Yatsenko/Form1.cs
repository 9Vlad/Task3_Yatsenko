using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task3_Yatsenko
{
    public partial class Form1 : Form
    {
        private TimeStruct globalTime;
        private Mutex mutex = new Mutex();

        private Thread writerThread;
        private Thread readerThread;

        private bool isRunning = true;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            writerThread = new Thread(UpdateTime);
            readerThread = new Thread(DisplayTime);

            writerThread.Start();
            readerThread.Start();
        }
        private void UpdateTime()
        {
            while (isRunning)
            {
                mutex.WaitOne();

                DateTime now = DateTime.Now;
                globalTime.Hours = now.Hour;
                globalTime.Minutes = now.Minute;
                globalTime.Seconds = now.Second;

                mutex.ReleaseMutex();

                Thread.Sleep(1000);
            }
        }

        private void DisplayTime()
        {
            while (isRunning)
            {
                TimeStruct temp;

                mutex.WaitOne();
                temp = globalTime;
                mutex.ReleaseMutex();

                string timeText = $"{temp.Hours:D2}:{temp.Minutes:D2}:{temp.Seconds:D2}";

                if (labelTime != null && !labelTime.IsDisposed && this.IsHandleCreated)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        labelTime.Text = timeText;
                    }));
                }
                Thread.Sleep(500);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;

            writerThread?.Join();
            readerThread?.Join();
        }
    }
}
