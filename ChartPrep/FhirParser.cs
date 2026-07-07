using Hl7.Fhir.Model;
using Hl7.Fhir.Serialization;
using static ChartPrep.ClinicalModels;
namespace ChartPrep
{
    public class FhirParser
    {

        public static PatientSummary ParsePatient(string json)
        {

            Patient patient = new FhirJsonParser().Parse<Patient>(json);
            var addr = patient.Address?.FirstOrDefault();
            PatientSummary patientSummary = new PatientSummary
            {
                FullName = $"{patient.Name[0].GivenElement[0]} {patient.Name[0].Family}",
                DateOfBirth = patient.BirthDate,
                Gender = patient.Gender.ToString(),
                Address = $"{addr?.Line?.FirstOrDefault()}, {addr?.City}, {addr?.State} {addr?.PostalCode}"
            };
            return patientSummary;

        }
        public static List<ConditionSummary> ParseConditions(string bundleJson)
        {
            List<ConditionSummary> conditions = new List<ConditionSummary>();
            Bundle condition = new FhirJsonParser().Parse<Bundle>(bundleJson); 
            foreach (var entry in condition.Entry)
            {
               var conditionResource = entry.Resource as Condition;
                if (conditionResource != null)
                {
                    ConditionSummary conditionSummary = new ConditionSummary
                    {
                        Name = conditionResource.Code?.Coding?.FirstOrDefault()?.Display
       ?? conditionResource.Code?.Text,
                        ClinicalStatus = conditionResource.ClinicalStatus?.Coding?.FirstOrDefault()?.Code,
                        OnsetDate = conditionResource.Onset?.ToString(),
                        Category = conditionResource.Category?[0].Coding?[0].Display
                    };
                    conditions.Add(conditionSummary);
                }
            }
            return conditions;
        }

        public static List<MedicationSummary> ParseMedications(string bundleJson)
        {
            List<MedicationSummary> medications = new List<MedicationSummary>();
            Bundle medicationRequest = new FhirJsonParser().Parse<Bundle>(bundleJson);
            foreach (var entry in medicationRequest.Entry)
            {
                var medicationResource = entry.Resource as MedicationRequest;
                if (medicationResource != null)
                {
                    var med = medicationResource.Medication as CodeableConcept;
                
                    MedicationSummary medicationSummary = new MedicationSummary
                    {
                        Name = med?.Coding?.FirstOrDefault()?.Display ?? med?.Text,
                        Status = medicationResource.Status?.ToString(),
                        Dosage = medicationResource.DosageInstruction?.FirstOrDefault()?.Text,
                        DatePrescribed = medicationResource.AuthoredOn?.ToString()
                    };
                    medications.Add(medicationSummary);
                }
            }
            return medications;
        }

    }
}
