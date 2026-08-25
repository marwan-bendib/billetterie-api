# Étape 1 : compiler l'application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o /sortie

# Étape 2 : préparer l'image finale qui fera tourner l'app
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /sortie .
EXPOSE 8080
ENTRYPOINT ["dotnet", "mon-api.dll"]