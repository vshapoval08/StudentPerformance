using System.Text;
using System.Windows.Input;
using StudentPerformanceXml.Models;
using StudentPerformanceXml.Services;
using StudentPerformanceXml.Strategies;

namespace StudentPerformanceXml.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private static readonly FilePickerFileType XmlFileType = new(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        [DevicePlatform.WinUI] = [".xml"],
        [DevicePlatform.MacCatalyst] = ["public.xml"],
        [DevicePlatform.iOS] = ["public.xml"],
        [DevicePlatform.Android] = ["text/xml", "application/xml"]
    });

    private readonly IDialogService _dialogs;
    private readonly INavigationService _navigation;
    private readonly IXmlSearchStrategy[] _strategies;
    private readonly XmlSearchContext _context;

    private string _xmlPath = string.Empty;
    private string _xslPath = string.Empty;

    private AttributeCatalog _catalog = new();
    private string _fileName = string.Empty;
    private int _selectedStrategyIndex;
    private string? _fullName;
    private string? _selectedFaculty;
    private string? _selectedDepartment;
    private string? _selectedCourse;
    private string? _selectedGroup;
    private string? _selectedStudyForm;
    private string? _selectedDiscipline;
    private string? _minGradeText;
    private string? _maxGradeText;
    private string _output = string.Empty;

    public MainViewModel(IDialogService dialogs, INavigationService navigation)
    {
        _dialogs = dialogs;
        _navigation = navigation;
        _strategies = [new SaxSearchStrategy(), new DomSearchStrategy(), new LinqSearchStrategy()];
        _context = new XmlSearchContext(_strategies[0]);

        PickFileCommand = new Command(async () => await PickFileAsync());
        SearchCommand = new Command(async () => await SearchAsync());
        TransformCommand = new Command(async () => await TransformAsync());
        ClearCommand = new Command(Clear);
        ExitCommand = new Command(async () => await ExitAsync());
        HelpCommand = new Command(async () => await _dialogs.ShowAsync("Довідка", HelpText));
        AboutCommand = new Command(async () => await _navigation.GoToAsync("about"));
    }

    public ICommand PickFileCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand TransformCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand ExitCommand { get; }
    public ICommand HelpCommand { get; }
    public ICommand AboutCommand { get; }

    private const string HelpText = """
    1. «Відкрити XML…» (Ctrl+O) — вибір файлу. За замовчуванням відкрито students.xml.
    2. Оберіть спосіб пошуку: SAX API, DOM API або LINQ to XML.
    3. Задайте параметри: ключове слово в ПІ, значення атрибутів зі списків,
       дисципліну та діапазон оцінок. Незаповнені параметри не враховуються.
    4. «Пошук» (Ctrl+F) — результати з'являться праворуч.
    5. «У HTML» — знайдені записи перетворюються в HTML за допомогою XSL
       і відкриваються в браузері.
    6. «Clear» очищує параметри пошуку та поле виводу.
    """;

    public IReadOnlyList<string> StrategyNames => _strategies.Select(s => s.Name).ToList();

    public int SelectedStrategyIndex
    {
        get => _selectedStrategyIndex;
        set
        {
            if (value >= 0 && SetProperty(ref _selectedStrategyIndex, value))
                _context.SetStrategy(_strategies[value]);
        }
    }

    public AttributeCatalog Catalog { get => _catalog; private set => SetProperty(ref _catalog, value); }
    public string FileName { get => _fileName; private set => SetProperty(ref _fileName, value); }
    public string? FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string? SelectedFaculty { get => _selectedFaculty; set => SetProperty(ref _selectedFaculty, value); }
    public string? SelectedDepartment { get => _selectedDepartment; set => SetProperty(ref _selectedDepartment, value); }
    public string? SelectedCourse { get => _selectedCourse; set => SetProperty(ref _selectedCourse, value); }
    public string? SelectedGroup { get => _selectedGroup; set => SetProperty(ref _selectedGroup, value); }
    public string? SelectedStudyForm { get => _selectedStudyForm; set => SetProperty(ref _selectedStudyForm, value); }
    public string? SelectedDiscipline { get => _selectedDiscipline; set => SetProperty(ref _selectedDiscipline, value); }
    public string? MinGradeText { get => _minGradeText; set => SetProperty(ref _minGradeText, value); }
    public string? MaxGradeText { get => _maxGradeText; set => SetProperty(ref _maxGradeText, value); }
    public string Output { get => _output; private set => SetProperty(ref _output, value); }

    public async Task InitializeAsync()
    {
        if (_xmlPath.Length > 0) return;
        _xslPath = await AssetFileService.CopyToAppDataAsync("students.xsl");
        LoadFile(await AssetFileService.CopyToAppDataAsync("students.xml"));
    }

    public async Task ExitAsync()
    {
        if (await _dialogs.ConfirmAsync("Вихід", "Чи дійсно ви хочете завершити роботу з програмою?"))
            Application.Current?.Quit();
    }

    private void LoadFile(string path)
    {
        Catalog = AttributeCatalog.Load(path);
        _xmlPath = path;
        FileName = Path.GetFileName(path);
        Clear();
    }

    private async Task PickFileAsync()
    {
        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Оберіть XML-файл",
            FileTypes = XmlFileType
        });
        if (file is null) return;

        try
        {
            LoadFile(file.FullPath);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowAsync("Помилка", $"Не вдалося прочитати файл:\n{ex.Message}");
        }
    }

    private async Task SearchAsync()
    {
        var result = await RunSearchAsync();
        if (result is not null)
            Output = FormatResult(result);
    }

    private async Task TransformAsync()
    {
        var result = await RunSearchAsync();
        if (result is null) return;

        var htmlPath = Path.Combine(FileSystem.AppDataDirectory, Path.ChangeExtension(FileName, ".html"));
        HtmlTransformer.Transform(result, _xslPath, htmlPath);

        Output = FormatResult(result) + $"\nHTML збережено: {htmlPath}";
        await Launcher.Default.OpenAsync(new OpenFileRequest("Результат", new ReadOnlyFile(htmlPath)));
    }

    private void Clear()
    {
        FullName = null;
        SelectedFaculty = null;
        SelectedDepartment = null;
        SelectedCourse = null;
        SelectedGroup = null;
        SelectedStudyForm = null;
        SelectedDiscipline = null;
        MinGradeText = null;
        MaxGradeText = null;
        Output = string.Empty;
    }

    private async Task<IReadOnlyList<Student>?> RunSearchAsync()
    {
        if (!TryParseGrade(MinGradeText, out var min) || !TryParseGrade(MaxGradeText, out var max))
        {
            await _dialogs.ShowAsync("Некоректні параметри", "Оцінка має бути цілим числом від 0 до 100.");
            return null;
        }
        if (min > max)
        {
            await _dialogs.ShowAsync("Некоректні параметри", "Мінімальна оцінка не може перевищувати максимальну.");
            return null;
        }

        var criteria = new SearchCriteria
        {
            FullName = string.IsNullOrWhiteSpace(FullName) ? null : FullName.Trim(),
            Faculty = SelectedFaculty,
            Department = SelectedDepartment,
            Course = SelectedCourse,
            Group = SelectedGroup,
            StudyForm = SelectedStudyForm,
            Discipline = SelectedDiscipline,
            MinGrade = min,
            MaxGrade = max
        };
        return _context.Search(_xmlPath, criteria);
    }

    private string FormatResult(IReadOnlyList<Student> result)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Спосіб пошуку: {_context.StrategyName}");
        if (_strategies[SelectedStrategyIndex] is DomSearchStrategy dom)
            sb.AppendLine($"XPath: {dom.LastXPath}");
        sb.AppendLine($"Знайдено: {result.Count}");
        sb.AppendLine();

        if (result.Count == 0)
            sb.AppendLine("За заданими параметрами нічого не знайдено.");
        foreach (var student in result)
            sb.AppendLine(student.ToString());

        return sb.ToString();
    }

    private static bool TryParseGrade(string? text, out int? grade)
    {
        grade = null;
        if (string.IsNullOrWhiteSpace(text)) return true;
        if (!int.TryParse(text, out var value) || value is < 0 or > 100) return false;
        grade = value;
        return true;
    }
}