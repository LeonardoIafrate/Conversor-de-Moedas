# 💱 Câmbio · Conversor de Moedas

Conversor de moedas em tempo real com **front-end em React** e **API em ASP.NET (.NET 10)**. As cotações vêm da **[AwesomeAPI](https://docs.awesomeapi.com.br/api-de-moedas)** (gratuita e sem chave de API), e o back-end guarda o histórico de cotações em **SQLite** com **Entity Framework Core**.


![Prévia do conversor no desktop](frontend/docs/preview-desktop.png)

## 🏗️ Arquitetura

```
┌──────────────┐        ┌───────────────────────┐        ┌──────────────┐
│   frontend   │  HTTP  │        backend        │  HTTP  │  AwesomeAPI  │
│ React + Vite │ ─────► │ ASP.NET Core (.NET 10)│ ─────► │  (cotações)  │
└──────────────┘        │  EF Core + SQLite     │        └──────────────┘
                        │  histórico de cotações│
                        └───────────────────────┘
```

O front-end conversa apenas com a API própria. A API busca as cotações na AwesomeAPI, grava cada consulta no SQLite e devolve os dados já normalizados.

### Resiliência a falhas da API externa

Cada consulta segue a ordem **cache → trava do 429 → AwesomeAPI → último resultado bom → banco**:

- **Cache em memória** (`IMemoryCache`): 1 a 5 minutos para cotações e 6 horas para o histórico diário, reduzindo chamadas à AwesomeAPI.
- **Trava do 429**: se a AwesomeAPI limitar as requisições, a API para de chamá-la por 2 minutos em vez de insistir.
- **Último resultado bom**: uma cópia de reserva (6 horas) mantém a tela completa, com variação do dia, mesmo durante falhas.
- **Banco SQLite**: se nada estiver em memória, devolve a última cotação salva de cada moeda.

Com a internet desligada, o app continua mostrando as últimas cotações conhecidas.

## ✨ Funcionalidades

- **Conversão entre 12 moedas**: Real, Dólar, Euro, Libra, Iene, Dólar Canadense, Dólar Australiano, Franco Suíço, Yuan, Peso Argentino, Bitcoin e Ethereum.
- **Qualquer par de moedas**: a AwesomeAPI cobre os pares `XXX-BRL`, então o app usa o Real como ponte (`USD → BRL → EUR`) para calcular taxas cruzadas.
- **Cotações ao vivo** de todas as moedas em uma única requisição à API, com atualização automática a cada 60 segundos e botão "Atualizar".
- **Gráfico dos últimos 15 dias** em SVG puro, com cursor interativo, mínima e máxima.
- **Painel "Mercado hoje"** com a cotação e a variação diária de cada moeda em BRL.
- **Tratamento de erros** com fallback no back-end e formatação brasileira com `Intl.NumberFormat`.
- **Responsivo** e acessível: `aria-live`, navegação por teclado e respeito a `prefers-reduced-motion`.

## 🔌 Endpoints da API

Base: `http://localhost:5154/api`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/cotacoes?moedas=USD,EUR,BTC` | Última cotação de várias moedas em BRL, com variação do dia (até 20 moedas) |
| GET | `/cotacoes/{origem}/{destino}` | Última cotação de um par (ex.: `/cotacoes/USD/BRL`) |
| GET | `/cotacoes/converter?de=USD&para=BRL&valor=100` | Converte um valor entre duas moedas |
| GET | `/cotacoes/{origem}/{destino}/historico?dias=15` | Histórico diário do par (1 a 30 dias) |

Códigos inválidos, valor menor ou igual a zero e períodos fora do limite retornam **400**; par sem cotação retorna **404**. Exemplos prontos em [`backend/ConversorDeMoedas.Api.http`](backend/ConversorDeMoedas.Api.http).

## 🗄️ Banco de dados

Tabela `Cotacao`, mapeada com `IEntityTypeConfiguration`:

| Coluna         | Tipo          | Regras                                   |
|----------------|---------------|------------------------------------------|
| `Id`           | int           | Chave primária                           |
| `MoedaOrigem`  | string        | Obrigatória, até 3 caracteres (ISO 4217) |
| `MoedaDestino` | string        | Obrigatória, até 3 caracteres            |
| `Valor`        | decimal(18,8) | Obrigatório (8 casas para cripto)        |
| `DataConsulta` | DateTime      | Gravada em UTC                           |

Índice em (`MoedaOrigem`, `MoedaDestino`, `DataConsulta`) para consultar o histórico de um par por período.

## 🧰 Tecnologias

| Camada    | Tecnologia |
|-----------|------------|
| Front-end | [React 19](https://react.dev), [Vite](https://vite.dev), [Axios](https://axios-http.com), CSS puro |
| Back-end  | C#, [ASP.NET Core](https://learn.microsoft.com/aspnet/core) (.NET 10), OpenAPI |
| Dados     | [Entity Framework Core](https://learn.microsoft.com/ef/core) 10, SQLite |
| Externo   | [AwesomeAPI](https://docs.awesomeapi.com.br/api-de-moedas) (cotações de câmbio e cripto) |

## 🗂️ Estrutura

```
conversor-moedas/
├── backend/                          # API ASP.NET Core (.NET 10)
│   ├── Clients/AwesomeApiClient.cs       # chamadas HTTP à AwesomeAPI
│   ├── Controllers/CotacaoController.cs  # endpoints e validações
│   ├── Data/
│   │   ├── Configurations/
│   │   │   └── CotacaoConfiguration.cs   # mapeamento da tabela Cotacao
│   │   └── AppDbContext.cs               # DbContext do EF Core
│   ├── Dtos/                             # contratos de entrada e saída
│   ├── Interfaces/                       # IAwesomeApiClient, ICotacaoRepository, ICotacaoService
│   ├── Mappers/CotacaoMapper.cs          # DTO da AwesomeAPI ↔ entidade ↔ resposta
│   ├── Migrations/                       # migrations do EF Core
│   ├── Models/
│   │   └── Cotacao.cs                    # entidade
│   ├── Repository/CotacaoRepository.cs   # acesso ao SQLite
│   ├── Services/CotacaoService.cs        # cache, fallback e regras de negócio
│   ├── Properties/launchSettings.json
│   ├── appsettings.json
│   ├── ConversorDeMoedas.Api.http        # testes dos endpoints
│   ├── ConversorDeMoedas.Api.csproj
│   └── Program.cs
├── frontend/                         # React + Vite
│   ├── .env.development                  # VITE_API_URL da API
│   ├── docs/                             # prints do app
│   ├── public/
│   └── src/
│       ├── components/                   # CurrencySelect, MarketList, Sparkline
│       ├── data/currencies.js            # moedas suportadas
│       ├── hooks/                        # useRates, useHistory
│       ├── services/api.js               # chamadas à API própria (Axios)
│       ├── utils/format.js               # formatação pt-BR
│       └── App.jsx
├── .gitignore
└── README.md
```

## 🚀 Como rodar

### Back-end

Pré-requisitos: [.NET 10 SDK](https://dotnet.microsoft.com/download) e a ferramenta do EF Core (`dotnet tool install --global dotnet-ef`).

```bash
cd backend
dotnet restore
dotnet ef database update          # cria o banco SQLite a partir das migrations
dotnet run                         # http://localhost:5154
```

Em desenvolvimento, o documento OpenAPI fica em `http://localhost:5154/openapi/v1.json`.

### Front-end

Pré-requisito: Node.js 20 ou superior.

```bash
cd frontend
npm install
npm run dev       # http://localhost:5173
```

A URL da API fica em `frontend/.env.development` (`VITE_API_URL=http://localhost:5154/api`). Suba o back-end antes do front.

Outros scripts: `npm run build`, `npm run preview` e `npm run lint` (oxlint).

## 🌐 AwesomeAPI (usada pelo back-end)

```text
GET https://economia.awesomeapi.com.br/json/last/USD-BRL,EUR-BRL,BTC-BRL   # última cotação de várias moedas
GET https://economia.awesomeapi.com.br/json/daily/USD-BRL/15               # fechamento dos últimos 15 dias
```

O `HttpClient` envia um `User-Agent` próprio: sem ele, a AwesomeAPI respondia `429` às chamadas do servidor.

A taxa entre duas moedas quaisquer usa o Real como ponte:

```js
// 1 EUR em USD = (EUR em BRL) / (USD em BRL)
const crossRate = (from, to) => toBRL(from) / toBRL(to)
```

## 📄 Aviso

As cotações são fornecidas pela AwesomeAPI e têm caráter apenas informativo.
