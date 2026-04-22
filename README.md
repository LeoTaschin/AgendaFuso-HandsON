# 📅 Agenda com Conversor de Fuso Horário

Aplicação console em **C# (.NET 8)** desenvolvida como atividade *Hands On* da Aula 09 — **Data e Tempo em C#** — da disciplina de desenvolvimento da **FIAP**.

---

## 🎯 Objetivo

- Ler entradas de agenda com **descrição**, **data/hora** e **timezone**.
- Exibir compromissos do **dia atual** de acordo com um timezone informado.
- Exibir compromissos de uma **data específica** de acordo com o timezone informado.

---

## ✨ Funcionalidades

| # | Funcionalidade |
|---|----------------|
| 1 | Adicionar compromisso com descrição, data/hora e timezone |
| 2 | Listar compromissos de **hoje** em qualquer timezone |
| 3 | Listar compromissos de uma **data específica** em qualquer timezone |
| 4 | Buscar e listar timezones disponíveis no sistema |

---

## 🧠 Conceitos aplicados (Aula 09)

- `DateTime` / `DateTimeOffset` — armazenamento e conversão de datas
- `TimeSpan` — cálculo de diferenças de tempo
- `DateOnly` — comparação de datas sem componente de hora
- `TimeZoneInfo` — conversão entre fusos horários
- `ConvertTime()` / `GetUtcOffset()` — manipulação de timezone
- `IsAmbiguousTime()` — detecção de ambiguidade (DST)
- **Boas práticas:** dados sempre persistidos em UTC, conversão apenas na exibição

---

## 🚀 Como executar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado

### Passos

```bash
# Clone o repositório
git clone <URL_DO_REPOSITORIO>
cd AgendaFuso

# Execute a aplicação
dotnet run
```

---

## 🗺️ Exemplos de Timezone

| Sistema   | ID do Timezone              |
|-----------|-----------------------------|
| Windows   | `E. South America Standard Time` |
| Linux/Mac | `America/Sao_Paulo`         |
| UTC       | `UTC`                       |
| New York  | `Eastern Standard Time` / `America/New_York` |
| Lisboa    | `GMT Standard Time` / `Europe/Lisbon` |

> **Dica:** Use a opção **4** no menu para buscar timezones pelo nome.

---

## 👥 Membros

- **[Seu Nome]** — RM: XXXXXX
- **[Nome do colega]** — RM: XXXXXX

---

## 📁 Estrutura do projeto

```
AgendaFuso/
├── AgendaFuso.csproj   # Configuração do projeto .NET 8
├── Program.cs          # Código principal (Program, Agenda, Compromisso)
└── README.md           # Este arquivo
```

---

*Desenvolvido para a disciplina de C# — FIAP 2025*
