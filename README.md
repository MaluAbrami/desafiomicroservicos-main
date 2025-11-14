# 📌 Desafio Microserviços

Este projeto é um sistema distribuído baseado na arquitetura de **microserviços**, desenvolvido para gerenciar o cadastro de **pets**, **agendamentos** e **envio de notificações por e-mail** para os tutores. Ele utiliza **.NET 5**, **RabbitMQ** para mensageria e **MySQL** como banco de dados, além de contar com a conteinerização via **Docker**.

## 📖 Índice
- [📌 Desafio Microserviços](#-desafio-microserviços)
- [📖 Índice](#-índice)
- [🛠 Contexto do Projeto](#-contexto-do-projeto)
- [🚀 Tecnologias e Dependências](#-tecnologias-e-dependências)
- [📌 Pré-requisitos](#-pré-requisitos)
- [▶️ Como Rodar Localmente](#️-como-rodar-localmente)
- [📂 Estrutura do Projeto](#-estrutura-do-projeto)
- [📡 APIs e Endpoints](#-apis-e-endpoints)

---

## 🛠 Contexto do Projeto

O sistema foi projetado para **automatizar e facilitar o gerenciamento de pets e agendamentos**, garantindo uma comunicação eficiente entre os serviços. Ele se divide em três principais microserviços:  

1. **Serviço de Cadastro de Pets**  
   - Permite o **cadastro de pets** com informações básicas.  
   - Consome uma **API externa** para buscar dados adicionais sobre a raça de gatos e cachorros.  
   - Sempre que um pet é cadastrado, aciona automaticamente o serviço de **agendamento** via RabbitMQ.  

2. **Serviço de Agendamento**  
   - Responsável pelo **gerenciamento de agendamentos**.  
   - Os agendamentos podem ser feitos de **forma manual**, via API(síncrono), ou **automaticamente**, quando um pet é cadastrado, via RabbitMq(assíncrono).  
   - Utiliza **RabbitMQ** para processar os eventos de novos cadastros e enviar para o **Worker de Notificação**.  
   - Possui tipos de serviços já definidos em uma classe **Enum**, são eles:
      - Vacina (número 0) 
      - Banho (número 1) 
      - Tosa (número 2) 
      - ConsultaVeterinaria (número 3) 
      - Medicacao (número 4) 

3. **Worker de Notificação**  
   - Serviço assíncrono que monitora os **novos agendamentos**.  
   - Envia um **e-mail para o tutor do pet** sempre que um agendamento é criado.

O uso de **RabbitMQ** garante a comunicação eficiente entre os serviços, permitindo escalabilidade e desacoplamento entre as funcionalidades.

## 🚀 Tecnologias e Dependências

O projeto foi desenvolvido utilizando as seguintes tecnologias:

- **Linguagem:** .NET 5  
- **Mensageria:** RabbitMQ (conteinerizado com Docker)  
- **Banco de Dados:** MySQL  
- **API Externa:** Consome das APIs TheCatApi e TheDogApi para obtenção de informações sobre raças de gatos e cachorros
- **Docker:** Para conteinerização e gerenciamento dos serviços 

## 📌 Pré-requisitos

- **.NET 5 SDK** → Necessário para rodar os microserviços  
  🔗 [Download .NET 5 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/5.0)  

- **Docker** → Utilizado para subir o RabbitMQ e, opcionalmente, o MySQL  
  🔗 [Download Docker](https://www.docker.com/get-started/)  
  🔗 [Instalação no Ubuntu](https://docs.docker.com/engine/install/ubuntu/)

- **MySQL** → Banco de dados do sistema (será executado via Docker)  

- **RabbitMQ** → Sistema de mensageria (será executado via Docker)  

- **Postman ou outra ferramenta para testar APIs** (Opcional) 

### ▶️ Como Rodar Localmente

Após instalar os pré-requisitos, siga os passos abaixo para configurar o ambiente:

1. **Clone este repositório**:

    Você pode clonar o repositório usando SSH ou HTTP:

    - Via **SSH**:
    ```sh
    git clone git@git.gft.com:mzam/desafiomicroservicos.git
    ```

    - Via **HTTP**:
    ```sh
    git clone https://git.gft.com/mzam/desafiomicroservicos.git
    ```

    Após clonar o repositório, acesse seu Ubuntu e dentro dele entre na pasta do projeto:
    ```sh
    cd desafiomicroservicos
    ```
    **Observação**: fique atento ao caminho da pasta do projeto, pois pode ser diferente do que está no exemplo acima

2. **Rode o docker-compose**:

    Depois de entrar dentro da pasta do projeto no Ubuntu, você já pode subir o docker-compose com o comando abaixo:
    - para versão mais recente do docker compose
    ```sh
    docker compose up -d
    ```
    - para versão mais antiga
    ```sh
    docker-compose up -d
    ```

3. **Tudo pronto**:

    Se todos os containers rodaram corretamente, você já deve conseguir acessar as APIs dos serviços em suas respectivas URLs:
    - **Serviço de Pets**: http://localhost:5001/swagger/index.html
    - **Serviço de Agendamento**: http://localhost:5225/swagger/index.html

## 📂 Estrutura do Projeto
### Descrição das camadas e pastas

- **docker-compose.yml**: Configura o Docker Compose para orquestrar a execução de múltiplos containers, como o RabbitMQ, o MySQL e os microserviços.

- **PetService/**: Este microserviço é responsável pelo cadastro de pets, incluindo a lógica de negócios, a API e a interação com o banco de dados.
  - **Controllers/**: Contém os controladores da API que expõem endpoints para interagir com o sistema.
  - **Services/**: Contém os serviços que implementam a lógica de negócios, como o serviço de cadastro de pets.
  - **Repository/**: Interage com o banco de dados, implementando os repositórios.
  - **Models/**: Contém as entidades do domínio, como `Pet` e `Raça`.

- **AgendamentoDeCuidados/**: Este microserviço gerencia os agendamentos para os pets, incluindo tanto agendamentos automáticos (via RabbitMQ) quanto manuais (via API).
  - **AG.Api/**: Contém os controladores para os endpoints que lidam com os agendamentos.
  - **AG.Service/**: Contém a lógica de negócios, como o serviço de criação de agendamentos.
  - **AG.Repository/**: Lida com a persistência dos agendamentos no banco de dados.
  - **AG.Domain/**: Contém as entidades do domínio, como `Agendamento`, também possui as entidades utilizadas para realizar o consumo de informações através de mensageria e API REST como `Pet` e `Raca`.

- **Notificacoes/**: Microserviço assíncrono que envia notificações por e-mail sempre que um agendamento é realizado.
  - **NT.Worker/**: Contém o worker que roda em background, processa as mensagens de agendamentos e envia os e-mails para os tutores.
  - **NT.Service/**: Contém a lógica de negócios para envio de e-mails e outros recursos necessários.
  - **NT.Domain/**: Contém as entidades utilizadas para realizar o consumo de informações através de mensageria como `Agendamento`, `Pet` e `Raca`.

## 📡 APIs e Endpoints
### PetService - Endpoints

O serviço de PetService fornece endpoints para cadastro de pets e integração com uma API externa sobre raças.

Está todo documentado no swagger na URL: http://localhost:5001/swagger/index.html.
Além disso, dentro do projeto também é possível encontrar o seu collection do postman. 

### 🐾 PetController

### 🔹 Criar um novo pet
#### 📌 POST `/api/Pet`
**Descrição:** Cadastra um novo pet.  
**Request Body (JSON):**
```sh
{
  "Nome": "Rex",
  "Especie": "Cachorro",
  "Tutor": "João",
  "EmailTutor": "joao@gmail.com",
  "Raca": "American Bulldog",
  "Idade": 4,
  "Peso": 12.567,
  "Cor": "branco",
  "Descricao": "adora correr"
}
```
**Respostas**:

- ✅ 201 Created – Pet adicionado com sucesso.
- ❌ 400 Bad Request – Erro ao adicionar o pet.


### 🔹Listar todos os pets
#### 📌 GET `/api/Pet/listAll`
**Descrição**: Lista todos os pets cadastrados.

**Respostas**:

- ✅ 200 OK – Retorna a lista de pets cadastrados.
- ✅ 200 OK – Nenhum pet cadastrado.
- ❌ 400 Bad Request – Erro ao listar pets.

### 🔹 Listar pets por espécie
#### 📌 GET ``/api/Pet/porEspecie/{especie}``
**Descrição**: Retorna os pets cadastrados de uma espécie específica.
**Parâmetro de URL**:
especie (string) – Exemplo: "Gato".

**Respostas**:
- ✅ 200 OK – Retorna a lista de pets da espécie informada.
- ✅ 200 OK – Não há pets cadastrados dessa espécie.
- ❌ 400 Bad Request – Erro ao listar pets por espécie.

### 🔹 Listar pets por raça
#### 📌 GET ``/api/Pet/porRaca/{nomeRaca}``
**Descrição**: Retorna os pets cadastrados de uma raça específica.
**Parâmetro de URL**:
nomeRaca (string) – Exemplo: "Poodle".

**Respostas**:
- ✅ 200 OK – Retorna a lista de pets da raça informada.
- ✅ 200 OK – Não há pets cadastrados dessa raça.
- ❌ 400 Bad Request – Erro ao listar pets por raça.

### 🔹 Buscar pet por ID
#### 📌 GET ``/api/Pet/{id}``
**Descrição**: Retorna um pet específico pelo seu ID.
**Parâmetro de URL**:
id (int) – Exemplo: 1.

**Respostas**:
- ✅ 200 OK – Retorna os dados do pet.
- ❌ 404 Not Found – Pet não encontrado.
- ❌ 400 Bad Request – Erro ao buscar pet.

### 🔹 Atualizar pet
#### 📌 PUT ``/api/Pet/{id}``
**Descrição**: Atualiza as informações de um pet existente.
**Parâmetro de URL**:
id (int) – ID do pet a ser atualizado.

**Request Body (JSON):**
```sh
{
  "Nome": "Rex",
  "Especie": "Cachorro",
  "Tutor": "João",
  "EmailTutor": "joao@gmail.com",
  "Raca": "American Bulldog",
  "Idade": 4,
  "Peso": 12.567,
  "Cor": "branco",
  "Descricao": "adora correr"
}
```

**Respostas**:
- ✅ 200 OK – Pet atualizado com sucesso.
- ❌ 404 Not Found – Pet não encontrado.
- ❌ 400 Bad Request – Erro ao atualizar o pet.

### 🔹 Deletar pet
#### 📌 DELETE ``/api/Pet/{id}``
**Descrição**: Remove um pet específico do banco de dados. Esta funcionalidade não permite que um pet seja deletado caso ele esteja associado a algum agendamento armazenado no banco de dados do serviço de agendamentos.
**Parâmetro de URL**:
id (int) – ID do pet a ser deletado.

**Respostas**:
- ✅ 204 No Content – Pet deletado com sucesso.
- ❌ 404 Not Found – Pet não encontrado.
- ❌ 400 Bad Request – Erro ao deletar pet.

### 🐾 RacaController

### 🔹 Adicionar Raças de Gatos
#### 📌 POST `/api/Raca/gatos`
**Descrição**: Adiciona todas as raças de gatos da api externa theCatApi no banco de dados.
**Respostas**:

- ✅ 201 Created – Raças de gatos atualizadas com sucesso no banco de dados.
- ❌ 400 Bad Request – Erro ao tentar atualizar as raças de gatos no seu banco de dados.

### 🔹 Adicionar Raças de Cachorros
#### 📌 POST `/api/Raca/cachorros`
**Descrição**: Adiciona todas as raças de cachorros da api externa theDogApi no banco de dados.
**Respostas**:

- ✅ 201 Created – Raças de cachorros atualizadas com sucesso no banco de dados.
- ❌ 400 Bad Request – Erro ao tentar atualizar as raças de cachorros no seu banco de dados.

### 🔹 Listar Todas as Raças
#### 📌 GET `/api/Raca`
**Descrição**: Lista todas as raças cadastradas no banco de dados.

**Respostas**:

- ✅ 200 OK – Retorna a lista de raças cadastradas no banco de dados.
- ✅ 200 OK – Nenhuma raça cadastrada.
- ❌ 400 Bad Request – Erro ao listar raças.

### 🔹 Buscar Imagem por Raça
#### 📌 GET `/api/Raca/imagem/{nomeRaca}`
**Descrição**: Retorna uma imagem aleatória de uma raça específica através do consumo da api externa theCatApi e theDogApi
**Parâmetro de URL**:
nomeRaca (string) – Exemplo: York Chocolate.

**Respostas**:
- ✅ 200 OK – Retorna uma imagem da raça.
- ❌ 404 Not Found – Raça não encontrada.
- ❌ 400 Bad Request – Erro ao buscar raça.

### 🔹 Buscar Informações Extras por Raça
#### 📌 GET `/api/Raca/informaçõesExtras/{nomeRaca}`
**Descrição**: Retorna informações extras sobre uma raça específica através do consumo da api externa theCatApi e theDogApi
**Parâmetro de URL**:
nomeRaca (string) – Exemplo: York Chocolate.

**Respostas**:
- ✅ 200 OK – Retorna as informações da raça que estão na api externa.
- ❌ 404 Not Found – Raça não encontrada.
- ❌ 400 Bad Request – Erro ao buscar raça.

### AgendamentoDeCuidados - Endpoints

O serviço de AgendamentoDeCuidados permite que agendamentos sejam realizados manualmente ou automaticamente (ao cadastrar um pet).

Está todo documentado no swagger na URL: http://localhost:5225/swagger/index.html
Além disso, dentro do projeto também é possível encontrar o seu collection do postman.

### 🐾 AgendamentoController

### 🔹 Criar um novo agendamento
#### 📌 POST `/api/Agendamento`
**Descrição:** Cadastra um novo agendamento. Para adicionar um agendamento é necessário inserir um tipo de serviço válido, os tipos de serviços disponíveis são: 
- Vacina 
- Banho
- Tosa
- ConsultaVeterinaria
- Medicacao
- **Obs**: é necessário inserir as palavras idênticas as que estão acima no TipoServico

**Request Body (JSON):**
```sh
{
  "PetId": 1,
  "TipoServico": "Banho",
  "DataHora": "2025-03-10T16:30:00.000Z",
  "Observacoes": "não gosta de banho"
}
```
**Respostas**:

- ✅ 201 Created – Agendamento adicionado com sucesso.
- ❌ 400 Bad Request – Erro ao adicionar o agendamento.


### 🔹Listar todos os Agendamentos
#### 📌 GET `/api/Agendamento`
**Descrição**: Lista todos os agendamentos cadastrados no banco de dados.

**Respostas**:

- ✅ 200 OK – Retorna a lista de agendamentos cadastrados.
- ✅ 200 OK – Nenhum agendamento cadastrado.
- ❌ 400 Bad Request – Erro ao listar agendamentos.

### 🔹 Buscar Agendamento por ID
#### 📌 GET ``/api/Agendamento/{id}``
**Descrição**: Retorna um agendamento específico pelo seu ID.

**Parâmetro de URL**:
id (int) – Exemplo: 1.

**Respostas**:
- ✅ 200 OK – Retorna os dados do Agendamento.
- ❌ 404 Not Found – Agendamento não encontrado.
- ❌ 400 Bad Request – Erro ao buscar Agendamento.

### 🔹 Atualizar Agendamento
#### 📌 PUT ``/api/Agendamento/{id}``
**Descrição**: Atualiza as informações de um pet existente. Ele não permite atualizar o PetId e o TipoServico de agendamentos automáticos(que foram criados automaticamente quando um pet foi cadastrado), portanto se esse for o seu caso insira o id do pet e o tipo de serviço que já estavam lá, alterando somente a data, hora e observações. Para os casos restantes é possível atualizar tudo normalmente.

**Parâmetro de URL**:
id (int) – ID do Agendamento a ser atualizado.

**Request Body (JSON):**
```sh
{
  "PetId": 1,
  "TipoServico": "Vacina",
  "DataHora": "2025-03-10T16:30:00.000Z",
  "Observacoes": "não gosta de agulhas"
}
```

**Respostas**:
- ✅ 200 OK – Agendamento atualizado com sucesso.
- ❌ 404 Not Found – Agendamento não encontrado.
- ❌ 400 Bad Request – Erro ao atualizar o agendamento.

### 🔹 Deletar Agendamento
#### 📌 DELETE ``/api/Agendamento/{id}``
**Descrição**: Remove um Agendamento específico do banco de dados.
**Parâmetro de URL**:
id (int) – ID do Agendamento a ser deletado.

**Respostas**:
- ✅ 204 No Content – Agendamento deletado com sucesso.
- ❌ 404 Not Found – Agendamento não encontrado.
- ❌ 400 Bad Request – Erro ao deletar Agendamento.

### 📧 Notificacoes - Funcionalidade

O serviço de Notificacoes não tem um endpoint HTTP, pois é um worker que roda em background. Ele monitora os novos agendamentos e envia um e-mail automaticamente para o tutor do pet quando um agendamento é criado.

**Processo**: Assim que um agendamento é criado no sistema, o RabbitMQ envia a mensagem para o worker, que então processa o evento e envia um e-mail destinado ao tutor do pet.