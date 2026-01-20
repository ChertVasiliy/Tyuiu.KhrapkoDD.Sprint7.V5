using LibraryKhrapkoDD;
using LibraryKhrapkoDD.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Project.V12.Forms
{
    public partial class PCEditForm_KhrapkoDD : Form
    {
        public PC_KhrapkoDD PC_KhrapkoDD { get; private set; }
        private List<Company_KhrapkoDD> companies;

        private TextBox textBoxManufacturer_KhrapkoDD;
        private TextBox textBoxProcessor_KhrapkoDD;
        private NumericUpDown numericClockSpeed_KhrapkoDD;
        private NumericUpDown numericRAM_KhrapkoDD;
        private NumericUpDown numericHDD_KhrapkoDD;
        private DateTimePicker dateTimePickerRelease_KhrapkoDD;
        private ComboBox comboBoxCompany_KhrapkoDD;
        private Button buttonSave_KhrapkoDD;
        private Button buttonCancel_KhrapkoDD;

        public PCEditForm_KhrapkoDD(PC_KhrapkoDD pc, List<Company_KhrapkoDD> companiesList)
        {
            InitializeComponent_KhrapkoDD();
            companies = companiesList;

            if (pc != null)
            {
                PC_KhrapkoDD = pc;
                LoadData_KhrapkoDD();
            }
            else
            {
                PC_KhrapkoDD = new PC_KhrapkoDD();
            }

            LoadCompanies_KhrapkoDD();
        }

        private void InitializeComponent_KhrapkoDD()
        {
            this.Text = PC_KhrapkoDD.Id == null ? "Добавить ПЭВМ" : "Редактировать ПЭВМ";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var panelMain_KhrapkoDD = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            // Создание элементов управления
            int yPos = 20;
            int labelWidth = 150;
            int controlWidth = 250;

            // Производитель
            var labelManufacturer_KhrapkoDD = new Label
            {
                Text = "Фирма-изготовитель:",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            textBoxManufacturer_KhrapkoDD = new TextBox
            {
                Location = new Point(180, yPos),
                Width = controlWidth
            };

            // Тип процессора
            yPos += 40;
            var labelProcessor_KhrapkoDD = new Label
            {
                Text = "Тип процессора:",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            textBoxProcessor_KhrapkoDD = new TextBox
            {
                Location = new Point(180, yPos),
                Width = controlWidth
            };

            // Тактовая частота
            yPos += 40;
            var labelClockSpeed_KhrapkoDD = new Label
            {
                Text = "Тактовая частота (ГГц):",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            numericClockSpeed_KhrapkoDD = new NumericUpDown
            {
                Location = new Point(180, yPos),
                Width = controlWidth,
                Minimum = 0.1m,
                Maximum = 10.0m,
                DecimalPlaces = 1,
                Increment = 0.1m,
                Value = 2.0m
            };

            // Объем ОЗУ
            yPos += 40;
            var labelRAM_KhrapkoDD = new Label
            {
                Text = "Объем ОЗУ (ГБ):",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            numericRAM_KhrapkoDD = new NumericUpDown
            {
                Location = new Point(180, yPos),
                Width = controlWidth,
                Minimum = 1,
                Maximum = 256,
                Value = 8
            };

            // Объем жесткого диска
            yPos += 40;
            var labelHDD_KhrapkoDD = new Label
            {
                Text = "Объем ЖД (ГБ):",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            numericHDD_KhrapkoDD = new NumericUpDown
            {
                Location = new Point(180, yPos),
                Width = controlWidth,
                Minimum = 128,
                Maximum = 10000,
                Value = 1000,
                Increment = 256
            };

            // Дата выпуска
            yPos += 40;
            var labelReleaseDate_KhrapkoDD = new Label
            {
                Text = "Дата выпуска:",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            dateTimePickerRelease_KhrapkoDD = new DateTimePicker
            {
                Location = new Point(180, yPos),
                Width = controlWidth,
                Format = DateTimePickerFormat.Short
            };

            // Фирма-реализатор
            yPos += 40;
            var labelCompany_KhrapkoDD = new Label
            {
                Text = "Фирма-реализатор:",
                Location = new Point(20, yPos),
                Width = labelWidth
            };

            comboBoxCompany_KhrapkoDD = new ComboBox
            {
                Location = new Point(180, yPos),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Кнопки
            yPos += 60;
            buttonSave_KhrapkoDD = new Button
            {
                Text = "Сохранить",
                Location = new Point(180, yPos),
                Width = 100,
                DialogResult = DialogResult.OK
            };

            buttonCancel_KhrapkoDD = new Button
            {
                Text = "Отмена",
                Location = new Point(300, yPos),
                Width = 100,
                DialogResult = DialogResult.Cancel
            };

            buttonSave_KhrapkoDD.Click += ButtonSave_Click_KhrapkoDD;

            // Добавление элементов на панель
            panelMain_KhrapkoDD.Controls.AddRange(new Control[] {
                labelManufacturer_KhrapkoDD, textBoxManufacturer_KhrapkoDD,
                labelProcessor_KhrapkoDD, textBoxProcessor_KhrapkoDD,
                labelClockSpeed_KhrapkoDD, numericClockSpeed_KhrapkoDD,
                labelRAM_KhrapkoDD, numericRAM_KhrapkoDD,
                labelHDD_KhrapkoDD, numericHDD_KhrapkoDD,
                labelReleaseDate_KhrapkoDD, dateTimePickerRelease_KhrapkoDD,
                labelCompany_KhrapkoDD, comboBoxCompany_KhrapkoDD,
                buttonSave_KhrapkoDD, buttonCancel_KhrapkoDD
            });

            this.Controls.Add(panelMain_KhrapkoDD);
        }

        private void LoadData_KhrapkoDD()
        {
            textBoxManufacturer_KhrapkoDD.Text = PC_KhrapkoDD.Manufacturer_KhrapkoDD;
            textBoxProcessor_KhrapkoDD.Text = PC_KhrapkoDD.ProcessorType_KhrapkoDD;
            numericClockSpeed_KhrapkoDD.Value = (decimal)PC_KhrapkoDD.ClockSpeed_KhrapkoDD;
            numericRAM_KhrapkoDD.Value = PC_KhrapkoDD.RAM_KhrapkoDD;
            numericHDD_KhrapkoDD.Value = PC_KhrapkoDD.HDD_KhrapkoDD;
            dateTimePickerRelease_KhrapkoDD.Value = PC_KhrapkoDD.ReleaseDate_KhrapkoDD;
        }

        private void LoadCompanies_KhrapkoDD()
        {
            comboBoxCompany_KhrapkoDD.Items.Clear();
            comboBoxCompany_KhrapkoDD.Items.Add("-- Не выбрано --");

            foreach (var company in companies)
            {
                comboBoxCompany_KhrapkoDD.Items.Add(company);
            }

            if (PC_KhrapkoDD.CompanyId_KhrapkoDD != null)
            {
                var selectedCompany = companies.Find(c => c.Id == PC_KhrapkoDD.CompanyId_KhrapkoDD);
                if (selectedCompany != null)
                {
                    comboBoxCompany_KhrapkoDD.SelectedItem = selectedCompany;
                }
                else
                {
                    comboBoxCompany_KhrapkoDD.SelectedIndex = 0;
                }
            }
            else
            {
                comboBoxCompany_KhrapkoDD.SelectedIndex = 0;
            }
        }

        private void ButtonSave_Click_KhrapkoDD(object sender, EventArgs e)
        {
            if (ValidateData_KhrapkoDD())
            {
                SaveData_KhrapkoDD();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool ValidateData_KhrapkoDD()
        {
            if (string.IsNullOrWhiteSpace(textBoxManufacturer_KhrapkoDD.Text))
            {
                MessageBox.Show("Введите фирму-изготовитель", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxManufacturer_KhrapkoDD.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxProcessor_KhrapkoDD.Text))
            {
                MessageBox.Show("Введите тип процессора", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxProcessor_KhrapkoDD.Focus();
                return false;
            }

            return true;
        }

        private void SaveData_KhrapkoDD()
        {
            PC_KhrapkoDD.Manufacturer_KhrapkoDD = textBoxManufacturer_KhrapkoDD.Text.Trim();
            PC_KhrapkoDD.ProcessorType_KhrapkoDD = textBoxProcessor_KhrapkoDD.Text.Trim();
            PC_KhrapkoDD.ClockSpeed_KhrapkoDD = (double)numericClockSpeed_KhrapkoDD.Value;
            PC_KhrapkoDD.RAM_KhrapkoDD = (int)numericRAM_KhrapkoDD.Value;
            PC_KhrapkoDD.HDD_KhrapkoDD = (int)numericHDD_KhrapkoDD.Value;
            PC_KhrapkoDD.ReleaseDate_KhrapkoDD = dateTimePickerRelease_KhrapkoDD.Value;

            if (comboBoxCompany_KhrapkoDD.SelectedIndex > 0)
            {
                var selectedCompany = comboBoxCompany_KhrapkoDD.SelectedItem as Company_KhrapkoDD;
                PC_KhrapkoDD.CompanyId_KhrapkoDD = selectedCompany?.Id;
            }
            else
            {
                PC_KhrapkoDD.CompanyId_KhrapkoDD = null;
            }
        }
    }
}
