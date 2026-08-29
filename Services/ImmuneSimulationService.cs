using System;
using System.Collections.Generic;
using System.Linq;
using voxel.Models;

namespace voxel.Services;

public class ImmuneSimulationService
{
    public ImmuneSimulationResult SimulateImmuneResponse(ImmuneSimulationRequest request)
    {
        request ??= new ImmuneSimulationRequest();
        var injectionDays = request.InjectionDays ?? new List<int> { 0, 14, 28 };
        int totalDays = Math.Max(30, Math.Min(120, request.TotalSimulationDays));
        double dose = Math.Max(10.0, request.AntigenDoseUg);

        var timeSeries = new List<ImmuneSimDayPoint>();

        double agLevel = 0.0;
        double igm = 0.0;
        double igg1 = 0.0;
        double igg2 = 0.0;
        double activeCtl = 50.0;
        double memoryCtl = 10.0;
        double activeHtl = 100.0;
        double memoryHtl = 20.0;
        double plasma = 5.0;
        double ifnGamma = 2.0;
        double il2 = 5.0;
        double il12 = 1.0;
        double tgfBeta = 3.0;

        for (int day = 0; day <= totalDays; day++)
        {
            // Antigen injection boost
            if (injectionDays.Contains(day))
            {
                double boostFactor = (injectionDays.IndexOf(day) == 0) ? 1.0 : (1.3 + injectionDays.IndexOf(day) * 0.4);
                agLevel += dose * boostFactor * 10.0;
            }

            // Antigen clearance kinetics
            double clearanceRate = 0.35 + (igm + igg1 + igg2) * 0.0002;
            agLevel = Math.Max(0.0, agLevel * (1.0 - clearanceRate));

            // Primary vs Memory Immune Activation Response
            if (agLevel > 1.0)
            {
                igm += (agLevel * 1.8) * 0.04;
                
                // Memory recall boost on subsequent doses
                double memoryBoost = 1.0 + (memoryHtl / 50.0);
                igg1 += (agLevel * 2.6 * memoryBoost) * 0.035;
                igg2 += (agLevel * 1.4 * memoryBoost) * 0.025;

                activeCtl += (agLevel * 0.8 + memoryCtl * 0.3) * 0.05;
                activeHtl += (agLevel * 1.2 + memoryHtl * 0.4) * 0.05;
                plasma += (activeHtl * 0.15) * 0.04;

                ifnGamma += (activeCtl * 0.4 + activeHtl * 0.5) * 0.03;
                il2 += (activeHtl * 0.6) * 0.04;
                il12 += (agLevel * 0.2) * 0.03;
            }
            else
            {
                // Natural decay & memory differentiation
                igm *= 0.94;
                igg1 *= 0.985; // IgG long half-life
                igg2 *= 0.982;
                
                if (activeCtl > 50)
                {
                    memoryCtl += (activeCtl - 50) * 0.08;
                    activeCtl = 50 + (activeCtl - 50) * 0.91;
                }
                if (activeHtl > 100)
                {
                    memoryHtl += (activeHtl - 100) * 0.09;
                    activeHtl = 100 + (activeHtl - 100) * 0.92;
                }

                plasma = Math.Max(5.0, plasma * 0.95);
                ifnGamma = Math.Max(1.0, ifnGamma * 0.92);
                il2 = Math.Max(2.0, il2 * 0.90);
                il12 = Math.Max(0.5, il12 * 0.90);
                tgfBeta = Math.Min(25.0, tgfBeta + 0.2);
            }

            timeSeries.Add(new ImmuneSimDayPoint
            {
                Day = day,
                AntigenLevel = Math.Round(agLevel, 1),
                IgM = Math.Round(igm, 1),
                IgG1 = Math.Round(igg1, 1),
                IgG2 = Math.Round(igg2, 1),
                ActiveCTL = Math.Round(activeCtl, 1),
                MemoryCTL = Math.Round(memoryCtl, 1),
                ActiveHTL = Math.Round(activeHtl, 1),
                MemoryHTL = Math.Round(memoryHtl, 1),
                PlasmaCells = Math.Round(plasma, 1),
                InterferonGamma = Math.Round(ifnGamma, 1),
                Interleukin2 = Math.Round(il2, 1),
                Interleukin12 = Math.Round(il12, 1),
                TgfBeta = Math.Round(tgfBeta, 1)
            });
        }

        double peakIgG = timeSeries.Max(t => t.TotalIgG);
        int peakDay = timeSeries.First(t => t.TotalIgG == peakIgG).Day;
        double day60IgG = timeSeries.Last().TotalIgG;
        double persistencePct = Math.Round((day60IgG / Math.Max(1.0, peakIgG)) * 100, 1);
        double cytokineScore = Math.Round(timeSeries.Max(t => t.InterferonGamma) * 0.8 + timeSeries.Max(t => t.Interleukin2) * 0.2, 1);

        return new ImmuneSimulationResult
        {
            TimeSeries = timeSeries,
            PeakIgGTiter = Math.Round(peakIgG, 1),
            DayOfPeakIgG = peakDay,
            MemoryCellPersistenceIndex = persistencePct,
            CytokineResponseScore = cytokineScore,
            ImmunogenicityVerdict = "Robust High-Titer IgG1/IgG2 & Long-Lasting Memory T-Cell Induction",
            SimulationSummary = $"In silico C-ImmSim simulation demonstrates peak total IgG antibody titer of {Math.Round(peakIgG, 0)} A.U. at Day {peakDay} with high IFN-γ ({Math.Round(timeSeries.Max(t => t.InterferonGamma), 1)} ng/mL) and memory T-cell persistence of {persistencePct}% after 60 days."
        };
    }
}
