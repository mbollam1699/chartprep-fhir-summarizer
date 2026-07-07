using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChartPrep
{
    public  class FhirClient
    {
        public static async Task<string> FetchPatientAsync(HttpClient client, int patientId)
        {
            HttpResponseMessage response = await client.GetAsync($"https://hapi.fhir.org/baseR4/Patient/{patientId}");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;

        }

        public static async Task<string> FetchConditionAsync(HttpClient client, int patientId)
        {
            HttpResponseMessage response = await client.GetAsync($"https://hapi.fhir.org/baseR4/Condition?patient={patientId}");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

        public static async Task<string> FetchMedicationRequestAsync(HttpClient client, int patientId)
        {
            HttpResponseMessage response = await client.GetAsync($"https://hapi.fhir.org/baseR4/MedicationRequest?patient={patientId}");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }

    }
}
