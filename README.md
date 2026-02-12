# Sistema de Gestión Académica

## 📚 Descripción del Proyecto

Sistema de escritorio desarrollado en C# con .NET Framework 4.7.2 que permite a estudiantes gestionar sus notas, evaluaciones y rendimiento académico durante el semestre.

### Desarrollado por:
- Jorge Mejía
- Andrés Ventura

### Asignatura:
Programación Orientada a Objetos - Desarrollo de Software

---

## 🎯 Características Principales

### ✅ Gestión de Notas
- Registrar notas obtenidas
- Listar todas las notas
- Actualizar notas existentes
- Eliminar notas
- Persistencia de datos en JSON

### 📅 Gestión de Evaluaciones
- Registrar evaluaciones futuras (exámenes, pruebas, proyectos)
- Visualizar evaluaciones programadas
- Eliminar evaluaciones
- Cálculo automático de días restantes

### 🧮 Cálculos Académicos
- Calcular promedio general
- Calcular promedio por asignatura
- Estimar nota necesaria para aprobar el semestre
- Análisis de rendimiento académico

### 🔔 Alertas y Recordatorios
- Alertas automáticas al iniciar el sistema
- Notificación de evaluaciones próximas (7 días)
- Envío de recordatorios por email (simulado)
- Envío de recordatorios por SMS (simulado)
- Consejos de estudio personalizados

### 📊 Reportes Académicos
- Generación de reportes completos
- Visualización en pantalla
- Exportación a archivo TXT
- Simulación de impresión

---

## 🛠️ Tecnologías Utilizadas

- **Lenguaje:** C# 
- **Framework:** .NET Framework 4.7.2
- **IDE:** Visual Studio 2019/2022
- **Persistencia:** JSON (Newtonsoft.Json)
- **Arquitectura:** Programación Orientada a Objetos

### Librerías NuGet:
- Newtonsoft.Json 13.0.3 (Serialización JSON)
- **Twilio 6.18.0 (Envío de SMS REAL)** ✨ NUEVO

---

## 📁 Estructura del Proyecto

```
SistemaGestionAcademica/
│
├── Program.cs                      # Programa principal y menús
├── Nota.cs                         # Clase modelo para notas
├── Evaluacion.cs                   # Clase modelo para evaluaciones
├── GestorDatos.cs                  # Gestión de persistencia en JSON
├── SistemaAlertas.cs               # Sistema de alertas y recordatorios
├── ServicioNotificaciones.cs       # Envío de emails y SMS
├── GeneradorReportes.cs            # Generación de reportes
├── SistemaGestionAcademica.csproj  # Archivo de proyecto
├── SistemaGestionAcademica.sln     # Solución de Visual Studio
├── App.config                      # Configuración de la aplicación
├── packages.config                 # Paquetes NuGet
└── Properties/
    └── AssemblyInfo.cs             # Información del ensamblado
```

---

## 🚀 Instalación y Ejecución

### Requisitos Previos:
- Windows 7/8/10/11
- .NET Framework 4.7.2 o superior
- Visual Studio 2019 o superior (Community/Professional/Enterprise)

### Pasos para ejecutar:

1. **Descargar el proyecto**
   ```
   Descomprimir el archivo ZIP en una carpeta local
   ```

2. **Abrir en Visual Studio**
   ```
   Doble clic en SistemaGestionAcademica.sln
   ```

3. **Restaurar paquetes NuGet**
   ```
   Click derecho en el proyecto > Restaurar paquetes NuGet
   O desde la consola del Administrador de Paquetes:
   Update-Package -reinstall
   ```

4. **Compilar el proyecto**
   ```
   Menú: Compilar > Compilar solución
   O presionar: Ctrl + Shift + B
   ```

5. **Ejecutar**
   ```
   Presionar F5 (con depuración)
   O Ctrl + F5 (sin depuración)
   ```

---

## 📖 Manual de Uso

### Menú Principal

Al iniciar el sistema, se mostrarán las alertas de evaluaciones próximas y luego el menú principal:

```
════════════════════════════════════════════════════════
           SISTEMA DE GESTIÓN ACADÉMICA
════════════════════════════════════════════════════════

1. Gestión de Notas
2. Evaluaciones
3. Cálculos Académicos
4. Alertas y Recordatorios
5. Reportes Académicos
0. Salir
```

### 1. Gestión de Notas

#### Registrar Nota:
1. Ingresar nombre de la asignatura
2. Descripción (ej: "Examen Parcial 1")
3. Calificación (0-10)
4. Porcentaje sobre nota final

**Ejemplo:**
```
Asignatura: Programación Orientada a Objetos
Descripción: Examen Parcial 1
Calificación: 8.5
Porcentaje: 30
```

#### Listar Notas:
Muestra todas las notas registradas con:
- ID
- Asignatura
- Descripción
- Calificación
- Porcentaje
- Fecha de registro

#### Actualizar Nota:
1. Ver lista de notas
2. Ingresar ID de la nota a modificar
3. Ingresar nuevos datos

#### Eliminar Nota:
1. Ver lista de notas
2. Ingresar ID de la nota
3. Confirmar eliminación

### 2. Evaluaciones

#### Registrar Evaluación:
1. Asignatura
2. Tipo (Examen, Prueba, Proyecto, etc.)
3. Descripción
4. Fecha (formato: dd/mm/yyyy)
5. Porcentaje

**Ejemplo:**
```
Asignatura: Base de Datos
Tipo: Examen
Descripción: Examen Final
Fecha: 15/02/2026
Porcentaje: 40
```

### 3. Cálculos Académicos

#### Promedio General:
Calcula el promedio ponderado de todas las notas considerando sus porcentajes.

#### Promedio por Asignatura:
Calcula el promedio de una asignatura específica.

#### Nota Necesaria:
Calcula qué nota necesitas obtener en las evaluaciones restantes para alcanzar un promedio deseado.

**Ejemplo:**
```
Asignatura: Programación OO
Promedio actual: 7.2
Promedio deseado: 8.0
Nota necesaria: 9.5/10
```

### 4. Alertas y Recordatorios

#### Alertas Próximas:
Muestra evaluaciones en los próximos 7 días con clasificación de urgencia:
- HOY: Evaluación es hoy
- MAÑANA: Evaluación es mañana
- ¡URGENTE!: Evaluación en 2-3 días
- Normal: Evaluación en 4-7 días

#### Envío de Recordatorios:
- Email: Ingresa dirección de correo
- SMS: Ingresa número telefónico
- **Nota:** Las notificaciones están simuladas en esta versión

#### Consejos de Estudio:
Muestra 3 consejos aleatorios sobre técnicas de estudio efectivas.

### 5. Reportes Académicos

#### Ver Reporte:
Muestra reporte completo en pantalla con:
- Promedio general
- Estado académico
- Detalle por asignatura
- Evaluaciones próximas
- Observaciones y recomendaciones

#### Guardar Reporte:
Exporta el reporte a archivo TXT con fecha y hora.

#### Simular Impresión:
Simula el envío del reporte a la impresora.

---

## 💾 Persistencia de Datos

El sistema guarda automáticamente la información en archivos JSON:

- **notas.json**: Todas las notas registradas
- **evaluaciones.json**: Todas las evaluaciones programadas

Estos archivos se crean automáticamente en la carpeta de ejecución del programa.

### Formato de Datos:

**notas.json:**
```json
[
  {
    "Id": 1,
    "Asignatura": "Programación OO",
    "Descripcion": "Examen Parcial 1",
    "Calificacion": 8.5,
    "Fecha": "2026-02-01T10:30:00",
    "Porcentaje": 30.0
  }
]
```

**evaluaciones.json:**
```json
[
  {
    "Id": 1,
    "Asignatura": "Base de Datos",
    "Descripcion": "Examen Final",
    "FechaEvaluacion": "2026-02-15T00:00:00",
    "TipoEvaluacion": "Examen",
    "Porcentaje": 40.0
  }
]
```

---

## 🔧 Configuración para Envío Real de Notificaciones

### ✨ SMS REAL con Twilio (IMPLEMENTADO):

El sistema ahora **SÍ envía SMS reales** usando Twilio. Para configurarlo:

1. **Crear cuenta gratuita en Twilio:**
   - Ir a: https://www.twilio.com/try-twilio
   - Obtener $15 USD de crédito gratis (~2000 SMS)

2. **Obtener credenciales:**
   - Account SID
   - Auth Token  
   - Número de teléfono Twilio

3. **Configurar en el código:**
   - Abrir `ServicioNotificaciones.cs`
   - Reemplazar las credenciales:
   ```csharp
   private string twilioAccountSid = "TU_ACCOUNT_SID";
   private string twilioAuthToken = "TU_AUTH_TOKEN";
   private string twilioPhoneNumber = "+1234567890";
   ```

4. **Instalar paquete NuGet:**
   ```
   Ya está incluido en packages.config
   Visual Studio lo descargará automáticamente
   ```

5. **¡Listo!** Los SMS se enviarán automáticamente cuando uses la opción del menú.

**📖 Guía completa:** Ver archivo `CONFIGURACION_TWILIO.md` para instrucciones detalladas paso a paso.

**💡 Modo Trial:** En cuenta gratuita solo puedes enviar a números verificados. Para enviar a cualquier número, actualiza tu cuenta (no requiere costo inicial).

---

### Email (Gmail):

1. Editar `ServicioNotificaciones.cs`
2. Configurar credenciales:

```csharp
private string emailOrigen = "tu_email@gmail.com";
private string passwordEmail = "tu_contraseña_aplicacion";
```

3. Habilitar "Acceso de aplicaciones menos seguras" en Gmail
4. O crear una "Contraseña de aplicación" (recomendado)
5. Descomentar el código de envío real

---

## 🎨 Características Técnicas

### Programación Orientada a Objetos:

✅ **Encapsulamiento:** 
- Propiedades privadas con accesores públicos
- Métodos con responsabilidad única

✅ **Herencia y Polimorfismo:**
- Uso de clases base y derivadas
- Override del método ToString()

✅ **Abstracción:**
- Separación de responsabilidades en clases específicas
- Interfaces claras entre componentes

### Patrones de Diseño:

- **Singleton Pattern:** GestorDatos como instancia única
- **Repository Pattern:** Gestión de datos centralizada
- **Service Layer:** Servicios de notificaciones separados

### Principios SOLID:

- **S**ingle Responsibility: Cada clase tiene una responsabilidad
- **O**pen/Closed: Extensible sin modificar código existente
- **L**iskov Substitution: Herencia correcta
- **I**nterface Segregation: Interfaces específicas
- **D**ependency Inversion: Dependencias de abstracciones

---

## 🐛 Solución de Problemas

### Error: "No se encuentra Newtonsoft.Json"
**Solución:**
```
1. Menú: Herramientas > Administrador de paquetes NuGet > Consola
2. Ejecutar: Install-Package Newtonsoft.Json
```

### Error: ".NET Framework 4.7.2 no instalado"
**Solución:**
```
Descargar e instalar desde:
https://dotnet.microsoft.com/download/dotnet-framework/net472
```

### Error: "No se puede abrir el archivo .sln"
**Solución:**
```
Actualizar Visual Studio a la versión más reciente
```

---

## 📝 Notas Adicionales

### Limitaciones Actuales:

- Sistema monousuario (un estudiante)
- Notificaciones simuladas (email y SMS)
- No incluye sincronización en la nube
- No funciona como servicio en segundo plano

### Mejoras Futuras:

- [ ] Interfaz gráfica con Windows Forms
- [ ] Gráficos de rendimiento
- [ ] Backup automático en la nube
- [ ] Aplicación móvil companion
- [ ] Integración con calendarios
- [ ] Modo multiusuario
- [ ] Sistema de recordatorios automáticos
- [ ] Exportación a Excel y PDF

---

## 📄 Licencia

Este proyecto es un trabajo académico desarrollado para la asignatura de Programación Orientada a Objetos.

---

## 👥 Autores

**Jorge Mejía**  
**Andrés Ventura**

Instituto Superior Tecnológico  
Carrera: Desarrollo de Software  
Fecha: Enero 2026

---

## 📞 Soporte

Para dudas o sugerencias sobre el proyecto, contactar a los autores a través de la institución educativa.

---

**¡Éxitos en tus estudios! 📚🎓**
