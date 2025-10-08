# 🧩 User Microservice

**User-Microservice** é uma **Minimal API em .NET 8**, responsável pela gestão de usuários do ecossistema **FIAP Cloud Games**.  
A aplicação está **hospedada na Azure** dentro de um **Container App**, protegida por um **Azure API Management (APIM)** e integrada a um **Azure SQL Server** para persistência dos dados.

---

## ☁️ Infraestrutura

| Componente | Tecnologia | Descrição |
|-------------|-------------|-----------|
| **Linguagem** | .NET 8 (Minimal API) | Back-end principal |
| **Hospedagem** | Azure Container App | Deploy da aplicação |
| **Banco de Dados** | Azure SQL Server | Armazena dados de usuários |
| **Segurança** | Azure API Management | Protege e gerencia o acesso à API |
| **Notificações** | Azure Function | Envia e-mails de boas-vindas ao criar uma nova conta |

---

## 🌐 Endpoint Base

https://fiapcloudgameslower.azure-api.net/user/


Todas as rotas abaixo devem ser prefixadas por essa URL base e incluir, se necessário, os cabeçalhos de autenticação e chave do APIM.

---

## 🔑 Autenticação

Os endpoints protegidos requerem um **JWT Bearer Token** e a **subscription key** do APIM:

Authorization: Bearer <seu_token_jwt>
Ocp-Apim-Subscription-Key: <sua_chave_apim>

---

## 📚 Endpoints Disponíveis

1. 👤 Criar Usuário

POST /
Cria um novo usuário no sistema e dispara automaticamente a Azure Function Email Notification, que envia um e-mail de boas-vindas.

POST https://fiapcloudgameslower.azure-api.net/user/
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Content-Type: application/json

{
  "nome": "Lucas Losano",
  "dataDeNascimento": "2000-08-01T03:40:10.735Z",
  "email": "lucas.losano@fiap.com.br",
  "senha": "Senhaforte!1", // Deve ter pelo menos 8 digitos, com números e caracteres especiais 
  "role": 1 // 1 - Administrador, 2 - User
}


2. 🔐 Login

POST /login
Valida as credenciais do usuário e retorna um JWT token de autenticação.

POST https://fiapcloudgameslower.azure-api.net/user/login
Ocp-Apim-Subscription-Key: <sua_chave_apim>
Content-Type: application/json

{
  "email": "lucas.losano@fiap.com.br",
  "senha": "SenhaForte123!"
}

3. ♻️ Reativar Usuário

PATCH /reativar/{id}
Reativa uma conta de usuário previamente desativada.
⚠️ Acesso restrito a usuários com a role "Administrador".

PATCH https://fiapcloudgameslower.azure-api.net/user/reativar/123
Authorization: Bearer <token_de_administrador>
Ocp-Apim-Subscription-Key: <sua_chave_apim>


---