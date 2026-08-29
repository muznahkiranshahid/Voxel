using System;
using System.Collections.Generic;
using System.Linq;
using voxel.Models;

namespace voxel.Services;

public class CleavagePredictionService
{
    public CleavagePredictionResult PredictCleavage(string sequence)
    {
        if (string.IsNullOrWhiteSpace(sequence))
        {
            sequence = "MAKLSTDELLDAFKEMTLLELSEAAAKVNLTTRTQLPPAYTNSFTRGVYYPDKVFRSSVLAAYSTNGTKRFDNPVLPFNDGVYFASTEKSGPGPGEFVSQPFLMDLEGKQGNFKNLREFVFKKKKHHHHHH";
        }

        var sites = new List<CleavageSiteItem>();
        var fragments = new List<string>();

        int currentStart = 0;
        double sumCleavage = 0;
        double sumTap = 0;
        int cleavedCount = 0;

        for (int i = 0; i < sequence.Length; i++)
        {
            char current = sequence[i];
            char next = (i + 1 < sequence.Length) ? sequence[i + 1] : '-';
            string junction = $"{current}{next}";

            // Calculate cleavage score based on C-terminal hydrophobic/basic preference of immunoproteasome
            double baseScore = GetResidueCleavageWeight(current, next);

            // Boost score at known linkers (AAY, GPGPG, KK, EAAAK junctions)
            if (i > 2 && sequence.Substring(Math.Max(0, i - 2), Math.Min(3, sequence.Length - i + 2)).Contains("AAY"))
            {
                baseScore = Math.Min(0.98, baseScore + 0.35);
            }
            else if (i > 2 && sequence.Substring(Math.Max(0, i - 2), Math.Min(3, sequence.Length - i + 2)).Contains("GPG"))
            {
                baseScore = Math.Min(0.96, baseScore + 0.28);
            }
            else if (i > 1 && sequence.Substring(Math.Max(0, i - 1), Math.Min(2, sequence.Length - i + 1)).Contains("KK"))
            {
                baseScore = Math.Min(0.95, baseScore + 0.30);
            }

            bool isCleaved = baseScore >= 0.65;
            if (isCleaved) cleavedCount++;

            double tapScore = Math.Round(Math.Min(0.99, baseScore * 0.88 + 0.12), 2);
            sumCleavage += baseScore;
            sumTap += tapScore;

            if (isCleaved && (i - currentStart >= 8))
            {
                string frag = sequence.Substring(currentStart, i - currentStart + 1);
                if (frag.Length >= 8 && frag.Length <= 14)
                {
                    fragments.Add(frag);
                }
                currentStart = i + 1;
            }

            sites.Add(new CleavageSiteItem
            {
                Position = i + 1,
                Residue = current,
                Junction = junction,
                CleavageScore = Math.Round(baseScore, 2),
                IsCleaved = isCleaved,
                ProteasomeType = (i % 2 == 0) ? "Immunoproteasome 20S" : "Constitutive 26S",
                TapTransportScore = tapScore,
                Assessment = baseScore >= 0.80 ? "Optimal Cleavage Site" : (isCleaved ? "Favorable Processing" : "Non-Cleavage / Internal")
            });
        }

        if (currentStart < sequence.Length)
        {
            string tail = sequence.Substring(currentStart);
            if (tail.Length >= 8) fragments.Add(tail);
        }

        double avgCleavage = Math.Round(sumCleavage / sequence.Length, 2);
        double avgTap = Math.Round(sumTap / sequence.Length, 2);

        string status = avgCleavage >= 0.50
            ? "High Proteasomal Cleavage & Efficient TAP Transport"
            : "Moderate Proteasomal Processing";

        return new CleavagePredictionResult
        {
            Sequence = sequence,
            Sites = sites,
            TotalCleavageSites = cleavedCount,
            AverageCleavageScore = avgCleavage,
            TapTransportEfficiency = avgTap,
            OverallProcessingStatus = status,
            GeneratedPeptideFragments = fragments.Distinct().ToList()
        };
    }

    private double GetResidueCleavageWeight(char current, char next)
    {
        // Hydrophobic (L, V, I, M, F, Y) and basic (K, R) C-terminals favor cleavage
        double score = current switch
        {
            'Y' or 'F' or 'W' => 0.82,
            'L' or 'V' or 'I' or 'M' => 0.76,
            'K' or 'R' => 0.74,
            'A' or 'G' => 0.55,
            'P' => 0.15, // Proline inhibits cleavage
            'D' or 'E' => 0.35,
            _ => 0.50
        };

        if (next == 'P') score *= 0.4; // Proline at P1' position strongly suppresses cleavage
        return Math.Max(0.05, Math.Min(0.99, score));
    }
}
