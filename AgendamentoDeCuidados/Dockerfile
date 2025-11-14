# Etapa 1: Build do Projeto
FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build

# Definir o diretório de trabalho
WORKDIR /app

# Copiar o arquivo de solução
COPY AgendamentoDeCuidados.sln ./

# Copiar os arquivos dos projetos
COPY AG.Api/AG.Api.csproj ./AG.Api/
COPY AG.Service/AG.Service.csproj ./AG.Service/
COPY AG.Repository/AG.Repository.csproj ./AG.Repository/
COPY AG.Domain/AG.Domain.csproj ./AG.Domain/

# Restaurar as dependências
RUN dotnet restore

# Copiar o restante dos arquivos do código
COPY . ./

# Publicar o projeto API
WORKDIR /app/AG.Api
RUN dotnet publish -c Release -o /app/publish

# Etapa 2: Imagem de Produção
FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base

# Definir o diretório de trabalho
WORKDIR /app

# Copiar os arquivos publicados da fase de build
COPY --from=build /app/publish .

# Expor a porta que a aplicação irá rodar
EXPOSE 5225

# Definir o comando para rodar a aplicação
ENTRYPOINT ["dotnet", "AG.Api.dll"]