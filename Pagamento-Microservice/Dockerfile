# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

COPY . /source
WORKDIR /source

RUN dotnet restore Pagamento-Microservice/
RUN dotnet publish Pagamento-Microservice/ -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN apt-get update && apt-get install -y curl dpkg
RUN mkdir -p /opt/datadog \
    && mkdir -p /var/log/datadog \
    && TRACER_VERSION=$(curl -s https://api.github.com/repos/DataDog/dd-trace-dotnet/releases/latest | grep tag_name | cut -d '"' -f 4 | cut -c2-) \
    && curl -LO https://github.com/DataDog/dd-trace-dotnet/releases/download/v${TRACER_VERSION}/datadog-dotnet-apm_${TRACER_VERSION}_amd64.deb \
    && dpkg -i ./datadog-dotnet-apm_${TRACER_VERSION}_amd64.deb \
    && rm ./datadog-dotnet-apm_${TRACER_VERSION}_amd64.deb

ENV CORECLR_ENABLE_PROFILING=1
ENV CORECLR_PROFILER={846F5F1C-F9AE-4B07-969E-05C26BC060D8}
ENV CORECLR_PROFILER_PATH=/opt/datadog/Datadog.Trace.ClrProfiler.Native.so
ENV DD_DOTNET_TRACER_HOME=/opt/datadog
ENV DD_TRACE_ENABLED=true
ENV DD_AGENT_HOST=localhost
ENV DD_TRACE_AGENT_PORT=8126

COPY --from=build /source/out .


ENV DD_API_KEY=6fd9e3df750502cb6eada8b7725d52e7
ENV DD_SITE="us3.datadoghq.com"
ENV ASPNETCORE_URLS=http://+:5230
EXPOSE 5230

# Entrypoint
ENTRYPOINT ["dotnet", "Pagamento-Microservice.dll"]