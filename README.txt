==================================
1. Definición del proyecto
==================================

-> Nombre: TaskManagerAPI
-> Descripción: API RESTful para gestionar proyectos y tareas con usuarios y roles.

-> Usuarios:
	- Admin: puede gestionar usuarios, proyectos y tareas.
	- Usuario normal: puede ver y gestionar sus propias tareas y proyectos asignados.

-> Entidades principales:
	- User -> Id, Nombre, Email, Password (hashed), Role
	- Project -> Id, Nombre, Descripción, FechaCreación, UsuarioCreadorId
	- Task -> Id, Título, Descripción, Estado (Pendiente/En progreso/Completada), FechaVencimiento, ProjectId, UsuarioAsignadoId

-> Relaciones:
	- Un usuario puede tener varios proyectos y tareas asignadas.
	- Un proyecto puede tener varias tareas.

==================================
2. Funcionalidades básicas
==================================

- Registro y login de usuarios (JWT).
- CRUD de proyectos (solo creador o admin puede modificar).
- CRUD de tareas (solo asignado, creador o admin puede modificar).
- Filtrado de tareas por estado o fecha de vencimiento.
- Roles y autorización en endpoints.
- Documentación con Swagger.

Opcional avanzado:
- Paginación en listados.
- Tests unitarios para servicios y controladores.
- Soft delete en proyectos/tareas