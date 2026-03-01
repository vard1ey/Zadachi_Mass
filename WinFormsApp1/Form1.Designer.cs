partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Button button1;
    private Button button2;
    private Button button3;
    private Button button4;
    private Button button5;
    private Button button6;
    private TextBox textBox1;
    private Label label1;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        button1 = new Button();
        button2 = new Button();
        button3 = new Button();
        button4 = new Button();
        button5 = new Button();
        button6 = new Button();
        textBox1 = new TextBox();
        label1 = new Label();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new Point(23, 23);
        button1.Margin = new Padding(4, 3, 4, 3);
        button1.Name = "button1";
        button1.Size = new Size(117, 35);
        button1.TabIndex = 0;
        button1.Text = "Задача 1";
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new Point(23, 69);
        button2.Margin = new Padding(4, 3, 4, 3);
        button2.Name = "button2";
        button2.Size = new Size(117, 35);
        button2.TabIndex = 1;
        button2.Text = "Задача 2";
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Location = new Point(23, 115);
        button3.Margin = new Padding(4, 3, 4, 3);
        button3.Name = "button3";
        button3.Size = new Size(117, 35);
        button3.TabIndex = 2;
        button3.Text = "Задача 3";
        button3.Click += button3_Click;
        // 
        // button4
        // 
        button4.Location = new Point(23, 162);
        button4.Margin = new Padding(4, 3, 4, 3);
        button4.Name = "button4";
        button4.Size = new Size(117, 35);
        button4.TabIndex = 3;
        button4.Text = "Задача 4";
        button4.Click += button4_Click;
        // 
        // button5
        // 
        button5.Location = new Point(23, 208);
        button5.Margin = new Padding(4, 3, 4, 3);
        button5.Name = "button5";
        button5.Size = new Size(117, 35);
        button5.TabIndex = 4;
        button5.Text = "Задача 5";
        button5.Click += button5_Click;
        // 
        // button6
        // 
        button6.Location = new Point(23, 254);
        button6.Margin = new Padding(4, 3, 4, 3);
        button6.Name = "button6";
        button6.Size = new Size(117, 35);
        button6.TabIndex = 5;
        button6.Text = "Задача 6";
        button6.Click += button6_Click;
        // 
        // textBox1
        // 
        textBox1.Location = new Point(163, 23);
        textBox1.Margin = new Padding(4, 3, 4, 3);
        textBox1.Multiline = true;
        textBox1.Name = "textBox1";
        textBox1.ScrollBars = ScrollBars.Vertical;
        textBox1.Size = new Size(233, 230);
        textBox1.TabIndex = 6;
        // 
        // label1
        // 
        label1.Location = new Point(163, 265);
        label1.Margin = new Padding(4, 0, 4, 0);
        label1.Name = "label1";
        label1.Size = new Size(233, 35);
        label1.TabIndex = 7;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(448, 301);
        Controls.Add(button1);
        Controls.Add(button2);
        Controls.Add(button3);
        Controls.Add(button4);
        Controls.Add(button5);
        Controls.Add(button6);
        Controls.Add(textBox1);
        Controls.Add(label1);
        Margin = new Padding(4, 3, 4, 3);
        Name = "MainForm";
        Text = "Задания с массивами";
        ResumeLayout(false);
        PerformLayout();
    }
}