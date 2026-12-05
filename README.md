
# AI Customer Support API

An AI-powered customer support REST API built with ASP.NET Core and Groq API. The project demonstrates practical LLM integration, prompt engineering, structured JSON responses, streaming responses, and task-specific model selection.

## Project Overview

This project was developed as part of my AI and Agent Orchestration learning journey to gain hands-on experience in integrating Large Language Models into backend applications.

The application provides two main functionalities:

- Analyzing and classifying customer support messages.
- Generating customer support responses through real-time streaming.

## Features

- LLM integration using Groq API
- Prompt engineering and system instructions
- Customer message classification
- Priority detection and message summarization
- Structured JSON responses using JSON Mode
- Real-time streaming responses
- Task-specific model selection
- Configuration-based model management
- LLM service abstraction
- Dependency injection
- Asynchronous programming
- Request cancellation with CancellationToken
- Secure API key management using .NET User Secrets

## Technologies

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Development platform |
| ASP.NET Core Web API | REST API development |
| Groq API | LLM integration |
| GPT-OSS 20B | Customer message analysis |
| GPT-OSS 120B | Customer support response generation |
| HttpClient | HTTP communication |
| System.Text.Json | JSON serialization and deserialization |
| Server-Sent Events (SSE) | Receiving streamed LLM responses |
| IAsyncEnumerable | Asynchronous response streaming |
| Postman | API testing |

## Architecture

```mermaid
flowchart TD
    A[Client] --> B[CustomerSupportController]
    B --> C[ILlmService]
    C --> D[GroqService]
    D --> E[GPT-OSS 20B]
    D --> F[GPT-OSS 120B]
    E --> G[JSON Response]
    F --> H[Streaming Response]
```

The application uses a service abstraction to reduce direct dependency on the LLM provider. Model configuration is separated from the application logic, allowing different models to be assigned to different tasks without modifying the source code.

## Project Structure

```text
AiCustomerSupport.Api/
├── Controllers/
│   └── CustomerSupportController.cs
├── Models/
│   ├── CustomerMessageRequest.cs
│   └── CustomerMessageResponse.cs
├── Services/
│   ├── ILlmService.cs
│   └── GroqService.cs
├── appsettings.json
├── Program.cs
└── AiCustomerSupport.Api.csproj
```

## API Endpoints

### 1. Analyze Customer Message

```http
POST /api/CustomerSupport/analyze
```

Analyzes a customer support message and returns its category, priority, and a short summary.

**Request**

```json
{
  "message": "My order has not been shipped for five days."
}
```

**Example Response**

```json
{
  "category": "SHIPPING",
  "priority": "MEDIUM",
  "summary": "The customer's order has not been shipped for five days."
}
```

Supported categories:

- SHIPPING
- PAYMENT
- RETURN
- OTHER

Supported priority levels:

- LOW
- MEDIUM
- HIGH

### 2. Stream Customer Support Response

```http
POST /api/CustomerSupport/reply/stream
```

Generates a natural language customer support response and streams the generated text to the client.

**Request**

```json
{
  "message": "My order has not arrived yet. What should I do?"
}
```

The application receives incremental response chunks from Groq API through Server-Sent Events and forwards the generated text to the client.

## Model Selection

The application supports task-specific model configuration.

| Task | Model | Response Type |
|---|---|---|
| Message Analysis | GPT-OSS 20B | JSON |
| Customer Support | GPT-OSS 120B | Streaming Text |

Models can be configured through `appsettings.json`:

```json
{
  "Groq": {
    "BaseUrl": "https://api.groq.com/openai/v1/",
    "AnalysisModel": "openai/gpt-oss-20b",
    "ReplyModel": "openai/gpt-oss-120b"
  }
}
```
