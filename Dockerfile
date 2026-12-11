FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore Frontend/Frontend.csproj
RUN dotnet publish Frontend/Frontend.csproj -c Release -o /app

FROM nginx:latest
COPY --from=build /app/wwwroot /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80