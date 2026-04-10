namespace RINGMVC.DTO;

public class CalculationResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CalculatedAt { get; set; } = DateTime.UtcNow;

    public CalculationRequest Request { get; set; } = null!;

    public List<CalculationRow> Rows { get; set; } = new();

    public MassCalculationResult MassResult { get; set; } = null!;
}

public class CalculationRow
{
    public string ParameterName { get; set; } = string.Empty;
    public string Formula { get; set; } = string.Empty;
    public string Example { get; set; } = string.Empty;
    public decimal? Size { get; set; }
    public decimal? Tolerance { get; set; }
    public decimal? b { get; set; }
    public decimal? DeltaHalf { get; set; }
}

public class MassCalculationResult
{
    public decimal Density { get; set; } = 7.85m; // т/м³
    public List<MassRow> WithoutSample { get; set; } = new();
    public List<MassRow> WithSample { get; set; } = new();
}

public class MassRow
{
    public string Name { get; set; } = string.Empty;
    public decimal D { get; set; }
    public decimal R { get; set; }
    public decimal H { get; set; }
    public decimal Volume { get; set; }
    public decimal MassDisk { get; set; }
    public decimal? MassWithHole { get; set; }
    public string Note { get; set; } = string.Empty;
}