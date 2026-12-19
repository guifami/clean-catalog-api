# syntax=docker/dockerfile:1

# The build runs on the computer's own processor, also when the final image is for another one.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src src
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/CleanCatalog.Api --configuration Release --output /out/api && \
    dotnet publish src/CleanCatalog.Web --configuration Release --output /out/web

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
USER $APP_UID
EXPOSE 8080
# The image has no curl, so bash asks for the page by itself.
HEALTHCHECK --interval=5s --timeout=3s --start-period=30s --retries=12 \
    CMD ["bash", "-c", "exec 3<>/dev/tcp/localhost/8080 && printf 'GET /health HTTP/1.0\\r\\n\\r\\n' >&3 && grep -q '200 OK' <&3"]

FROM runtime AS api
COPY --from=build /out/api .
ENTRYPOINT ["dotnet", "CleanCatalog.Api.dll"]

FROM runtime AS web
# The keys of the login cookies. In a volume, nobody is logged out when the container is replaced.
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys
COPY --from=build /out/web .
ENTRYPOINT ["dotnet", "CleanCatalog.Web.dll"]
