FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy the entire repo into the build context so project references are available
COPY . ./

# Restore and publish
RUN dotnet restore "FlowLead.API/FlowLead.API.csproj"
RUN dotnet publish "FlowLead.API/FlowLead.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

# Expose a default port (Render will provide PORT env)
EXPOSE 8080

# Start the app binding to the Render-provided $PORT (fallback 8080)
CMD ["bash", "-lc", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet FlowLead.API.dll"]
