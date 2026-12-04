// Pompă dozatoare de hipoclorit (NaOCl) – stația de tratare a apei, treapta de dezinfecție.
// Scrisă „rapid, ca să meargă HMI-ul" de un coleg care între timp a plecat din echipă.
//
// Fișa tehnică: debitul maxim al pompei este fix (din construcție).
// Tabela de calibrare: debitul măsurat (l/h) la 25 %, 50 %, 75 % și 100 % din cursă.
public class DosingPump
{
    public string Tag { get; }                        // ex. P-301 (eticheta din schema P&ID)
    public double MaxFlow { get; }                    // l/h, din fișa tehnică
    private double _flow;                       // l/h, debitul cerut acum
                      // pompa dozează?
    public IReadOnlyList<double> CalibrationPoints { get; }   // 4 valori, l/h
    private double _totalDosed;                 // litri dozați de la punerea în funcțiune

    public double Flow
    {
        get => _flow;
        set {
            if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || value > MaxFlow)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Debitul trebuie sa fie intre 0 si MaxFlow.");
            }
            _flow = value;
        }
    }
    public bool IsRunning => Flow > 0;

    public double TotalDosed => _totalDosed;



    public DosingPump(string tag, double maxFlow, List<double> calibrationPoints)
    {
        if(string.IsNullOrEmpty(tag))
        {
            throw new ArgumentNullException(nameof(tag), "Tag-ul nu poate fi goala.");
        }
        if(double.IsNaN(maxFlow) ||  double.IsInfinity(maxFlow) || maxFlow <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxFlow), "MaxFlow este invalid.");
        }

        if (calibrationPoints is null || calibrationPoints.Count != 4)
        {
            throw new ArgumentException
            (
                "Sunt necesare 4 puncte de calibrare.",
                 nameof(calibrationPoints)
            );
        }

        Tag = tag;
        MaxFlow = maxFlow;

        CalibrationPoints = new List<double>(calibrationPoints);
    }

    // Simulează funcționarea pompei pentru un număr de ore.
    public void Run(double hours)
    {
        if(double.IsNaN(hours) || double.IsInfinity(hours) || hours <=0)
        {
            throw new ArgumentOutOfRangeException(nameof(hours));
        }
        if (IsRunning)
        {
            _totalDosed += _flow * hours;
        }
    }

    public override string ToString()
    {
        return $"{Tag}: {Flow} / {MaxFlow} l/h, total {TotalDosed} l";
    }
}
