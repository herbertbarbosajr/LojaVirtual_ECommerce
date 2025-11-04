# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["LojaVirtual_ECommerce.API/LojaVirtual_ECommerce.API.csproj", "LojaVirtual_ECommerce.API/"]
COPY ["LojaVirtual_ECommerce.Domain/LojaVirtual_ECommerce.Domain.csproj", "LojaVirtual_ECommerce.Domain/"]
COPY ["LojaVirtual_ECommerce.Infrastructure/LojaVirtual_ECommerce.Infrastructure.csproj", "LojaVirtual_ECommerce.Infrastructure/"]
RUN dotnet restore "LojaVirtual_ECommerce.API/LojaVirtual_ECommerce.API.csproj"
COPY . .
WORKDIR "/src/LojaVirtual_ECommerce.API"
RUN dotnet build "LojaVirtual_ECommerce.API.csproj" -c Release -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
RUN dotnet publish "LojaVirtual_ECommerce.API.csproj" -c Release -o /app/publish

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "LojaVirtual_ECommerce.API.dll"]
