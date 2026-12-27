# TajerBox.Domain

The domain layer of the backend: the business types of TajerBox, and the contracts the other layers
use to reach them. It has no dependencies. No EF Core, no ASP.NET Core, no package references.

## Layout

| Folder | Holds |
| --- | --- |
| `Entities` | Business entities, and the base type every entity shares |
| `Enums` | Business enumerations used by entities and contracts |
| `Interfaces` | Repository and unit-of-work contracts, implemented by the infrastructure layer |

Entities are added as the database tables are defined. `User` is the first one, taken from the first
table. The base type and the contracts are here first, so every table has an obvious place to land and
a shape to follow.
