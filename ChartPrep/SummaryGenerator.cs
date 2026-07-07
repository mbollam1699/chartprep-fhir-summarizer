using Hl7.Fhir.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ChartPrep.ClinicalModels;

namespace ChartPrep
{
    public class SummaryGenerator
    {
        public async Task<string> GenerateSummaryAsync(PatientSummary patient)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Patient: {patient.FullName}");
            sb.AppendLine($"DOB: {patient.DateOfBirth} | Gender: {patient.Gender}");
            sb.AppendLine($"Address: {patient.Address}");
            sb.AppendLine();
            sb.AppendLine("Active Conditions");
            foreach(var c in patient.Conditions)
            {
                sb.AppendLine($"-{c.Name} (onset: {c.OnsetDate}, status: {c.ClinicalStatus})");

            }
            sb.AppendLine();
            sb.AppendLine("Active Medications");
            foreach (var m in patient.Medications)
            {
                sb.AppendLine($"- {m.Name} - {m.Dosage}");
            }

            return sb.ToString();
        }
    }
}
