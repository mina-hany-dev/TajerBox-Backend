# TajerBox.Application

Use cases, and the interfaces they depend on. It depends on `TajerBox.Domain`, and `TajerBox.Api`
depends on it. Nothing above it depends on the implementations behind its interfaces.

No use case exists yet. The first one arrives with the first feature, and is registered in
`AddApplication()` in `DependencyInjection.cs`.
