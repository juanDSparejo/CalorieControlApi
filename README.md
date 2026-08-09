##### LINK VIDEO

---

https://drive.google.com/file/d/1l1LhHQqIsoTp23MET-P42f8cwk8XGjlP/view?usp=drivesdk

---

# CalorieControlAPI

API REST desarrollada en **.NET** para el control y seguimiento del consumo de calorías a corto mediano y largo plazo.

El proyecto permite registrar usuarios, analizar fotografías de comidas mediante **Google Gemini**, obtener una estimación de calorías y guardar las comidas que el usuario decide registrar.

> Esta es una versión DEMO del proyecto.

---

## Objetivo del proyecto

CaloriesControlApi busca ayudar a las personas a llevar un control sencillo de su alimentación mediante el registro de las comidas consumidas.

La API integra Inteligencia Artificial para analizar fotografías de una comida y realizar una estimación de sus calorías.

El usuario mantiene el control sobre la información:

1. El usuario envía una fotografía.
2. Gemini analiza la comida.
3. La API devuelve los alimentos detectados, las calorías estimadas y una recomendación.
4. El usuario decide si desea guardar el resultado.
5. Si desea guardarlo, selecciona el tipo de comida.
6. La API almacena la información en MariaDB.

La imagen **no se almacena en la base de datos**.

---

## Objetivos de Desarrollo Sostenible

El proyecto busca contribuir principalmente con:

### ODS 2 — Hambre Cero

Promueve una alimentación adecuada y el seguimiento de los hábitos alimentarios.

### ODS 3 — Salud y Bienestar

Busca fomentar hábitos saludables mediante el control del consumo diario de calorías y una mayor conciencia sobre la alimentación.

---

## Tecnologías utilizadas

- **.NET 9**
- **ASP.NET Core Web API**
- **C#**
- **Entity Framework Core**
- **Pomelo.EntityFrameworkCore.MySql**
- **MariaDB**
- **Apache / XAMPP**
- **MySQL Connector**
- **Swagger / OpenAPI**
- **Google Gemini API**
- **Git / GitHub**

---

## Arquitectura

El proyecto utiliza una arquitectura basada en controladores:

CalorieControlApi
│
├── Controllers
│ ├── UsuariosController.cs
│ └── ComidasController.cs
│
├── Data
│ └── AppDbContext.cs
│
├── DTOs
│ ├── UsuarioCreateDto.cs
│ ├── UsuarioResponseDto.cs
│ ├── CrearComidaDto.cs
│ └── ComidaAnalizadaDto.cs
│
├── Models
│ ├── Usuario.cs
│ ├── Comida.cs
│ ├── TipoComida.cs
│ ├── Objetivo.cs
│ └── ActividadFisica.cs
│
├── Services
│ ├── IGeminiService.cs
│ └── GeminiService.cs
│
├── Program.cs
├── appsettings.json
└── README.md

---

# Base de datos

El proyecto utiliza MariaDB.

Nombre de la base de datos: nutritrackdb

La base de datos contiene las entidades principales:

- Usuarios
- Objetivos
- ActividadesFisicas
- TiposComida
- Comidas

## Relación principal

Usuario
│
├── Objetivo
│
├── ActividadFisica
│
└── Comidas
│
└── TipoComida

Las fotografías de las comidas no se almacenan.

# Requisitos

Para ejecutar el proyecto necesitas:

- .NET 9 SDK
- MariaDB
- Apache/XAMPP
- Visual Studio o Visual Studio Code
- Una API Key de Google Gemini
- Git (opcional)

# Instalación

## Clonar el repositorio:

- git clone URL_DEL_REPOSITORIO

## Entrar al proyecto:

- cd CalorieControlApi

## Restaurar las dependencias:

- dotnet restore

## Compilar:

- dotnet build

## Ejecutar:

- dotnet run

##

También puedes utilizar:

- dotnet watch run

## Configuración de MariaDB

La API utiliza una cadena de conexión similar a:

{
"ConnectionStrings": {
"DefaultConnection": "Server=localhost;Port=3306;Database=nutritrackdb;User=root;Password=;"
}
}

En esta configuración:

Servidor: localhost
Puerto: 3306
Base de datos: nutritrackdb
Usuario: root
Contraseña: vacía

Ajusta la cadena de conexión si tu instalación de MariaDB utiliza una contraseña diferente o un puerto distinto.

# Configuración de Gemini

La aplicación utiliza Google Gemini para analizar las fotografías de comidas.

La API Key debe almacenarse como variable de entorno.

Windows PowerShell
[Environment]::SetEnvironmentVariable(
"GEMINI_API_KEY",
"TU_API_KEY",
"User"

Después de crear la variable de entorno, reinicia la terminal.

# Swagger

Una vez ejecutada la aplicación, Swagger permite probar los endpoints de la API.

La dirección será similar a:

http://localhost:5003/swagger

El puerto puede cambiar dependiendo de la configuración de launchSettings.json.

# ENDPOINTS

## Usuarios

La API permite registrar usuarios con información necesaria para el futuro cálculo de sus necesidades calóricas.

### Crear usuario

#### POST /api/Usuarios

Ejemplo:

{
"nombre": "Juan",
"email": "juan@example.com",
"fechaNacimiento": "2000-05-15",
"peso": 70.50,
"estatura": 1.75,
"sexo": "Masculino",
"objetivoId": 1,
"actividadFisicaId": 1
}

- Unidades utilizadas
  Peso → kilogramos (kg)
  Estatura → metros (m)

Por ejemplo:

Peso: 70.50 kg
Estatura: 1.75 m

El IdObjetivo:

ID 1 bajar de peso
ID 2 mantener peso
ID 3 subir de peso

IdActividadFisica:

ID 1 sedentario
ID 2 ligero
ID 3 moderado
ID 4 intenso
ID 5 muy intenso

## Análisis de comidas con IA

La funcionalidad principal de la demo es el análisis de fotografías mediante Gemini.

Analizar una comida

### POST /api/Comidas/analizar

El endpoint recibe una imagen mediante:

multipart/form-data

### Formatos permitidos:

JPG
PNG
WEBP

Gemini analiza la fotografía y devuelve una estimación.

- Ejemplo de respuesta:

{
"descripcion": "Arroz con pollo y ensalada",
"caloriasEstimadas": 650,
"recomendacion": "Es una comida relativamente equilibrada."
}

## Guardar una comida

El análisis de Gemini no se guarda automáticamente.

El usuario primero revisa el resultado y decide si desea registrarlo.

Endpoint

### POST /api/Comidas

Ejemplo:

{
"usuarioId": 1,
"tipoComidaId": 2,
"descripcion": "Arroz con pollo y ensalada",
"calorias": 650
}

El usuario selecciona el tipo de comida.

Por ejemplo:

ID 1 Desayuno
ID 2 Almuerzo
ID 3 Cena
ID 4 Merienda

## Consultar una comida

### GET /api/Comidas/{id}

Ejemplo:

GET /api/Comidas/1

Permite consultar la información de una comida registrada DE UN USUARIO MEDIANTE SU ID.

# Flujo de análisis

La funcionalidad principal funciona de la siguiente manera:

             USUARIO
                │
                │ fotografía
                ▼
       ┌───────────────────┐
       │   Comidas API     │
       │     /analizar     │
       └─────────┬─────────┘
                 │
                 ▼
        ┌─────────────────┐
        │   Gemini API    │
        │      IA         │
        └────────┬────────┘
                 │
                 │ análisis
                 ▼
       ┌───────────────────┐
       │ Calorías estimadas│
       │ Descripción       │
       │ Recomendación     │
       └─────────┬─────────┘
                 │
                 ▼
              USUARIO
                 │
          ¿Desea guardar?
             /       \
           NO         SÍ
                      │
                      ▼
                 Selecciona
                 tipo comida
                      │
                      ▼
                  MariaDB
                      │
          └───────────┘

# Funcionalidades futuras

Esta versión corresponde a una demo funcional.

Se planea agregar:

- Calorías consumidas durante el día.
- Historial de consumo.
- Estadísticas semanales y mensuales.
- Día con mayor consumo.
- Cálculo de calorías objetivo.
- Comparación entre calorías consumidas y objetivo.
- Autenticación de usuarios.
- Panel de estadísticas.
- Mejoras en la precisión del análisis nutricional.
- Aplicación frontend para consumir la API.
