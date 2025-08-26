1. Pré-requisitos

.NET 8 SDK

Oracle Database (pode ser Oracle XE ou um container Docker)

Docker Desktop (opcional, se quiser rodar o Oracle via container)

Configuração do appsettings.json no CatalogAPI:

{
  "ConnectionStrings": {
    "OracleCatalog": "User Id=system;Password=oracle;Data Source=localhost:1521/XEPDB1;"
  }
}

2. Passo a passo para rodar localmente

Clone o repositório:

git clone https://github.com/Allanbm100/CP-DOTNET-ALLANBRITO.git
cd microplay


Suba o Oracle (exemplo com Docker):

docker run -d --name oracle -p 1521:1521 -e ORACLE_PWD=oracle gvenzl/oracle-xe


Configure o CatalogAPI (appsettings.json) com a connection string correta.

Rode as migrações (se estiver usando EnsureCreated, não precisa):

dotnet ef database update --project MicroPlay.Infrastructure --startup-project MicroPlay.CatalogAPI


Suba os microsserviços:

dotnet run --project MicroPlay.CatalogAPI
dotnet run --project MicroPlay.PokemonAPI
dotnet run --project MicroPlay.WebApp


Acesse:

Swagger CatalogAPI: https://localhost:5001/swagger

Swagger PokemonAPI: https://localhost:5002/swagger

WebApp (MVC): https://localhost:5003

3. Princípios SOLID aplicados

S (Single Responsibility):
Cada camada/projeto tem responsabilidade única (Domain = entidades, Application = interfaces, Infrastructure = repositórios, APIs = exposição).

O (Open/Closed):
Repositórios implementam interfaces, permitindo extensão sem alterar código existente.

L (Liskov Substitution):
IPokemonRepository pode ser substituído por qualquer implementação (mock, fake, EF Core).

I (Interface Segregation):
Interfaces especializadas (IPokemonRepository) ao invés de genéricas enormes.

D (Dependency Inversion):
Controllers dependem de abstrações (interfaces/serviços), não de implementações diretas.

4. Endpoints principais
📌 CatalogAPI

GET /api/treinador → Lista todos os treinadores com seus Pokémons

POST /api/treinador → Cria um treinador

{ "nome": "Ash Ketchum" }


GET /api/pokemon/treinador/{treinadorId} → Lista Pokémons do treinador

POST /api/pokemon → Cria um Pokémon vinculado ao treinador

DELETE /api/pokemon/{id} → Remove Pokémon

📌 PokemonAPI (consome a PokeAPI pública)

GET /api/pokemon/{nameOrId}
Exemplo:

GET /api/pokemon/pikachu


Resposta:

{
  "name": "pikachu",
  "baseExperience": 112,
  "abilities": [{ "name": "static" }],
  "moves": [{ "name": "thunder-shock" }, { "name": "quick-attack" }]
}

📌 WebApp (MVC)

/Home/Index → Lista treinadores

/Home/AddTreinador → Form para adicionar treinador

/Home/Pokemons/{treinadorId} → Lista Pokémons de um treinador

/Home/AddPokemon/{treinadorId} → Adicionar Pokémon (busca via PokemonAPI e salva no CatalogAPI)

5. System Design
flowchart TD
    subgraph WebApp[WebApp (ASP.NET MVC)]
        Controller --> ApiService
    end

    subgraph CatalogAPI[Catalog API]
        CatalogController --> PokemonRepository
        PokemonRepository --> Oracle[(Oracle DB)]
    end

    subgraph PokemonAPI[Pokemon API]
        PokeApiController --> PokeApiService --> PokeAPI[(PokeAPI pública)]
    end

    WebApp --> CatalogAPI
    WebApp --> PokemonAPI
    CatalogAPI --> Oracle
    PokemonAPI --> PokeAPI