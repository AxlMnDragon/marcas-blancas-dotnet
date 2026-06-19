# Mini App Web - Caso: Marcas Blancas

Proyecto desarrollado en C# (.NET 6) con integración CI/CD usando Jenkins.

## Flujo de trabajo
VS Code → GitHub → Jenkins

## Comandos .NET

```bash
dotnet restore    # Restaurar dependencias
dotnet build      # Compilar proyecto
dotnet test       # Ejecutar pruebas
dotnet publish    # Publicar aplicación
```

## Estructura del proyecto
```
marcas-blancas-dotnet/
├── Program.cs
├── mi-proyecto.csproj
├── Jenkinsfile       ← IMPORTANTE
└── tests/
    ├── Tests.cs
    └── tests.csproj
```

## Caso: Marcas Blancas
Las marcas blancas son productos comercializados por supermercados e hipermercados.
- Hasta **45% más económicas** en bebidas y lácteos
- Hasta **50% más económicas** en postres preparados
- Cuota de mercado actual en España: **22%**
- Proyección próximos 3 años: **45%**
