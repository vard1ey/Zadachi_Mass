using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        int[] numbers = new int[10];
        string input = Microsoft.VisualBasic.Interaction.InputBox("Введите 10 чисел через пробел:", "Задача 1");
        string[] parts = input.Split(' ');

        for (int i = 0; i < 10; i++)
        {
            numbers[i] = Convert.ToInt32(parts[i]);
        }

        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum = sum + numbers[i];
        }

        textBox1.Text = "Массив: ";
        for (int i = 0; i < 10; i++)
        {
            textBox1.Text = textBox1.Text + numbers[i] + " ";
        }
        textBox1.Text = textBox1.Text + "\r\nСумма: " + sum;
    }

    private void button2_Click(object sender, EventArgs e)
    {
        string input = Microsoft.VisualBasic.Interaction.InputBox("Введите размер массива N:", "Задача 2");
        int n = Convert.ToInt32(input);

        int[] numbers = new int[n];
        Random rand = new Random();

        for (int i = 0; i < n; i++)
        {
            numbers[i] = rand.Next(1, 101);
        }

        int max = numbers[0];
        int min = numbers[0];
        int maxIndex = 0;
        int minIndex = 0;

        for (int i = 1; i < n; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
                maxIndex = i;
            }
            if (numbers[i] < min)
            {
                min = numbers[i];
                minIndex = i;
            }
        }

        textBox1.Text = "Массив: ";
        for (int i = 0; i < n; i++)
        {
            textBox1.Text = textBox1.Text + numbers[i] + " ";
        }
        textBox1.Text = textBox1.Text + "\r\nМаксимум: " + max + " (индекс " + maxIndex + ")";
        textBox1.Text = textBox1.Text + "\r\nМинимум: " + min + " (индекс " + minIndex + ")";
    }

    private void button3_Click(object sender, EventArgs e)
    {
        int[] numbers = new int[15];
        Random rand = new Random();

        for (int i = 0; i < 15; i++)
        {
            numbers[i] = rand.Next(10, 51);
        }

        int even = 0;
        int odd = 0;

        foreach (int num in numbers)
        {
            if (num % 2 == 0)
            {
                even++;
            }
            else
            {
                odd++;
            }
        }

        textBox1.Text = "Массив: ";
        foreach (int num in numbers)
        {
            textBox1.Text = textBox1.Text + num + " ";
        }
        textBox1.Text = textBox1.Text + "\r\nЧетных: " + even;
        textBox1.Text = textBox1.Text + "\r\nНечетных: " + odd;
    }

    private void button4_Click(object sender, EventArgs e)
    {
        string input = Microsoft.VisualBasic.Interaction.InputBox("Введите 5 чисел через пробел:", "Задача 4");
        string[] parts = input.Split(' ');

        int[] numbers = new int[5];
        for (int i = 0; i < 5; i++)
        {
            numbers[i] = Convert.ToInt32(parts[i]);
        }

        int[] reversed = new int[5];
        for (int i = 0; i < 5; i++)
        {
            reversed[i] = numbers[4 - i];
        }

        textBox1.Text = "Исходный: ";
        for (int i = 0; i < 5; i++)
        {
            textBox1.Text = textBox1.Text + numbers[i] + " ";
        }
        textBox1.Text = textBox1.Text + "\r\nРеверс: ";
        for (int i = 0; i < 5; i++)
        {
            textBox1.Text = textBox1.Text + reversed[i] + " ";
        }

        for (int i = 0; i < 5 / 2; i++)
        {
            int temp = numbers[i];
            numbers[i] = numbers[4 - i];
            numbers[4 - i] = temp;
        }
    }

    private void button5_Click(object sender, EventArgs e)
    {
        int[] numbers = { 1, 2, 3, 4, 5 };

        int last = numbers[4];
        for (int i = 4; i > 0; i--)
        {
            numbers[i] = numbers[i - 1];
        }
        numbers[0] = last;

        textBox1.Text = "Сдвиг вправо: ";
        for (int i = 0; i < 5; i++)
        {
            textBox1.Text = textBox1.Text + numbers[i] + " ";
        }
    }

    private void button6_Click(object sender, EventArgs e)
    {
        string input = Microsoft.VisualBasic.Interaction.InputBox("Введите 10 чисел через пробел:", "Задача 6");
        string[] parts = input.Split(' ');

        int[] numbers = new int[10];
        for (int i = 0; i < 10; i++)
        {
            numbers[i] = Convert.ToInt32(parts[i]);
        }

        textBox1.Text = "";

        for (int i = 0; i < 10; i++)
        {
            bool сountOK = false;
            for (int j = 0; j < i; j++)
            {
                if (numbers[i] == numbers[j])
                {
                    сountOK = true;
                    break;
                }
            }

            if (!сountOK)
            {
                int count = 0;
                for (int j = 0; j < 10; j++)
                {
                    if (numbers[j] == numbers[i])
                    {
                        count++;
                    }
                }
                textBox1.Text = textBox1.Text + "Число " + numbers[i] + " встречается " + count + " раз(а)\r\n";
            }
        }
    }
}