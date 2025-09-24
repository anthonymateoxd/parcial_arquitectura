# Imagen base con .NET Framework 4.8
FROM mcr.microsoft.com/dotnet/framework/runtime:4.8

# Crear una carpeta dentro del contenedor
WORKDIR /app

# Copiar los archivos binarios (EXE, DLL, etc.)
COPY ./bin/Release/ ./

# Ejecutar el programa (debe estar compilado previamente)
CMD ["PruebaConexion001.exe"]
