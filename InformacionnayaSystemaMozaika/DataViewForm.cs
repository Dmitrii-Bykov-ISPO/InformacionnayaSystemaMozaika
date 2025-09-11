using System.ComponentModel;
using System.Data;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Предприятие_Мозайка
{
    public partial class DataViewForm : Form
    {
        private readonly DataBaseContext _context;
        private readonly string _tableName;
        private Type _entityType;
        private DataGridView _dataGridView;
        private Panel _detailPanel;
        private Button _refreshButton;
        private Button _saveButton;
        private Button _addButton;
        private List<Control> _detailControls;
        private object _currentEntity;
        private bool _isNewEntity = false;
        private Employee user;
        private readonly Color _mainBackgroundColor = Color.White;
        private readonly Color _secondaryBackgroundColor = Color.FromArgb(0xAB, 0xCF, 0xCE);
        private readonly Color _accentColor = Color.FromArgb(0x54, 0x6F, 0x94);
        private readonly Font _comicSansFont = new Font("Comic Sans MS", 9);
        public DataViewForm(string tableName, Employee? user)
        {
            _tableName = tableName;
            _context = new DataBaseContext();
            _detailControls = new List<Control>();
            this.user = user;
            InitializeComponent();
            InitializeCustomComponents();
            LoadData();
        }
        private void InitializeCustomComponents()
        {
            this.Text = $"Просмотр данных: {_tableName}";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _mainBackgroundColor;
            this.Font = _comicSansFont;
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _mainBackgroundColor
            };
            _refreshButton = new Button
            {
                Text = "Обновить",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Comic Sans MS", 10),
                BackColor = _accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _refreshButton.FlatAppearance.BorderSize = 0;
            _refreshButton.Click += RefreshButton_Click;
            _addButton = new Button
            {
                Text = "Добавить новую запись",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Comic Sans MS", 10),
                BackColor = _accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _addButton.FlatAppearance.BorderSize = 0;
            _addButton.Click += AddButton_Click;
            _saveButton = new Button
            {
                Text = "Сохранить изменения",
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Comic Sans MS", 10),
                BackColor = _accentColor,
                ForeColor = Color.White,
                Enabled = false,
                FlatStyle = FlatStyle.Flat
            };
            _saveButton.FlatAppearance.BorderSize = 0;
            _saveButton.Click += SaveButton_Click;
            _dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                Font = _comicSansFont,
                BackgroundColor = _mainBackgroundColor,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.None,
                ScrollBars = ScrollBars.Both,
                EnableHeadersVisualStyles = false
            };
            _dataGridView.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _accentColor,
                ForeColor = Color.White,
                Font = new Font("Comic Sans MS", 9, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };
            _dataGridView.RowHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _secondaryBackgroundColor,
                ForeColor = Color.Black,
                Font = _comicSansFont
            };
            _dataGridView.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _mainBackgroundColor,
                ForeColor = Color.Black,
                Font = _comicSansFont,
                SelectionBackColor = _secondaryBackgroundColor,
                SelectionForeColor = Color.Black
            };
            _dataGridView.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _secondaryBackgroundColor,
                ForeColor = Color.Black
            };
            _dataGridView.SelectionChanged += DataGridView_SelectionChanged;
            _dataGridView.CellDoubleClick += DataGridView_CellDoubleClick;
            var splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 300,
                BackColor = _mainBackgroundColor
            };
            splitContainer.Panel1.Controls.Add(_dataGridView);
            var detailGroupBox = new GroupBox
            {
                Text = "Детальная информация",
                Dock = DockStyle.Fill,
                Font = new Font("Comic Sans MS", 10, FontStyle.Bold),
                ForeColor = _accentColor,
                BackColor = _mainBackgroundColor
            };
            _detailPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = _mainBackgroundColor
            };
            detailGroupBox.Controls.Add(_detailPanel);
            if (user != null)
            {
                splitContainer.Panel2.Controls.Add(detailGroupBox);
            }
            mainPanel.Controls.Add(splitContainer);
            mainPanel.Controls.Add(_saveButton);
            mainPanel.Controls.Add(_addButton);
            mainPanel.Controls.Add(_refreshButton);
            this.Controls.Add(mainPanel);
        }
        private void LoadData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _entityType = GetEntityType(_tableName);
                if (_entityType == null)
                {
                    MessageBox.Show($"Таблица {_tableName} не найдена", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }
                var data = LoadDataFromContext();
                var dataTable = new DataTable();
                var properties = GetDisplayProperties(_entityType);
                foreach (var prop in properties)
                {
                    var columnType = GetColumnType(prop.PropertyType);
                    dataTable.Columns.Add(prop.Name, columnType);
                }
                foreach (var item in data)
                {
                    var row = dataTable.NewRow();
                    foreach (var prop in properties)
                    {
                        var value = prop.GetValue(item);
                        row[prop.Name] = FormatValueForDataTable(value, prop.PropertyType);
                    }
                    dataTable.Rows.Add(row);
                }
                _dataGridView.DataSource = dataTable;
                foreach (DataGridViewColumn column in _dataGridView.Columns)
                {
                    var prop = _entityType.GetProperty(column.Name);
                    if (prop != null)
                    {
                        column.HeaderText = GetDisplayName(prop);
                    }
                }
                _dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        private List<object> LoadDataFromContext()
        {
            switch (_tableName)
            {
                case "Employee": return _context.Employee.Cast<object>().ToList();
                case "Product": return _context.Product.Cast<object>().ToList();
                case "Material": return _context.Material.Cast<object>().ToList();
                case "Applications": return _context.Applications.Cast<object>().ToList();
                case "Partner": return _context.Partner.Cast<object>().ToList();
                case "Storage": return _context.Storage.Cast<object>().ToList();
                case "Workshop": return _context.Workshop.Cast<object>().ToList();
                case "Dealer": return _context.Dealer.Cast<object>().ToList();
                case "Package": return _context.Package.Cast<object>().ToList();
                case "AccessLevel": return _context.AccessLevel.Cast<object>().ToList();
                case "EmployeeAccessLevel": return _context.EmployeeAccessLevel.Cast<object>().ToList();
                case "EmployeeMoveHistory": return _context.EmployeeMoveHistory.Cast<object>().ToList();
                case "MaterialOnStorage": return _context.MaterialOnStorage.Cast<object>().ToList();
                case "ProductMaterials": return _context.ProductMaterials.Cast<object>().ToList();
                case "SellLocations": return _context.SellLocations.Cast<object>().ToList();
                case "SellHistory": return _context.SellHistory.Cast<object>().ToList();
                case "RatingHistory": return _context.RatingHistory.Cast<object>().ToList();
                case "SupplyHistory": return _context.SupplyHistory.Cast<object>().ToList();
                default: return new List<object>();
            }
        }
        private Type GetColumnType(Type propertyType)
        {
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            if (underlyingType == typeof(byte[])) return typeof(string);
            if (underlyingType == typeof(DateOnly)) return typeof(DateTime);
            if (underlyingType == typeof(TimeOnly)) return typeof(TimeSpan);
            if (underlyingType == typeof(decimal)) return typeof(decimal);
            return underlyingType;
        }
        private object FormatValueForDataTable(object value, Type propertyType)
        {
            if (value == null) return DBNull.Value;
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            if (underlyingType == typeof(byte[])) return "[Изображение]";
            if (underlyingType == typeof(DateOnly)) return ((DateOnly)value).ToDateTime(TimeOnly.MinValue);
            if (underlyingType == typeof(TimeOnly)) return ((TimeOnly)value).ToTimeSpan();

            return value;
        }
        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (_dataGridView.SelectedRows.Count == 0) return;

            var selectedRow = _dataGridView.SelectedRows[0];
            ShowDetails(selectedRow);
        }
        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = _dataGridView.Rows[e.RowIndex];
                ShowDetails(row);
            }
        }
        private void ShowDetails(DataGridViewRow row)
        {
            try
            {
                _detailPanel.Controls.Clear();
                _detailControls.Clear();
                _isNewEntity = false;
                var keyProperty = GetKeyProperty(_entityType);
                var keyValue = row.Cells[keyProperty.Name].Value;
                var data = LoadDataFromContext();
                _currentEntity = data.FirstOrDefault(item =>
                {
                    var itemKeyValue = keyProperty.GetValue(item);
                    return itemKeyValue != null && itemKeyValue.Equals(keyValue);
                });
                if (_currentEntity == null) return;
                CreateDetailControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения деталей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateDetailControls()
        {
            _detailPanel.Controls.Clear();
            _detailControls.Clear();
            var properties = GetDisplayProperties(_entityType);
            var yPos = 20;
            foreach (var prop in properties)
            {
                var value = _currentEntity != null ? prop.GetValue(_currentEntity) : GetDefaultValue(prop.PropertyType);
                var label = new Label
                {
                    Text = GetDisplayName(prop) + ":",
                    Location = new Point(20, yPos),
                    Width = 200,
                    Font = new Font("Comic Sans MS", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleRight,
                    ForeColor = _accentColor
                };
                Control inputControl = CreateInputControl(prop, value, yPos);
                _detailPanel.Controls.Add(label);
                _detailPanel.Controls.Add(inputControl);
                _detailControls.Add(inputControl);
                if (prop.PropertyType == typeof(byte[]))
                { yPos += 150; }
                else
                { yPos += 40; }
            }
            _saveButton.Enabled = _isNewEntity;
        }
        private Control CreateInputControl(PropertyInfo prop, object value, int yPos)
        {
            if (prop.PropertyType == typeof(byte[]))
            { return CreatePictureBoxControl(prop, value, yPos); }
            else if (IsForeignKeyProperty(prop) && value != null)
            { return CreateComboBoxControl(prop, value, yPos); }
            else if (prop.PropertyType == typeof(bool) || prop.PropertyType == typeof(bool?))
            { return CreateCheckBoxControl(prop, value, yPos); }
            else if (prop.PropertyType == typeof(DateOnly) || prop.PropertyType == typeof(DateOnly?))
            { return CreateDatePickerControl(prop, value, yPos); }
            else if (prop.PropertyType == typeof(TimeOnly) || prop.PropertyType == typeof(TimeOnly?))
            { return CreateTextBoxControl(prop, value, yPos); }
            else { return CreateTextBoxControl(prop, value, yPos); }
        }
        private Control CreatePictureBoxControl(PropertyInfo prop, object value, int yPos)
        {
            var panel = new Panel
            {
                Location = new Point(230, yPos),
                Size = new Size(300, 130),
                BorderStyle = BorderStyle.FixedSingle,
                Tag = prop,
                BackColor = _mainBackgroundColor
            };
            var pictureBox = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Tag = prop,
                BackColor = _mainBackgroundColor
            };
            if (value is byte[] imageBytes && imageBytes.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        pictureBox.Image = Image.FromStream(ms);
                    }
                }
                catch
                {
                    pictureBox.Image = null;
                }
            }
            var uploadButton = new Button
            {
                Text = "Загрузить изображение",
                Dock = DockStyle.Bottom,
                Height = 30,
                Tag = prop,
                Font = _comicSansFont,
                BackColor = _accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            uploadButton.FlatAppearance.BorderSize = 0;
            uploadButton.Click += UploadButton_Click;
            panel.Controls.Add(pictureBox);
            panel.Controls.Add(uploadButton);
            return panel;
        }
        private Control CreateComboBoxControl(PropertyInfo prop, object value, int yPos)
        {
            var comboBox = new ComboBox
            {
                Location = new Point(230, yPos),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Tag = prop,
                Font = _comicSansFont,
                BackColor = _mainBackgroundColor,
                ForeColor = Color.Black
            };
            LoadComboBoxData(comboBox, prop);
            SetComboBoxValue(comboBox, value);
            comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;

            return comboBox;
        }
        private Control CreateCheckBoxControl(PropertyInfo prop, object value, int yPos)
        {
            var checkBox = new CheckBox
            {
                Location = new Point(230, yPos),
                Checked = value as bool? ?? false,
                Tag = prop,
                Enabled = !IsKeyProperty(prop) || _isNewEntity,
                Font = _comicSansFont
            };
            checkBox.CheckedChanged += CheckBox_CheckedChanged;
            return checkBox;
        }
        private Control CreateDatePickerControl(PropertyInfo prop, object value, int yPos)
        {
            var datePicker = new DateTimePicker
            {
                Location = new Point(230, yPos),
                Width = 300,
                Format = DateTimePickerFormat.Short,
                Tag = prop,
                Enabled = !IsKeyProperty(prop) || _isNewEntity,
                Font = _comicSansFont,
                CalendarTitleBackColor = _accentColor,
                CalendarForeColor = Color.Black
            };
            if (value is DateOnly dateOnly)
            {
                datePicker.Value = dateOnly.ToDateTime(TimeOnly.MinValue);
            }
            else if (value is DateTime dateTime)
            {
                datePicker.Value = dateTime;
            }
            datePicker.ValueChanged += DatePicker_ValueChanged;
            return datePicker;
        }
        private Control CreateTextBoxControl(PropertyInfo prop, object value, int yPos)
        {
            var textBox = new TextBox
            {
                Text = value?.ToString() ?? "",
                Location = new Point(230, yPos),
                Width = 300,
                ReadOnly = IsKeyProperty(prop) && IsNumericType(prop.PropertyType),
                Tag = prop,
                Font = _comicSansFont,
                BackColor = _mainBackgroundColor,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle
            };
            if (!IsKeyProperty(prop) || !IsNumericType(prop.PropertyType))
            {
                textBox.TextChanged += TextBox_TextChanged;
            }
            return textBox;
        }
        private bool IsNumericType(Type type)
        {
            var underlyingType = Nullable.GetUnderlyingType(type) ?? type;
            return underlyingType == typeof(int) ||
                   underlyingType == typeof(decimal) ||
                   underlyingType == typeof(double) ||
                   underlyingType == typeof(float) ||
                   underlyingType == typeof(long) ||
                   underlyingType == typeof(short);
        }
        private void UploadButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var prop = button?.Tag as PropertyInfo;
            if (prop == null) return;
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var imageBytes = File.ReadAllBytes(openFileDialog.FileName);
                        prop.SetValue(_currentEntity, imageBytes);
                        var panel = button.Parent as Panel;
                        var pictureBox = panel?.Controls.OfType<PictureBox>().FirstOrDefault();
                        if (pictureBox != null)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                pictureBox.Image = Image.FromStream(ms);
                            }
                        }
                        _saveButton.Enabled = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void LoadComboBoxData(ComboBox comboBox, PropertyInfo prop)
        {
            try
            {
                var relatedEntityType = GetRelatedEntityType(prop);
                if (relatedEntityType != null)
                {
                    List<object> relatedData = new List<object>();
                    switch (relatedEntityType.Name)
                    {
                        case "Employee": relatedData = _context.Employee.Cast<object>().ToList(); break;
                        case "Product": relatedData = _context.Product.Cast<object>().ToList(); break;
                        case "Material": relatedData = _context.Material.Cast<object>().ToList(); break;
                        case "Partner": relatedData = _context.Partner.Cast<object>().ToList(); break;
                        case "Storage": relatedData = _context.Storage.Cast<object>().ToList(); break;
                        case "Workshop": relatedData = _context.Workshop.Cast<object>().ToList(); break;
                        case "Dealer": relatedData = _context.Dealer.Cast<object>().ToList(); break;
                        case "AccessLevel": relatedData = _context.AccessLevel.Cast<object>().ToList(); break;
                    }

                    var displayProperty = GetDisplayPropertyName(relatedEntityType);
                    var valueProperty = GetKeyProperty(relatedEntityType);

                    comboBox.DisplayMember = displayProperty;
                    comboBox.ValueMember = valueProperty.Name;

                    comboBox.DataSource = relatedData;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных для ComboBox: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void SetComboBoxValue(ComboBox comboBox, object value)
        {
            if (comboBox.DataSource != null && value != null)
            {
                foreach (var item in comboBox.Items)
                {
                    var itemValue = comboBox.ValueMember != null ?
                        item.GetType().GetProperty(comboBox.ValueMember)?.GetValue(item) :
                        item;

                    if (itemValue != null && itemValue.Equals(value))
                    {
                        comboBox.SelectedItem = item;
                        return;
                    }
                }
            }
        }
        private object GetDefaultValue(Type type)
        {
            if (type == typeof(string)) return string.Empty;
            if (type == typeof(int)) return 0;
            if (type == typeof(decimal)) return 0m;
            if (type == typeof(bool)) return false;
            if (type == typeof(DateTime)) return DateTime.Now;
            if (type == typeof(DateOnly)) return DateOnly.FromDateTime(DateTime.Now);
            if (type == typeof(TimeOnly)) return TimeOnly.FromDateTime(DateTime.Now);
            if (type == typeof(byte[])) return null;
            return Activator.CreateInstance(type);
        }
        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                _currentEntity = Activator.CreateInstance(_entityType);
                _isNewEntity = true;
                CreateDetailControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания новой записи: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _saveButton.Enabled = true;
        }
        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            _saveButton.Enabled = true;
        }
        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _saveButton.Enabled = true;
        }
        private void DatePicker_ValueChanged(object sender, EventArgs e)
        {
            _saveButton.Enabled = true;
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentEntity == null) return;
                if (_isNewEntity)
                {
                    var keyProperty = GetKeyProperty(_entityType);
                    if (IsNumericType(keyProperty.PropertyType))
                    {
                        var maxId = GetMaxIdFromDatabase();
                        keyProperty.SetValue(_currentEntity, maxId + 1);
                    }
                    else
                    {
                        var keyValue = keyProperty.GetValue(_currentEntity);
                        if (keyValue == null || keyValue.Equals(GetDefaultValue(keyProperty.PropertyType)))
                        {
                            MessageBox.Show("Заполните ключевое поле!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    var existingData = LoadDataFromContext();
                    var keyValueToCheck = keyProperty.GetValue(_currentEntity);
                    if (existingData.Any(item => keyProperty.GetValue(item)?.Equals(keyValueToCheck) == true))
                    {
                        MessageBox.Show("Запись с таким ключом уже существует!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                foreach (var control in _detailControls)
                {
                    var prop = control.Tag as PropertyInfo;
                    if (prop == null) continue;
                    if (IsKeyProperty(prop) && IsNumericType(prop.PropertyType))
                        continue;
                    try
                    {
                        if (control is ComboBox comboBox && comboBox.SelectedItem != null)
                        {
                            var selectedValue = comboBox.SelectedItem.GetType()
                                .GetProperty(comboBox.ValueMember)?.GetValue(comboBox.SelectedItem);
                            prop.SetValue(_currentEntity, selectedValue);
                        }
                        else if (control is TextBox textBox)
                        {
                            if (!string.IsNullOrEmpty(textBox.Text))
                            {
                                var convertedValue = ConvertValue(textBox.Text, prop.PropertyType);
                                if (_tableName == "Partner")
                                {
                                    Partner partner = (Partner)(_currentEntity);
                                    if (Decimal.TryParse(convertedValue.ToString(), out decimal rate))
                                    {
                                        if (partner.CurrentRating != rate && partner.CurrentRating <= 5 && partner.CurrentRating >= 1 && rate <=5 && rate >=1)
                                        {
                                            RatingHistory ratingHistory = new RatingHistory();
                                            ratingHistory.PartnerID = partner.PartnerID;
                                            ratingHistory.Before = partner.CurrentRating;
                                            ratingHistory.After = (decimal)convertedValue;
                                            if (ratingHistory.After > 5) ratingHistory.After = 5;
                                            ratingHistory.Amount = ratingHistory.After - ratingHistory.Before;
                                            ratingHistory.Date = DateTime.Now;
                                            _context.RatingHistory.Add(ratingHistory);
                                        }
                                    }
                                }
                                prop.SetValue(_currentEntity, convertedValue);
                            }
                        }
                        else if (control is CheckBox checkBox)
                        {
                            prop.SetValue(_currentEntity, checkBox.Checked);
                        }
                        else if (control is DateTimePicker datePicker)
                        {
                            if (prop.PropertyType == typeof(DateOnly) || prop.PropertyType == typeof(DateOnly?))
                            {
                                prop.SetValue(_currentEntity, DateOnly.FromDateTime(datePicker.Value));
                            }
                            else
                            {
                                prop.SetValue(_currentEntity, datePicker.Value);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка установки значения для {prop.Name}: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                if (_isNewEntity)
                {
                    var addMethod = _context.GetType().GetMethod("Add");
                    var genericAdd = addMethod.MakeGenericMethod(_entityType);
                    genericAdd.Invoke(_context, new[] { _currentEntity });
                }
                _context.SaveChanges();
                MessageBox.Show("Изменения сохранены успешно", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _saveButton.Enabled = false;
                _isNewEntity = false;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetMaxIdFromDatabase()
        {
            var data = LoadDataFromContext();
            var keyProperty = GetKeyProperty(_entityType);
            int maxId = 0;
            foreach (var item in data)
            {
                var idValue = keyProperty.GetValue(item);
                if (idValue is int id && id > maxId)
                {
                    maxId = id;
                }
            }
            return maxId;
        }
        private object ConvertValue(string text, Type targetType)
        {
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (underlyingType == typeof(int)) return int.Parse(text);
            if (underlyingType == typeof(decimal)) return decimal.Parse(text);
            if (underlyingType == typeof(double)) return double.Parse(text);
            if (underlyingType == typeof(float)) return float.Parse(text);
            if (underlyingType == typeof(DateTime)) return DateTime.Parse(text);
            if (underlyingType == typeof(DateOnly)) return DateOnly.Parse(text);
            if (underlyingType == typeof(TimeOnly)) return TimeOnly.Parse(text);
            if (underlyingType == typeof(string)) return text;

            return Convert.ChangeType(text, underlyingType);
        }
        private void RefreshButton_Click(object sender, EventArgs e)
        {
            LoadData();
            _detailPanel.Controls.Clear();
            _currentEntity = null;
            _saveButton.Enabled = false;
            _isNewEntity = false;
        }
        private List<PropertyInfo> GetDisplayProperties(Type entityType)
        {
            return entityType.GetProperties()
                .Where(p => p.CanRead &&
                           !p.GetGetMethod().IsVirtual &&
                           p.GetCustomAttribute<NotMappedAttribute>() == null)
                .OrderBy(p => IsKeyProperty(p) ? 0 : 1)
                .ToList();
        }
        private bool IsKeyProperty(PropertyInfo prop)
        {
            return prop.GetCustomAttribute<KeyAttribute>() != null ||
                   prop.Name.Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                   prop.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase) ||
                   prop.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase);
        }
        private bool IsForeignKeyProperty(PropertyInfo prop)
        {
            return (prop.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase) ||
                   prop.Name.EndsWith("ID", StringComparison.OrdinalIgnoreCase)) &&
                   !IsKeyProperty(prop);
        }
        private string GetDisplayName(PropertyInfo prop)
        {
            var displayAttr = prop.GetCustomAttribute<DisplayNameAttribute>();
            if (displayAttr != null) return displayAttr.DisplayName;
            var name = prop.Name;
            if (name.EndsWith("Id")) name = name.Substring(0, name.Length - 2);
            if (name.EndsWith("ID")) name = name.Substring(0, name.Length - 2);

            return System.Text.RegularExpressions.Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
        }
        private PropertyInfo GetKeyProperty(Type entityType)
        {
            return entityType.GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null) ??
                   entityType.GetProperties()
                       .FirstOrDefault(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase)) ??
                   entityType.GetProperties().First();
        }
        private string GetDisplayPropertyName(Type entityType)
        {
            var properties = entityType.GetProperties();
            var nameProperty = properties.FirstOrDefault(p =>
                p.Name.Equals("Name", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("FullName", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("CompanyName", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Title", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Type", StringComparison.OrdinalIgnoreCase) ||
                p.Name.Equals("Door", StringComparison.OrdinalIgnoreCase));

            return nameProperty?.Name ?? properties.First().Name;
        }
        private Type GetRelatedEntityType(PropertyInfo prop)
        {
            var relatedTableName = prop.Name;
            if (relatedTableName.EndsWith("Id")) relatedTableName = relatedTableName.Substring(0, relatedTableName.Length - 2);
            if (relatedTableName.EndsWith("ID")) relatedTableName = relatedTableName.Substring(0, relatedTableName.Length - 2);

            return GetEntityType(relatedTableName);
        }
        private Type GetEntityType(string tableName)
        {
            var dbSetProperty = typeof(DataBaseContext).GetProperties()
                .FirstOrDefault(p => p.PropertyType.IsGenericType &&
                                   p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>) &&
                                   string.Equals(p.Name, tableName, StringComparison.OrdinalIgnoreCase));
            return dbSetProperty?.PropertyType.GetGenericArguments()[0];
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}