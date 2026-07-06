# API .NET 9 (GuiasClinicasAPI) — imagen para Render / Cloud Run / cualquier host Docker.

# 1) Compilar y publicar
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restaurar dependencias (capa cacheable)
COPY GuiasClinicasAPI.csproj ./
RUN dotnet restore GuiasClinicasAPI.csproj

# Copiar el resto y publicar en Release
COPY . ./
RUN dotnet publish GuiasClinicasAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

# 2) Imagen de ejecución (más ligera)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_ENVIRONMENT=Production
# El puerto real lo inyecta el host en la variable PORT; Program.cs la lee.
EXPOSE 8080

ENTRYPOINT ["dotnet", "GuiasClinicasAPI.dll"]
