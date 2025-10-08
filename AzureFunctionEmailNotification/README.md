# Azure Function: Envio de E-mails

Esta Azure Function foi criada para enviar e-mails de forma simples, utilizando a API do SendGrid. Ela é ativada por uma solicitação HTTP POST e requer parâmetros específicos no corpo da requisição para funcionar corretamente. A função está protegida por um **API Management (APIM)** e requer uma chave de API, além da **chave de função** do Azure, para ser acessada.

## Requisitos

- .NET 8
- SendGrid API Key
- Conta SendGrid (para enviar e-mails)
- **API Management (APIM)** configurado para proteger a função
- **Chave de API** do APIM
- **Chave de Função** do Azure Functions

## Endpoints

### Método: POST

**URL:**  
`https://fiapcloudgameslower.azure-api.net/notification/SendEmail`

### Cabeçalhos Necessários

1. **Chave de API do APIM**: A função está protegida por um **API Management (APIM)**, então é necessário incluir um cabeçalho `Ocp-Apim-Subscription-Key` com a chave de assinatura da API para autorizar a requisição.

    ```bash
    Ocp-Apim-Subscription-Key: [SUA_CHAVE_APIM]
    ```

2. **Chave de Função**: Além da chave do APIM, também será necessário passar a **chave de função** do Azure para autenticar a função. Isso pode ser incluído no cabeçalho `x-functions-key`:

    ```bash
    x-functions-key: [SUA_CHAVE_DE_FUNCAO]
    ```

### Corpo da Requisição

O corpo da requisição deve ser um JSON com os seguintes campos:

```json
{
  "to": "destinatario@example.com",
  "subject": "Assunto do E-mail",
  "body": "Conteúdo do e-mail"
}
