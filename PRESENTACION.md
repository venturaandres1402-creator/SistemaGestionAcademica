# 📊 PRESENTACIÓN DEL PROYECTO
## Sistema de Gestión Académica

---

## 🎯 INFORMACIÓN GENERAL

**Proyecto:** Sistema de Gestión Académica para Estudiantes  
**Asignatura:** Programación Orientada a Objetos  
**Carrera:** Desarrollo de Software  
**Institución:** Instituto Superior Tecnológico  
**Fecha:** Enero 2026

**Integrantes:**
- Jorge Mejía
- Andrés Ventura

---

## 📝 INTRODUCCIÓN

El Sistema de Gestión Académica es una aplicación de escritorio desarrollada en C# con .NET Framework, diseñada para ayudar a los estudiantes a organizar, monitorear y mejorar su rendimiento académico durante el semestre.

### Problema Identificado:

Los estudiantes enfrentan dificultades para:
- Llevar un registro organizado de sus notas
- Calcular promedios ponderados correctamente
- Recordar fechas importantes de evaluaciones
- Estimar qué calificaciones necesitan para aprobar
- Tener una visión clara de su rendimiento académico

### Solución Propuesta:

Una aplicación integral que centraliza toda la información académica, automatiza cálculos, genera alertas y proporciona reportes detallados del rendimiento estudiantil.

---

## 🎯 OBJETIVOS DEL PROYECTO

### Objetivo General:

Desarrollar una aplicación funcional en C# que permita a los estudiantes registrar, organizar y analizar sus notas y evaluaciones académicas, proporcionando alertas, cálculos de rendimiento y apoyo al estudio para mejorar su desempeño durante el semestre.

### Objetivos Específicos:

1. ✅ Diseñar una interfaz de consola clara y fácil de usar
2. ✅ Implementar persistencia de datos mediante archivos JSON
3. ✅ Desarrollar algoritmos de cálculo de promedios ponderados
4. ✅ Crear sistema de alertas basado en fechas
5. ✅ Integrar funciones de notificaciones (email y SMS)
6. ✅ Generar reportes académicos completos
7. ✅ Aplicar principios de Programación Orientada a Objetos

---

## 🏗️ ARQUITECTURA DEL SISTEMA

### Diagrama de Clases:

```
┌─────────────────┐
│     Program     │
│  (Main Menu)    │
└────────┬────────┘
         │
         ├──────────┬──────────────┬──────────────┬─────────────────┐
         │          │              │              │                 │
    ┌────▼────┐ ┌──▼────────┐ ┌──▼────────┐ ┌──▼─────────────┐ ┌─▼───────────┐
    │  Nota   │ │Evaluacion │ │GestorDatos│ │SistemaAlertas  │ │Generador    │
    │         │ │           │ │           │ │                │ │Reportes     │
    └─────────┘ └───────────┘ └─────┬─────┘ └────────────────┘ └─────────────┘
                                     │
                              ┌──────▼───────────┐
                              │ServicioNotif.    │
                              │(Email/SMS)       │
                              └──────────────────┘
```

### Clases Principales:

1. **Nota.cs**
   - Propiedades: Id, Asignatura, Descripcion, Calificacion, Porcentaje, Fecha
   - Métodos: ToString()

2. **Evaluacion.cs**
   - Propiedades: Id, Asignatura, Descripcion, FechaEvaluacion, TipoEvaluacion, Porcentaje
   - Métodos: DiasRestantes(), ToString()

3. **GestorDatos.cs**
   - Gestión CRUD de notas y evaluaciones
   - Persistencia en JSON
   - Cálculos académicos

4. **SistemaAlertas.cs**
   - Generación de alertas
   - Recordatorios
   - Consejos de estudio

5. **ServicioNotificaciones.cs**
   - Envío de emails
   - Envío de SMS

6. **GeneradorReportes.cs**
   - Creación de reportes
   - Exportación a TXT
   - Simulación de impresión

---

## 🔧 TECNOLOGÍAS IMPLEMENTADAS

### Lenguaje y Framework:
- **C# 7.3**
- **.NET Framework 4.7.2**

### Bibliotecas Externas:
- **Newtonsoft.Json 13.0.3** (Serialización JSON)
- **System.Net.Mail** (Envío de emails)

### Herramientas de Desarrollo:
- **Visual Studio 2022**
- **NuGet Package Manager**
- **Git** (Control de versiones)

### Conceptos de POO Aplicados:
- ✅ Encapsulamiento
- ✅ Herencia
- ✅ Polimorfismo
- ✅ Abstracción
- ✅ Composición

### Principios SOLID:
- ✅ Single Responsibility Principle
- ✅ Open/Closed Principle
- ✅ Liskov Substitution Principle
- ✅ Interface Segregation Principle
- ✅ Dependency Inversion Principle

---

## ⚙️ FUNCIONALIDADES IMPLEMENTADAS

### 1. Gestión de Notas ✅

**Funciones:**
- ✅ Registrar notas con calificación y porcentaje
- ✅ Listar todas las notas
- ✅ Actualizar notas existentes
- ✅ Eliminar notas
- ✅ Persistencia automática en JSON

**Casos de Uso:**
- Estudiante registra nota de examen parcial
- Estudiante consulta todas sus calificaciones
- Estudiante corrige una nota mal ingresada

### 2. Gestión de Evaluaciones ✅

**Funciones:**
- ✅ Registrar evaluaciones futuras
- ✅ Listar evaluaciones cronológicamente
- ✅ Eliminar evaluaciones
- ✅ Cálculo automático de días restantes

**Casos de Uso:**
- Estudiante programa examen final
- Estudiante revisa próximas pruebas
- Estudiante elimina evaluación cancelada

### 3. Cálculos Académicos ✅

**Funciones:**
- ✅ Promedio general ponderado
- ✅ Promedio por asignatura
- ✅ Estimación de nota necesaria para aprobar
- ✅ Análisis de estado académico

**Fórmulas Implementadas:**

**Promedio Ponderado:**
```
Promedio = Σ(Nota × Porcentaje) / Σ(Porcentaje)
```

**Nota Necesaria:**
```
NotaNecesaria = (PromedioDeseado × 100 - NotasActuales × PorcentajesActuales) / PorcentajeRestante
```

### 4. Alertas y Recordatorios ✅

**Funciones:**
- ✅ Alertas automáticas al inicio
- ✅ Clasificación por urgencia
- ✅ Recordatorios por email (simulado)
- ✅ Recordatorios por SMS (simulado)
- ✅ Consejos de estudio aleatorios

**Niveles de Urgencia:**
- 🔴 HOY: Evaluación es hoy
- 🟠 MAÑANA: Evaluación mañana
- 🟡 URGENTE: 2-3 días
- 🟢 NORMAL: 4-7 días

### 5. Reportes Académicos ✅

**Funciones:**
- ✅ Generación de reporte completo
- ✅ Visualización en consola
- ✅ Exportación a archivo TXT
- ✅ Simulación de impresión

**Contenido del Reporte:**
- Promedio general
- Estado académico
- Detalle por asignatura
- Evaluaciones próximas
- Observaciones y recomendaciones

---

## 💾 PERSISTENCIA DE DATOS

### Formato de Almacenamiento: JSON

**Ventajas:**
- ✅ Legible por humanos
- ✅ Fácil de depurar
- ✅ Compatible con múltiples plataformas
- ✅ Liviano y eficiente

### Archivos Generados:

1. **notas.json**
   - Almacena todas las notas registradas
   - Actualización automática

2. **evaluaciones.json**
   - Almacena evaluaciones futuras
   - Actualización automática

### Ubicación:
```
bin\Debug\notas.json
bin\Debug\evaluaciones.json
```

---

## 🎨 INTERFAZ DE USUARIO

### Características de la UI:

- ✅ Menús jerárquicos claros
- ✅ Colores para diferentes estados
- ✅ Mensajes de confirmación
- ✅ Validación de entradas
- ✅ Feedback inmediato al usuario

### Paleta de Colores:

- 🔵 Cyan: Títulos principales
- 🟢 Green: Operaciones exitosas
- 🔴 Red: Errores y alertas urgentes
- 🟡 Yellow: Advertencias
- 🟣 Magenta: Cálculos
- 🔵 Blue: Reportes

---

## 📊 RESULTADOS Y PRUEBAS

### Casos de Prueba Ejecutados:

✅ **Caso 1: Registro de Notas**
- Entrada: Nota con calificación 8.5, porcentaje 30%
- Resultado: Guardado exitoso en JSON
- Estado: PASADO ✓

✅ **Caso 2: Cálculo de Promedio**
- Entrada: 3 notas con diferentes porcentajes
- Resultado: Promedio ponderado correcto
- Estado: PASADO ✓

✅ **Caso 3: Alertas de Evaluaciones**
- Entrada: Evaluación en 2 días
- Resultado: Alerta "URGENTE" mostrada
- Estado: PASADO ✓

✅ **Caso 4: Nota Necesaria**
- Entrada: Promedio actual 7.0, deseado 8.0
- Resultado: Cálculo correcto de nota necesaria
- Estado: PASADO ✓

✅ **Caso 5: Persistencia de Datos**
- Acción: Cerrar y reabrir aplicación
- Resultado: Datos conservados
- Estado: PASADO ✓

---

## 🔮 TRABAJO FUTURO

### Mejoras Planificadas:

#### Corto Plazo:
- [ ] Interfaz gráfica con Windows Forms
- [ ] Gráficos de rendimiento
- [ ] Exportación a PDF
- [ ] Calendario visual

#### Mediano Plazo:
- [ ] Base de datos SQL Server
- [ ] Sincronización en la nube
- [ ] Aplicación móvil
- [ ] Notificaciones push reales

#### Largo Plazo:
- [ ] Sistema multiusuario
- [ ] Integración con sistemas institucionales
- [ ] Machine Learning para predicciones
- [ ] Gamificación del aprendizaje

---

## 💡 APRENDIZAJES

### Técnicos:

✅ Manejo profundo de C# y .NET Framework
✅ Implementación de POO en proyecto real
✅ Persistencia de datos con JSON
✅ Manejo de excepciones robusto
✅ Diseño de arquitectura escalable

### Metodológicos:

✅ Planificación de proyectos software
✅ Documentación técnica completa
✅ Testing y validación
✅ Control de versiones
✅ Trabajo en equipo

---

## 📈 CONCLUSIONES

### Logros Alcanzados:

1. ✅ **Sistema completamente funcional** con todas las características especificadas
2. ✅ **Código limpio y bien estructurado** siguiendo principios SOLID
3. ✅ **Documentación completa** para usuarios y desarrolladores
4. ✅ **Persistencia de datos** implementada correctamente
5. ✅ **Interfaz intuitiva** y fácil de usar
6. ✅ **Aplicación práctica de POO** en escenario real

### Impacto del Proyecto:

El sistema desarrollado demuestra cómo la tecnología puede apoyar efectivamente el proceso de aprendizaje, proporcionando a los estudiantes herramientas para:
- Mejorar organización académica
- Tomar decisiones informadas sobre su estudio
- Anticipar necesidades de esfuerzo
- Mantener seguimiento constante de su progreso

### Valor Académico:

Este proyecto consolida los conocimientos adquiridos en Programación Orientada a Objetos, demostrando la capacidad de:
- Diseñar sistemas completos
- Implementar soluciones escalables
- Aplicar buenas prácticas de desarrollo
- Crear software con valor real para usuarios

---

## 🙏 AGRADECIMIENTOS

Agradecemos a:
- Docente de la asignatura por la guía y apoyo
- Instituto Superior Tecnológico por la formación
- Compañeros de clase por el feedback

---

## 📚 REFERENCIAS

### Documentación Técnica:
- Microsoft .NET Framework Documentation
- Newtonsoft.Json Documentation
- C# Programming Guide

### Libros Consultados:
- "C# 8.0 in a Nutshell" - Joseph Albahari
- "Clean Code" - Robert C. Martin
- "Design Patterns" - Gang of Four

---

## 📞 CONTACTO

**Autores:**
- Jorge Mejía
- Andrés Ventura

**Institución:**
Instituto Superior Tecnológico  
Carrera: Desarrollo de Software

**Fecha de Presentación:**
Enero 2026

---

**¡GRACIAS POR SU ATENCIÓN! 🎓**

---

## ANEXOS

### A. Capturas de Pantalla del Sistema
*(En presentación real, incluir screenshots)*

### B. Código Fuente Completo
*(Disponible en la carpeta del proyecto)*

### C. Manual de Usuario
*(Ver README.md)*

### D. Guía de Instalación
*(Ver INSTALACION.md)*
