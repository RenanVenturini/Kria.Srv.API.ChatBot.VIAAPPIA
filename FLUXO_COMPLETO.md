# 🚀 PLANO DE DESENVOLVIMENTO COMPLETO - ChatBot KCOR

## 📋 Resumo Executivo

Este documento descreve o fluxo completo de desenvolvimento para a integração do ChatBot com o KCOR, atendendo 7 requisitos funcionais (RF-001 a RF-007).

---

## 🏗️ ARQUITETURA EM CAMADAS

```
┌─────────────────────────────────────────────────────────────┐
│                    KRIA.API.CHATBOT (WebAPI)                │
│         Controllers, DTOs, Middleware, Endpoints             │
└─────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────┐
│              CHATBOT.VIAAPPIA.APPLICATION (Services)         │
│         ProcessService, IncidentService, ChatService         │
│         SatisfactionService, Business Logic                  │
└─────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────┐
│          CHATBOT.VIAAPPIA.INFRASTRUCTURE (Data Access)       │
│   Repositories, ExternalServices, Database Connection        │
└─────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────┐
│           CHATBOT.VIAAPPIA.CORE (Domain Model)              │
│      Entities, Enums, Interfaces, Business Rules            │
└─────────────────────────────────────────────────────────────┘
                              ↕
┌─────────────────────────────────────────────────────────────┐
│                  Oracle Database (KCOR)                      │
│         TabCTAProcessos, TabCCOOcorrencias, etc              │
└─────────────────────────────────────────────────────────────┘
```

---

## 📊 FLUXO DE DESENVOLVIMENTO FASE-A-FASE

### ✅ FASE 1: CORE LAYER (CONCLUÍDA)

**Status:** ✅ COMPLETO

**O que foi criado:**
- 5 Entities (Processo, Ocorrencia, Documento, MensagemChat, PesquisaSatisfacao)
- 5 Enums (StatusProcesso, StatusOcorrencia, StatusEnvioMensagem, TipoMensagem, StatusPesquisa)
- 7 Interfaces (IProcessRepository, IIncidentRepository, IDocumentRepository, IChatMessageRepository, ISatisfactionRepository, IMessagingService, IEmailService, ISatisfactionLinkService)

**Localização:** `ChatBot.VIAAPPIA.Core/`

---

### 🔄 FASE 2: INFRASTRUCTURE LAYER (EM PROGRESSO)

**Status:** ⏳ 70% COMPLETO

**O que será criado:**

#### Repositories (CONCLUÍDO)
- ✅ ProcessRepository (CRUD de Processos)
- ✅ IncidentRepository (CRUD de Ocorrências)
- ✅ DocumentRepository (Gerenciar Documentos)
- ✅ ChatMessageRepository (Gerenciar Mensagens de Chat)
- ✅ SatisfactionRepository (Gerenciar Pesquisas)

#### External Services (PARCIALMENTE CONCLUÍDO)
- ✅ SerbetMessagingService (Envio de mensagens para ChatBot)
- ✅ EmailService (Envio de e-mails)
- ✅ SatisfactionLinkService (Gerar links encriptados)
- ❌ KcorRepository (Integração com APIs CTA e CCO existentes) - FALTANDO

**Localização:** `ChatBot.VIAAPPIA.Infrastructure/`

---

### 📦 FASE 3: APPLICATION LAYER (A FAZER)

**Status:** ⏳ 0% - A INICIAR

**O que será criado:**

#### DTOs (Data Transfer Objects)

**ProcessesController DTOs:**
```
✓ CreateProcessRequest
  - Nome
  - Telefone
  - Email
  - TipoProcesso
  - Detalhe
  - Descricao

✓ ProcessResponse
  - CodProcesso (Protocolo)
  - Status
  - DataCriacao
  
✓ ProcessStatusResponse
  - CodProcesso
  - Status
  - DataAtualizacao
```

**IncidentsController DTOs:**
```
✓ CreateIncidentRequest
  - IDIntegração
  - Origem
  - TipoAtendimento
  - NomeUsuário
  - TelefoneUsuário
  - Dados do Veículo (Tipo, Marca, Modelo, Placa, Cor, Ano)
  - Latitude/Longitude

✓ IncidentResponse
  - ID de atendimento gerado
  - Status
  - DataAbertura
```

**ChatController DTOs:**
```
✓ SendChatMessageRequest
  - IDAtendimento
  - Mensagem
  
✓ ChatMessageResponse
  - ID
  - Status
```

#### Services (Business Logic)

**ProcessService** (RF-001, RF-002, RF-003)
```
✓ CriarProcessoAsync(CreateProcessRequest)
  ├─ Validar dados
  ├─ Gerar CodProcesso (protocolo)
  ├─ Chamar API CTA para registrar
  ├─ Salvar no banco local
  └─ Retornar CodProcesso

✓ ConsultarStatusAsync(string codProcesso)
  ├─ Buscar processo no banco
  ├─ Chamar API CTA para status
  └─ Retornar status atualizado

✓ EnviarDocumentosAsync(int processoId, IFormFile[] arquivos)
  ├─ Validar tipos de arquivo
  ├─ Salvar arquivo no servidor
  ├─ Registrar no banco
  ├─ Chamar API CTA
  └─ Retornar confirmação
```

**IncidentService** (RF-005)
```
✓ CriarOcorrenciaAsync(CreateIncidentRequest)
  ├─ Validar dados obrigatórios
  ├─ Chamar API CCO para registrar
  ├─ Receber ID de atendimento
  ├─ Salvar no banco local
  └─ Retornar ID de atendimento
```

**ChatService** (RF-006)
```
✓ EnviarMensagemAsync(SendChatMessageRequest)
  ├─ Validar ID do atendimento
  ├─ Chamar SerbetMessagingService
  ├─ Registrar mensagem no banco
  └─ Retornar status de envio

✓ ReceberMensagemAsync(int incidentId, string mensagem)
  ├─ Receber mensagem do usuário
  ├─ Repassar para operador do CCO
  ├─ Registrar no banco
  └─ Notificar operador
```

**SatisfactionService** (RF-004, RF-007)
```
✓ EnviarPesquisaAsync(int processoId, string email)
  ├─ Gerar link encriptado
  ├─ Enviar via e-mail
  ├─ Registrar pesquisa no banco
  └─ Agendar expiração (24h)

✓ MonitorarProcessosConcluidosAsync()
  ├─ Buscar processos finalizados
  ├─ Gerar link de pesquisa
  ├─ Enviar e-mail automaticamente
  └─ Atualizar status

✓ MonitorarOcorrenciasConcluidasAsync()
  ├─ Buscar ocorrências finalizadas
  ├─ Gerar link de pesquisa
  ├─ Enviar via ChatBot
  └─ Atualizar status
```

**Localização:** `Chatbot.VIAAPPIA.Application/`

---

### 🌐 FASE 4: API LAYER (A FAZER)

**Status:** ⏳ 0% - A INICIAR

**Controllers:**

#### ProcessesController (RF-001, RF-002, RF-003)
```
POST /api/v1/processes/open
  Entrada: CreateProcessRequest
  Saída: { codProcesso: "202605-001", status: 201 }
  Função: Abrir novo processo (RF-001)

GET /api/v1/processes/{codProcesso}
  Entrada: codProcesso
  Saída: { codProcesso, status, dataAtualizacao }
  Função: Consultar status do processo (RF-002)

POST /api/v1/processes/{codProcesso}/documents
  Entrada: arquivo(s) + codProcesso
  Saída: { documentoId, status: 201 }
  Função: Enviar documentos (RF-003)
```

#### IncidentsController (RF-005, RF-006)
```
POST /api/v1/incidents/open
  Entrada: CreateIncidentRequest
  Saída: { idAtendimento: "123456", status: 201 }
  Função: Criar ocorrência (RF-005)

POST /api/v1/incidents/{idAtendimento}/chat
  Entrada: SendChatMessageRequest
  Saída: { messageId, status: 201 }
  Função: Enviar mensagem de chat (RF-006)

GET /api/v1/incidents/{idAtendimento}/chat
  Entrada: idAtendimento
  Saída: [ { id, remetente, mensagem, dataEnvio } ]
  Função: Obter histórico de chat
```

#### SatisfactionController (RF-004, RF-007)
```
POST /api/v1/satisfaction/send-email/{processoId}
  Entrada: email
  Saída: { status: 201, pesquisaId }
  Função: Enviar pesquisa por e-mail (RF-004)

POST /api/v1/satisfaction/send-chat/{ocorrenciaId}
  Entrada: phoneNumber
  Saída: { status: 201, pesquisaId }
  Função: Enviar pesquisa por chat (RF-007)

GET /api/v1/satisfaction/{pesquisaId}
  Entrada: pesquisaId
  Saída: { linkPesquisa, status, respondida }
  Função: Obter status da pesquisa
```

#### Middleware & Security
```
✓ JwtAuthMiddleware
  - Validar JWT Bearer Token
  - Extrair claims
  - Validar expiração (24h)

✓ ErrorHandlingMiddleware
  - Capturar exceções
  - Retornar erro estruturado
  - Logging

✓ HTTPS Enforcement
  - TLS 1.2 mínimo
  - Redirect HTTP → HTTPS
```

**Localização:** `Kria.API.ChatBot/`

---

### 🔧 FASE 5: WORKER SERVICE (BACKGROUND JOBS)

**Status:** ⏳ 20% - PRECISA COMPLETAR

**O que será feito:**

```
✓ ProcessarMensagensCCOService (JÁ EXISTE)
  - Poll a cada 2s para mensagens pendentes
  - Enviar via Serbet
  - Atualizar status

✓ MonitorarPesquisasService (NOVO)
  - Poll a cada hora
  - Buscar pesquisas pendentes
  - Enviar e-mails automáticos
  - Marcar como expiradas (24h)

✓ MonitorarProcessosConcluídosService (NOVO)
  - Poll a cada 30min
  - Buscar processos finalizados
  - Gerar e enviar pesquisa

✓ MonitorarOcorrênciasConcluídosService (NOVO)
  - Poll a cada 30min
  - Buscar ocorrências finalizadas
  - Gerar e enviar pesquisa via chat
```

**Localização:** `Kria.Srv.ChatBot/`

---

### 🧪 FASE 6: TESTES UNITÁRIOS (A FAZER)

**Status:** ⏳ 0% - A INICIAR

**Testes a criar:**

```
✓ ProcessServiceTests
  - TestCriarProcessoAsync_ValidData_RetornaProtocolo()
  - TestConsultarStatusAsync_ProcessoExistente_RetornaStatus()
  - TestEnviarDocumentosAsync_ArquivoValido_Salva()

✓ IncidentServiceTests
  - TestCriarOcorrenciaAsync_ValidData_RetornaId()
  - TestCriarOcorrenciaAsync_DadosInvalidos_Falha()

✓ ChatServiceTests
  - TestEnviarMensagemAsync_ValidData_EnviaCom Sucesso()
  - TestReceberMensagemAsync_MensagemValida_Registra()

✓ SatisfactionServiceTests
  - TestEnviarPesquisaAsync_EmailValido_Envia()
  - TestMonitorarProcessosConcluidosAsync_ProcessoFinalizado_EnviaPesquisa()
```

**Localização:** `Kria.API.ChatBot.Tests/`

---

## 🔗 FLUXO DE REQUISITOS (RF-001 A RF-007)

### RF-001: CTA - Abertura de Processo

```
CHATBOT
   ↓
[POST /api/v1/processes/open]
   ↓
ProcessesController.CriarAsync()
   ↓
ProcessService.CriarProcessoAsync()
   ├─ Validar dados
   ├─ Gerar CodProcesso
   ├─ ProcessRepository.CriarAsync()
   └─ Chamar API CTA (Kria.API.COM)
   ↓
CTA API ← ← ← KCOR Database
   ↓
Retornar CodProcesso (Protocolo)
   ↓
CHATBOT recebe protocolo
```

### RF-002: CTA - Consulta de Status do Processo

```
CHATBOT informa CodProcesso
   ↓
[GET /api/v1/processes/{codProcesso}]
   ↓
ProcessesController.ConsultarAsync()
   ↓
ProcessService.ConsultarStatusAsync()
   ├─ ProcessRepository.ObterPorCodigoAsync()
   └─ Chamar API CTA para status atualizado
   ↓
CTA API ← ← ← KCOR Database
   ↓
Retornar Status
   ↓
CHATBOT exibe status
```

### RF-003: CTA - Envio de Documentos

```
CHATBOT envia arquivo + CodProcesso
   ↓
[POST /api/v1/processes/{codProcesso}/documents]
   ↓
ProcessesController.EnviarDocumentosAsync()
   ↓
ProcessService.EnviarDocumentosAsync()
   ├─ Validar tipo de arquivo
   ├─ Salvar no servidor
   ├─ DocumentRepository.CriarAsync()
   └─ Chamar API CTA para vincular
   ↓
CTA API ← ← ← KCOR Database
   ↓
Retornar confirmação
   ↓
CHATBOT confirma upload
```

### RF-004: CTA - Pesquisa de Satisfação

```
MonitorarProcessosConcluídosService (Background Job - A CADA 30MIN)
   ↓
Buscar processos com Status = 3 (Fechado)
   ↓
SatisfactionService.EnviarPesquisaAsync()
   ├─ Gerar link encriptado
   ├─ EmailService.EnviarEmailAsync()
   ├─ SatisfactionRepository.CriarAsync()
   └─ Agendar expiração (24h)
   ↓
E-MAIL com link para usuário
   ↓
Usuário responde pesquisa (em portal externo)
```

### RF-005: CCO - Abertura da Ocorrência

```
CHATBOT
   ↓
[POST /api/v1/incidents/open]
   ↓
IncidentsController.CriarAsync()
   ↓
IncidentService.CriarOcorrenciaAsync()
   ├─ Validar dados
   ├─ IncidentRepository.CriarAsync()
   └─ Chamar API CCO (Kria.API.CTA.COM)
   ↓
CCO API ← ← ← KCOR Database
   ↓
Gerar alerta no CCO
   ↓
Retornar ID_Atendimento
   ↓
CHATBOT recebe ID de atendimento
```

### RF-006: CCO - Comunicação via Chat

```
FLUXO 1: CCO → USUÁRIO

Operador do CCO escreve mensagem no KCOR
   ↓
KCOR notifica API (via webhook/polling)
   ↓
[POST /api/v1/incidents/{idAtendimento}/chat]
   ↓
ChatService.EnviarMensagemAsync()
   ├─ SerbetMessagingService.EnviarMensagemUsuarioAsync()
   ├─ ChatMessageRepository.CriarAsync()
   └─ Atualizar status
   ↓
Serbet API (ChatBot)
   ↓
CHATBOT envia mensagem via WhatsApp
   ↓
USUÁRIO recebe mensagem

---

FLUXO 2: USUÁRIO → CCO

USUÁRIO responde no WhatsApp
   ↓
CHATBOT recebe mensagem
   ↓
[POST /api/v1/incidents/{idAtendimento}/chat/receive]
   ↓
ChatService.ReceberMensagemAsync()
   ├─ ChatMessageRepository.CriarAsync()
   └─ Notificar operador do CCO
   ↓
KCOR exibe mensagem para operador
```

### RF-007: CCO - Pesquisa de Satisfação

```
MonitorarOcorrênciasConcluídosService (Background Job - A CADA 30MIN)
   ↓
Buscar ocorrências com Status = 3 (Fechada)
   ↓
SatisfactionService.EnviarPesquisaOcorrenciaAsync()
   ├─ Gerar link encriptado
   ├─ SerbetMessagingService.EnviarMensagemAsync()
   ├─ SatisfactionRepository.CriarAsync()
   └─ Agendar expiração (24h)
   ↓
Serbet API → ChatBot → WhatsApp
   ↓
USUÁRIO recebe link no WhatsApp
   ↓
USUÁRIO acessa portal e responde
```

---

## 📝 CONFIGURAÇÃO E SEGURANÇA

### JWT Bearer Token (24h)

```json
Token Structure:
{
  "sub": "chatbot-service",
  "iat": 1234567890,
  "exp": 1234654290,  // +24h
  "iss": "kria-api",
  "aud": "kcor-integration"
}
```

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "ConnectionStrings": {
    "KcorDb": "User Id=USRKCOR;Password=***;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.30.224)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=KCORCOLTST)));"
  },
  "SerbetApi": {
    "BaseUrl": "https://api.pedagiobr.com",
    "ApiKey": "***"
  },
  "JwtSettings": {
    "SecretKey": "***",
    "Issuer": "kria-api",
    "Audience": "kcor-integration",
    "ExpiryMinutes": 1440
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "FromEmail": "***",
    "FromPassword": "***"
  },
  "SatisfactionSettings": {
    "BaseUrl": "https://pesquisa.kria.com",
    "EncryptionKey": "***",
    "ExpiracaoHoras": 24
  }
}
```

---

## 🎯 PRÓXIMOS PASSOS

### HOJE (Fase 3 - Application Layer)
- [ ] Criar DTOs (Requests/Responses)
- [ ] Criar ProcessService
- [ ] Criar IncidentService
- [ ] Criar ChatService
- [ ] Criar SatisfactionService

### AMANHÃ (Fase 4 - API Layer)
- [ ] Criar ProcessesController
- [ ] Criar IncidentsController
- [ ] Criar SatisfactionController
- [ ] Implementar Middleware JWT
- [ ] Configurar Swagger/OpenAPI
- [ ] Implementar Error Handling

### DIA SEGUINTE (Fase 5 & 6)
- [ ] Completar Worker Service
- [ ] Criar Unit Tests
- [ ] Testar integração com KCOR
- [ ] Deploy em staging

---

## 📊 RESUMO DE ARQUIVOS

```
Total: ~80 arquivos a criar

Core Layer:         18 arquivos ✅
Infrastructure:      8 arquivos ✅
Application:        20 arquivos ⏳
API Layer:          18 arquivos ⏳
Worker:              6 arquivos ⏳
Tests:               8 arquivos ⏳
Config:              4 arquivos ⏳
```

---

## ✅ CHECKLIST DE CONCLUSÃO

- [x] Projeto estruturado em camadas
- [x] Core Layer criada
- [x] Infrastructure Layer 70% criada
- [ ] Application Layer com DTOs e Services
- [ ] API Layer com Controllers
- [ ] Worker Service completo
- [ ] Testes unitários
- [ ] Integração com KCOR testada
- [ ] Deploy em produção

---

**Status Geral:** 25% completo
**Estimativa:** 5-7 dias de desenvolvimento
