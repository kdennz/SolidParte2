# Sistema de Gestión de Colegio (C# · WinForms · SOLID)

Modelo de clases de un colegio (profesores, estudiantes, administrativos, padres, aulas, asignaturas,
cursos, horarios, pagos y calificaciones) con una interfaz en Windows Forms. Los datos viven en memoria
y se cargan datos de ejemplo al abrir la aplicación.

## Cómo ejecutarlo
Requisitos: Windows, **.NET 10 SDK** (o Visual Studio 2026 (o 2022 actualizado) con la carga de trabajo "Desarrollo de escritorio .NET").

- Visual Studio: abrir `ColegioApp.sln` y presionar F5.
- Terminal: `dotnet run --project ColegioApp`

## Estructura
```
ColegioApp/
├─ Dominio/
│  ├─ Entidades/      Persona, Profesor, Estudiante, Administrativo, Padre, Aula, Asignatura,
│  │                  Curso, Inscripcion, Horario, Pago, Calificacion
│  └─ Contratos/      Interfaces: repositorios, reglas, estrategias y servicios
├─ Aplicacion/
│  ├─ Servicios/      Inscripcion, Horario, Calificacion, Pago, Familia
│  ├─ Reglas/         Reglas de inscripción y conflictos de horario
│  ├─ Estrategias/    Cálculo de notas, métodos de pago, descuentos
│  └─ Registro/       Un registrador por tipo de persona
├─ Infraestructura/   Repositorio en memoria, ContenedorDeServicios (raíz de composición), DatosDemo
└─ Presentacion/      Formulario principal y una pantalla (UserControl) por módulo
```

## Dónde se aplica cada principio SOLID

| Principio | Aplicación en el proyecto |
|---|---|
| **S** (responsabilidad única) | Las entidades solo guardan datos y validan sus propias reglas. Cada servicio hace una sola cosa: `InscripcionService` inscribe, `HorarioService` programa, `PagoService` cobra, `CalificacionService` calcula notas. La interfaz no contiene lógica de negocio. |
| **O** (abierto/cerrado) | Se agrega comportamiento nuevo con clases nuevas, sin modificar las existentes: nuevas reglas (`IReglaInscripcion`, `IReglaConflictoHorario`), nuevos métodos de pago (`IMetodoPago`), descuentos (`IPoliticaDescuento`), formas de calcular la nota (`ICalculadoraNota`) y nuevos roles de persona (`IRegistradorPersona`). |
| **L** (sustitución de Liskov) | `Profesor`, `Estudiante`, `Administrativo` y `Padre` heredan de `Persona` y se usan como `Persona` (por ejemplo, la lista de personas) sin romper nada. Las tres implementaciones de `IMetodoPago` son intercambiables y respetan el mismo contrato. |
| **I** (segregación de interfaces) | `IReadRepository<T>` (solo consulta) e `IWriteRepository<T>` (solo escritura) en lugar de un repositorio gigante. Cada registrador solo depende de `IWriteRepository`; cada pantalla recibe solo las interfaces que usa. |
| **D** (inversión de dependencias) | Servicios y pantallas dependen de interfaces, nunca de clases concretas. Todas las dependencias se conectan en un solo lugar: `Infraestructura/ContenedorDeServicios.cs`. Cambiar el repositorio en memoria por una base de datos solo requiere una nueva implementación de `IRepository<T>`. |

## Diagrama de clases (resumen)
```mermaid
classDiagram
    class Entidad { +Guid Id }
    Entidad <|-- Persona
    Persona <|-- Profesor
    Persona <|-- Estudiante
    Persona <|-- Administrativo
    Persona <|-- Padre
    Entidad <|-- Aula
    Entidad <|-- Asignatura
    Entidad <|-- Curso
    Entidad <|-- Inscripcion
    Entidad <|-- Horario
    Entidad <|-- Pago
    Entidad <|-- Calificacion
    Estudiante "*" -- "*" Padre : familia
    Curso "1" -- "*" Inscripcion
    Estudiante "1" -- "*" Inscripcion
    Curso "*" -- "*" Asignatura
    Curso "*" -- "0..1" Profesor : titular
    Horario --> Curso
    Horario --> Asignatura
    Horario --> Profesor
    Horario --> Aula
    Pago --> Estudiante
    Calificacion --> Estudiante
    Calificacion --> Asignatura
    Calificacion --> Curso
    class IMetodoPago { <<interface>> }
    IMetodoPago <|.. PagoEfectivo
    IMetodoPago <|.. PagoTarjeta
    IMetodoPago <|.. PagoTransferencia
    class ICalculadoraNota { <<interface>> }
    ICalculadoraNota <|.. PromedioSimple
    ICalculadoraNota <|.. PromedioPonderado
    class IPoliticaDescuento { <<interface>> }
    IPoliticaDescuento <|.. DescuentoPagoAnticipado
    IPoliticaDescuento <|.. DescuentoPorHermanos
```

## Cosas para probar en la aplicación
- **Cupo:** el curso "4to B" tiene capacidad 2. Inscribe a dos estudiantes más y verás el rechazo.
- **Conflictos de horario:** programa dos clases con el mismo profesor, aula o curso a la misma hora.
- **Descuentos:** Ana y Luis son hermanos. Genera una mensualidad para uno y cóbrala con 5 o más días de anticipación: se suman el descuento por hermanos y el de pago anticipado.
- **Recargo:** cobrar con tarjeta agrega 2.5 %.
- **Notas:** registra varias notas con distinto peso y revisa el boletín (promedio ponderado, literal y estado).
