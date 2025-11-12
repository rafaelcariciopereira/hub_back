# Instruções para Criar e Aplicar Migrations

## Pré-requisitos
- MySQL instalado e rodando
- .NET 8 SDK instalado
- Criar o banco de dados MySQL manualmente ou permitir que o EF crie

## Passos para criar e aplicar as migrations:

### 1. Navegue até a pasta do projeto API:
```bash
cd backend/HubEmpresas.API
```

### 2. Crie a migration inicial:
```bash
dotnet ef migrations add InitialCreate --project ../HubEmpresas.Infrastructure/HubEmpresas.Infrastructure.csproj --startup-project HubEmpresas.API.csproj
```

### 3. Aplique a migration ao banco de dados:
```bash
dotnet ef database update --project ../HubEmpresas.Infrastructure/HubEmpresas.Infrastructure.csproj --startup-project HubEmpresas.API.csproj
```

## Configuração do MySQL

Antes de executar as migrations, configure a string de conexão no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=hubempresas;Uid=root;Pwd=sua_senha_aqui;"
  }
}
```

Altere `sua_senha_aqui` para a senha do seu usuário MySQL.

## Criar usuário admin inicial (Opcional)

Após aplicar as migrations, você pode criar um usuário admin diretamente no banco:

```sql
INSERT INTO Usuarios (Nome, Email, SenhaHash, Papel, DataCriacao)
VALUES (
    'Administrador',
    'admin@hubempresas.com',
    'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', -- senha: admin123
    'admin',
    NOW()
);
```

Ou use o endpoint `/api/auth/register` para criar usuários via API.

## Comandos úteis:

### Remover a última migration (se necessário):
```bash
dotnet ef migrations remove --project ../HubEmpresas.Infrastructure/HubEmpresas.Infrastructure.csproj --startup-project HubEmpresas.API.csproj
```

### Ver o SQL que será executado:
```bash
dotnet ef migrations script --project ../HubEmpresas.Infrastructure/HubEmpresas.Infrastructure.csproj --startup-project HubEmpresas.API.csproj
```

### Restaurar dependências e compilar:
```bash
dotnet restore
dotnet build
```

### Executar a API:
```bash
dotnet run
```

A API estará disponível em: http://localhost:5000
Swagger UI: http://localhost:5000/swagger
