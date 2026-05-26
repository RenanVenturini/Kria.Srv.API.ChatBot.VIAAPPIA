# ChatBot KCOR - Guia de Setup

## Estrutura do Projeto

```
Nova/
├── ChatBot.VIAAPPIA.Core/                    (Entidades, Interfaces, Enums)
│   ├── Entity/
│   │   ├── Processo.cs
│   │   ├── Ocorrencia.cs
│   │   ├── Documento.cs
│   │   ├── MensagemChat.cs
│   │   ├── AtendimentoCCO.cs
│   │   └── MensagemCCO.cs
│   ├── Enums/
│   │   ├── StatusProcesso.cs
│   │   ├── TipoMensagem.cs
│   │   └── StatusEnvioMensagem.cs
│   ├── Interface/
│   │   ├── IProcessRepository.cs
│   │   ├── IIncidentRepository.cs
│   │   ├── IMessagingService.cs
│   │   ├── IEmailService.cs
│   │   └── IKcorRepository.cs
│   └── ChatBot.VIAAPPIA.Core.csproj
│
├── ChatBot.VIAAPPIA.Infrastructure/          (Database, External Services)
│   ├── Repository/
│   │   ├── ProcessRepository.cs
│   │   ├── IncidentRepository.cs
│   │   ├── DocumentRepository.cs
│   │   ├── ChatMessageRepository.cs
│   │   └── KcorRepository.cs
│   ├── ExternalService/
│   │   ├── SerbetMessagingService.cs
│   │   ├── EmailService.cs
│   │   ├── SatisfactionLinkService.cs
│   │   └── DTOs/
│   │       └── CCOReplyRequest.cs
│   └── ChatBot.VIAAPPIA.Infrastructure.csproj
│
├── Chatbot.VIAAPPIA.Application/             (Business Logic)
│   ├── Service/
│   │   ├── ProcessService.cs                 (RF-001, RF-002, RF-003)
│   │   ├── IncidentService.cs                (RF-005)
│   │   ├── ChatService.cs                    (RF-006)
│   │   ├── SatisfactionService.cs            (RF-004, RF-007)
│   │   └── ProcessarMensagensCCOService.cs
│   ├── DTOs/
│   │   ├── Requests/
│   │   ├── Responses/
│   │   └── Mappers/
│   └── Chatbot.VIAAPPIA.Application.csproj
│
├── Kria.API.ChatBot/                         (WebAPI REST)
│   ├── Controllers/
│   │   ├── ProcessesController.cs            (RF-001, RF-002, RF-003)
│   │   ├── IncidentsController.cs            (RF-005, RF-006)
│   │   ├── SatisfactionController.cs         (RF-004, RF-007)
│   │   └── HealthController.cs
│   ├── Middleware/
│   │   ├── JwtAuthMiddleware.cs
│   │   └── ErrorHandlingMiddleware.cs
│   ├── Configuration/
│   │   ├── JwtSettings.cs
│   │   └── ServiceConfiguration.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Program.cs
│   └── Kria.API.ChatBot.csproj
│
├── Kria.Srv.ChatBot/                         (Background Worker)
│   ├── Service/
│   │   └── ProcessarMensagensCCOService.cs
│   ├── Worker.cs
│   ├── Program.cs
│   └── Kria.Srv.ChatBot.csproj
│
├── Kria.API.ChatBot.Tests/                   (Unit Tests)
│   ├── UnitTests/
│   │   ├── ProcessServiceTests.cs
│   │   └── IncidentServiceTests.cs
│   └── Kria.API.ChatBot.Tests.csproj
│
└── Kria.Srv.ChatBot.sln

```

## Passo a Passo de Implementação

### Phase 1: Core Layer (HOJE)
- [ ] Criar ChatBot.VIAAPPIA.Core.csproj
- [ ] Criar Entities
- [ ] Criar Enums
- [ ] Criar Interfaces

### Phase 2: Infrastructure (PRÓXIMO)
- [ ] Criar ChatBot.VIAAPPIA.Infrastructure.csproj
- [ ] Adicionar NuGet: Dapper, Oracle.ManagedDataAccess.Core
- [ ] Criar Repositories
- [ ] Criar ExternalServices

### Phase 3: Application (DEPOIS)
- [ ] Criar Chatbot.VIAAPPIA.Application.csproj
- [ ] Criar Services (Business Logic)
- [ ] Criar DTOs

### Phase 4: WebAPI (DEPOIS)
- [ ] Criar Kria.API.ChatBot.csproj
- [ ] Adicionar NuGet: Swashbuckle, JWT
- [ ] Criar Controllers
- [ ] Criar Middleware

### Phase 5: Tests (FINAL)
- [ ] Criar Kria.API.ChatBot.Tests.csproj
- [ ] Unit Tests

---

## Comandos para Adicionar Projetos à Solution

```bash
cd C:\Users\Renan Venturini\Desktop\AAAMinhaAPI\Nova

# Criar solução
dotnet new sln -n Kria.Srv.ChatBot

# Adicionar Core
dotnet sln add ChatBot.VIAAPPIA.Core/ChatBot.VIAAPPIA.Core.csproj

# Adicionar Infrastructure
dotnet sln add ChatBot.VIAAPPIA.Infrastructure/ChatBot.VIAAPPIA.Infrastructure.csproj
dotnet add ChatBot.VIAAPPIA.Infrastructure/ChatBot.VIAAPPIA.Infrastructure.csproj reference ChatBot.VIAAPPIA.Core/ChatBot.VIAAPPIA.Core.csproj

# Adicionar Application
dotnet sln add Chatbot.VIAAPPIA.Application/Chatbot.VIAAPPIA.Application.csproj
dotnet add Chatbot.VIAAPPIA.Application/Chatbot.VIAAPPIA.Application.csproj reference ChatBot.VIAAPPIA.Core/ChatBot.VIAAPPIA.Core.csproj
dotnet add Chatbot.VIAAPPIA.Application/Chatbot.VIAAPPIA.Application.csproj reference ChatBot.VIAAPPIA.Infrastructure/ChatBot.VIAAPPIA.Infrastructure.csproj

# Adicionar API
dotnet sln add Kria.API.ChatBot/Kria.API.ChatBot.csproj
dotnet add Kria.API.ChatBot/Kria.API.ChatBot.csproj reference ChatBot.VIAAPPIA.Core/ChatBot.VIAAPPIA.Core.csproj
dotnet add Kria.API.ChatBot/Kria.API.ChatBot.csproj reference ChatBot.VIAAPPIA.Infrastructure/ChatBot.VIAAPPIA.Infrastructure.csproj
dotnet add Kria.API.ChatBot/Kria.API.ChatBot.csproj reference Chatbot.VIAAPPIA.Application/Chatbot.VIAAPPIA.Application.csproj

# Adicionar Worker
dotnet sln add Kria.Srv.ChatBot/Kria.Srv.ChatBot.csproj
dotnet add Kria.Srv.ChatBot/Kria.Srv.ChatBot.csproj reference ChatBot.VIAAPPIA.Infrastructure/ChatBot.VIAAPPIA.Infrastructure.csproj
dotnet add Kria.Srv.ChatBot/Kria.Srv.ChatBot.csproj reference Chatbot.VIAAPPIA.Application/Chatbot.VIAAPPIA.Application.csproj

# Adicionar Testes
dotnet sln add Kria.API.ChatBot.Tests/Kria.API.ChatBot.Tests.csproj
dotnet add Kria.API.ChatBot.Tests/Kria.API.ChatBot.Tests.csproj reference Kria.API.ChatBot/Kria.API.ChatBot.csproj
```

---

## Requisitos Funcionais Mapeados

| RF | Descrição | Componente | Status |
|----|-----------|-----------|--------|
| RF-001 | CTA: Abertura de Processo | ProcessesController + ProcessService | ⏳ |
| RF-002 | CTA: Consulta de Status | ProcessesController + ProcessService | ⏳ |
| RF-003 | CTA: Envio de Documentos | ProcessesController + DocumentRepository | ⏳ |
| RF-004 | CTA: Pesquisa de Satisfação | SatisfactionController + SatisfactionService | ⏳ |
| RF-005 | CCO: Abertura de Ocorrência | IncidentsController + IncidentService | ⏳ |
| RF-006 | CCO: Chat | IncidentsController + ChatService | ⏳ |
| RF-007 | CCO: Pesquisa de Satisfação | SatisfactionController + SatisfactionService | ⏳ |
