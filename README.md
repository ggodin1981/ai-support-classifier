# AI-Powered Customer Support Classifier

Production-ready starter project that demonstrates a Python AI microservice integrated with an ASP.NET backend.

## What it does

- Classifies support messages into: `Inquiry`, `Complaint`, `Refund`, and `Technical Issue`
- Exposes the AI model through a FastAPI microservice
- Integrates the AI service into an ASP.NET Web API using `HttpClient`
- Adds routing logic to assign tickets to the correct support team
- Includes Docker, Docker Compose, tests, CI workflow, and SQL starter schema

## Tech Stack

- Python 3.12
- FastAPI
- Scikit-learn
- ASP.NET Core 8 Web API
- Docker / Docker Compose
- GitHub Actions
- SQL Server schema starter

## Project Structure

```text
ai-support-classifier/
  ai-service/        # Python FastAPI AI microservice
  dotnet-api/        # ASP.NET Core API integration layer
  sql/               # SQL Server table script
  .github/workflows/ # CI pipeline
  docker-compose.yml
  README.md
```

## Run locally with Docker

```bash
docker compose up --build
```

AI service:

```text
http://localhost:8000/docs
```

ASP.NET API:

```text
http://localhost:5000/swagger
```

## Test the AI service directly

```bash
curl -X POST "http://localhost:8000/predict" \
  -H "Content-Type: application/json" \
  -H "x-api-key: dev-secret-key" \
  -d "{\"text\":\"I want a refund\"}"
```

Expected response:

```json
{
  "category": "Refund",
  "confidence": 0.42,
  "model_version": "v1.0.0-demo"
}
```

## Test the ASP.NET integration

```bash
curl -X POST "http://localhost:5000/api/support/classify" \
  -H "Content-Type: application/json" \
  -d "{\"text\":\"The app keeps crashing\"}"
```

Expected response:

```json
{
  "message": "The app keeps crashing",
  "category": "Technical Issue",
  "confidence": 0.44,
  "assignedTeam": "Technical Support Team",
  "createdAtUtc": "2026-01-01T00:00:00Z"
}
```

## Run without Docker

### AI service

```bash
cd ai-service
python -m venv .venv
.venv\Scripts\activate   # Windows
pip install -r requirements.txt
uvicorn app.main:app --reload
```

### ASP.NET API

```bash
cd dotnet-api
dotnet restore
dotnet run
```

## Production improvements included

- API key protection between services
- Health check endpoint
- Configurable AI service base URL and timeout
- Dockerized services
- Automated CI workflow
- Test coverage starter
- SQL Server prediction logging schema
- Clean separation between AI service and .NET integration layer

## Suggested next improvements

- Replace sample training data with real support tickets
- Add SQL Server persistence in the ASP.NET API
- Add retry policy and circuit breaker
- Add model registry/versioning
- Add monitoring and structured logging
- Deploy Python API and ASP.NET API to Azure App Service or containers

## Resume bullet

Built an AI-powered customer support classification microservice using Python, FastAPI, Scikit-learn, and ASP.NET Core, integrating machine learning inference into a .NET backend through REST APIs to automate ticket categorization and support routing.
