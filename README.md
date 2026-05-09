<div align="center">

# 🌉 Bridge-Finance: De Empleado a Emprendedor

**App de control financiero personal para calcular tu Ingreso Mínimo Operativo (IMO) e Ingreso Operativo Diario (IOD)**

*Basada en el método de Felipe Aguirre*

[![.NET](https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![MAUI](https://img.shields.io/badge/MAUI-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/maui/)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![License](https://img.shields.io/badge/License-MIT-D4A054?style=for-the-badge)](LICENSE)

</div>

---

## 📋 Descripción

**Bridge-Finance** es una herramienta de gestión financiera personal diseñada para ingenieros de software y profesionales que buscan transicionar de empleados a emprendedores independientes.

La app te permite:

- 📊 **Calcular tu IMO** (Ingreso Mínimo Operativo): cuánto necesitas ganar realmente para cubrir tus gastos esenciales + un 30% de seguridad.
- ⏰ **Conocer tu Valor-Hora**: basado en las horas mensuales que deseas trabajar.
- 🌉 **Visualizar tu Puente de Ingresos**: qué porcentaje de tu IMO ya cubres con ingresos independientes.
- 🛡️ **Planificar tu Fondo de Emergencia**: objetivo configurable de 3 a 12 meses de IMO.
- 💰 **Registrar ingresos y gastos**: con categorías del método de los 7 días.

---

## 🏗️ Stack Tecnológico

| Componente | Tecnología |
|---|---|
| **Framework** | .NET 9 / MAUI |
| **Arquitectura** | Clean Architecture |
| **Patrón UI** | MVVM (CommunityToolkit.Mvvm) |
| **Base de datos** | SQLite (sqlite-net-pcl) |
| **Gráficos** | LiveCharts2 |
| **UI Kit** | CommunityToolkit.Maui |
| **Plataformas** | Android, iOS, macOS, Windows |

---

## 📐 Arquitectura

```
FinanzasLibres/
├── src/
│   ├── FinanzasLibres.Domain/          # Entidades, Enums, Interfaces, Calculator
│   ├── FinanzasLibres.Application/     # DTOs, Services, Validators
│   ├── FinanzasLibres.Infrastructure/  # SQLite, Repositories, Seeder
│   └── FinanzasLibres.App/            # MAUI App (Views, ViewModels, Resources)
└── tests/
    ├── FinanzasLibres.Domain.Tests/
    └── FinanzasLibres.Application.Tests/
```

### Principios Aplicados
- ✅ **SOLID** — Interfaces segregadas, responsabilidad única
- ✅ **Clean Architecture** — Dependencias fluyen hacia el dominio
- ✅ **MVVM** — Separación completa View/ViewModel
- ✅ **Inyección de Dependencias** — Contenedor nativo de MAUI
- ✅ **Validación de datos** — TransactionValidator con reglas de negocio
- ✅ **Repository Pattern** — Abstracción de acceso a datos

---

## 🧮 Fórmulas Financieras

| Cálculo | Fórmula | Descripción |
|---|---|---|
| **IMO** | `Σ(gastos esenciales) × 1.3` | Ingreso Mínimo Operativo |
| **IOD** | `IMO / 30` | Ingreso Operativo Diario |
| **Valor-Hora** | `IMO / horas mensuales` | Cuánto cobrar por hora |
| **Fondo Emergencia** | `IMO × meses (3–12)` | Colchón financiero |
| **Puente de Ingresos** | `(ingreso independiente / IMO) × 100` | % de libertad |

### Categorías del Método de 7 Días
| Categoría | Icono | Descripción |
|---|---|---|
| 🏠 Casa | Vivienda | Renta, hipoteca, servicios |
| 🍽️ Alimentación | Comida | Supermercado, restaurantes |
| 🚗 Autos | Transporte | Gasolina, mantenimiento, seguro |
| 👤 Personales | Personal | Ropa, salud, entretenimiento |

---

## 🚀 Inicio Rápido

### Prerequisitos

```bash
# Instalar .NET 9 SDK
# https://dotnet.microsoft.com/download/dotnet/9.0

# Instalar workload MAUI
dotnet workload install maui
```

### Compilar

```bash
git clone https://github.com/tu-usuario/Bridge-Finance.git
cd Bridge-Finance
dotnet restore
dotnet build
```

### Ejecutar Tests

```bash
dotnet test tests/FinanzasLibres.Domain.Tests/
dotnet test tests/FinanzasLibres.Application.Tests/
```

### Ejecutar en Android

```bash
dotnet build -t:Run -f net9.0-android
```

---

## 🎨 Diseño UI/UX

- **Modo Oscuro** por defecto con paleta cálida (amber/golden)
- **Cards con bordes sutiles** y elevación visual
- **Gráficos interactivos** (LiveCharts2 Pie Chart)
- **Indicadores de progreso** para el Puente de Ingresos
- **Selector visual de categorías** con chips de colores
- **Navegación por tabs** intuitiva (Dashboard, Movimientos, Metas, Ajustes)

---

## 📄 Licencia

Este proyecto está bajo la licencia MIT. Ver [LICENSE](LICENSE) para más detalles.

---

<div align="center">

Hecho con 💛 para tu libertad financiera

*Bridge-Finance — Construye tu puente hacia la independencia*

</div>
