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

namespace ThreadPriority
{
    public partial class Form1 : Form
    {
        private Thread threadA, threadB, threadC, threadD;
        public Form1()
        {
            InitializeComponent();
        }

        private void runBtn_Click(object sender, EventArgs e)
        {
            ThreadStart delObjThread1 = new ThreadStart(MyThreadClass.Thread1);
            ThreadStart delObjThread2 = new ThreadStart(MyThreadClass.Thread2);

            try
            {
                Console.WriteLine("- Thread Start -");
                threadA = new Thread(delObjThread1);
                threadA.Name = "Thread A Process";
                threadB = new Thread(delObjThread2);
                threadB.Name = "Thread B Process";
                threadC = new Thread(delObjThread1);
                threadC.Name = "Thread C Process";

                threadD = new Thread(new ThreadStart(delObjThread2));
                threadD.Name = "Thread D Process";

                threadA.Priority = System.Threading.ThreadPriority.Highest;
                threadB.Priority = System.Threading.ThreadPriority.Normal;
                threadC.Priority = System.Threading.ThreadPriority.AboveNormal;
                threadD.Priority = System.Threading.ThreadPriority.BelowNormal;

                threadA.Start();
                threadB.Start();
                threadC.Start();
                threadD.Start();

                threadA.Join();
                threadB.Join();
                threadC.Join();
                threadD.Join();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[!] ERROR: " + ex.ToString());
            }
            finally
            {
                Console.WriteLine("- End of Thread -");
                label1.Text = "- End of Thread -";
            }
        }
    }
}
