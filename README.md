# 💱 Câmbio · Conversor de Moedas

Conversor de moedas em tempo real com **front-end em React** e **API em ASP.NET (.NET 10)**. As cotações vêm da **[AwesomeAPI](https://docs.awesomeapi.com.br/api-de-moedas)** (gratuita e sem chave de API), e o back-end guarda o histórico de cotações em **SQLite** com **Entity Framework Core**.

> 🚧 **Em desenvolvimento:** o front-end está pronto e hoje ainda consulta a AwesomeAPI diretamente. O back-end já tem o modelo de dados e o banco configurados; os endpoints da API serão implementados a seguir, e então o front passará a consumir a API própria.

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

Fluxo planejado: o front chama a API própria; a API busca as cotações na AwesomeAPI, grava cada consulta no SQLite e devolve os dados ao front, além de servir o histórico a partir do banco.

## ✨ Funcionalidades (front-end)

- **Conversão entre 12 moedas**: Real, Dólar, Euro, Libra, Iene, Dólar Canadense, Dólar Australiano, Franco Suíço, Yuan, Peso Argentino, Bitcoin e Ethereum.
- **Qualquer par de moedas**: a AwesomeAPI cobre os pares `XXX-BRL`, então o app usa o Real como ponte (`USD → BRL → EUR`) para calcular taxas cruzadas.
- **Cotações ao vivo** em uma única requisição, com atualização automática a cada 60 segundos e botão "Atualizar".
- **Gráfico dos últimos 15 dias** em SVG puro, com cursor interativo, mínima e máxima.
- **Painel "Mercado hoje"** com a cotação e a variação diária de cada moeda em BRL.
- **Tratamento de erros**, incluindo o limite de requisições (`429`), e formatação brasileira com `Intl.NumberFormat`.
- **Responsivo** e acessível: `aria-live`, navegação por teclado e respeito a `prefers-reduced-motion`.

## 🗄️ Banco de dados (backend)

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
│   ├── Data/
│   │   ├── Configurations/
│   │   │   └── CotacaoConfiguration.cs   # mapeamento da tabela Cotacao
│   │   └── AppDbContext.cs               # DbContext do EF Core
│   ├── Models/
│   │   └── Cotacao.cs                    # entidade
│   ├── Properties/launchSettings.json
│   ├── appsettings.json
│   ├── ConversorDeMoedas.Api.csproj
│   └── Program.cs
├── frontend/                         # React + Vite
│   ├── docs/                             # prints do app
│   ├── public/
│   └── src/
│       ├── components/                   # CurrencySelect, MarketList, Sparkline
│       ├── data/currencies.js            # moedas suportadas
│       ├── hooks/                        # useRates, useHistory
│       ├── services/api.js               # instância do Axios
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
dotnet ef migrations add Inicial   # só na primeira vez, se ainda não houver migrations
dotnet ef database update          # cria/atualiza o banco SQLite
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

Outros scripts: `npm run build`, `npm run preview` e `npm run lint` (oxlint).

## 🔌 AwesomeAPI

```text
GET https://economia.awesomeapi.com.br/json/last/USD-BRL,EUR-BRL,BTC-BRL   # última cotação de várias moedas
GET https://economia.awesomeapi.com.br/json/daily/USD-BRL/15               # fechamento dos últimos 15 dias
```

A taxa entre duas moedas quaisquer usa o Real como ponte:

```js
// 1 EUR em USD = (EUR em BRL) / (USD em BRL)
const crossRate = (from, to) => toBRL(from) / toBRL(to)
```

## 📄 Aviso

As cotações são fornecidas pela AwesomeAPI e têm caráter apenas informativo.
