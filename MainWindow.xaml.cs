using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace ScheduleEditor
{
    public partial class MainWindow : Window
    {
        private List<WeekSchedule> scheduleData = new List<WeekSchedule>();
        private object draggedItem;

        public MainWindow()
        {
            InitializeComponent();
            
            // Add initial staff members
            AddStaffMember("Dr. Smith");
            AddStaffMember("Dr. Jones");
            AddStaffMember("Dr. Williams");
            
            // Add first week
            AddNewWeek();
        }

        // Add staff member to pool
        private void AddStaffMember(string name)
        {
            var border = new Border
            {
                Style = (Style)FindResource("StaffItemStyle"),
                Tag = name
            };

            var textBlock = new TextBlock
            {
                Text = name,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12
            };

            border.Child = textBlock;
            border.MouseDown += StaffItem_MouseDown;
            StaffPoolPanel.Children.Add(border);
        }

        // Handle staff item mouse down
        private void StaffItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border != null)
            {
                draggedItem = border.Tag.ToString();
                DragDrop.DoDragDrop(border, draggedItem, DragDropEffects.Copy);
            }
        }

        // Handle special item mouse down
        private void SpecialItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border != null)
            {
                draggedItem = border.Tag.ToString();
                DragDrop.DoDragDrop(border, draggedItem, DragDropEffects.Copy);
            }
        }

        // Add new week table
        private void AddNewWeek()
        {
            var weekSchedule = new WeekSchedule
            {
                WeekName = $"Week {scheduleData.Count + 1}",
                Days = new List<DaySchedule>()
            };

            // Add 7 days
            var daysOfWeek = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            foreach (var day in daysOfWeek)
            {
                weekSchedule.Days.Add(new DaySchedule
                {
                    Date = day,
                    DayCareSpec = new List<string>(),
                    DayCareCons = new List<string>(),
                    ClinicSpec = new List<string>(),
                    ClinicCons = new List<string>(),
                    OnCall = new List<string>()
                });
            }

            scheduleData.Add(weekSchedule);
            RenderWeekTable(weekSchedule);
        }

        // Render a week table
        private void RenderWeekTable(WeekSchedule week)
        {
            var tableContainer = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

            // Week header
            var headerPanel = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            
            var weekTitle = new TextBlock
            {
                Text = week.WeekName,
                FontSize = 18,
                FontWeight = FontWeights.Bold
            };
            DockPanel.SetDock(weekTitle, Dock.Left);
            headerPanel.Children.Add(weekTitle);

            var deleteBtn = new Button
            {
                Content = "Delete Week",
                Padding = new Thickness(8, 4, 8, 4),
                Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Tag = week
            };
            deleteBtn.Click += DeleteWeek_Click;
            DockPanel.SetDock(deleteBtn, Dock.Right);
            headerPanel.Children.Add(deleteBtn);

            tableContainer.Children.Add(headerPanel);

            // Create table
            var grid = new Grid();

            // Define columns
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) }); // Date
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // DayCare Spec
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // DayCare Cons
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Clinic Spec
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Clinic Cons
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // On-call

            // Add header row
            AddHeaderCell(grid, "Day/Date", 0, 0);
            AddHeaderCell(grid, "DayCare Spec", 1, 0);
            AddHeaderCell(grid, "DayCare Cons", 2, 0);
            AddHeaderCell(grid, "Clinic Spec", 3, 0);
            AddHeaderCell(grid, "Clinic Cons", 4, 0);
            AddHeaderCell(grid, "On-call", 5, 0);

            // Add day rows
            for (int i = 0; i < week.Days.Count; i++)
            {
                var day = week.Days[i];
                int rowIdx = i + 1;

                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // Date cell
                var dateCell = CreateDateCell(day);
                Grid.SetRow(dateCell, rowIdx);
                Grid.SetColumn(dateCell, 0);
                grid.Children.Add(dateCell);

                // Schedule cells
                AddScheduleCell(grid, day.DayCareSpec, 1, rowIdx);
                AddScheduleCell(grid, day.DayCareCons, 2, rowIdx);
                AddScheduleCell(grid, day.ClinicSpec, 3, rowIdx);
                AddScheduleCell(grid, day.ClinicCons, 4, rowIdx);
                AddScheduleCell(grid, day.OnCall, 5, rowIdx);
            }

            tableContainer.Children.Add(grid);
            ScheduleTablesPanel.Children.Add(tableContainer);
        }

        // Create date cell
        private Border CreateDateCell(DaySchedule day)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(221, 221, 221)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8)
            };

            var textBox = new TextBox
            {
                Text = day.Date,
                FontWeight = FontWeights.Bold,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                TextAlignment = TextAlignment.Center
            };

            textBox.TextChanged += (s, e) => { day.Date = textBox.Text; };
            border.Child = textBox;
            return border;
        }

        // Add header cell
        private void AddHeaderCell(Grid grid, string text, int col, int row)
        {
            var border = new Border
            {
                Style = (Style)FindResource("HeaderCellStyle")
            };

            var textBlock = new TextBlock
            {
                Text = text,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center
            };

            border.Child = textBlock;
            Grid.SetRow(border, row);
            Grid.SetColumn(border, col);
            grid.Children.Add(border);
        }

        // Add schedule cell with drag-drop support
        private void AddScheduleCell(Grid grid, List<string> dataList, int col, int row)
        {
            var border = new Border
            {
                Style = (Style)FindResource("ScheduleCellStyle"),
                AllowDrop = true,
                Tag = dataList
            };

            var stackPanel = new StackPanel();
            foreach (var item in dataList)
            {
                stackPanel.Children.Add(CreateCellItem(item, dataList));
            }

            border.Child = stackPanel;

            // Drag and drop handlers
            border.Drop += Cell_Drop;
            border.DragEnter += Cell_DragEnter;
            border.DragLeave += Cell_DragLeave;

            Grid.SetRow(border, row);
            Grid.SetColumn(border, col);
            grid.Children.Add(border);
        }

        // Create item in cell
        private Border CreateCellItem(string text, List<string> parentList)
        {
            var itemBorder = new Border
            {
                Background = GetItemColor(text),
                Padding = new Thickness(6, 4, 6, 4),
                Margin = new Thickness(2),
                CornerRadius = new CornerRadius(3),
                Tag = new CellItemTag { Text = text, ParentList = parentList }
            };

            var textBlock = new TextBlock
            {
                Text = text == "BLACK_BOX" ? "" : text,
                Foreground = Brushes.White,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap
            };

            itemBorder.Child = textBlock;
            itemBorder.MouseRightButtonDown += CellItem_RightClick;
            return itemBorder;
        }

        // Get color for item type
        private Brush GetItemColor(string text)
        {
            return text switch
            {
                "BLOCKED" => new SolidColorBrush(Color.FromRgb(108, 117, 125)),
                "Holiday" => new SolidColorBrush(Color.FromRgb(0, 123, 255)),
                "consult" => new SolidColorBrush(Color.FromRgb(23, 162, 184)),
                "BLACK_BOX" => Brushes.Black,
                _ => new SolidColorBrush(Color.FromRgb(40, 167, 69))
            };
        }

        // Handle cell drop
        private void Cell_Drop(object sender, DragEventArgs e)
        {
            var border = sender as Border;
            if (border != null && draggedItem != null)
            {
                var dataList = border.Tag as List<string>;
                var stackPanel = border.Child as StackPanel;

                if (dataList != null && stackPanel != null && !dataList.Contains(draggedItem.ToString()))
                {
                    dataList.Add(draggedItem.ToString());
                    stackPanel.Children.Add(CreateCellItem(draggedItem.ToString(), dataList));
                }

                border.Background = Brushes.White;
            }
        }

        // Handle cell drag enter
        private void Cell_DragEnter(object sender, DragEventArgs e)
        {
            var border = sender as Border;
            if (border != null)
            {
                border.Background = new SolidColorBrush(Color.FromRgb(230, 247, 255));
            }
        }

        // Handle cell drag leave
        private void Cell_DragLeave(object sender, DragEventArgs e)
        {
            var border = sender as Border;
            if (border != null)
            {
                border.Background = Brushes.White;
            }
        }

        // Handle right-click on cell item to remove
        private void CellItem_RightClick(object sender, MouseButtonEventArgs e)
        {
            var itemBorder = sender as Border;
            if (itemBorder != null)
            {
                var tag = itemBorder.Tag as CellItemTag;
                if (tag != null)
                {
                    var result = MessageBox.Show($"Remove '{tag.Text}'?", "Confirm", 
                        MessageBoxButton.YesNo, MessageBoxImage.Question);
                    
                    if (result == MessageBoxResult.Yes)
                    {
                        tag.ParentList.Remove(tag.Text);
                        RefreshAllTables();
                    }
                }
            }
        }

        // Refresh all tables
        private void RefreshAllTables()
        {
            ScheduleTablesPanel.Children.Clear();
            foreach (var week in scheduleData)
            {
                RenderWeekTable(week);
            }
        }

        // Button handlers
        private void AddStaff_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new InputDialog("Enter staff member name (e.g., Dr. Smith):");
            if (dialog.ShowDialog() == true)
            {
                AddStaffMember(dialog.ResponseText);
            }
        }

        private void AddWeek_Click(object sender, RoutedEventArgs e)
        {
            AddNewWeek();
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Clear all assignments? This cannot be undone.", 
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            
            if (result == MessageBoxResult.Yes)
            {
                foreach (var week in scheduleData)
                {
                    foreach (var day in week.Days)
                    {
                        day.DayCareSpec.Clear();
                        day.DayCareCons.Clear();
                        day.ClinicSpec.Clear();
                        day.ClinicCons.Clear();
                        day.OnCall.Clear();
                    }
                }
                RefreshAllTables();
                StatusText.Text = "Schedule cleared";
            }
        }

        private void DeleteWeek_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var week = button?.Tag as WeekSchedule;
            
            if (week != null)
            {
                var result = MessageBox.Show($"Delete {week.WeekName}?", 
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                
                if (result == MessageBoxResult.Yes)
                {
                    scheduleData.Remove(week);
                    RefreshAllTables();
                }
            }
        }

        private void SaveSchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    DefaultExt = "json",
                    FileName = "schedule.json"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    var json = JsonSerializer.Serialize(scheduleData, new JsonSerializerOptions 
                    { 
                        WriteIndented = true 
                    });
                    File.WriteAllText(saveDialog.FileName, json);
                    StatusText.Text = $"Schedule saved to {Path.GetFileName(saveDialog.FileName)}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openDialog = new OpenFileDialog
                {
                    Filter = "JSON files (*.json)|*.json",
                    DefaultExt = "json"
                };

                if (openDialog.ShowDialog() == true)
                {
                    var json = File.ReadAllText(openDialog.FileName);
                    scheduleData = JsonSerializer.Deserialize<List<WeekSchedule>>(json);
                    RefreshAllTables();
                    StatusText.Text = $"Schedule loaded from {Path.GetFileName(openDialog.FileName)}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    DefaultExt = "pdf",
                    FileName = $"schedule_{DateTime.Now:yyyy-MM-dd}.pdf"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    // Generate the PDF
                    SchedulePdfGenerator.GeneratePdf(scheduleData, saveDialog.FileName);
                    
                    StatusText.Text = $"PDF exported to {Path.GetFileName(saveDialog.FileName)}";
                    
                    // Ask if user wants to open the PDF
                    var result = MessageBox.Show(
                        "PDF created successfully! Would you like to open it?",
                        "Success",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Information);
                    
                    if (result == MessageBoxResult.Yes)
                    {
                        // Open the PDF with default viewer
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting PDF: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // Data models
    public class WeekSchedule
    {
        public string WeekName { get; set; }
        public List<DaySchedule> Days { get; set; }
    }

    public class DaySchedule
    {
        public string Date { get; set; }
        public List<string> DayCareSpec { get; set; }
        public List<string> DayCareCons { get; set; }
        public List<string> ClinicSpec { get; set; }
        public List<string> ClinicCons { get; set; }
        public List<string> OnCall { get; set; }
    }

    public class CellItemTag
    {
        public string Text { get; set; }
        public List<string> ParentList { get; set; }
    }
}
