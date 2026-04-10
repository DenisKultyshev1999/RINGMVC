namespace RINGMVC.Services;

public class ToleranceTable
{
    private readonly Dictionary<(HeightRange, DiameterRange), (decimal b, decimal deltaHalf)> _table = new()
    {
        
        [(HeightRange.H100_150, DiameterRange.D0_500)] = (24, 9),
        [(HeightRange.H100_150, DiameterRange.D500_630)] = (25, 9),
        [(HeightRange.H100_150, DiameterRange.D630_800)] = (27, 10),

       
        [(HeightRange.H150_200, DiameterRange.D0_500)] = (24, 9),
        [(HeightRange.H150_200, DiameterRange.D500_630)] = (25, 9),
        [(HeightRange.H150_200, DiameterRange.D630_800)] = (27, 10),
        [(HeightRange.H150_200, DiameterRange.D800_1000)] = (29, 11),
        [(HeightRange.H150_200, DiameterRange.D1000_1250)] = (31, 11),
        [(HeightRange.H150_200, DiameterRange.D1250_1400)] = (35, 13),

        [(HeightRange.H200_250, DiameterRange.D0_500)] = (25, 9),
        [(HeightRange.H200_250, DiameterRange.D500_630)] = (26, 9),
        [(HeightRange.H200_250, DiameterRange.D630_800)] = (28, 10),
        [(HeightRange.H200_250, DiameterRange.D800_1000)] = (30, 11),
        [(HeightRange.H200_250, DiameterRange.D1000_1250)] = (32, 12),
        [(HeightRange.H200_250, DiameterRange.D1250_1400)] = (36, 13),
        [(HeightRange.H200_250, DiameterRange.D1400_1600)] = (38, 14),
        [(HeightRange.H200_250, DiameterRange.D1600_1800)] = (40, 15),

        [(HeightRange.H250_315, DiameterRange.D0_500)] = (27, 10),
        [(HeightRange.H250_315, DiameterRange.D500_630)] = (28, 10),
        [(HeightRange.H250_315, DiameterRange.D630_800)] = (30, 11),
        [(HeightRange.H250_315, DiameterRange.D800_1000)] = (32, 12),
        [(HeightRange.H250_315, DiameterRange.D1000_1250)] = (34, 13),
        [(HeightRange.H250_315, DiameterRange.D1250_1400)] = (38, 14),
        [(HeightRange.H250_315, DiameterRange.D1400_1600)] = (41, 15),
        [(HeightRange.H250_315, DiameterRange.D1600_1800)] = (44, 16),
        [(HeightRange.H250_315, DiameterRange.D1800_2000)] = (47, 18),


        [(HeightRange.H315_400, DiameterRange.D0_500)] = (28, 10),
        [(HeightRange.H315_400, DiameterRange.D500_630)] = (29, 11),
        [(HeightRange.H315_400, DiameterRange.D630_800)] = (31, 11),
        [(HeightRange.H315_400, DiameterRange.D800_1000)] = (33, 12),
        [(HeightRange.H315_400, DiameterRange.D1000_1250)] = (35, 13),
        [(HeightRange.H315_400, DiameterRange.D1250_1400)] = (40, 15),
        [(HeightRange.H315_400, DiameterRange.D1400_1600)] = (42, 16),
        [(HeightRange.H315_400, DiameterRange.D1600_1800)] = (46, 17),
        [(HeightRange.H315_400, DiameterRange.D1800_2000)] = (49, 19),

        [(HeightRange.H400_500, DiameterRange.D0_500)] = (29, 11),
        [(HeightRange.H400_500, DiameterRange.D500_630)] = (30, 11),
        [(HeightRange.H400_500, DiameterRange.D630_800)] = (31, 11),
        [(HeightRange.H400_500, DiameterRange.D800_1000)] = (34, 13),
        [(HeightRange.H400_500, DiameterRange.D1000_1250)] = (36, 13),
        [(HeightRange.H400_500, DiameterRange.D1250_1400)] = (41, 15),
        [(HeightRange.H400_500, DiameterRange.D1400_1600)] = (44, 16),
        [(HeightRange.H400_500, DiameterRange.D1600_1800)] = (48, 18),
        [(HeightRange.H400_500, DiameterRange.D1800_2000)] = (51, 19),


        [(HeightRange.H500_630, DiameterRange.D0_500)] = (30, 11),
        [(HeightRange.H500_630, DiameterRange.D500_630)] = (31, 11),
        [(HeightRange.H500_630, DiameterRange.D630_800)] = (33, 12),
        [(HeightRange.H500_630, DiameterRange.D800_1000)] = (35, 13),
        [(HeightRange.H500_630, DiameterRange.D1000_1250)] = (37, 14),
        [(HeightRange.H500_630, DiameterRange.D1250_1400)] = (43, 16),
        [(HeightRange.H500_630, DiameterRange.D1400_1600)] = (46, 17),
        [(HeightRange.H500_630, DiameterRange.D1600_1800)] = (50, 19),

        [(HeightRange.H630_800, DiameterRange.D500_630)] = (33, 12),
        [(HeightRange.H630_800, DiameterRange.D630_800)] = (36, 13),
        [(HeightRange.H630_800, DiameterRange.D800_1000)] = (38, 14),
        [(HeightRange.H630_800, DiameterRange.D1000_1250)] = (41, 15),
        [(HeightRange.H630_800, DiameterRange.D1250_1400)] = (46, 17),
        [(HeightRange.H630_800, DiameterRange.D1400_1600)] = (50, 19),
        [(HeightRange.H630_800, DiameterRange.D1600_1800)] = (54, 20),
    };

    public ToleranceResult GetTolerance(decimal height, decimal diameter)
    {
        var hRange = GetHeightRange(height);
        var dRange = GetDiameterRange(diameter);

        var key = (hRange, dRange);

        if (_table.TryGetValue(key, out var result))
        {
            return new ToleranceResult
            {
                b = result.b,
                DeltaHalf = result.deltaHalf,
                bWithSample = result.b + 2,
                DeltaHalfWithSample = result.deltaHalf + 1
            };
        }

        return new ToleranceResult { b = 40, DeltaHalf = 15, bWithSample = 42, DeltaHalfWithSample = 16 };
    }

    private HeightRange GetHeightRange(decimal h) => h switch
    {
        <= 150 => HeightRange.H100_150,
        <= 200 => HeightRange.H150_200,
        <= 250 => HeightRange.H200_250,
        <= 315 => HeightRange.H250_315,
        <= 400 => HeightRange.H315_400,
        <= 500 => HeightRange.H400_500,
        <= 630 => HeightRange.H500_630,
        <= 800 => HeightRange.H630_800,
        <= 1000 => HeightRange.H800_1000,
        <= 1250 => HeightRange.H1000_1250,
        <= 1400 => HeightRange.H1250_1400,
        <= 1600 => HeightRange.H1400_1600,
        <= 1800 => HeightRange.H1600_1800,
        <= 2000 => HeightRange.H1800_2000,
        <= 2250 => HeightRange.H2000_2250,
        _ => HeightRange.H2250_2500
    };

    private DiameterRange GetDiameterRange(decimal d) => d switch
    {
        <= 500 => DiameterRange.D0_500,
        <= 630 => DiameterRange.D500_630,
        <= 800 => DiameterRange.D630_800,
        <= 1000 => DiameterRange.D800_1000,
        <= 1250 => DiameterRange.D1000_1250,
        <= 1400 => DiameterRange.D1250_1400,
        <= 1600 => DiameterRange.D1400_1600,
        <= 1800 => DiameterRange.D1600_1800,
        <= 2000 => DiameterRange.D1800_2000,
        <= 2250 => DiameterRange.D2000_2250,
        <= 2500 => DiameterRange.D2250_2500,
        <= 2800 => DiameterRange.D2500_2800,
        <= 3150 => DiameterRange.D2800_3150,
        <= 3500 => DiameterRange.D3150_3500,
        <= 4000 => DiameterRange.D3500_4000,
        <= 4500 => DiameterRange.D4000_4500,
        _ => DiameterRange.D4500_5000
    };
}

public enum HeightRange
{
    H100_150, H150_200, H200_250, H250_315, H315_400, H400_500,
    H500_630, H630_800, H800_1000, H1000_1250, H1250_1400,
    H1400_1600, H1600_1800, H1800_2000, H2000_2250, H2250_2500
}

public enum DiameterRange
{
    D0_500, D500_630, D630_800, D800_1000, D1000_1250, D1250_1400,
    D1400_1600, D1600_1800, D1800_2000, D2000_2250, D2250_2500,
    D2500_2800, D2800_3150, D3150_3500, D3500_4000, D4000_4500, D4500_5000
}

public class ToleranceResult
{
    public decimal b { get; set; }
    public decimal DeltaHalf { get; set; }
    public decimal bWithSample { get; set; }
    public decimal DeltaHalfWithSample { get; set; }
}