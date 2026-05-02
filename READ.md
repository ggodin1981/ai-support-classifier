# AI Support Classifier Project Guide

## Overview

This project is a small AI-powered support ticket classification system built with two services:

- A Python `FastAPI` microservice that classifies support text
- An `ASP.NET Core 8` Web API that calls the AI service and assigns the ticket to the right team

The system is designed as a simple production-style starter project that shows how a machine learning service can be integrated into a .NET backend through HTTP APIs.

## Project Workflow

### 1. User sends a support message

A client sends a request to the ASP.NET API:

- Endpoint: `POST /api/support/classify`
- Example message: `"The app keeps crashing"`

### 2. ASP.NET API receives the request

The .NET API handles the incoming request in `SupportController`.

It then:

- Validates and reads the support message
- Sends the message to the Python AI service
- Waits for the prediction result

### 3. ASP.NET API calls the AI service

The `AiClassifierClient` uses `HttpClient` to call:

- Endpoint: `POST /predict`

It also includes:

- JSON request body with the support text
- `x-api-key` header for service-to-service protection

### 4. Python AI service classifies the text

The FastAPI service:

- Accepts the request
- Verifies the API key
- Loads the text classifier
- Predicts the support category
- Returns the category, confidence score, and model version

Possible categories:

- `Inquiry`
- `Complaint`
- `Refund`
- `Technical Issue`

### 5. ASP.NET API applies ticket routing logic

After receiving the prediction, the .NET API maps the category to a support team using `TicketRoutingService`.

Examples:

- `Refund` -> `Billing Team`
- `Complaint` -> `Customer Success Team`
- `Technical Issue` -> `Technical Support Team`
- `Inquiry` -> `General Support Team`

### 6. Final response is returned to the client

The ASP.NET API returns a structured result containing:

- Original message
- Predicted category
- Confidence score
- Assigned team
- UTC timestamp

## Technologies Used

### Python AI Service

- `Python 3.12`
  Used as the runtime for the AI microservice.

- `FastAPI`
  Provides the REST API endpoints such as `/health` and `/predict`.

- `Pydantic`
  Defines request and response schemas for validation and serialization.

- `Scikit-learn`
  Builds and runs the machine learning classifier.

- `TfidfVectorizer`
  Converts support text into numeric features for the model.

- `LogisticRegression`
  Performs the actual text classification.

- `NumPy`
  Helps compute confidence values from prediction probabilities.

- `Uvicorn`
  Runs the FastAPI application server.

- `Pytest`
  Used for API tests in the Python service.

### ASP.NET Backend

- `ASP.NET Core 8 Web API`
  Serves as the main backend integration layer.

- `C#`
  Used to implement controllers, models, and service classes.

- `HttpClient`
  Connects the .NET API to the Python AI service.

- `Swagger / Swashbuckle`
  Provides interactive API documentation for the .NET service.

- `Dependency Injection`
  Registers services like `AiClassifierClient` and `TicketRoutingService`.

### DevOps and Infrastructure

- `Docker`
  Containerizes both services for consistent local and deployment environments.

- `Docker Compose`
  Starts the Python and .NET services together.

- `GitHub Actions`
  Supports CI automation through the workflow in `.github/workflows/ci.yml`.

- `SQL Server schema starter`
  The `sql/support_predictions.sql` file provides a starting point for saving predictions.

## Project Structure

```text
ai-support-classifier/
  ai-service/        Python FastAPI AI classifier
  dotnet-api/        ASP.NET Core API integration layer
  sql/               SQL schema starter
  docs/              Extra project documentation
  .github/workflows/ CI configuration
  docker-compose.yml Local multi-service startup
  README.md          Setup and run instructions
  READ.md            Workflow and technology overview
```

## Main Code Areas

### Python side

- `ai-service/app/main.py`
  FastAPI app, routes, and API key validation

- `ai-service/app/model.py`
  ML model creation and prediction logic

- `ai-service/app/dataset.py`
  Sample training data

- `ai-service/app/schemas.py`
  Request and response models

### .NET side

- `dotnet-api/Program.cs`
  App startup and dependency registration

- `dotnet-api/Controllers/SupportController.cs`
  Main classification endpoint

- `dotnet-api/Services/AiClassifierClient.cs`
  Communication with the Python service

- `dotnet-api/Services/TicketRoutingService.cs`
  Category-to-team routing logic

## How the Services Work Together

The Python service is responsible only for AI inference.

The ASP.NET API is responsible for:

- Receiving client requests
- Calling the AI service
- Applying business rules
- Returning the final result

This separation makes the system easier to maintain, test, and scale independently.

## Typical Local Run Flow

### Option 1: Docker

Run both services together:

```bash
docker compose up --build
```

### Option 2: Run services separately

Start the AI service:

```bash
cd ai-service
py -3.12 -m venv .venv
.venv\Scripts\activate
pip install -r requirements.txt
uvicorn app.main:app --reload
```

Start the ASP.NET API:

```bash
cd dotnet-api
dotnet restore
dotnet run
```

## Summary

This project demonstrates a clean microservice workflow where:

- Python handles machine learning
- ASP.NET Core handles API orchestration and business logic
- Docker and CI support deployment-friendly development

It is a practical starter template for integrating AI classification into a backend support workflow.
