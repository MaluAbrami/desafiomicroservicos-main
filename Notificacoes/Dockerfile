# Etapa 1: Build do Projeto
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build

# Definir o diretório de trabalho
WORKDIR /app

# Copiar o arquivo de solução
COPY Notificacoes.sln ./

# Copiar os arquivos dos projetos
COPY NT.Worker/NT.Worker.csproj ./NT.Worker/
COPY NT.Service/NT.Service.csproj ./NT.Service/
COPY NT.Repository/NT.Repository.csproj ./NT.Repository/
COPY NT.Domain/NT.Domain.csproj ./NT.Domain/

# Restaurar as dependências
RUN dotnet restore

# Copiar o restante dos arquivos do código
COPY . ./

# Publicar o projeto API
WORKDIR /app/NT.Worker
RUN dotnet publish -c Release -o /app/publish

# Etapa 2: Imagem de Produção
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base

# Definir o diretório de trabalho
WORKDIR /app

# Copiar os arquivos publicados da fase de build
COPY --from=build /app/publish .

# Definir o comando para rodar a aplicação
ENTRYPOINT ["dotnet", "NT.Worker.dll"]