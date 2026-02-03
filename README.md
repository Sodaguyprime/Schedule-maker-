# Schedule Editor - WPF Application

A drag-and-drop schedule editor for managing doctor schedules across weeks. Built with C# and WPF.

## Features

- **Drag-and-Drop Interface**: Drag staff members from the pool into schedule cells
- **Multiple Weeks**: Add and manage multiple week schedules
- **Special Items**: Add blocked slots, holidays, consults, and black boxes
- **Editable Dates**: Click on date cells to edit them
- **Save/Load**: Save schedules to JSON files and load them later
- **Remove Items**: Right-click on any item in a cell to remove it

## Requirements

- Visual Studio 2022 or later
- .NET 8.0 SDK (or .NET 6.0+)
- Windows OS

## How to Run

### Option 1: Using Visual Studio

1. Open Visual Studio 2022
2. Click "Open a project or solution"
3. Navigate to the folder and select `ScheduleEditor.csproj`
4. Press F5 or click the "Start" button to run

### Option 2: Using Command Line

```bash
# Navigate to the project folder
cd ScheduleEditor

# Build the project
dotnet build

# Run the application
dotnet run
```

## How to Use

### Adding Staff Members

1. Click "Add Staff Member" button
2. Enter the staff member's name (e.g., "Dr. Smith")
3. The new staff member appears in the Staff Pool on the left

### Creating Schedule

1. **Drag staff members** from the Staff Pool to any schedule cell
2. **Right-click** on an item in a cell to remove it
3. **Edit dates** by clicking on the date cells and typing

### Special Items

The app includes special items you can drag:
- **BLOCKED**: Gray cell indicating unavailable slot
- **Holiday**: Blue cell for holidays
- **consult**: Teal cell for consultation slots
- **BLACK_BOX**: Black box for special marking

### Managing Weeks

- Click "Add Week" to add a new week table
- Click "Delete Week" button on any week to remove it
- Each week has 7 days (Monday-Sunday)

### Saving and Loading

- **Save Schedule**: Saves your schedule to a JSON file
- **Load Schedule**: Loads a previously saved schedule
- **Clear All**: Removes all assignments from all cells
- **Export to PDF**: Generates a professional PDF document of your schedule

## PDF Export

The application uses QuestPDF to generate professional PDF documents. When you click "Export to PDF":

1. Choose where to save the PDF file
2. The app generates a landscape-oriented PDF with:
   - Title header with generation date
   - Separate table for each week
   - Color-coded special items (BLOCKED, Holiday, consult, etc.)
   - Page numbers
3. Option to open the PDF immediately after creation

**Note**: QuestPDF Community license is free for:
- Open source projects
- Non-commercial use
- Companies with less than $1M USD annual revenue

For commercial use above this threshold, you'll need a QuestPDF commercial license.

## Project Structure

```
ScheduleEditor/
├── App.xaml                     # Application definition
├── App.xaml.cs                  # Application code-behind (includes QuestPDF license config)
├── MainWindow.xaml              # Main window UI
├── MainWindow.xaml.cs           # Main window logic and drag-drop
├── InputDialog.xaml             # Dialog for adding staff
├── InputDialog.xaml.cs          # Dialog logic
├── SchedulePdfGenerator.cs      # PDF generation using QuestPDF
├── ScheduleEditor.csproj        # Project file (includes QuestPDF package)
└── README.md                    # This file
```

## Data Models

### WeekSchedule
- `WeekName`: Name of the week (e.g., "Week 1")
- `Days`: List of 7 DaySchedule objects

### DaySchedule
- `Date`: The date/day name
- `DayCareSpec`: List of specialists for day care
- `DayCareCons`: List of consultants for day care
- `ClinicSpec`: List of specialists for clinic
- `ClinicCons`: List of consultants for clinic
- `OnCall`: List of on-call doctors

## Customization Ideas

### Add More Columns
Edit `RenderWeekTable()` in MainWindow.xaml.cs to add more column types.

### Change Colors
Modify the `GetItemColor()` method in MainWindow.xaml.cs to customize item colors in the app.
Modify the `GetItemBackgroundColor()` method in SchedulePdfGenerator.cs to customize colors in PDFs.

### Customize PDF Layout
Edit `SchedulePdfGenerator.cs` to:
- Change page size or orientation
- Add company logo to header
- Modify fonts and colors
- Add additional information or notes sections

### Add Database Support
Replace JSON file saving with a database like SQLite:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

## Next Steps for Beginners

1. **Learn WPF Data Binding**: This will make your code cleaner
   - Use `ObservableCollection` instead of `List`
   - Implement `INotifyPropertyChanged`
   - Use MVVM pattern

2. **Add Validation**: Prevent duplicate assignments, check for conflicts

3. **Add Undo/Redo**: Implement command pattern for undo functionality

4. **Improve UI**: Add tooltips, better styling, animations

5. **Add Export Options**: Excel export, email integration

## Troubleshooting

### Build Errors
- Make sure you have .NET 8.0 SDK installed
- Try changing `TargetFramework` in .csproj to `net6.0-windows` if needed

### Drag-Drop Not Working
- Make sure `AllowDrop="True"` is set on target elements
- Check that event handlers are properly connected

### Can't Save Files
- Ensure the application has write permissions in the chosen directory
- Check that the JSON serialization is working correctly

## Resources

- [WPF Tutorial - Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
- [C# Programming Guide](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [WPF Drag and Drop](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/drag-and-drop-overview)

## License

Free to use and modify for your company's needs.
"# Schedule-maker-" 
