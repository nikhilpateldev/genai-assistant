# GenAI Assistant – .NET 8 + LLaMA (Ollama)

This repository contains a **sample Generative AI assistant built with .NET 8**, using **LLaMA models running locally via Ollama**.

The project demonstrates how a traditional .NET Web API can integrate with a **local Large Language Model (LLM)** for intent detection, conversational responses, and backend driven workflows.

---

## 🚀 Features

- .NET 8 Web API
- Local LLaMA model inference using Ollama
- Clean architecture with service abstractions
- AI powered intent detection and responses
- Database backed queries using EF Core
- Swagger enabled API

---

## 🧠 Prerequisites

Make sure you have the following installed:

- .NET 8 SDK
- Ollama
- A LLaMA model pulled locally
- SQL Server (or another supported database)

---

## 🦙 Installing Ollama

### Step 1: Download Ollama

Download Ollama from:

https://ollama.com

Install it for your operating system. Ollama runs as a local background service.

---

### Step 2: Verify Ollama

After installation, verify Ollama is available:

```bash
ollama --version
```

Check the Ollama API is running:

```bash
curl http://localhost:11434/api/tags
```

---

## 📦 Installing LLaMA Model

Pull the LLaMA model locally:

```bash
ollama pull llama3
```

Test the model:

```bash
ollama run llama3
```

If the model responds, the setup is complete.

---

## ⚙️ Application Configuration

### Database Configuration

The database connection string is read from configuration.

For local development, use **.NET User Secrets**:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-connection-string>"
```

Secrets are never committed to source control.

---

### Ollama Configuration

Ollama settings are defined in `appsettings.json`:

```json
"Ollama": {
  "BaseUrl": "http://localhost:11434/",
  "Model": "llama3"
}
```

---

## ▶️ Running the Application

From the API project directory:

```bash
dotnet restore
dotnet run
```

Swagger UI will be available at:

```
https://localhost:<port>/swagger
```

---

## 🔌 Example API Usage

### POST `/api/chat`

Request:

```json
{
  "message": "What is the status of tenant 12345?"
}
```

The API will:
1. Send the message to the LLaMA model via Ollama
2. Interpret intent and identifiers
3. Query the database if needed
4. Return a natural language response

---

## 🏗️ Project Structure

```text
src/
 └── AIChatBot.Api/
     ├── Controllers/
     ├── Services/
     ├── Models/
     ├── DB/
     ├── Prompts/
     └── Program.cs
```

---

## 🎯 Purpose

This repository is intended for:

- Learning local LLM integration with .NET
- Demonstrating clean backend architecture with AI
- Serving as a foundation for more advanced GenAI applications

---

## 📄 License

This project is provided for learning and experimentation.