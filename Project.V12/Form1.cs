using LibraryKhrapkoDD.Models;
using Project.V12.DataModels;
using Project.V12.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Project.V12.Forms
{
    public partial class MainForm_KhrapkoDD : Form
    {
        private DataStore_KhrapkoDD dataStore;
        private FileService_KhrapkoDD fileService;

        // Элементы управления
        private MenuStrip menuStripMain_KhrapkoDD;
        private ToolStrip toolStripMain_KhrapkoDD;
        private DataGridView dataGridViewPC_KhrapkoDD;
        private Panel panelSearch_KhrapkoDD;
        private StatusStrip statusStripMain_KhrapkoDD;

        public MainForm_KhrapkoDD()
        {
            InitializeComponent_KhrapkoDD();
            dataStore = new DataStore_KhrapkoDD();
            fileService = new FileService_KhrapkoDD();
            LoadInitialData_KhrapkoDD();
            UpdateStatus_KhrapkoDD();
        }

        private void InitializeComponent_KhrapkoDD()
        {
            // Настройка формы
            this.Text = "Управление персональными ЭВМ - Khrapko D.D.";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);

            // Создание меню
            CreateMenuStrip_KhrapkoDD();

            // Создание панели инструментов
            CreateToolStrip_KhrapkoDD();

            // Создание DataGridView
            CreateDataGridView_KhrapkoDD();

            // Создание панели поиска
            CreateSearchPanel_KhrapkoDD();

            // Создание статус-бара
            CreateStatusStrip_KhrapkoDD();

            // Настройка расположения
            SetupLayout_KhrapkoDD();
        }

        private void CreateMenuStrip_KhrapkoDD()
        {
            menuStripMain_KhrapkoDD = new MenuStrip();

            // Файл
            var menuItemFile_KhrapkoDD = new ToolStripMenuItem("Файл");
            menuItemFile_KhrapkoDD.DropDownItems.Add("Загрузить ПЭВМ...", null, (s, e) => LoadPCsFromFile_KhrapkoDD());
            menuItemFile_KhrapkoDD.DropDownItems.Add("Сохранить ПЭВМ...", null, (s, e) => SavePCsToFile_KhrapkoDD());
            menuItemFile_KhrapkoDD.DropDownItems.Add(new ToolStripSeparator());
            menuItemFile_KhrapkoDD.DropDownItems.Add("Загрузить фирмы...", null, (s, e) => LoadCompaniesFromFile_KhrapkoDD());
            menuItemFile_KhrapkoDD.DropDownItems.Add("Сохранить фирмы...", null, (s, e) => SaveCompaniesToFile_KhrapkoDD());
            menuItemFile_KhrapkoDD.DropDownItems.Add(new ToolStripSeparator());
            menuItemFile_KhrapkoDD.DropDownItems.Add("Выход", null, (s, e) => Close());

            // Правка
            var menuItemEdit_KhrapkoDD = new ToolStripMenuItem("Правка");
            menuItemEdit_KhrapkoDD.DropDownItems.Add("Добавить ПЭВМ", null, (s, e) => AddPC_KhrapkoDD());
            menuItemEdit_KhrapkoDD.DropDownItems.Add("Редактировать ПЭВМ", null, (s, e) => EditPC_KhrapkoDD());
            menuItemEdit_KhrapkoDD.DropDownItems.Add("Удалить ПЭВМ", null, (s, e) => DeletePC_KhrapkoDD());
            menuItemEdit_KhrapkoDD.DropDownItems.Add(new ToolStripSeparator());
            menuItemEdit_KhrapkoDD.DropDownItems.Add("Управление фирмами", null, (s, e) => ShowCompaniesForm_KhrapkoDD());

            // Вид
            var menuItemView_KhrapkoDD = new ToolStripMenuItem("Вид");
            menuItemView_KhrapkoDD.DropDownItems.Add("Сортировать по производителю", null, (s, e) => SortByManufacturer_KhrapkoDD());
            menuItemView_KhrapkoDD.DropDownItems.Add("Сортировать по частоте", null, (s, e) => SortByClockSpeed_KhrapkoDD());
            menuItemView_KhrapkoDD.DropDownItems.Add("Сортировать по ОЗУ", null, (s, e) => SortByRAM_KhrapkoDD());
            menuItemView_KhrapkoDD.DropDownItems.Add(new ToolStripSeparator());
            menuItemView_KhrapkoDD.DropDownItems.Add("Показать статистику", null, (s, e) => ShowStatistics_KhrapkoDD());
            menuItemView_KhrapkoDD.DropDownItems.Add("Показать графики", null, (s, e) => ShowCharts_KhrapkoDD());

            // Справка
            var menuItemHelp_KhrapkoDD = new ToolStripMenuItem("Справка");
            menuItemHelp_KhrapkoDD.DropDownItems.Add("Руководство пользователя", null, (s, e) => ShowHelp_KhrapkoDD());
            menuItemHelp_KhrapkoDD.DropDownItems.Add("О программе", null, (s, e) => ShowAbout_KhrapkoDD());

            menuStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                menuItemFile_KhrapkoDD,
                menuItemEdit_KhrapkoDD,
                menuItemView_KhrapkoDD,
                menuItemHelp_KhrapkoDD
            });

            this.Controls.Add(menuStripMain_KhrapkoDD);
        }

        private void CreateToolStrip_KhrapkoDD()
        {
            toolStripMain_KhrapkoDD = new ToolStrip();
            toolStripMain_KhrapkoDD.ImageScalingSize = new Size(24, 24);

            var buttonAddPC_KhrapkoDD = new ToolStripButton("Добавить");
            buttonAddPC_KhrapkoDD.ToolTipText = "Добавить новую ПЭВМ";
            buttonAddPC_KhrapkoDD.Click += (s, e) => AddPC_KhrapkoDD();

            var buttonEditPC_KhrapkoDD = new ToolStripButton("Редактировать");
            buttonEditPC_KhrapkoDD.ToolTipText = "Редактировать выбранную ПЭВМ";
            buttonEditPC_KhrapkoDD.Click += (s, e) => EditPC_KhrapkoDD();

            var buttonDeletePC_KhrapkoDD = new ToolStripButton("Удалить");
            buttonDeletePC_KhrapkoDD.ToolTipText = "Удалить выбранную ПЭВМ";
            buttonDeletePC_KhrapkoDD.Click += (s, e) => DeletePC_KhrapkoDD();

            toolStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                buttonAddPC_KhrapkoDD,
                buttonEditPC_KhrapkoDD,
                buttonDeletePC_KhrapkoDD,
                new ToolStripSeparator()
            });

            // Поле поиска в ToolStrip
            var labelSearch_KhrapkoDD = new ToolStripLabel("Поиск:");
            var comboBoxSearchField_KhrapkoDD = new ToolStripComboBox();
            comboBoxSearchField_KhrapkoDD.Items.AddRange(new string[] { "Все поля", "Производитель", "Процессор", "Фирма" });
            comboBoxSearchField_KhrapkoDD.SelectedIndex = 0;
            comboBoxSearchField_KhrapkoDD.ToolTipText = "Выберите поле для поиска";

            var textBoxSearch_KhrapkoDD = new ToolStripTextBox();
            textBoxSearch_KhrapkoDD.Width = 200;
            textBoxSearch_KhrapkoDD.ToolTipText = "Введите текст для поиска";
            textBoxSearch_KhrapkoDD.TextChanged += (s, e) => SearchPCs_KhrapkoDD(textBoxSearch_KhrapkoDD.Text, comboBoxSearchField_KhrapkoDD.Text);

            toolStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                labelSearch_KhrapkoDD,
                comboBoxSearchField_KhrapkoDD,
                textBoxSearch_KhrapkoDD,
                new ToolStripSeparator()
            });

            // Кнопки фильтрации
            var buttonFilter_KhrapkoDD = new ToolStripButton("Фильтр");
            buttonFilter_KhrapkoDD.ToolTipText = "Применить фильтр";
            buttonFilter_KhrapkoDD.Click += (s, e) => ShowFilterDialog_KhrapkoDD();

            var buttonClearFilter_KhrapkoDD = new ToolStripButton("Сбросить");
            buttonClearFilter_KhrapkoDD.ToolTipText = "Сбросить фильтр";
            buttonClearFilter_KhrapkoDD.Click += (s, e) => ClearFilter_KhrapkoDD();

            toolStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                buttonFilter_KhrapkoDD,
                buttonClearFilter_KhrapkoDD,
                new ToolStripSeparator()
            });

            // Кнопки статистики и графиков
            var buttonStatistics_KhrapkoDD = new ToolStripButton("Статистика");
            buttonStatistics_KhrapkoDD.ToolTipText = "Показать статистику";
            buttonStatistics_KhrapkoDD.Click += (s, e) => ShowStatistics_KhrapkoDD();

            var buttonCharts_KhrapkoDD = new ToolStripButton("Графики");
            buttonCharts_KhrapkoDD.ToolTipText = "Показать графики";
            buttonCharts_KhrapkoDD.Click += (s, e) => ShowCharts_KhrapkoDD();

            toolStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                buttonStatistics_KhrapkoDD,
                buttonCharts_KhrapkoDD
            });

            this.Controls.Add(toolStripMain_KhrapkoDD);
        }

        private void CreateDataGridView_KhrapkoDD()
        {
            dataGridViewPC_KhrapkoDD = new DataGridView();
            dataGridViewPC_KhrapkoDD.Dock = DockStyle.Fill;
            dataGridViewPC_KhrapkoDD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPC_KhrapkoDD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPC_KhrapkoDD.MultiSelect = false;
            dataGridViewPC_KhrapkoDD.ReadOnly = true;
            dataGridViewPC_KhrapkoDD.AllowUserToAddRows = false;
            dataGridViewPC_KhrapkoDD.AllowUserToDeleteRows = false;

            // Добавление колонок
            dataGridViewPC_KhrapkoDD.Columns.Add("Manufacturer", "Производитель");
            dataGridViewPC_KhrapkoDD.Columns.Add("Processor", "Тип процессора");
            dataGridViewPC_KhrapkoDD.Columns.Add("ClockSpeed", "Тактовая частота (ГГц)");
            dataGridViewPC_KhrapkoDD.Columns.Add("RAM", "Объем ОЗУ (ГБ)");
            dataGridViewPC_KhrapkoDD.Columns.Add("HDD", "Объем ЖД (ГБ)");
            dataGridViewPC_KhrapkoDD.Columns.Add("ReleaseDate", "Дата выпуска");
            dataGridViewPC_KhrapkoDD.Columns.Add("Company", "Фирма-реализатор");

            // Настройка ширины колонок
            dataGridViewPC_KhrapkoDD.Columns["ReleaseDate"].Width = 100;
            dataGridViewPC_KhrapkoDD.Columns["ClockSpeed"].Width = 120;
            dataGridViewPC_KhrapkoDD.Columns["RAM"].Width = 100;
            dataGridViewPC_KhrapkoDD.Columns["HDD"].Width = 100;
        }

        private void CreateSearchPanel_KhrapkoDD()
        {
            panelSearch_KhrapkoDD = new Panel();
            panelSearch_KhrapkoDD.Dock = DockStyle.Bottom;
            panelSearch_KhrapkoDD.Height = 40;
            panelSearch_KhrapkoDD.BackColor = SystemColors.ControlLight;

            var labelResults_KhrapkoDD = new Label();
            labelResults_KhrapkoDD.Text = "Найдено записей: 0";
            labelResults_KhrapkoDD.Location = new Point(10, 10);
            labelResults_KhrapkoDD.Name = "labelSearchResults_KhrapkoDD";

            panelSearch_KhrapkoDD.Controls.Add(labelResults_KhrapkoDD);
        }

        private void CreateStatusStrip_KhrapkoDD()
        {
            statusStripMain_KhrapkoDD = new StatusStrip();
            statusStripMain_KhrapkoDD.Dock = DockStyle.Bottom;

            var labelStatus_KhrapkoDD = new ToolStripStatusLabel();
            labelStatus_KhrapkoDD.Text = "Готово";
            labelStatus_KhrapkoDD.Name = "labelStatus_KhrapkoDD";

            var labelRecordCount_KhrapkoDD = new ToolStripStatusLabel();
            labelRecordCount_KhrapkoDD.Text = "Записей: 0";
            labelRecordCount_KhrapkoDD.Name = "labelRecordCount_KhrapkoDD";
            labelRecordCount_KhrapkoDD.BorderSides = ToolStripStatusLabelBorderSides.Left;
            labelRecordCount_KhrapkoDD.BorderStyle = Border3DStyle.Etched;

            statusStripMain_KhrapkoDD.Items.AddRange(new ToolStripItem[] {
                labelStatus_KhrapkoDD,
                new ToolStripStatusLabel { Spring = true },
                labelRecordCount_KhrapkoDD
            });
        }

        private void SetupLayout_KhrapkoDD()
        {
            // Контейнер для DataGridView
            var panelMain_KhrapkoDD = new Panel();
            panelMain_KhrapkoDD.Dock = DockStyle.Fill;
            panelMain_KhrapkoDD.Padding = new Padding(10);

            panelMain_KhrapkoDD.Controls.Add(dataGridViewPC_KhrapkoDD);

            this.Controls.Add(panelMain_KhrapkoDD);
            this.Controls.Add(panelSearch_KhrapkoDD);
            this.Controls.Add(statusStripMain_KhrapkoDD);

            // Убедимся, что меню и тулбар сверху
            this.Controls.SetChildIndex(menuStripMain_KhrapkoDD, 0);
            this.Controls.SetChildIndex(toolStripMain_KhrapkoDD, 1);
        }

        private void LoadInitialData_KhrapkoDD()
        {
            // Загрузка тестовых данных
            var company1 = new Company_KhrapkoDD
            {
                Name_KhrapkoDD = "Компьютерный мир",
                Address_KhrapkoDD = "ул. Ленина, 10",
                Phone_KhrapkoDD = "+7 (495) 123-45-67",
                Notes_KhrapkoDD = "Официальный дилер"
            };

            var company2 = new Company_KhrapkoDD
            {
                Name_KhrapkoDD = "Электрон-Сервис",
                Address_KhrapkoDD = "пр. Мира, 25",
                Phone_KhrapkoDD = "+7 (495) 987-65-43",
                Notes_KhrapkoDD = "Сервисный центр"
            };

            dataStore.Companies.AddRange(new[] { company1, company2 });

            // Тестовые ПЭВМ
            dataStore.PCs.AddRange(new[]
            {
                new PC_KhrapkoDD
                {
                    Manufacturer_KhrapkoDD = "Dell",
                    ProcessorType_KhrapkoDD = "Intel Core i5",
                    ClockSpeed_KhrapkoDD = 3.2,
                    RAM_KhrapkoDD = 8,
                    HDD_KhrapkoDD = 1000,
                    ReleaseDate_KhrapkoDD = new DateTime(2022, 3, 15),
                    CompanyId_KhrapkoDD = company1.Id
                },
                new PC_KhrapkoDD
                {
                    Manufacturer_KhrapkoDD = "HP",
                    ProcessorType_KhrapkoDD = "AMD Ryzen 7",
                    ClockSpeed_KhrapkoDD = 3.8,
                    RAM_KhrapkoDD = 16,
                    HDD_KhrapkoDD = 2000,
                    ReleaseDate_KhrapkoDD = new DateTime(2023, 1, 20),
                    CompanyId_KhrapkoDD = company2.Id
                },
                new PC_KhrapkoDD
                {
                    Manufacturer_KhrapkoDD = "Lenovo",
                    ProcessorType_KhrapkoDD = "Intel Core i7",
                    ClockSpeed_KhrapkoDD = 4.2,
                    RAM_KhrapkoDD = 32,
                    HDD_KhrapkoDD = 512,
                    ReleaseDate_KhrapkoDD = new DateTime(2023, 6, 10),
                    CompanyId_KhrapkoDD = company1.Id
                }
            });

            RefreshDataGrid_KhrapkoDD();
        }

        private void RefreshDataGrid_KhrapkoDD()
        {
            dataGridViewPC_KhrapkoDD.Rows.Clear();

            foreach (var pc in dataStore.PCs)
            {
                var company = dataStore.Companies.FirstOrDefault(c => c.Id == pc.CompanyId_KhrapkoDD);
                string companyName = company != null ? company.Name_KhrapkoDD : "Не указана";

                dataGridViewPC_KhrapkoDD.Rows.Add(
                    pc.Manufacturer_KhrapkoDD,
                    pc.ProcessorType_KhrapkoDD,
                    pc.ClockSpeed_KhrapkoDD.ToString("F1"),
                    pc.RAM_KhrapkoDD,
                    pc.HDD_KhrapkoDD,
                    pc.ReleaseDate_KhrapkoDD.ToString("dd.MM.yyyy"),
                    companyName
                );
            }

            UpdateStatus_KhrapkoDD();
        }

        private void UpdateStatus_KhrapkoDD()
        {
            var statusLabel = statusStripMain_KhrapkoDD.Items["labelRecordCount_KhrapkoDD"] as ToolStripStatusLabel;
            if (statusLabel != null)
            {
                statusLabel.Text = $"Записей: {dataStore.PCs.Count} | Фирм: {dataStore.Companies.Count}";
            }
        }

        // Основные методы функционала
        private void AddPC_KhrapkoDD()
        {
            var form = new PCEditForm_KhrapkoDD(null, dataStore.Companies);
            if (form.ShowDialog() == DialogResult.OK)
            {
                dataStore.PCs.Add(form.PC_KhrapkoDD);
                RefreshDataGrid_KhrapkoDD();
                ShowMessage_KhrapkoDD("ПЭВМ успешно добавлена", "Добавление");
            }
        }

        private void EditPC_KhrapkoDD()
        {
            if (dataGridViewPC_KhrapkoDD.SelectedRows.Count == 0)
            {
                ShowMessage_KhrapkoDD("Выберите запись для редактирования", "Предупреждение", MessageBoxIcon.Warning);
                return;
            }

            int index = dataGridViewPC_KhrapkoDD.SelectedRows[0].Index;
            if (index >= 0 && index < dataStore.PCs.Count)
            {
                var form = new PCEditForm_KhrapkoDD(dataStore.PCs[index], dataStore.Companies);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshDataGrid_KhrapkoDD();
                    ShowMessage_KhrapkoDD("ПЭВМ успешно обновлена", "Редактирование");
                }
            }
        }

        private void DeletePC_KhrapkoDD()
        {
            if (dataGridViewPC_KhrapkoDD.SelectedRows.Count == 0)
            {
                ShowMessage_KhrapkoDD("Выберите запись для удаления", "Предупреждение", MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранную ПЭВМ?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int index = dataGridViewPC_KhrapkoDD.SelectedRows[0].Index;
                if (index >= 0 && index < dataStore.PCs.Count)
                {
                    dataStore.PCs.RemoveAt(index);
                    RefreshDataGrid_KhrapkoDD();
                    ShowMessage_KhrapkoDD("ПЭВМ успешно удалена", "Удаление");
                }
            }
        }

        private void SearchPCs_KhrapkoDD(string searchText, string searchField)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshDataGrid_KhrapkoDD();
                return;
            }

            var results = dataStore.PCs.Where(pc =>
            {
                switch (searchField)
                {
                    case "Производитель":
                        return pc.Manufacturer_KhrapkoDD.Contains(searchText, StringComparison.OrdinalIgnoreCase);
                    case "Процессор":
                        return pc.ProcessorType_KhrapkoDD.Contains(searchText, StringComparison.OrdinalIgnoreCase);
                    case "Фирма":
                        var company = dataStore.Companies.FirstOrDefault(c => c.Id == pc.CompanyId_KhrapkoDD);
                        return company?.Name_KhrapkoDD.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false;
                    default: // Все поля
                        return pc.Manufacturer_KhrapkoDD.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                               pc.ProcessorType_KhrapkoDD.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                               pc.ClockSpeed_KhrapkoDD.ToString().Contains(searchText) ||
                               pc.RAM_KhrapkoDD.ToString().Contains(searchText) ||
                               pc.HDD_KhrapkoDD.ToString().Contains(searchText);
                }
            }).ToList();

            DisplaySearchResults_KhrapkoDD(results);
        }

        private void DisplaySearchResults_KhrapkoDD(List<PC_KhrapkoDD> results)
        {
            dataGridViewPC_KhrapkoDD.Rows.Clear();

            foreach (var pc in results)
            {
                var company = dataStore.Companies.FirstOrDefault(c => c.Id == pc.CompanyId_KhrapkoDD);
                string companyName = company != null ? company.Name_KhrapkoDD : "Не указана";

                dataGridViewPC_KhrapkoDD.Rows.Add(
                    pc.Manufacturer_KhrapkoDD,
                    pc.ProcessorType_KhrapkoDD,
                    pc.ClockSpeed_KhrapkoDD.ToString("F1"),
                    pc.RAM_KhrapkoDD,
                    pc.HDD_KhrapkoDD,
                    pc.ReleaseDate_KhrapkoDD.ToString("dd.MM.yyyy"),
                    companyName
                );
            }

            // Обновляем панель поиска
            var label = panelSearch_KhrapkoDD.Controls["labelSearchResults_KhrapkoDD"] as Label;
            if (label != null)
            {
                label.Text = $"Найдено записей: {results.Count}";
            }
        }

        private void SortByManufacturer_KhrapkoDD()
        {
            dataStore.PCs = dataStore.PCs.OrderBy(p => p.Manufacturer_KhrapkoDD).ToList();
            RefreshDataGrid_KhrapkoDD();
        }

        private void SortByClockSpeed_KhrapkoDD()
        {
            dataStore.PCs = dataStore.PCs.OrderByDescending(p => p.ClockSpeed_KhrapkoDD).ToList();
            RefreshDataGrid_KhrapkoDD();
        }

        private void SortByRAM_KhrapkoDD()
        {
            dataStore.PCs = dataStore.PCs.OrderByDescending(p => p.RAM_KhrapkoDD).ToList();
            RefreshDataGrid_KhrapkoDD();
        }

        private void ShowStatistics_KhrapkoDD()
        {
            var form = new StatisticsForm_KhrapkoDD(dataStore.PCs, dataStore.Companies);
            form.ShowDialog();
        }

        private void ShowCharts_KhrapkoDD()
        {
            var form = new ChartForm_KhrapkoDD(dataStore.PCs, dataStore.Companies);
            form.ShowDialog();
        }

        private void ShowCompaniesForm_KhrapkoDD()
        {
            var form = new CompanyForm_KhrapkoDD(dataStore.Companies);
            if (form.ShowDialog() == DialogResult.OK)
            {
                dataStore.Companies = form.Companies_KhrapkoDD;
                RefreshDataGrid_KhrapkoDD();
            }
        }

        private void LoadPCsFromFile_KhrapkoDD()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.Title = "Загрузить данные ПЭВМ";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var pcs = fileService.LoadPCsFromCSV_KhrapkoDD(dialog.FileName);
                        dataStore.PCs.AddRange(pcs);
                        RefreshDataGrid_KhrapkoDD();
                        ShowMessage_KhrapkoDD($"Загружено {pcs.Count} записей", "Загрузка данных");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage_KhrapkoDD($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SavePCsToFile_KhrapkoDD()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.Title = "Сохранить данные ПЭВМ";
                dialog.FileName = "pcs_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        fileService.SavePCsToCSV_KhrapkoDD(dataStore.PCs, dialog.FileName);
                        ShowMessage_KhrapkoDD($"Сохранено {dataStore.PCs.Count} записей", "Сохранение данных");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage_KhrapkoDD($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadCompaniesFromFile_KhrapkoDD()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.Title = "Загрузить данные фирм";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var companies = fileService.LoadCompaniesFromCSV_KhrapkoDD(dialog.FileName);
                        dataStore.Companies.AddRange(companies);
                        RefreshDataGrid_KhrapkoDD();
                        ShowMessage_KhrapkoDD($"Загружено {companies.Count} фирм", "Загрузка данных");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage_KhrapkoDD($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveCompaniesToFile_KhrapkoDD()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.Title = "Сохранить данные фирм";
                dialog.FileName = "companies_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        fileService.SaveCompaniesToCSV_KhrapkoDD(dataStore.Companies, dialog.FileName);
                        ShowMessage_KhrapkoDD($"Сохранено {dataStore.Companies.Count} фирм", "Сохранение данных");
                    }
                    catch (Exception ex)
                    {
                        ShowMessage_KhrapkoDD($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ShowFilterDialog_KhrapkoDD()
        {
            // Реализация диалога фильтрации
            var form = new Form
            {
                Text = "Фильтр ПЭВМ",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent
            };

            // Добавьте элементы управления для фильтрации
            var buttonApply_KhrapkoDD = new Button
            {
                Text = "Применить",
                DialogResult = DialogResult.OK,
                Location = new Point(200, 220)
            };

            form.Controls.Add(buttonApply_KhrapkoDD);

            if (form.ShowDialog() == DialogResult.OK)
            {
                // Применить фильтр
            }
        }

        private void ClearFilter_KhrapkoDD()
        {
            RefreshDataGrid_KhrapkoDD();
            var label = panelSearch_KhrapkoDD.Controls["labelSearchResults_KhrapkoDD"] as Label;
            if (label != null)
            {
                label.Text = "Найдено записей: 0";
            }
        }

        private void ShowHelp_KhrapkoDD()
        {
            var helpText = @"Руководство пользователя

1. Добавление ПЭВМ:
   - Нажмите кнопку 'Добавить' или выберите 'Правка -> Добавить ПЭВМ'
   - Заполните все поля формы
   - Нажмите 'Сохранить'

2. Редактирование:
   - Выберите запись в таблице
   - Нажмите кнопку 'Редактировать'
   - Внесите изменения и сохраните

3. Поиск:
   - Используйте поле поиска на панели инструментов
   - Выберите поле для поиска из выпадающего списка

4. Сортировка:
   - Используйте меню 'Вид -> Сортировать по...'

5. Статистика и графики:
   - Доступны через меню 'Вид' или кнопки на панели инструментов";

            MessageBox.Show(helpText, "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAbout_KhrapkoDD()
        {
            var aboutText = @"Управление персональными ЭВМ
Версия 1.0
Разработчик: Khrapko D.D.
Дата сборки: " + DateTime.Now.ToString("dd.MM.yyyy") + @"

Функционал:
- Управление данными о ПЭВМ
- Управление фирмами-реализаторами
- Поиск, сортировка и фильтрация
- Статистика и графики
- Экспорт/импорт в CSV";

            MessageBox.Show(aboutText, "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowMessage_KhrapkoDD(string message, string title, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
    }
}