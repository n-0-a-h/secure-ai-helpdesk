# Secure AI Helpdesk

An internal IT helpdesk where employees log tickets and an AI service automatically classifies **category** and **urgency** and **suggests a fix**. Built as a secure, cloud-deployed system using only free tools.

[![CI](https://github.com/n-0-a-h/secure-ai-helpdesk/actions/workflows/ci.yml/badge.svg)](https://github.com/n-0-a-h/secure-ai-helpdesk/actions)

> **Status:** 🚧 In active development (16-week build). The checklist below shows what is done.

**Live demo:** _coming in Phase 4 (https://YOUR-NAME.duckdns.org)_  
**Demo video:** _coming in Phase 7_  
**Demo login:** _added when the live site is up_

---

![Swagger UI showing the tickets API](docs/images/swagger-week1.png)

## Table of Contents
1. [Features](#features)
2. [Architecture](#architecture)
3. [Tech Stack](#tech-stack)
4. [Project Structure](#project-structure)
5. [Getting Started](#getting-started)
6. [API Endpoints](#api-endpoints)
7. [Security](#security)
8. [AI Service](#ai-service)
9. [CI/CD and Deployment](#cicd-and-deployment)
10. [Testing](#testing)
11. [Build Progress](#build-progress)
12. [Known Limitations](#known-limitations)
13. [License](#license)

---

## Features

Tick these off as I build them (change `[ ]` to `[x]`).

- [x] Create, read and delete tickets (REST API + Swagger UI)
- [ ] Update tickets (PUT) and input validation
- [ ] Input validation and clean error responses (ProblemDetails)
- [ ] User registration and login with **JWT**
- [ ] Password hashing with **BCrypt**
- [ ] **Role-based access control** (Admin / User)
- [ ] **Audit logging** (who did what, when, from which IP)
- [ ] **Rate limiting** and account lockout
- [ ] Security headers and **OWASP Top 10** hardening
- [ ] **PostgreSQL** with Entity Framework Core
- [ ] Docker + Docker Compose
- [ ] **CI/CD** with GitHub Actions (build, test, scan, deploy)
- [ ] Deployment on **Oracle Cloud Always Free** VM
- [ ] **Kubernetes (k3s)** with Secrets and rolling updates
- [ ] **HTTPS** with Let's Encrypt
- [ ] Python **AI microservice** that classifies tickets and suggests fixes
- [ ] Ticket attachments (S3 API via LocalStack/MinIO, local only)

## Architecture

```
User ──HTTPS──► Traefik Ingress (k3s) ──► ASP.NET Core API
                                              │  JWT · RBAC · rate limit · audit log
                                              ├──► PostgreSQL (EF Core)
                                              └──► Python FastAPI AI service (internal only)
                                                      category · urgency · suggested fix

GitHub Actions: build → test → security scan → push image (GHCR) → deploy to k3s on Oracle VM
```

_A proper diagram (draw.io) will replace this in Phase 7: `docs/architecture.png`._

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET Core (.NET 10 LTS), Entity Framework Core |
| Database | SQLite (early) → PostgreSQL |
| AI service | Python, scikit-learn (TF-IDF + Logistic Regression), FastAPI |
| Containers | Docker, Docker Compose |
| Orchestration | Kubernetes (k3s), Traefik, cert-manager |
| CI/CD | GitHub Actions, GitHub Container Registry |
| Hosting | Oracle Cloud Always Free VM |
| Security | JWT, BCrypt, RBAC, rate limiting, CodeQL, Trivy, OWASP ZAP |
| Testing | xUnit |

## Project Structure

```
secure-ai-helpdesk/
├── SecureAiHelpdesk.Api/      ASP.NET Core API (Controllers, Models, DTOs, Services, Data, Middleware)
├── SecureAiHelpdesk.Tests/    xUnit tests
├── SecureAiHelpdesk.slnx      Solution file
├── global.json                Pins the .NET SDK version
├── ai-service/                Python classifier service (train.py, app.py, kb.json, data/)
├── k8s/                       Kubernetes manifests
├── docs/                      Learning log, diagrams, screenshots
├── .github/workflows/         CI/CD and security pipelines
├── docker-compose.yml         Local stack (added in Phase 3)
├── .env.example               Example environment variables (copy to .env)
└── SECURITY.md                Security policy and OWASP mapping
```

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Git](https://git-scm.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (from Phase 3)

### Run the API locally

```bash
git clone https://github.com/n-0-a-h/secure-ai-helpdesk.git
cd secure-ai-helpdesk
dotnet run --project SecureAiHelpdesk.Api
```

Open the URL printed in the terminal and add `/swagger`. If `dotnet run --project SecureAiHelpdesk.Api` gives an error, navigate to `SecureAiHelpdesk.Api` folder and run `dotnet run` command in the terminal.

### Run everything with Docker _(available from Phase 3)_

```bash
cp .env.example .env      # then edit the values
docker compose up --build
```

## API Endpoints

_Filled in as endpoints are built._

| Method | Route | Status | Description |
|---|---|---|---|
| GET | `/api/tickets` | ✅ Live | List all tickets |
| GET | `/api/tickets/{id}` | ✅ Live | Get one ticket |
| POST | `/api/tickets` | ✅ Live | Create a ticket |
| DELETE | `/api/tickets/{id}` | ✅ Live | Delete a ticket |
| PUT | `/api/tickets/{id}` | ⬜ Week 2 | Update a ticket |
| POST | `/auth/register` | ⬜ Week 3 | Register |
| POST | `/auth/login` | ⬜ Week 3 | Log in, returns JWT |
| GET | `/api/audit-logs` | ⬜ Week 4 | View audit log (Admin) |
| GET | `/health` | ⬜ Week 5 | Health check |

## Security

| OWASP Top 10 (2021) | What this project does | Where |
|---|---|---|
| A01 Broken Access Control | Ownership checks + RBAC, tested | _TBD_ |
| A02 Cryptographic Failures | BCrypt, HTTPS, no secrets in Git | _TBD_ |
| A03 Injection | EF Core parameterised queries, input validation | _TBD_ |
| A04 Insecure Design | Rate limiting, account lockout | _TBD_ |
| A05 Security Misconfiguration | Security headers, no stack traces, locked-down CORS | _TBD_ |
| A06 Vulnerable Components | Dependabot, `dotnet list package --vulnerable`, Trivy | _TBD_ |
| A07 Auth Failures | Short-lived JWT, lockout, audit | _TBD_ |
| A08 Integrity Failures | Protected main branch, CI required | _TBD_ |
| A09 Logging & Monitoring | Audit log | _TBD_ |
| A10 SSRF | Fixed AI service URL + Kubernetes NetworkPolicy | _TBD_ |

See [SECURITY.md](SECURITY.md) for how to report a vulnerability.

## AI Service

_Added in Phase 6. This section will document:_ the dataset, the model (TF-IDF + Logistic Regression), honest accuracy/F1 on held-out data, how suggested fixes are chosen (similarity search over a knowledge base), what happens when the AI service is down (fallback), and its limitations.

## CI/CD and Deployment

_Added in Phases 3–4._ Every push to `main` runs the build and tests, scans the code and image, pushes an image to GHCR and deploys to a k3s cluster on an Oracle Cloud Always Free VM with a rolling update.

## Testing

```bash
dotnet test
```

## Build Progress

| Phase | Weeks | Focus | Status |
|---|---|---|---|
| 1 | 1–2 | C# foundations + API skeleton | 🟡 In progress (Week 1 done) |
| 2 | 3–4 | Database, auth, roles, audit | ⬜ |
| 3 | 5–6 | Docker, Oracle deployment, CI/CD | ⬜ |
| 4 | 7–8 | k3s, Secrets, HTTPS | ⬜ |
| 5 | 9 | Security hardening | ⬜ |
| 6 | 10–11 | Python AI microservice | ⬜ |
| 7 | 12–16 | Polish, CV, applications | ⬜ |

## Known Limitations

- Trained on a small, hand-built dataset: accuracy will not match a production system.
- Runs on free-tier infrastructure with no uptime guarantee.
- Attachments use a local S3 emulator and are not available on the live site.

## License

[MIT](LICENSE)

## Author

Built by **Hlompho Nyathi** as a 16-week learning project. [LinkedIn](https://linkedin.com/in/hlompho-nyathi-44a9b4309  ) · [GitHub](https://github.com/n-0-a-h)
