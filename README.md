# EsavDocService.RD

Servicio **WCF (Windows Communication Foundation)** para la plataforma **ESAVDOM (República Dominicana)**. Actúa como el motor desacoplado encargado exclusivamente de las transacciones de escritura, publicaciones y comandos de modificación (**Transacciones / POST**) provenientes del portal web.

---

## ⚡ Características Principales

* **Estrategia de Desacoplamiento (CQRS Write Layer):** Mientras `EsavServiceCore.RD` maneja las lecturas (GET), este servicio administra de forma aislada las operaciones transaccionales y registros.
* **Comunicaciones Empresariales:** Implementación sobre **WCF** para garantizar protocolos estrictos de contrato y seguridad transaccional.
* **Acceso a Datos:** Capa de datos eficiente construida con **ADO.NET** y **SQL Server**.
* **Pruebas Integradas:** Incluye proyecto de pruebas unitarias (`UnitTestProject1`).

---

## 🏗️ Arquitectura por Capas

* `EsavBe`: **Business Entities** (Modelos transaccionales y DTOs).
* `EsavBr`: **Business Rules** (Validaciones previas a la persistencia).
* `EsavDa`: **Data Access** (Comandos transaccionales SQL Server vía ADO.NET).
* `EsavDocService`: **WCF Service** (Contratos e interfaces de servicio SOAP/WCF).
* `UnitTestProject1`: Proyecto de pruebas unitarias para verificación de componentes.

---

## 🛠️ Tecnologías

* **Tecnología:** .NET / WCF Service
* **Base de Datos:** SQL Server + ADO.NET
* **Testing:** MSTest / Visual Studio Test Framework
