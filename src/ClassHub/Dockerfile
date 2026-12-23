# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base

# Prepara o diretório persistente das chaves
# de Data Protection do ClassHub.
RUN mkdir -p /var/lib/classhub/dataprotection-keys \
    && chown "$APP_UID" /var/lib/classhub/dataprotection-keys \
    && chmod 700 /var/lib/classhub/dataprotection-keys

USER $APP_UID

WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ClassHub/ClassHub.csproj","src/ClassHub/"]
COPY ["src/ClassHub.Application/ClassHub.Application.csproj","src/ClassHub.Application/"]
COPY ["src/ClassHub.Domain/ClassHub.Domain.csproj","src/ClassHub.Domain/"]
COPY ["src/ClassHub.Infrastructure/ClassHub.Infrastructure.csproj","src/ClassHub.Infrastructure/"]
RUN dotnet restore "./src/ClassHub/ClassHub.csproj"
COPY . .
WORKDIR "/src/src/ClassHub"
RUN dotnet build "./ClassHub.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ClassHub.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClassHub.dll"]