
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Autosalon_Lab10_WinForms;

public class MainForm : Form
{
    private readonly TextBox inputTextBox;
    private readonly TextBox resultTextBox;
    private readonly CheckBox readFromFileCheckBox;
    private readonly RadioButton celsiusToFahrenheitRadio;
    private readonly RadioButton fahrenheitToCelsiusRadio;
    private readonly RadioButton celsiusToKelvinRadio;
    private readonly Button calculateButton;
    private readonly Button clearButton;
    private readonly Label statusLabel;

    private const string InputFile = "input.txt";
    private const string ResultFile = "result.txt";

    public MainForm()
    {
        Text = "Лабораторна робота №9/10 — Конвертер температур";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(720, 520);
        MinimumSize = new Size(680, 470);
        BackColor = Color.FromArgb(245, 248, 255);
        Font = new Font("Segoe UI", 10);

        var title = new Label
        {
            Text = "Конвертер температур",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(25, 20),
            ForeColor = Color.FromArgb(25, 60, 115)
        };

        var description = new Label
        {
            Text = "Виберіть тип конвертації, спосіб введення даних та натисніть кнопку обчислення.",
            AutoSize = true,
            Location = new Point(27, 62),
            ForeColor = Color.FromArgb(60, 60, 60)
        };

        var sourceGroup = new GroupBox
        {
            Text = "Спосіб введення",
            Location = new Point(30, 95),
            Size = new Size(300, 90),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        readFromFileCheckBox = new CheckBox
        {
            Text = "Зчитувати температуру з файлу input.txt",
            Location = new Point(15, 35),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        readFromFileCheckBox.CheckedChanged += (_, _) =>
        {
            inputTextBox.Enabled = !readFromFileCheckBox.Checked;
            statusLabel.Text = readFromFileCheckBox.Checked
                ? "Дані будуть прочитані з файлу input.txt"
                : "Дані вводяться вручну у TextBox";
        };
        sourceGroup.Controls.Add(readFromFileCheckBox);

        var operationGroup = new GroupBox
        {
            Text = "Тип конвертації",
            Location = new Point(360, 95),
            Size = new Size(310, 145),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        celsiusToFahrenheitRadio = new RadioButton
        {
            Text = "Цельсій → Фаренгейт",
            Location = new Point(15, 30),
            AutoSize = true,
            Checked = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        fahrenheitToCelsiusRadio = new RadioButton
        {
            Text = "Фаренгейт → Цельсій",
            Location = new Point(15, 65),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        celsiusToKelvinRadio = new RadioButton
        {
            Text = "Цельсій → Кельвін",
            Location = new Point(15, 100),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Regular)
        };
        operationGroup.Controls.Add(celsiusToFahrenheitRadio);
        operationGroup.Controls.Add(fahrenheitToCelsiusRadio);
        operationGroup.Controls.Add(celsiusToKelvinRadio);

        var inputLabel = new Label
        {
            Text = "Температура:",
            Location = new Point(30, 215),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        inputTextBox = new TextBox
        {
            Location = new Point(30, 245),
            Size = new Size(300, 30),
            Text = "36,6"
        };

        calculateButton = new Button
        {
            Text = "Обчислити",
            Location = new Point(30, 300),
            Size = new Size(145, 40),
            BackColor = Color.FromArgb(45, 105, 190),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        calculateButton.Click += CalculateButton_Click;

        clearButton = new Button
        {
            Text = "Очистити",
            Location = new Point(185, 300),
            Size = new Size(145, 40),
            BackColor = Color.FromArgb(120, 120, 120),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        clearButton.Click += (_, _) =>
        {
            inputTextBox.Clear();
            resultTextBox.Clear();
            statusLabel.Text = "Поля очищено.";
        };

        var resultLabel = new Label
        {
            Text = "Результат:",
            Location = new Point(360, 260),
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        resultTextBox = new TextBox
        {
            Location = new Point(360, 290),
            Size = new Size(310, 100),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical
        };

        statusLabel = new Label
        {
            Text = "Готово до роботи.",
            Location = new Point(30, 420),
            AutoSize = true,
            ForeColor = Color.FromArgb(25, 100, 55)
        };

        Controls.Add(title);
        Controls.Add(description);
        Controls.Add(sourceGroup);
        Controls.Add(operationGroup);
        Controls.Add(inputLabel);
        Controls.Add(inputTextBox);
        Controls.Add(calculateButton);
        Controls.Add(clearButton);
        Controls.Add(resultLabel);
        Controls.Add(resultTextBox);
        Controls.Add(statusLabel);
    }

    private void CalculateButton_Click(object? sender, EventArgs e)
    {
        try
        {
            double temperature = ReadTemperature();
            string operation;
            double result;

            if (celsiusToFahrenheitRadio.Checked)
            {
                operation = "Цельсій → Фаренгейт";
                result = temperature * 9 / 5 + 32;
            }
            else if (fahrenheitToCelsiusRadio.Checked)
            {
                operation = "Фаренгейт → Цельсій";
                result = (temperature - 32) * 5 / 9;
            }
            else
            {
                operation = "Цельсій → Кельвін";
                result = temperature + 273.15;
            }

            string category = GetTemperatureCategory(result, operation);
            string output = $"Операція: {operation}{Environment.NewLine}" +
                            $"Вхідне значення: {temperature:F2}{Environment.NewLine}" +
                            $"Результат: {result:F2}{Environment.NewLine}" +
                            $"Категорія: {category}{Environment.NewLine}" +
                            $"Дата: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";

            resultTextBox.Text = output;
            File.WriteAllText(ResultFile, output);
            statusLabel.Text = "Результат обчислено та записано у result.txt";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            statusLabel.Text = "Помилка введення або читання файлу.";
        }
    }

    private double ReadTemperature()
    {
        string rawText;

        if (readFromFileCheckBox.Checked)
        {
            if (!File.Exists(InputFile))
            {
                File.WriteAllText(InputFile, "36.6");
            }
            rawText = File.ReadAllText(InputFile).Trim();
        }
        else
        {
            rawText = inputTextBox.Text.Trim();
        }

        rawText = rawText.Replace(',', '.');
        if (!double.TryParse(rawText, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
        {
            throw new FormatException("Неможливо перетворити введене значення у число.");
        }

        return value;
    }

    private static string GetTemperatureCategory(double value, string operation)
    {
        double celsius = operation switch
        {
            "Фаренгейт → Цельсій" => value,
            "Цельсій → Фаренгейт" => (value - 32) * 5 / 9,
            "Цельсій → Кельвін" => value - 273.15,
            _ => value
        };

        return celsius switch
        {
            < 0 => "Нижче нуля",
            >= 0 and < 18 => "Прохолодно",
            >= 18 and <= 25 => "Комфортна температура",
            > 25 and <= 35 => "Тепло",
            _ => "Спекотно"
        };
    }
}
