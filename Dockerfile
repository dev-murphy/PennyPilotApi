# Adjust DOTNET_OS_VERSION as desired
ARG DOTNET_OS_VERSION="-alpine"
ARG DOTNET_SDK_VERSION=11.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK_VERSION}${DOTNET_OS_VERSION} AS build
WORKDIR /src

# copy everything
COPY . ./
# restore as distinct layers
RUN dotnet restore
# build and publish a release
RUN dotnet publish -c Release -o /app
# build an EF Core migration bundle, run by Fly's release_command on each deploy.
# Target glibc linux-x64 because the runtime image below is Debian, not Alpine.
RUN dotnet tool install --global dotnet-ef --version 11.0.1
ENV PATH="$PATH:/root/.dotnet/tools"
# Program.cs requires these to build the host; bundling never connects, so
# placeholders are fine. Real values come from Fly secrets when the bundle runs.
RUN ConnectionStrings__DefaultConnection="Host=build-placeholder" \
    Jwt__Key="build-placeholder" \
    dotnet ef migrations bundle --configuration Release --target-runtime linux-x64 --output /app/efbundle

# final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_SDK_VERSION}
ENV ASPNETCORE_URLS http://+:8080
ENV ASPNETCORE_ENVIRONMENT Production
EXPOSE 8080
WORKDIR /app
COPY --from=build /app .
# CMD, not ENTRYPOINT: Fly's release_command replaces CMD, but would be appended to an ENTRYPOINT
CMD [ "dotnet", "PennyPilotApi.dll" ]
