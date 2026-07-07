using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using static ChartPrep.ClinicalModels;

namespace ChartPrep.Functions
{
    public class SummarizePatient
    {

        private readonly HttpClient _client;

        public SummarizePatient(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
        }


        [Function("SummarizePatient")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get",
            Route ="summarize/{patientId}")] HttpRequestData req, string patientId)

        {
            string Prompt = "You are a clinical summarizer for physicians.\r\nGiven structured patient data," +
                " generate a concise clinical summary.\r\n- Use medical terminology appropriate for a physician " +
                "audience\r\n- Organize chronologically\r\n- Flag any concerning patterns (e.g., drug interactions, escalating doses)" +
                "\r\n- Keep it under 200 words\r\n- Do NOT fabricate information not present in the data\r\n- Do NOT provide treatment " +
                "recommendations";


            try
            {
                _client.DefaultRequestHeaders.Accept.Add(
                    new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/fhir-json")
                    );

                int id = int.Parse(patientId);
                string patientJson = await FhirClient.FetchPatientAsync(_client, id);
                string conditionJson = await FhirClient.FetchConditionAsync(_client, id);
                string medicationJson = await FhirClient.FetchMedicationRequestAsync(_client, id);

                PatientSummary patientSummary = FhirParser.ParsePatient(patientJson);
                patientSummary.Conditions = FhirParser.ParseConditions(conditionJson);
                patientSummary.Medications = FhirParser.ParseMedications(medicationJson);

                SummaryGenerator summaryGenerator = new();
                string summary = await summaryGenerator.GenerateSummaryAsync(patientSummary);
                string result = AIService.MakeAnthropicRequest(Prompt, summary);
                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(new
                {
                    patientId = patientId,
                    patientName = patientSummary.FullName,
                    summary = result
                });
                return response;
            }
            catch (Exception ex)
            {
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                await errorResponse.WriteAsJsonAsync(new { error = ex.Message });
                return errorResponse;
            }

        }

    }
}
