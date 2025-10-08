# 🧩 Pagamento Microservice

**Pagamento-Microservice** é uma **Minimal API em .NET 8**, responsável por gerenciar o processo de pagamento de jogos na plataforma **FIAP Cloud Games**.  
A aplicação está **hospedada na Azure** dentro de um **Container App**, protegida por um **Azure API Management (APIM)** e integrada a um **Azure SQL Server** para persistência dos dados. 
Ele utiliza o padrão de event sourcing para garantir o registro e a rastreabilidade de todos os eventos relacionados a pagamentos, como a criação de pedidos, a autorização de pagamentos e 
o acompanhamento do estado de cada transação.

---

## ☁️ Infraestrutura

| Componente | Tecnologia | Descrição |
|-------------|-------------|-----------|
| **Linguagem** | .NET 8 (Minimal API) | Back-end principal |
| **Hospedagem** | Azure Container App | Deploy da aplicação |
| **Banco de Dados** | Azure SQL Server | Armazena dados de eventos de pagamento |
| **Segurança** | Azure API Management | Protege e gerencia o acesso à API |

---

## 🌐 Endpoint Base

https://fiapcloudgameslower.azure-api.net/pagamento/

Todas as rotas abaixo devem ser prefixadas por essa URL base e incluir, se necessário, os cabeçalhos de autenticação e chave do APIM.

---

## 🔑 Autenticação

Os endpoints protegidos requerem um **JWT Bearer Token** e a **subscription key** do APIM:

Authorization: Bearer <seu_token_jwt>
Ocp-Apim-Subscription-Key: <sua_chave_apim>

---

## 📚 Endpoints Disponíveis

###
Gestão de Pagamentos
---

1. Realizar Pedido

POST /
Inicia o processo de compra de um jogo. Este endpoint cria um pedido de pagamento com as informações fornecidas.

POST https://fiapcloudgameslower.azure-api.net/pagamento/compra
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>
Content-Type: application/json

{
  "jogoId": "11111111-1111-1111-1111-111111111111",
  "preco": 0
}

2. Concluir Pedido

POST /autorizar/Id
Autoriza um pedido de pagamento já iniciado, com a aprovação do pagamento. Este endpoint também envia o jogo adquirido ao usuário após a autorização do pagamento.

POST https://fiapcloudgameslower.azure-api.net/pagamento/autorizar/{pagamentoId}?authorizedBy={authorizedBy}
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>
Content-Type: application/json


3. Consultar Estado do Pagamento

GET /id
Retorna o estado atual de um pagamento, identificando se está em andamento, autorizado ou falhado.

GET https://fiapcloudgameslower.azure-api.net/pagamento/{pagamentoId}
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>


4. Consultar Histórico de Pagamento
GET /
Retorna o histórico de eventos relacionados a um pagamento específico, incluindo informações sobre tentativas de pagamento, autorizações e falhas.

GET https://fiapcloudgameslower.azure-api.net/pagamento/{pagamentoId}/history
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>