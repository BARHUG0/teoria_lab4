FROM mcr.microsoft.com/dotnet/sdk:9.0

WORKDIR /source

COPY ./teoria_lab4.csproj ./

RUN dotnet restore

COPY . .

CMD ["dotnet", "run", "--urls", "http://0.0.0.0:5073"]
