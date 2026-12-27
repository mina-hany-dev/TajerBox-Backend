# TajerBox.Infrastructure

Persistence and external concerns, behind the interfaces `TajerBox.Domain` and `TajerBox.Application`
declare. It depends on both; neither depends on it.

| Folder | Holds |
| --- | --- |
| `Persistence` | `TajerBoxDbContext`, the repository implementation and the unit of work |

Registration lives in `AddInfrastructure()`. No database is configured yet: the connection string
`ConnectionStrings:TajerBox` is empty in `appsettings.json`, and the SQL Server provider is attached
only once it is filled in.
