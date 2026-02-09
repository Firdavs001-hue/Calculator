using System.Drawing.Text;

namespace Project;

public partial class Form1 : Form
{
    private TextBox display;
    private double result = 0;
    private string operation = "";
    private bool isNewInput = true;
    public Form1()
    {
        InitializeComponent();
        InitializeCalculator();
    }

    private void InitializeCalculator()
    {
        this.Text = "Calculator";
        this.ClientSize = new Size(260,50);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Поле ввода
        display = new TextBox();
        display.Size = new Size(260, 50);
        display.Location = new Point(20,20);
        display.Font = new Font("Arial", 16, FontStyle.Bold);
        display.TextAlign = HorizontalAlignment.Right;
        display.ReadOnly = true;
        display.Text = "0";

        this.Controls.Add(display);

        // Создаём кнопки
        CreateButton("C", 20, 80, ButtonC_CLick);
        CreateButton("±", 90, 80, ButtonPlusMinus_Click);
        CreateButton("%", 160, 80, ButtonPercent_Click);
        CreateButton("/", 230, 80, ButtonDivide_Click);
        CreateButton("7", 20, 140, Button7_Click);

        CreateButton("8", 90, 140, Button8_Click);
        CreateButton("9", 160, 140, Button9_Click);
        CreateButton("*", 230, 140, ButtonMultiply);
        CreateButton("7", 20, 140, Button7_Click);

        CreateButton("4", 20, 200, Button4_Click);
        CreateButton("5", 90, 200, Button5_Click);
        CreateButton("6", 160, 200, Button6_Click);
        CreateButton("-", 230, 200, ButtonSubtract_Click);

        CreateButton("1", 20, 260, Button1_Click);
        CreateButton("2", 90, 260, Button2_Click);
        CreateButton("3", 160, 260, Button3_Click);
        CreateButton("+", 230, 200, ButtonAdd_Click);

        CreateButton("0", 20, 320, Button0_Click);
        CreateButton(".", 160, 320, ButtonDot_CLick);
        CreateButton("=", 230, 320, ButtonEquals_Click);

        
    }

    // Вспомогательный метод для создания кнопки
    private void CreateButton(string text, int x, int y, EventHandler handler)
    {
        Button btn = new Button();
        btn.Text = text;
        btn.Size = new Size(60,50);
        btn.Location = new Point(x,y);
        btn.Font = new Font("Arial", 12, FontStyle.Bold);

        if("C±%/*-+".Contains(text))
            btn.BackColor = Color.Orange;
        else if(text == "=")
            btn.BackColor = Color.DarkOrange;
        else
            btn.BackColor = Color.LightGray;

        btn.Click += handler;
        this.Controls.Add(btn);
    }

    // Вспомогательные методы
    private void AppendDigit(string digit)
    {
        if (isNewInput)
        {
            display.Text = digit;
            isNewInput = false;
        }
        else
        {
            display.Text += digit;
        }
    }

    private void SetOperation(string op)
    {
        if(double.TryParse(display.Text, out double value))
        {
            result = value;
            operation = op;
            isNewInput = true;
        }
    }

    // Добавляем отдельнче обработки
    private void Button0_Click(object sender, EventArgs e) => AppendDigit("0");
    private void Button1_Click(object sender, EventArgs e) => AppendDigit("1");
    private void Button2_Click(object sender, EventArgs e) => AppendDigit("2");
    private void Button3_Click(object sender, EventArgs e) => AppendDigit("3");
    private void Button4_Click(object sender, EventArgs e) => AppendDigit("4");
    private void Button5_Click(object sender, EventArgs e) => AppendDigit("5");
    private void Button6_Click(object sender, EventArgs e) => AppendDigit("6");
    private void Button7_Click(object sender, EventArgs e) => AppendDigit("7");
    private void Button8_Click(object sender, EventArgs e) => AppendDigit("8");
    private void Button9_Click(object sender, EventArgs e) => AppendDigit("9");

    private void ButtonDot_CLick(object sender, EventArgs e)
    {
        if(!display.Text.Contains("."))
            display.Text += ".";
    }

    private void ButtonC_CLick(object sender, EventArgs e)
    {
        display.Text = "0";
        result = 0;
        operation = "";
        isNewInput = true;
    }

    public void ButtonPlusMinus_Click(object sender, EventArgs e)
    {
        if(double.TryParse(display.Text, out double value))
        {
            display.Text = (value * -1).ToString();
        }
    }

    private void ButtonPercent_Click(object sender, EventArgs e)
    {
        if(double.TryParse(display.Text, out double value))
        {
            display.Text = (value/100).ToString();
        }
    }

    private void ButtonDivide_Click(object sender, EventArgs e) => SetOperation("/");
    private void ButtonMultiply(object sender, EventArgs e) => SetOperation("*");
    private void ButtonSubtract_Click(object sender, EventArgs e) => SetOperation("-");
    private void ButtonAdd_Click(object sender, EventArgs e) => SetOperation("+");

    private void ButtonEquals_Click(object sender, EventArgs e)
    {
        if(string.IsNullOrEmpty(operation) || !double.TryParse(display.Text, out double secondNumber))
            return;

        double firstNumber = result;

        switch (operation)
        {
            case "+": result = firstNumber + secondNumber; break;
            case "-": result = firstNumber - secondNumber; break;
            case "*": result = firstNumber * secondNumber; break;
            case "/": result = secondNumber !=0? firstNumber / secondNumber: 0; break;
        }

        display.Text = result.ToString();
        operation = "";
        isNewInput = true;
    }

    // Вспомогательные методы
    private void AppenddDigit(string digit)
    {
        if (isNewInput)
        {
            display.Text = digit;
            isNewInput = false;
        }
        else
        {
            display.Text += digit;
        }
    }

    private void SeOperation(string op)
    {
        if(double.TryParse(display.Text, out double value))
        {
            result = value;
            operation = op;
            isNewInput = true;
        }
    }

}