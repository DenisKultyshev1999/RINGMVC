using RINGMVC.DTO;

namespace RINGMVC.Services;

public class ForgingCalculator
{
    private readonly ToleranceTable _toleranceTable;

    public ForgingCalculator()
    {
        _toleranceTable = new ToleranceTable();
    }

    public CalculationResult Calculate(CalculationRequest req)
    {
        var result = new CalculationResult { Request = req };

        // Расчёт H1 и H2 
        decimal H1 = req.H * req.x + (req.y * req.z) + req.NapuskTO;
        decimal H2 = req.H * req.x + (req.y * req.z) + req.Q + req.NapuskTO;

        var tol = _toleranceTable.GetTolerance(req.H, req.Di);

        result.Rows.Add(new CalculationRow
        {
            ParameterName = "H1 (без пробы)",
            Formula = "(H*X)+(Y*Z)+напуск на ТО",
            Example = $"{req.H}*{req.x}+({req.y}*{req.z})+{req.NapuskTO}",
            Size = Math.Round(H1, 0)
        });

        result.Rows.Add(new CalculationRow
        {
            ParameterName = "H2 (с пробой)",
            Formula = "(H*X)+(Y*Z)+Q+напуск на ТО",
            Example = $"{req.H}*{req.x}+({req.y}*{req.z})+{req.Q}+{req.NapuskTO}",
            Size = Math.Round(H2, 0)
        });

        // H без пробы
        decimal HBlank = H1 + tol.b;
        result.Rows.Add(new CalculationRow
        {
            ParameterName = "H заготовки = (Н1+б)+-∆/2",
            Formula = "(Н1+б)+-∆/2",
            Example = $"{Math.Round(H1)}+{tol.b} +- {tol.DeltaHalf}",
            Size = Math.Round(HBlank, 0),
            b = tol.b,
            DeltaHalf = tol.DeltaHalf,
            Tolerance = tol.DeltaHalf * 2
        });

        // H  с пробой
        decimal HBlankWithSample = H2 + tol.bWithSample;
        result.Rows.Add(new CalculationRow
        {
            ParameterName = "H заготовки с пробой = (Н2+б)+-∆/2",
            Formula = "(Н2+б)+-∆/2",
            Example = $"{Math.Round(H2)}+{tol.bWithSample} +- {tol.DeltaHalfWithSample}",
            Size = Math.Round(HBlankWithSample, 0),
            b = tol.bWithSample,
            DeltaHalf = tol.DeltaHalfWithSample,
            Tolerance = tol.DeltaHalfWithSample * 2
        });

        // Di заготовки
        decimal DiBlank = req.Di + tol.b + req.NapuskTO;
        result.Rows.Add(new CalculationRow
        {
            ParameterName = "D заг = (D+б)+-∆/2 +напуск на ТО",
            Formula = "(D+б)+-∆/2 +напуск на ТО",
            Example = $"{req.Di}+{tol.b}+{req.NapuskTO} +- {tol.DeltaHalf}",
            Size = Math.Round(DiBlank, 0),
            b = tol.b,
            DeltaHalf = tol.DeltaHalf,
            Tolerance = tol.DeltaHalf * 2
        });

        // d заготовки
        decimal dBlank = req.d - tol.b;
        result.Rows.Add(new CalculationRow
        {
            ParameterName = "d заг =(dдет-б)+-3б",
            Formula = "(dдет-б)+-3б",
            Example = $"{req.d}-{tol.b} +-3*{tol.b}",
            Size = Math.Round(dBlank, 0),
            b = tol.b,
            DeltaHalf = tol.b * 3,    
            Tolerance = tol.b * 6       
        });

        //расчёт массы 
        result.MassResult = CalculateMass(req, HBlank, HBlankWithSample, DiBlank, dBlank);

        return result;
    }

    private MassCalculationResult CalculateMass(CalculationRequest req, decimal HBlank, decimal HBlankWithSample,
        decimal DiBlank, decimal dBlank)
    {
        var mass = new MassCalculationResult();

        // без пробы
        mass.WithoutSample.Add(CreateMassRow("Диск номинал", DiBlank, HBlank, dBlank, "Номинальная масса"));
        mass.WithoutSample.Add(CreateMassRow("Диск максимал", DiBlank + 15, HBlank + 15, dBlank - 45, "Максимальная масса"));

        // С пробой
        mass.WithSample.Add(CreateMassRow("Диск номинал", DiBlank + 3, HBlankWithSample, dBlank - 3, "Номинальная масса"));
        mass.WithSample.Add(CreateMassRow("Диск максимал", DiBlank + 19, HBlankWithSample + 16, dBlank - 48, "Максимальная масса"));

        return mass;
    }

    private MassRow CreateMassRow(string name, decimal D, decimal H, decimal dHole, string note)
    {
        decimal R = D / 2m;
        decimal rHole = dHole > 0 ? dHole / 2m : 0;

        decimal volumeDisk = (decimal)Math.PI * R * R * H;
        decimal volumeHole = (decimal)Math.PI * rHole * rHole * H;
        decimal volumeNetto = volumeDisk - volumeHole;

        decimal massDisk = volumeDisk * 7.85m / 1_000_000_000m;
        decimal massWithHole = volumeNetto * 7.85m / 1_000_000_000m;

        return new MassRow
        {
            Name = name,
            D = Math.Round(D, 0),
            R = Math.Round(R, 1),
            H = Math.Round(H, 0),
            Volume = Math.Round(volumeNetto, 0),
            MassDisk = Math.Round(massDisk, 3),
            MassWithHole = Math.Round(massWithHole, 3),
            Note = note
        };
    }
}