# Cómo empezar (al clonar el repo)

Guía paso a paso para levantar la base de datos SALUD desde cero y verificar que todo funciona.
Tiempo estimado: ~10 min (una vez instalados los prerrequisitos).

> Esto levanta la **capa de datos** (base + mapeo EF). Todavía **no** hay API ni frontend.
> Para el panorama completo ver [`ESTADO_DEL_PROYECTO.md`](ESTADO_DEL_PROYECTO.md).

---

## 1. Prerrequisitos

Instalá esto antes de empezar:

| Herramienta | Versión | Cómo verificar | Obligatorio |
|---|---|---|---|
| **PostgreSQL** | 15+ (probado 17.6) | `psql --version` | Sí |
| **.NET SDK** | 8.x | `dotnet --version` | Sí |
| **dotnet-ef** | 8.x | `dotnet ef --version` | Sí — instalar con `dotnet tool install --global dotnet-ef` |
| **`psql` en el PATH** | — | `psql --version` | Sí (para scripts y pruebas) |
| **PostGIS** | 3.x | `SELECT * FROM pg_available_extensions WHERE name='postgis';` | Opcional (radar 5 km) |
| **Python** | 3.11+ | `python --version` | Opcional (solo para regenerar) |

> **Nota Windows:** `psql.exe` suele estar en `C:\Program Files\PostgreSQL\<versión>\bin`. Si no está en el
> PATH, pasá la ruta completa con `-Psql` a los scripts (ver abajo).

---

## 2. Clonar

```bash
git clone <url-del-repo>
cd salud-backend
```

---

## 3. Reconstruir la base (un comando)

El script `db/bootstrap.*` hace todo: crea la BD → schemas → migraciones EF → capa física (RLS,
polimórficos, `value[x]`, particiones, PostGIS si está, HARDENING).

**Windows (PowerShell):**
```powershell
./db/bootstrap.ps1 -DbHost localhost -Port 5432 -User postgres -Password '<tu_pass>' -Database salud
# Si psql no está en el PATH:
#   -Psql 'C:\Program Files\PostgreSQL\17\bin\psql.exe'
```

**Linux / Mac:**
```bash
PGPASSWORD='<tu_pass>' ./db/bootstrap.sh localhost 5432 postgres salud
```

Deberías ver:
```
==> 1. Crear base 'salud' (si no existe)
==> 2. Schemas + extensiones base (000)
==> 3. Migraciones EF (tablas, columnas, PK, FKs)
==> 4. Capa física (SQL)   019 → 020 → 030 → 040 → 050 → 060 → 070
==> LISTO. Base 'salud' reconstruida.
```
> Si PostGIS no está instalado, verás `060_postgis.sql SALTEADO` — es normal; el resto se aplica igual.

---

## 4. Probar que quedó bien

```powershell
# Windows
./db/run_tests.ps1 -Port 5432 -User postgres -Password '<tu_pass>' -Database salud
```
```bash
# Linux / Mac
PGPASSWORD='<tu_pass>' ./db/run_tests.sh localhost 5432 postgres salud
```

Corre 6 pruebas (RLS, polimórficos, `value[x]`, particiones, radar, HARDENING), cada una en una transacción
con `ROLLBACK` (no dejan datos). **Los INSERT marcados "DEBE fallar" muestran `ERROR` a propósito** — es el
resultado correcto (el constraint rechazó el dato inválido).

**Verificación rápida de conteos** (opcional):
```sql
SELECT
  (SELECT count(*) FROM pg_constraint WHERE contype='f') AS fks,          -- ~3295
  (SELECT count(*) FROM pg_policies WHERE policyname='tenant_isolation') AS rls, -- 99
  (SELECT count(*) FROM information_schema.columns WHERE column_name='geog') AS geog; -- 6 (si PostGIS)
```

---

## 5. Abrir la solución .NET

```bash
dotnet build Salud.sln     # 0 errores esperado
```
Abrí `Salud.sln` en Visual Studio / Rider / VS Code. La conexión la lee la variable de entorno **`SALUD_DB`**
(o el valor por defecto de `SaludDbContextFactory.cs`):
```
SALUD_DB=Host=localhost;Port=5432;Database=salud;Username=postgres;Password=<tu_pass>
```
> **En runtime, la app debe conectar como el rol `salud_app`** (no superusuario) para que la RLS aplique.
> Las migraciones/DDL usan el superusuario `postgres`.

---

## 6. Reglas al trabajar en este repo

- **No editar a mano** los archivos bajo `src/Salud.Domain/Schemas/` y
  `src/Salud.Infrastructure/Configurations/`: son **auto-generados** por `tools/generate.py`. Para cambiarlos,
  se ajusta el generador o el modelo y se regenera.
- **Regla de oro:** *no inventar* entidades, campos ni constraints fuera del modelo v3.3.3. Lo que el modelo
  no define va como **decisión abierta** (ver `docs/OPEN_PHYSICAL_DECISIONS.md`), no se inventa.
- **Regenerar** (solo si cambia el modelo): requiere la carpeta hermana `salud-backend-context/` y correr
  `python tools/generate.py` (+ `gen_rls.py`, `gen_polymorphic.py`, `gen_valuex.py`).

---

## 7. Problemas comunes

| Síntoma | Causa / solución |
|---|---|
| `psql: command not found` | PostgreSQL no está en el PATH. Usar la ruta completa (`-Psql` en Windows). |
| `dotnet ef: command not found` | `dotnet tool install --global dotnet-ef` y reabrir la terminal. |
| `060_postgis.sql SALTEADO` | PostGIS no instalado. Instalarlo (bundle OSGeo / Stack Builder) y correr `psql ... -f db/migrations/060_postgis.sql`. |
| `CREATE EXTENSION postgis ... no existe` | Ídem: falta instalar los binarios de PostGIS en el servidor. |
| La app "ve" datos de otros tenants | Está conectando como superusuario (ignora RLS). Usar el rol `salud_app` y `SET app.tenant_id`. |
| `password authentication failed` | Revisar usuario/contraseña; en Windows el script setea `PGPASSWORD` desde `-Password`. |

---

## 8. Qué sigue

Ver [`ESTADO_DEL_PROYECTO.md`](ESTADO_DEL_PROYECTO.md) §8 y `docs/OPEN_PHYSICAL_DECISIONS.md`. En resumen:
la **base está completa y probada**; lo próximo es **poblar los value_sets** (data del equipo) y construir la
**capa de aplicación** (los 23 casos de uso, API, auth) sobre este esquema.