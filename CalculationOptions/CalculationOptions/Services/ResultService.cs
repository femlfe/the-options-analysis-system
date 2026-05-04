using CalculationOptions.Interfaces;
using CalculationOptions.Models.Results;

internal class ResultService : IResultService
{
    protected readonly OptionResultsContext _contextResult;
    private readonly object _lockObject = new object();
    private List<Result> _buffer = new List<Result>();
    private const int BatchSize = 100;  // размер пакета

    public ResultService(OptionResultsContext context)
    {
        _contextResult = context;
    }

    public bool AddResult(Result result)
    {
        lock (_lockObject)
        {
            _buffer.Add(result);

            // Если накопилось достаточно или принудительно сохраняем
            if (_buffer.Count >= BatchSize)
            {
                return FlushBuffer();
            }
            return true;  // временно успешно, но еще не сохранено
        }
    }

    public bool FlushBuffer()  // вызывать в конце всех расчетов
    {
        lock (_lockObject)
        {
            if (_buffer.Count == 0) return true;

            _contextResult.AddRange(_buffer);
            var saved = _contextResult.SaveChanges();
            _buffer.Clear();
            return saved > 0;
        }
    }
}