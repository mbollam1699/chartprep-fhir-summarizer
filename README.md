# ChartPrep - FHIR-Native Clinical Summarizer

A serverless API that ingests patient data from any FHIR R4-compliant EHR system and generates AI-powered clinical summaries for physicians — reducing chart review time from 20 minutes to 30 seconds.

## The Problem

Physicians suffer from burnout spending an average of 20 minutes per patient digging through fragmented EHR data (Epic, Cerner) to piece together a patient's clinical history before walking into the exam room. That's hours of lost time every day spent on data retrieval instead of patient care.

## The Solution

ChartPrep is a backend engine that:
1. Fetches a patient's complete clinical record from a FHIR R4 server
2. Parses and normalizes the data into a structured format
3. Uses AI to generate a concise, chronological clinical summary with safety flags

One API call. One clean summary. Ready before the doctor opens the door.

## Live Demo

```
GET /api/summarize/131896579
```

```json
{
  "patientId": "131896579",
  "patientName": "Carlos Ramirez",
  "summary": "**CLINICAL SUMMARY: Carlos Ramirez**\n\n**Patient Demographics:** 50-year-old male\n\n**Active Medical Conditions:**\n- Type 2 diabetes mellitus without complications (dx 2016)\n- Hypertension (dx 2018)\n- Hyperlipidemia (dx 2019)\n- Depression related to financial stressors (dx 2022)\n\n**Current Medication Regimen:**\n- Metformin 500mg PO BID with meals\n- Metformin 1000mg PO daily with breakfast\n- Lisinopril 10mg PO daily\n- Atorvastatin 20mg PO qHS\n\n**Clinical Concerns:**\n- MEDICATION DISCREPANCY: Patient prescribed two different metformin formulations concurrently (500mg BID + 1000mg daily = 2000mg total daily dose). Clarification needed.\n- Psychosocial: Financial stress-related depression documented; no psychotropic medications listed."
}
```

The AI identified a potential **metformin duplication issue** and flagged missing depression treatment — the kind of clinical decision support that saves lives.

## Architecture

```
┌─────────────┐     GET /api/summarize/{id}     ┌──────────────────────┐
│   Client     │ ──────────────────────────────► │   Azure Function     │
│  (Browser /  │                                 │   HTTP Trigger       │
│   Postman)   │ ◄────────────────────────────── │   SummarizePatient   │
└─────────────┘       JSON Clinical Summary      └──────────┬───────────┘
                                                            │
                                              ┌─────────────┼─────────────┐
                                              ▼             ▼             ▼
                                        ┌──────────┐ ┌───────────┐ ┌───────────┐
                                        │FhirClient│ │FhirParser │ │ AIService │
                                        │  Fetch   │ │DTO Mapping│ │Claude API │
                                        └────┬─────┘ └───────────┘ └───────────┘
                                             │
                                             ▼
                                      ┌─────────────┐
                                      │  HAPI FHIR  │
                                      │  Server R4  │
                                      │ (Synthetic) │
                                      └─────────────┘
```

**Data Flow:**
1. Client sends a GET request with a patient ID
2. `FhirClient` fetches Patient, Condition, and MedicationRequest resources from the FHIR server
3. `FhirParser` deserializes FHIR Bundles into lightweight DTOs using the official Hl7.Fhir.R4 SDK
4. `SummaryGenerator` flattens the structured data into a prompt-ready text block
5. `AIService` sends the data to Claude with a safety-constrained system prompt
6. The function returns a structured JSON response with the clinical summary

## Tech Stack

| Layer | Technology | Why |
|-------|-----------|-----|
| Runtime | .NET 8 (LTS) | Long-term support, enterprise-standard |
| FHIR | HL7 FHIR R4 + Hl7.Fhir.R4 SDK | US healthcare standard, CMS-mandated |
| AI | Anthropic Claude API | Clinical-grade reasoning, low hallucination |
| Hosting | Azure Functions v4 (Isolated) | Serverless, scales to zero, pay-per-execution |
| Data | Public HAPI FHIR Server | Synthetic patient data for testing |

## Project Structure

```
ChartPrep/
├── ChartPrep/                      # Core library
│   ├── ClinicalModels.cs           # DTOs: PatientSummary, ConditionSummary, MedicationSummary
│   ├── FhirClient.cs               # HTTP calls to FHIR R4 server
│   ├── FhirParser.cs               # FHIR JSON -> DTO mapping with defensive null-safety
│   ├── SummaryGenerator.cs         # Builds structured prompt from patient data
│   ├── AIService.cs                # Anthropic Claude API integration
│   └── Program.cs                  # Console app entry point (development/testing)
│
├── ChartPrep.Functions/            # Serverless API
│   ├── SummarizePatient.cs         # HTTP trigger: GET /api/summarize/{patientId}
│   └── Program.cs                  # Azure Functions host with DI configuration
│
└── README.md
```

## Clinical Safety

This tool is a **summarizer, not a diagnostic engine**. The following safety constraints are enforced:

- **No fabrication** — the system prompt explicitly prohibits generating information not present in the source FHIR data
- **No treatment recommendations** — summarization only; the AI does not practice medicine
- **Auditable data sources** — all clinical data is fetched from FHIR-compliant servers with full provenance tracking
- **API key authentication** — `AuthorizationLevel.Function` prevents unauthorized access
- **Defensive parsing** — null-safe navigation throughout the FHIR deserialization layer handles incomplete or inconsistent clinical records without crashing

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local)
- An Anthropic API key (or compatible proxy endpoint)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/mbollam1699/chartprep-fhir-summarizer.git
   cd chartprep-fhir-summarizer
   ```

2. Set your API key as an environment variable:
   ```bash
   # Windows
   setx ANTHROPIC_API_KEY "your-key-here"

   # macOS/Linux
   export ANTHROPIC_API_KEY="your-key-here"
   ```

3. Configure local settings for Azure Functions:
   ```bash
   cd ChartPrep.Functions
   cp local.settings.example.json local.settings.json
   # Edit local.settings.json and add your API key
   ```

4. Run locally:
   ```bash
   cd ChartPrep.Functions
   func start
   ```

5. Test it:
   ```
   GET http://localhost:7071/api/summarize/131896579
   ```

## FHIR Resources Used

| Resource | Purpose | FHIR Spec |
|----------|---------|-----------|
| Patient | Demographics, identifiers, address | [HL7 Patient](https://hl7.org/fhir/R4/patient.html) |
| Condition | Active diagnoses, problem list | [HL7 Condition](https://hl7.org/fhir/R4/condition.html) |
| MedicationRequest | Active prescriptions, dosage instructions | [HL7 MedicationRequest](https://hl7.org/fhir/R4/medicationrequest.html) |

## Author

Manasa Bollam — [LinkedIn](https://www.linkedin.com/in/manasa-veena-bollam-91769416a/) | manasa.bollam@ingeniousmed.com
