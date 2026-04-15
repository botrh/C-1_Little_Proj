using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;          // user add
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
            serialPort1.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
            serialPort1.Encoding = Encoding.GetEncoding("GB2312");
            System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = false;
        }

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string recive_data;
                recive_data = serialPort1.ReadExisting();
                textBox1.AppendText(recive_data);
                textBox1.AppendText("\r\n");
            }
            catch { }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SearchAnAddSerialToComboBox(serialPort1, comboBox1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void SearchAnAddSerialToComboBox(SerialPort MyPort, ComboBox MyBox)
        {
            string[] Nmber0fport = new string[20];
            string MidString1;
            MyBox.Items.Clear();
            for (int i = 1; i<20; i++)
            {
                try
                {
                    MidString1 = "COM" + i.ToString();
                    MyPort.PortName = MidString1;
                    MyPort.Open();
                    Nmber0fport[i - 1] = MidString1;
                    MyBox.Items.Add(MidString1);
                    MyPort.Close();
                    MyBox.Text = Nmber0fport[i - 1];
                }
                catch { };
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.Text == "打开串口")//为0时，表示关闭，此时可以进行打开操作
            {
                try
                {
                    serialPort1.PortName = comboBox1.Text;//获取端口号
                    serialPort1.BaudRate = Convert.ToInt32(comboBox2.Text);//设置波特率
                    serialPort1.Open();//打开串口
                    button3.Text = "关闭串口";
                }
                catch
                {
                    MessageBox.Show("串口打开错误");
                }
            }
            else  //为1时，表示开启，此时可以进行关闭操作
            {
                try
                {
                    serialPort1.Close();//关闭串口
                    button3.Text = "打开串口";//置位为0，表示状态为关闭
                }
                catch { }
            }
        }
    }
}
