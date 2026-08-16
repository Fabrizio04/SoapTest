# 1. Stage di Build e Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia i file del progetto e ripristina le dipendenze
COPY ./SoapTest/*.csproj ./
RUN dotnet restore

# Copia tutto il resto del codice e compila
COPY ./SoapTest .
RUN dotnet publish -c Release -o /app/out -p:UseAppHost=false

# 2. Stage di Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Esponi le porte per HTTP e HTTPS
EXPOSE 8080
EXPOSE 443

# Copia i binari dalla fase di build
COPY --from=build /app/out .

# Usa il wildcard anche qui per far partire la DLL qualunque sia il nome
ENTRYPOINT ["dotnet", "SoapTest.dll"]