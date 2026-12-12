# Biblioteca Personal

## Descripción

Biblioteca Personal es una aplicación móvil desarrollada con .NET MAUI que permite administrar una colección personal de libros. La aplicación facilita el registro, consulta, organización y seguimiento de libros mediante una interfaz sencilla e intuitiva.

También integra Google Books API para buscar información de libros y permite almacenar los ejemplares seleccionados localmente mediante SQLite.

## Funcionalidades principales

- **Gestión de biblioteca:** agregar, consultar, editar y eliminar libros.
- **Búsqueda externa:** consultar libros mediante Google Books API por título, autor o ISBN.
- **Búsqueda local:** localizar libros almacenados por título o autor.
- **Control de lectura:** marcar libros como leídos o pendientes.
- **Organización:** filtrar libros por estado de lectura y género.
- **Valoración:** asignar una puntuación a cada libro.
- **Notas personales:** guardar observaciones sobre cada ejemplar.
- **Estadísticas:** consultar el total de libros, libros leídos, pendientes y páginas registradas.
- **Gráficos:** visualizar el progreso de lectura y la distribución de libros por género.
- **Temas visuales:** utilizar los modos claro, oscuro o el tema del sistema.

## Tecnologías utilizadas

- C#.
- .NET 9 MAUI.
- XAML.
- SQLite.
- Google Books API.
- CommunityToolkit.Mvvm.
- CommunityToolkit.Maui.
- GraphicsView e IDrawable.
- Patrón de arquitectura MVVM.

## Estructura del proyecto

- `Models`: modelos y estructuras de datos.
- `Views`: páginas e interfaces XAML.
- `ViewModels`: lógica de presentación y comandos.
- `Services`: acceso a SQLite y comunicación con Google Books API.
- `Drawables`: elementos gráficos personalizados.
- `Converters`: convertidores de datos.
- `Helpers`: clases auxiliares.
- `Resources`: imágenes, fuentes y recursos visuales.
- `Platforms`: configuración específica de cada plataforma.

## Requisitos

- Visual Studio 2022 con soporte para .NET MAUI.
- SDK de .NET 9.
- Carga de trabajo .NET MAUI.
- Conexión a Internet para utilizar Google Books API.

## Configuración

1. Abrir la solución del proyecto en Visual Studio.
2. Verificar que estén instaladas las dependencias NuGet necesarias.
3. Configurar una clave válida de Google Books API en `GoogleBooksService.cs`.
4. Seleccionar un emulador Android o dispositivo compatible.
5. Compilar y ejecutar la aplicación.

La biblioteca utiliza SQLite para almacenar los libros localmente. La búsqueda mediante Google Books API requiere conexión a Internet.

## Persistencia de datos

La información de los libros se almacena en una base de datos SQLite llamada `BibliotecaPersonal.db3`, ubicada en el directorio de datos de la aplicación.

## Capturas de pantalla

### Modo claro (Light)

![Biblioteca Light 1](Screenshots/biblioteca-light1.png)

![Biblioteca Light 2](Screenshots/biblioteca-light2.png)

![Biblioteca Light 3](Screenshots/biblioteca-light3.png)

![Biblioteca Light 4](Screenshots/biblioteca-light4.png)

### Modo oscuro (Dark)

![Biblioteca Dark 1](Screenshots/biblioteca-dark1.png)

![Biblioteca Dark 2](Screenshots/biblioteca-dark2.png)

![Biblioteca Dark 3](Screenshots/biblioteca-dark3.png)

![Biblioteca Dark 4](Screenshots/biblioteca-dark4.png)



## Autor

**Erickson David Encarnacion Encarnacion**

Instituto Tecnológico de las Américas (ITLA)

Desarrollo de Software

Matrícula: 2024-0083