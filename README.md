# 🛒 SisLoja — Sistema PDV, Estoque e Pagamentos (.NET 6 / C#)

Sistema desktop completo de **Ponto de Venda (PDV)**, gestão de estoque por grade/numeração, controle de clientes, trocas e integração com meios de pagamento desenvolvido em **C# (.NET 6 / Windows Forms)** e **SQL Server**.

---

## ✨ Principais Funcionalidades

- **Ponto de Venda (`fVendas`, `fTerminal`, `FrmPagamento`):**
  - Registro de vendas com múltiplos meios de pagamento (**Dinheiro, Pix, Crédito, Parcelado, Débito e Saldo**), descontos e taxas configuráveis.
  - **Integração nativa com maquininha PinPad PagSeguro (Bluetooth / Porta COM) e TEF** via P/Invoke (`PPPagSeguro.dll` e `libtefseguro.dll`, com suporte a pagamento à vista/parcelado e estorno/cancelamento).
  - **Geração de Pix Copia e Cola / QR Code** com `pix-payload-generator.net` e `QRCoder`.
  - **Leitura de código de barras / QR Code** com `ZXing.Net` e captura via webcam (`AForge.Video.DirectShow`).
  - Impressão de cupons/comprovantes, histórico de vendas (`fConVendas`), cancelamento e fluxo de troca de mercadorias (`popTroca`).
- **Controle de Estoque por Numeração (`fCadProduto`, `fCadEntrada`, `fConEstoque`):**
  - Cadastro de produtos com código de barras, QR Code, referência, cor, preço de venda, estoque mínimo e grade completa de numeração (`Num18` a `Num44`).
  - Registro de entradas de mercadorias e consultas rápidas (`fConsultar`).
- **Clientes e Configurações (`fCadCliente`, `fConCliente`, `fCfg`):**
  - Cadastro e consulta de clientes com exclusão lógica (`EstaAtivo`).
  - Painel de configurações da loja (rodapé do cupom, logo, impressora, porta COM da maquininha, taxas e descontos por forma de pagamento) + conexão SQL Server parametrizada via XML (`XML_DB_INFO`).

---

## 🏗️ Arquitetura e Estrutura

```text
├── Assets/Images/            # Ícones e recursos visuais da interface
├── Scripts/
│   └── SisLojaBD.sql         # Script de criação do banco SisLoja no SQL Server
└── Fontes/SisLoja/
    ├── SisLoja.sln
    └── SisLoja/
        ├── Models/           # Entidades (Cliente, Produto, Entrada, Venda, Config)
        ├── DAL/              # Acesso a dados SQL Server (queries parametrizadas) e XML_DB_INFO
        ├── BLL/              # Regras de negócio
        ├── UI/               # Formulários WinForms com Krypton.Toolkit
        └── Program.cs
```

---

## 🧰 Tecnologias

- **Linguagem & Runtime:** C# / .NET 6 (`net6.0-windows`, Windows Forms)
- **UI & Componentes:** `Krypton.Toolkit`, `CircularProgressBar`, `WinFormAnimation`
- **Pagamentos & Hardware:** P/Invoke (`PPPagSeguro.dll`, `libtefseguro.dll`), `pix-payload-generator.net`, `QRCoder`, `ZXing.Net`, `AForge.Video.DirectShow`
- **Banco de Dados:** SQL Server (`System.Data.SqlClient`)

---

## ⚙️ Como Configurar e Executar

1. Execute [`Scripts/SisLojaBD.sql`](Scripts/SisLojaBD.sql) em uma instância do **SQL Server** para criar o banco `SisLoja`.
2. Abra `Fontes/SisLoja/SisLoja.sln` no Visual Studio 2022+ (target `x86` / `.NET 6`) e configure os parâmetros de conexão SQL Server via tela de configuração/XML (`XML_DB_INFO`).
3. Compile e execute o projeto `SisLoja`.
