using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Hl7.Fhir.Model;

namespace ChartPrep
{
    public class ClinicalModels
    {

        public class PatientSummary {
       public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }

        public string Address { get; set; }
        public List<ConditionSummary> Conditions { get; set; } = new List<ConditionSummary>();
        public List<MedicationSummary> Medications { get; set; } = new List<MedicationSummary>();
        }


        public class ConditionSummary 
        {
            public string Name { get; set; }
            public string ClinicalStatus { get; set; }
            public string OnsetDate { get; set; }
            public string Category { get; set; }
        }
        public class MedicationSummary
        {
            public string Name { get; set; }
            public string Status { get; set; }
            public string Dosage { get; set; }
            public string DatePrescribed { get; set; }
        }



    }
}
