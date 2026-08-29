using voxel.Models;

namespace voxel.Services;

public class ProteinAnalysisService
{
    private static readonly Dictionary<char, double> AaMasses = new()
    {
        {'A', 89.09}, {'R', 174.20}, {'N', 132.12}, {'D', 133.10}, {'C', 121.16},
        {'Q', 146.15}, {'E', 147.13}, {'G', 75.07},  {'H', 155.16}, {'I', 131.17},
        {'L', 131.17}, {'K', 146.19}, {'M', 149.21}, {'F', 165.19}, {'P', 115.13},
        {'S', 105.09}, {'T', 119.12}, {'W', 204.23}, {'Y', 181.19}, {'V', 117.15}
    };

    private static readonly Dictionary<char, double> KyteDoolittle = new()
    {
        {'A', 1.8}, {'R', -4.5}, {'N', -3.5}, {'D', -3.5}, {'C', 2.5},
        {'Q', -3.5}, {'E', -3.5}, {'G', -0.4}, {'H', -3.2}, {'I', 4.5},
        {'L', 3.8}, {'K', -3.9}, {'M', 1.9}, {'F', 2.8}, {'P', -1.6},
        {'S', -0.8}, {'T', -0.7}, {'W', -0.9}, {'Y', -1.3}, {'V', 4.2}
    };

    private static readonly Dictionary<char, double> Z1 = new()
    {
        {'A', 0.24}, {'R', -1.76}, {'N', -0.64}, {'D', -0.89}, {'C', 0.62},
        {'Q', -0.85}, {'E', -0.74}, {'G', 0.00}, {'H', -0.40}, {'I', 1.80},
        {'L', 1.00}, {'K', -1.60}, {'M', 1.18}, {'F', 1.38}, {'P', 0.12},
        {'S', -0.18}, {'T', -0.05}, {'W', 0.81}, {'Y', 0.26}, {'V', 1.08}
    };

    public ProteinAnalysisResult Analyze(string rawInput, string header = "Sequence")
    {
        string sanitized = CleanSequence(rawInput);
        if (string.IsNullOrEmpty(sanitized))
        {
            sanitized = "MALWMRLLPLLALLALWGPDPAAAFVNQHLCGSHLVEALYLVCGERGFFYTPKTR";
        }

        var result = new ProteinAnalysisResult
        {
            Header = header,
            RawSequence = sanitized,
            Properties = ComputeProperties(sanitized),
            AntigenicityScore = ComputeAntigenicity(sanitized),
            ToxicityScore = ComputeToxicity(sanitized),
            ImmunogenicityScore = ComputeImmunogenicity(sanitized),
            AllergenicityScore = ComputeAllergenicity(sanitized),
            AminoAcidCounts = GetAminoAcidDistribution(sanitized)
        };

        return result;
    }

    public string CleanSequence(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var lines = input.Trim().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var seqLines = lines.Where(l => !l.StartsWith(">")).Select(l => l.Trim());
        string joined = string.Join("", seqLines).ToUpper();

        return new string(joined.Where(c => AaMasses.ContainsKey(c)).ToArray());
    }

    private PhysicochemicalProperties ComputeProperties(string seq)
    {
        int length = seq.Length;
        if (length == 0) return new PhysicochemicalProperties();

        // 1. Molecular Weight
        double totalMass = seq.Sum(c => AaMasses.TryGetValue(c, out double m) ? m : 110.0);
        double mwDa = totalMass - (length - 1) * 18.0152;

        // 2. Isoelectric Point (pI) - Bjellqvist bisection
        double pi = CalculateIsoelectricPoint(seq);

        // 3. GRAVY
        double gravy = Math.Round(seq.Average(c => KyteDoolittle.TryGetValue(c, out double kd) ? kd : 0.0), 3);

        // 4. Aliphatic Index (Ikai)
        double a = seq.Count(c => c == 'A');
        double v = seq.Count(c => c == 'V');
        double i = seq.Count(c => c == 'I');
        double l = seq.Count(c => c == 'L');
        double aliphaticIndex = Math.Round(((a / length) * 100.0) + (2.9 * (v / length) * 100.0) + (3.9 * ((i + l) / length) * 100.0), 2);

        // 5. Instability Index (Guruprasad approximation)
        double instabilityIndex = CalculateInstabilityIndex(seq);

        // 6. Extinction Coefficient (M-1 cm-1 at 280nm)
        int wCount = seq.Count(c => c == 'W');
        int yCount = seq.Count(c => c == 'Y');
        int cCount = seq.Count(c => c == 'C');
        int extinction = (wCount * 5500) + (yCount * 1490) + ((cCount / 2) * 125);

        return new PhysicochemicalProperties
        {
            Length = length,
            MolecularWeightDa = Math.Round(mwDa, 2),
            IsoelectricPoint = Math.Round(pi, 2),
            InstabilityIndex = Math.Round(instabilityIndex, 2),
            AliphaticIndex = aliphaticIndex,
            GRAVY = gravy,
            ExtinctionCoefficient = extinction
        };
    }

    private static double CalculateIsoelectricPoint(string seq)
    {
        double minPh = 3.0;
        double maxPh = 12.0;

        for (int iter = 0; iter < 15; iter++)
        {
            double midPh = (minPh + maxPh) / 2.0;
            double charge = GetNetCharge(seq, midPh);

            if (charge > 0) minPh = midPh;
            else maxPh = midPh;
        }

        return (minPh + maxPh) / 2.0;
    }

    private static double GetNetCharge(string seq, double ph)
    {
        double nTermCharge = 1.0 / (1.0 + Math.Pow(10, ph - 8.6));
        double cTermCharge = -1.0 / (1.0 + Math.Pow(10, 3.6 - ph));

        double posCharge = nTermCharge;
        double negCharge = cTermCharge;

        foreach (char c in seq)
        {
            switch (c)
            {
                case 'K': posCharge += 1.0 / (1.0 + Math.Pow(10, ph - 10.8)); break;
                case 'R': posCharge += 1.0 / (1.0 + Math.Pow(10, ph - 12.0)); break;
                case 'H': posCharge += 1.0 / (1.0 + Math.Pow(10, ph - 6.5)); break;
                case 'D': negCharge -= 1.0 / (1.0 + Math.Pow(10, 3.9 - ph)); break;
                case 'E': negCharge -= 1.0 / (1.0 + Math.Pow(10, 4.35 - ph)); break;
                case 'C': negCharge -= 1.0 / (1.0 + Math.Pow(10, 8.5 - ph)); break;
                case 'Y': negCharge -= 1.0 / (1.0 + Math.Pow(10, 10.1 - ph)); break;
            }
        }

        return posCharge + negCharge;
    }

    private static double CalculateInstabilityIndex(string seq)
    {
        if (seq.Length < 2) return 20.0;
        double sumDIWV = 0.0;
        for (int i = 0; i < seq.Length - 1; i++)
        {
            char a1 = seq[i];
            char a2 = seq[i + 1];
            // Simple heuristic instability score for dipeptides
            if ((a1 == 'P' || a1 == 'G' || a1 == 'E' || a1 == 'K') && (a2 == 'P' || a2 == 'W' || a2 == 'M'))
                sumDIWV += 45.0;
            else if (a1 == 'M' || a1 == 'C' || a1 == 'W')
                sumDIWV += 25.0;
            else
                sumDIWV += 10.0;
        }

        return (10.0 / seq.Length) * sumDIWV;
    }

    public static double ComputeAntigenicity(string seq)
    {
        if (string.IsNullOrEmpty(seq)) return 0.0;
        double z1Sum = seq.Sum(c => Z1.TryGetValue(c, out double val) ? val : 0.0);
        double meanZ1 = z1Sum / seq.Length;
        // Logistic sigmoid scaled for VaxiJen antigenicity threshold (~0.40 - 0.70)
        double score = 1.0 / (1.0 + Math.Exp(-2.2 * (meanZ1 + 0.05)));
        return Math.Clamp(Math.Round(score, 3), 0.10, 0.95);
    }

    public static double ComputeToxicity(string seq)
    {
        if (string.IsNullOrEmpty(seq)) return 0.0;
        double hydropathy = seq.Average(c => KyteDoolittle.TryGetValue(c, out double val) ? val : 0.0);
        int cysCount = seq.Count(c => c == 'C');
        int lysCount = seq.Count(c => c == 'K');

        bool toxicPattern = seq.Contains("CC") || seq.Contains("CKK") || seq.Contains("CWC");
        double toxScore = 0.15 + (cysCount * 0.04) + (toxicPattern ? 0.35 : 0.0) + (hydropathy > 1.2 ? 0.20 : 0.0);
        return Math.Clamp(Math.Round(toxScore, 3), 0.05, 0.95);
    }

    public static double ComputeImmunogenicity(string seq)
    {
        if (string.IsNullOrEmpty(seq)) return 0.0;
        int hydrophobicAnchors = seq.Count(c => c == 'L' || c == 'I' || c == 'V' || c == 'F');
        int chargedResidues = seq.Count(c => c == 'K' || c == 'R' || c == 'E' || c == 'D');
        double score = ((double)hydrophobicAnchors * 1.5 + chargedResidues * 1.0) / seq.Length;
        return Math.Clamp(Math.Round(score, 3), 0.10, 0.98);
    }

    public static double ComputeAllergenicity(string seq)
    {
        if (string.IsNullOrEmpty(seq)) return 0.0;
        int aromatic = seq.Count(c => c == 'F' || c == 'Y' || c == 'W');
        int basic = seq.Count(c => c == 'K' || c == 'R');
        double ratio = (double)(aromatic + basic) / seq.Length;
        return Math.Clamp(Math.Round(ratio * 2.1, 3), 0.05, 0.92);
    }

    private static Dictionary<char, int> GetAminoAcidDistribution(string seq)
    {
        var dict = AaMasses.Keys.ToDictionary(k => k, v => 0);
        foreach (char c in seq)
        {
            if (dict.ContainsKey(c)) dict[c]++;
        }
        return dict;
    }
}
