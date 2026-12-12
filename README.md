# Agenda de Contatos — Laboratório Cloud, CI/CD & IaC com .NET e Azure

Projeto prático desenvolvido para consolidar conhecimentos em arquitetura .NET/Blazor, PostgreSQL, Azure (IaaS e PaaS), gestão de segredos, observabilidade, pipelines de CI/CD e Infraestrutura como Código (Terraform).

O domínio da aplicação é propositalmente enxuto — uma plataforma de cadastro e gerenciamento de contatos com autenticação e upload de anexos/fotos — permitindo focar nos desafios reais de deploy, segurança, escala e automação em nuvem.

## Objetivos de Aprendizado

* **Desenvolvimento .NET & Blazor:** Construção de aplicação web em **Blazor Server** com arquitetura desacoplada por interfaces.
* **Persistência de Dados:** Modelagem e acesso a dados com **PostgreSQL** (rodando em container no laboratório), incluindo isolamento de dados por usuário autenticado.
* **Armazenamento em Nuvem:** Integração com **Azure Blob Storage** para upload e leitura segura de fotos/documentos dos contatos (evoluindo para *SAS Tokens* e *Managed Identity*).
* **Gestão de Segredos:** Centralização e rotação de connection strings, chaves e segredos sensíveis utilizando **Azure Key Vault** com controle de acesso via *Managed Identity* / RBAC.
* **Infraestrutura Azure:** Provisionamento de rede virtual (VNet/Subnets), regras de firewall (NSG), Máquina Virtual (VM), Storage Account, Key Vault e Load Balancer.
* **Observabilidade:** Coleta de logs estruturados, métricas de infraestrutura/aplicação e alertas com **Azure Monitor / Application Insights**.
* **CI/CD:** Automação de build, testes, empacotamento e deploy contínuo.
* **Infraestrutura como Código (IaC):** Reprodução completa e versionada do ambiente utilizando **Terraform**.

## Stack Tecnológica

* **Backend & Frontend:** .NET / Blazor Web App (Interactive Server)
* **Banco de Dados:** PostgreSQL (Docker)
* **Cloud Provider:** Microsoft Azure (VM, Blob Storage, Key Vault, Load Balancer, Azure Monitor)
* **CI/CD:** GitHub Actions (ou Azure DevOps)
* **IaC:** Terraform

## Arquitetura Evolutiva

1. **Estágio Inicial (Monólito Modular):** Blazor Server rodando na VM Azure, conectando-se ao PostgreSQL local (container) e ao Azure Blob Storage para arquivos.
2. **Estágio Intermediário (Segurança & Gestão de Segredos):** Adoção do **Azure Key Vault** e *Managed Identity* para eliminar credenciais sensíveis de arquivos de configuração e variáveis expostas.
3. **Estágio Avançado (Resiliência & Escala):** Adição de Load Balancer e monitoramento centralizado, garantindo que estado e arquivos não dependam do disco local da VM.

## Fases de Implementação

### Fase 1: MVP Local (Aplicação & Banco de Dados)

* [ ] Criar solução .NET com Blazor Web App (Server).
* [ ] Configurar autenticação e autorização (login/registro e isolamento de contatos por usuário).
* [ ] Implementar CRUD completo de contatos (nome, e-mail, telefone, observações) com PostgreSQL via Docker Compose.
* [ ] Abstrair serviços de negócio (`IContatoService`) e armazenamento (`IArquivoStorageService`) para facilitar testes e manutenção.
* [ ] Implementar upload local temporário com validação de extensão, tamanho e MIME type.

### Fase 2: Provisionamento Manual na Azure & Storage

* [ ] Criar Resource Group, VNet, Subnet e Network Security Group (NSG) na Azure.
* [ ] Provisionar a VM Linux e configurar ambiente Docker/runtime .NET.
* [ ] Criar a **Azure Storage Account** e configurar container privado para os anexos dos contatos.
* [ ] Substituir o armazenamento local pela integração com Azure Blob Storage (testando SAS URL / Managed Identity).
* [ ] Configurar backup automatizado do banco PostgreSQL para o Blob Storage.

### Fase 3: Segurança & Gestão de Segredos (Azure Key Vault)

* [ ] Provisionar uma instância do **Azure Key Vault** com modelo de permissão baseado em RBAC.
* [ ] Habilitar **Managed Identity** na VM Azure e conceder permissão de leitura (`Key Vault Secrets User`) apenas aos segredos necessários.
* [ ] Migrar connection strings do PostgreSQL, chaves de autenticação e configurações sensíveis do `appsettings` para o Key Vault.
* [ ] Integrar o provider `Azure.Extensions.AspNetCore.Configuration.Secrets` na inicialização da aplicação .NET.

### Fase 4: Observabilidade & Alta Disponibilidade

* [ ] Configurar logs estruturados na aplicação e integração com **Azure Monitor / Application Insights**.
* [ ] Criar métricas e alertas básicos (CPU/memória da VM, falhas HTTP, disponibilidade).
* [ ] Provisionar um **Azure Load Balancer** (e/ou reverse proxy) para testar distribuição de tráfego e comportamento de sessão/SignalR sem dependência de disco local.

### Fase 5: Esteira de CI/CD

* [ ] Criar pipeline de **CI** (build, restore, testes automatizados e análise estática a cada Pull Request / push).
* [ ] Criar pipeline de **CD** para deploy automatizado na VM Azure utilizando variáveis e segredos protegidos (ou integração OIDC com a Azure).
* [ ] Implementar estratégia de rollback e healthcheck pós-deploy.

### Fase 6: Infraestrutura como Código (Terraform)

* [ ] Estruturar projeto Terraform modular (`network`, `compute`, `storage`, `security/keyvault`, `monitoring`).
* [ ] Declarar toda a infraestrutura criada nas fases anteriores em arquivos `.tf` (incluindo políticas de acesso e Managed Identity do Key Vault).
* [ ] Validar o provisionamento do zero em um ambiente isolado (`terraform plan` / `apply` / `destroy`).
* [ ] Configurar remote state do Terraform armazenado em um container seguro no Azure Blob Storage.

## Estrutura Sugerida do Repositório

```
├── src/
│   ├── Contatos.Web/          # Aplicação Blazor Server
│   ├── Contatos.Core/         # Entidades, DTOs, interfaces e regras de domínio
│   └── Contatos.Infra/        # Repositórios PostgreSQL, Azure Blob Storage e Key Vault
├── tests/                     # Testes unitários e de integração
├── infra/
│   └── terraform/             # Módulos e ambientes IaC
├── .github/
│   └── workflows/             # Pipelines de CI/CD
├── docker-compose.yml         # Ambiente local (PostgreSQL / Azurite)
└── README.md
```