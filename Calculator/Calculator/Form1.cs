using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Calculator_form : Form
    {
        private const string DefaultDisplay = "0";
        private string currentExpression = DefaultDisplay;
        private bool lastInputWasResult;

        public Calculator_form()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void Calculator_form_Load(object sender, EventArgs e)
        {
            Text = "Calculator";
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.ShortcutsEnabled = false;
            ResetCalculator();
        }

        private void button_tuige_Click(object sender, EventArgs e)
        {
            if (lastInputWasResult)
            {
                ResetCalculator();
                return;
            }

            if (currentExpression.Length <= 1)
            {
                ResetCalculator();
                return;
            }

            currentExpression = currentExpression.Substring(0, currentExpression.Length - 1);

            if (string.IsNullOrEmpty(currentExpression))
            {
                currentExpression = DefaultDisplay;
            }

            UpdateDisplay();
        }

        private void button_qingping_Click(object sender, EventArgs e)
        {
            ResetCalculator();
        }

        private void button_1_Click(object sender, EventArgs e)
        {
            AppendDigit(button_1.Text);
        }

        private void button_2_Click(object sender, EventArgs e)
        {
            AppendDigit(button_2.Text);
        }

        private void button_3_Click(object sender, EventArgs e)
        {
            AppendDigit(button_3.Text);
        }

        private void button_4_Click(object sender, EventArgs e)
        {
            AppendDigit(button_4.Text);
        }

        private void button_5_Click(object sender, EventArgs e)
        {
            AppendDigit(button_5.Text);
        }

        private void button_6_Click(object sender, EventArgs e)
        {
            AppendDigit(button_6.Text);
        }

        private void button_7_Click(object sender, EventArgs e)
        {
            AppendDigit(button_7.Text);
        }

        private void button_8_Click(object sender, EventArgs e)
        {
            AppendDigit(button_8.Text);
        }

        private void button_9_Click(object sender, EventArgs e)
        {
            AppendDigit(button_9.Text);
        }

        private void button_0_Click(object sender, EventArgs e)
        {
            AppendDigit(button_0.Text);
        }

        private void button_jia_Click(object sender, EventArgs e)
        {
            AppendOperator(button_jia.Text);
        }

        private void button_jian_Click(object sender, EventArgs e)
        {
            AppendOperator(button_jian.Text);
        }

        private void button_cheng_Click(object sender, EventArgs e)
        {
            AppendOperator(button_cheng.Text);
        }

        private void button_chu_Click(object sender, EventArgs e)
        {
            AppendOperator(button_chu.Text);
        }

        private void button_dengyu_Click(object sender, EventArgs e)
        {
            if (EndsWithOperator(currentExpression))
            {
                return;
            }

            try
            {
                double result = EvaluateExpression(currentExpression);
                currentExpression = FormatNumber(result);
                lastInputWasResult = true;
                UpdateDisplay();
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("除数不能为零。", "计算错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("表达式不合法，请重新输入。", "计算错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetCalculator();
            }
        }

        private void ResetCalculator()
        {
            currentExpression = DefaultDisplay;
            lastInputWasResult = false;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            textBox1.Text = currentExpression;
            textBox1.SelectionStart = textBox1.Text.Length;
        }

        private void AppendDigit(string digit)
        {
            if (lastInputWasResult)
            {
                currentExpression = digit;
                lastInputWasResult = false;
                UpdateDisplay();
                return;
            }

            if (currentExpression == DefaultDisplay)
            {
                currentExpression = digit;
                UpdateDisplay();
                return;
            }

            int numberStart = FindCurrentNumberStart(currentExpression);
            string currentNumber = currentExpression.Substring(numberStart);

            if (currentNumber == DefaultDisplay)
            {
                currentExpression = currentExpression.Substring(0, numberStart) + digit;
            }
            else
            {
                currentExpression += digit;
            }

            UpdateDisplay();
        }

        private void AppendOperator(string currentOperator)
        {
            if (string.IsNullOrEmpty(currentExpression))
            {
                return;
            }

            if (lastInputWasResult)
            {
                lastInputWasResult = false;
            }

            if (currentExpression == DefaultDisplay)
            {
                return;
            }

            if (EndsWithOperator(currentExpression))
            {
                currentExpression = currentExpression.Substring(0, currentExpression.Length - 1) + currentOperator;
            }
            else
            {
                currentExpression += currentOperator;
            }

            UpdateDisplay();
        }

        private double EvaluateExpression(string expression)
        {
            Queue<string> postfixTokens = BuildPostfixTokens(expression);
            return EvaluatePostfix(postfixTokens);
        }

        private Queue<string> BuildPostfixTokens(string expression)
        {
            Queue<string> output = new Queue<string>();
            Stack<string> operators = new Stack<string>();
            List<string> infixTokens = Tokenize(expression);

            foreach (string token in infixTokens)
            {
                double numberValue;
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out numberValue))
                {
                    output.Enqueue(token);
                    continue;
                }

                while (operators.Count > 0 && GetOperatorPriority(operators.Peek()) >= GetOperatorPriority(token))
                {
                    output.Enqueue(operators.Pop());
                }

                operators.Push(token);
            }

            while (operators.Count > 0)
            {
                output.Enqueue(operators.Pop());
            }

            return output;
        }

        private List<string> Tokenize(string expression)
        {
            List<string> tokens = new List<string>();
            int index = 0;

            while (index < expression.Length)
            {
                char currentChar = expression[index];

                if (char.IsDigit(currentChar) || currentChar == '.')
                {
                    int start = index;

                    while (index < expression.Length && (char.IsDigit(expression[index]) || expression[index] == '.'))
                    {
                        index++;
                    }

                    tokens.Add(expression.Substring(start, index - start));
                    continue;
                }

                if (IsOperator(currentChar))
                {
                    tokens.Add(currentChar.ToString());
                    index++;
                    continue;
                }

                throw new InvalidOperationException();
            }

            return tokens;
        }

        private double EvaluatePostfix(Queue<string> postfixTokens)
        {
            Stack<double> numbers = new Stack<double>();

            while (postfixTokens.Count > 0)
            {
                string token = postfixTokens.Dequeue();
                double numberValue;

                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out numberValue))
                {
                    numbers.Push(numberValue);
                    continue;
                }

                if (numbers.Count < 2)
                {
                    throw new InvalidOperationException();
                }

                double right = numbers.Pop();
                double left = numbers.Pop();
                numbers.Push(ApplyOperator(left, right, token));
            }

            if (numbers.Count != 1)
            {
                throw new InvalidOperationException();
            }

            return numbers.Pop();
        }

        private double ApplyOperator(double left, double right, string currentOperator)
        {
            switch (currentOperator)
            {
                case "+":
                    return left + right;
                case "-":
                    return left - right;
                case "*":
                    return left * right;
                case "/":
                    if (Math.Abs(right) < 0.000000000001d)
                    {
                        throw new DivideByZeroException();
                    }

                    return left / right;
                default:
                    throw new InvalidOperationException();
            }
        }

        private int GetOperatorPriority(string currentOperator)
        {
            if (currentOperator == "*" || currentOperator == "/")
            {
                return 2;
            }

            if (currentOperator == "+" || currentOperator == "-")
            {
                return 1;
            }

            throw new InvalidOperationException();
        }

        private int FindCurrentNumberStart(string expression)
        {
            for (int i = expression.Length - 1; i >= 0; i--)
            {
                if (IsOperator(expression[i]))
                {
                    return i + 1;
                }
            }

            return 0;
        }

        private bool EndsWithOperator(string expression)
        {
            return !string.IsNullOrEmpty(expression) && IsOperator(expression[expression.Length - 1]);
        }

        private bool IsOperator(char value)
        {
            return value == '+' || value == '-' || value == '*' || value == '/';
        }

        private string FormatNumber(double value)
        {
            if (Math.Abs(value % 1) < 0.000000000001d)
            {
                return ((long)Math.Round(value)).ToString(CultureInfo.InvariantCulture);
            }

            return value.ToString("0.############", CultureInfo.InvariantCulture);
        }
    }
}
