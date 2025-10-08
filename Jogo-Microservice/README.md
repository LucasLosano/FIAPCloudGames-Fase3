# 🧩 Jogo Microservice

**Jogo-Microservice** é uma **Minimal API em .NET 8**, responsável pela gestão de jogos do ecossistema **FIAP Cloud Games**.  
A aplicação está **hospedada na Azure** dentro de um **Container App**, protegida por um **Azure API Management (APIM)** e integrada a um **Azure SQL Server** para persistência dos dados.

---

## ☁️ Infraestrutura

| Componente | Tecnologia | Descrição |
|-------------|-------------|-----------|
| **Linguagem** | .NET 8 (Minimal API) | Back-end principal |
| **Hospedagem** | Azure Container App | Deploy da aplicação |
| **Banco de Dados** | Azure SQL Server | Armazena dados de usuários |
| **ElasticSearch** | ElasticSearch Service | Indexação de jogos e busca recomendada |
| **Segurança** | Azure API Management | Protege e gerencia o acesso à API |
| **Notificações** | Azure Function | Envia e-mails de notificação ao usuário sobre compras |

---

## 🌐 Endpoint Base

https://fiapcloudgameslower.azure-api.net/jogo/

E, para as rotas de usuário, a URL base é:
https://fiapcloudgameslower.azure-api.net/jogo/userjogos/


Todas as rotas abaixo devem ser prefixadas por essa URL base e incluir, se necessário, os cabeçalhos de autenticação e chave do APIM.

---

## 🔑 Autenticação

Os endpoints protegidos requerem um **JWT Bearer Token** e a **subscription key** do APIM:

Authorization: Bearer <seu_token_jwt>
Ocp-Apim-Subscription-Key: <sua_chave_apim>

---

## 📚 Endpoints Disponíveis

###
 🎮 Gestão de Jogos
---

1. Criar Jogo

POST /
Cria um novo jogo no sistema. A rota é acessível apenas por administradores.

POST https://fiapcloudgameslower.azure-api.net/jogo/
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <token_de_administrador>
Content-Type: application/json

{
  "nome": "Persona 4 Reload",
  "empresa": "Atlus",
  "preco": 75.0,
  "classificacao": 1,
  "genero": 1
}


2. Atualizar Jogo

PUT /id
Atualiza as informações de um jogo existente. A rota é acessível apenas por administradores.

PUT https://fiapcloudgameslower.azure-api.net/jogo/{id}
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <token_de_administrador>
Content-Type: application/json

{
  "nome": "Persona 4 Reload",
  "empresa": "Atlus",
  "preco": 75.0,
  "classificacao": 1,
  "genero": 1
}


3. Excluir Jogo

DELETE /id
Remove um jogo do sistema. A rota é acessível apenas por administradores.

DELETE https://fiapcloudgameslower.azure-api.net/jogo/{id}
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <token_de_administrador>


4. Listar Todos os Jogos
GET /
Retorna todos os jogos cadastrados no sistema.

GET https://fiapcloudgameslower.azure-api.net/jogo/
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>


###
 🎮 Gestão de Jogos do Usuário
---

1. Ver Jogos Adquiridos

GET /
Retorna todos os jogos adquiridos por um usuário.

GET https://fiapcloudgameslower.azure-api.net/jogo/userjogos/
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>


2. Jogos Recomendados

GET /recomendados
Retorna uma lista de jogos recomendados com base nos jogos adquiridos pelo usuário.

GET https://fiapcloudgameslower.azure-api.net/jogo/userjogos/recomendados
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>

3. Jogos Mais Vendidos

GET /top
Retorna os jogos mais vendidos no sistema.

GET https://fiapcloudgameslower.azure-api.net/jogo/userjogos/top
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>


4. Comprar Jogo

POST /compraJogo
Inicia o processo de compra de um jogo para o usuário. Se comunica com Pagamento-Microservice abrindo começando o processo de pagamento.

POST https://fiapcloudgameslower.azure-api.net/jogo/userjogos/compraJogo?jogoId=11111111-1111-1111-1111-111111111111
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>
Content-Type: application/json

5. Finaliza compra

POST /
Adiciona um jogo adquirido ao perfil do usuário e envia uma notificação por e-mail sobre a compra. Esse endpoint é utilizado por Pagamento-Microservice após a autorização do pagamento.

POST https://fiapcloudgameslower.azure-api.net/jogo/userjogos?11111111-1111-1111-1111-111111111111
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Authorization: Bearer <seu_token_jwt>
Content-Type: application/json

---