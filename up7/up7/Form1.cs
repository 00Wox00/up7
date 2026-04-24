using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;
using System.IO;
namespace up7
{
    public partial class Form1 : Form
    {
        private int _rows;
        private int _cols;
        private string _recordsFile = "records.json";
        private string _playerName;
        private int _moves = 0;
        private BindingList<RecordEntry> _records = new BindingList<RecordEntry>();
        Random random = new Random();
        List<string> icons;
        List<Label> allLabels = new List<Label>();

        Label firstClicked = null;
        Label secondClicked = null;
        private readonly string[] allIcons = {
            "!", "N", ",", "k", "b", "v", "w", "z",
            "a", "c", "d", "f", "g", "h", "i", "j",
            "l", "m", "o", "p", "q", "r", "s", "t",
            "u", "x", "y", "e", "n", "2", "3", "4"
        };

        public Form1(string playerName, int size)
        {
            InitializeComponent();
            tabPage1.Name = "Игра";
            tabPage2.Name = "Результаты игр";
            _playerName = playerName;
            _rows = size;
            _cols = size;
            this.Text = $"Игра — {_playerName} | Поле {_rows}×{_cols}";
            int cellSize = 80;
            int formSize = size * cellSize + 100;
            this.Size = new Size(formSize, formSize + 50);
            this.MinimumSize = new Size(400, 450);
            SetupDataGridView();
            CreateTable(_rows, _cols);
            PrepareIcons();
            AssignIconsToSquares();
        }

        private void SetupDataGridView()
        {
            LoadRecords();
            dataGridView1.DataSource = _records;
            dataGridView1.Columns["PlayerName"].HeaderText = "Игрок";
            dataGridView1.Columns["Moves"].HeaderText = "Ходов";
            dataGridView1.Columns["FieldSize"].HeaderText = "Размер поля";

            dataGridView1.Columns["PlayerName"].Width = 150;
            dataGridView1.Columns["Moves"].Width = 100;
            dataGridView1.Columns["FieldSize"].Width = 120;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
        }

        private void LoadRecords()
        {
            if (!File.Exists(_recordsFile)) return;

            string json = File.ReadAllText(_recordsFile);
            List<RecordEntry> list = JsonSerializer.Deserialize<List<RecordEntry>>(json);

            if (list == null) return;

            _records.Clear();
            foreach (RecordEntry r in list)
                _records.Add(r);
        }
        private void PrepareIcons()
        {
            int pairsNeeded = (_rows * _cols) / 2;
            icons = new List<string>();
            for (int i = 0; i < pairsNeeded; i++)
            {
                icons.Add(allIcons[i]);
                icons.Add(allIcons[i]);
            }
        }

        private void CreateTable(int rows, int cols)
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();

            tableLayoutPanel1.RowCount = rows;
            tableLayoutPanel1.ColumnCount = cols;
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.BackColor = Color.CornflowerBlue;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;

            for (int i = 0; i < cols; i++)
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
            for (int i = 0; i < rows; i++)
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

            allLabels.Clear();
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    Label label = new Label();
                    label.BackColor = Color.CornflowerBlue;
                    label.Dock = DockStyle.Fill;
                    label.TextAlign = ContentAlignment.MiddleCenter;
                    label.Font = new Font("Webdings", 48, FontStyle.Bold);
                    label.Click += label_Click;
                    tableLayoutPanel1.Controls.Add(label, col, row);
                    allLabels.Add(label);
                }
            }
        }

        private void AssignIconsToSquares()
        {
            foreach (Label label in allLabels)
            {
                int randomNumber = random.Next(icons.Count);
                label.Text = icons[randomNumber];
                label.ForeColor = label.BackColor;
                icons.RemoveAt(randomNumber);
            }
        }

        private void label_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) return;

            Label clickedLabel = sender as Label;
            if (clickedLabel == null) return;
            if (clickedLabel == firstClicked) return;
            if (clickedLabel.ForeColor == Color.Black) return;
            if (clickedLabel.ForeColor == Color.Green) return; 

            if (firstClicked == null)
            {
                firstClicked = clickedLabel;
                firstClicked.ForeColor = Color.Black;
                return;
            }

            secondClicked = clickedLabel;
            secondClicked.ForeColor = Color.Black;

            _moves++;
            this.Text = $"Игра — {_playerName} | Поле {_rows}×{_cols} | Ходов: {_moves}";

            if (firstClicked.Text == secondClicked.Text)
            {
                firstClicked.ForeColor = Color.Green;
                secondClicked.ForeColor = Color.Green;
                firstClicked = null;
                secondClicked = null;
                CheckForWinner();
                return;
            }
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            firstClicked.ForeColor = firstClicked.BackColor;
            secondClicked.ForeColor = secondClicked.BackColor;
            firstClicked = null;
            secondClicked = null;
        }

        private void CheckForWinner()
        {
            foreach (Label label in allLabels)
            {
                if (label.ForeColor == label.BackColor)
                    return;
            }

            MessageBox.Show($"Поздравляем, {_playerName}!\nВы прошли за {_moves} ходов!", "Победа!");
            SaveRecord();
            tabControl1.SelectedIndex = 1;
        }

        private void SaveRecord()
        {
            RecordEntry existing = null;
            foreach (RecordEntry r in _records)
            {
                if (r.PlayerName == _playerName && r.FieldSize == $"{_rows}×{_cols}")
                {
                    existing = r;
                    break;
                }
            }

            if (existing != null)
            {
                if (_moves < existing.Moves)
                {
                    existing.Moves = _moves;
                    MessageBox.Show($"Новый рекорд для {_playerName}!\nЛучший результат: {_moves} ходов!", "Рекорд!");
                }
                else
                {
                    MessageBox.Show($"Ваш рекорд {existing.Moves} ходов остаётся лучшим!", "Рекорд не побит");
                }
            }
            else
            {
                _records.Add(new RecordEntry
                {
                    PlayerName = _playerName,
                    Moves = _moves,
                    FieldSize = $"{_rows}×{_cols}"
                });
            }

            SortRecords();
            string json = JsonSerializer.Serialize(_records, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_recordsFile, json);
        }

        private void SortRecords()
        {
            List<RecordEntry> sorted = new List<RecordEntry>(_records);
            sorted.Sort((a, b) => a.Moves.CompareTo(b.Moves));

            _records.Clear();
            foreach (RecordEntry r in sorted)
                _records.Add(r);
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}