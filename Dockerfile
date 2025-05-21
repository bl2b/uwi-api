#.NET 6 DOCKERFILE

FROM mcr.microsoft.com/dotnet/sdk:6.0-alpine AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY *.sln .
COPY src/_shared/PersequiOS.SharedResource/*.csproj ./src/_shared/PersequiOS.SharedResource/
COPY src/services/contact-ui/Contact.UI.Application/*.csproj ./src/services/contact-ui/Contact.UI.Application/
COPY src/services/contact-ui/Contact.UI.Domain/*.csproj ./src/services/contact-ui/Contact.UI.Domain/
COPY src/services/contact-ui/Contact.UI.Infrastructure/*.csproj ./src/services/contact-ui/Contact.UI.Infrastructure/
COPY src/services/contact-ui/Contact.UI.Web.API/*.csproj ./src/services/contact-ui/Contact.UI.Web.API/

RUN dotnet restore

#Copy everything else and build
COPY . ./
RUN dotnet publish -c Release -o build --no-restore

# # ARG MIGRATION_CONNECTION
# # RUN dotnet ef database update --connection $MIGRATION_CONNECTION

FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build-env app/build .
ENV ASPNETCORE_URLS=http://*:8080
EXPOSE 8080
ENTRYPOINT [ "dotnet", "Contact.UI.Web.API.dll" ]