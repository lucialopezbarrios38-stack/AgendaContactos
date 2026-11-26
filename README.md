# Agenda de Contactos (C# / Windows Forms, .NET 10)

Aplicación de escritorio con 3 pantallas y datos en memoria (sin base de datos).

## Ejecutar
1. Abre `AgendaContactos.sln` en Visual Studio 2026 / 2022 (con .NET 10 SDK instalado).
2. Pulsa F5.

Terminal: `cd AgendaContactos` y `dotnet run`.

## Pantallas
1. **AGENDA DE CONTACTOS** (inicio): Nombre, Teléfono, Correo, ¿Tienes cita? (Sí/No + día).
   Botones Guardar, Ver, Buscar y Limpiar.
2. **MI AGENDA DE CONTACTOS**: tabla con todos los contactos, contador y botón Eliminar.
3. **BUSCAR CONTACTOS**: filtra por nombre, teléfono o correo mientras escribes; también permite eliminar.

## Validaciones
- Nombre y teléfono obligatorios.
- Teléfono: solo dígitos, espacios, +, -, paréntesis (7 a 15 dígitos).
- Correo (opcional): si se escribe debe ser válido (nombre@dominio.com).
- Si «Tienes cita» = Sí, se debe elegir el día.

## Estructura
    AgendaContactos/
    ├── Program.cs
    ├── FormAgregar.cs         Pantalla 1 (inicio)
    ├── FormContactos.cs       Pantalla 2
    ├── FormBuscar.cs          Pantalla 3
    ├── Models/Contacto.cs
    ├── Services/              AgendaService (lista en memoria), Validador
    └── Controls/              FormBase (degradado), Estilo, CampoTexto, PanelMarco, TablaContactos
