FROM mcr.microsoft.com/dotnet/sdk:10.0.401-alpine3.24 AS dacpacbuild
RUN apk update && apk upgrade && rm -rf /var/cache/apk/*
WORKDIR /dacpac
COPY database/NHSD.GPITBuyingCatalogue.Database .
RUN dotnet build "NHSD.GPITBuyingCatalogue.Database.sqlproj" -c Release -o build

FROM mcr.microsoft.com/mssql-tools:latest AS dacfx
RUN apt-get update && apt-get upgrade -y && \
    apt-get install -y ca-certificates libunwind8 libicu-dev wget unzip && \
    rm -rf /var/lib/apt/lists/*
WORKDIR /deploy-db
RUN wget https://go.microsoft.com/fwlink/?linkid=2338525 -O sqlpackage.zip \
    && mkdir sqlpackage \
    && unzip sqlpackage.zip -d /sqlpackage \
    && chmod a+x /sqlpackage/sqlpackage \
    && rm sqlpackage.zip
COPY --from=dacpacbuild /dacpac/build/*.dacpac .
COPY database/NHSD.GPITBuyingCatalogue.Database/entrypoint.sh .

RUN chmod a+x entrypoint.sh
ENTRYPOINT ["./entrypoint.sh"]
