# 🚀 GUÍA DE INSTALACIÓN Y EJECUCIÓN
## Sistema de Gestión Académica

---

## PASO 1: REQUISITOS DEL SISTEMA

Antes de comenzar, verifica que tengas:

✅ **Sistema Operativo:**
   - Windows 7, 8, 10 u 11 (32 o 64 bits)

✅ **Software necesario:**
   - Visual Studio 2019 o 2022
   - .NET Framework 4.7.2 o superior

---

## PASO 2: INSTALAR VISUAL STUDIO

### Si NO tienes Visual Studio:

1. **Descargar Visual Studio Community (GRATIS)**
   - Ir a: https://visualstudio.microsoft.com/es/downloads/
   - Descargar "Visual Studio 2022 Community"

2. **Instalación:**
   - Ejecutar el instalador descargado
   - En "Cargas de trabajo", seleccionar:
     * ✅ "Desarrollo de escritorio de .NET"
   - Click en "Instalar"
   - Esperar (puede tardar 30-60 minutos)

3. **Reiniciar el PC** después de la instalación

---

## PASO 3: VERIFICAR .NET FRAMEWORK

### Comprobar si está instalado:

1. Presiona `Windows + R`
2. Escribe: `cmd` y presiona Enter
3. En la consola, escribe:
   ```
   reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release
   ```
4. Si aparece un número mayor a 461808, ya tienes .NET 4.7.2

### Si NO está instalado:

1. Descargar desde:
   ```
   https://dotnet.microsoft.com/download/dotnet-framework/net472
   ```
2. Ejecutar el instalador
3. Reiniciar el PC

---

## PASO 4: PREPARAR EL PROYECTO

### Opción A: Desde archivo ZIP

1. **Descomprimir:**
   - Click derecho en el archivo ZIP
   - "Extraer todo..."
   - Elegir carpeta de destino (ej: `C:\Proyectos\`)

2. **Ubicación final:**
   ```
   C:\Proyectos\SistemaGestionAcademica\
   ```

### Opción B: Crear manualmente

1. Crear carpeta: `SistemaGestionAcademica`
2. Copiar todos los archivos `.cs` dentro
3. Copiar archivos de configuración (.csproj, .sln, etc.)

---

## PASO 5: ABRIR EL PROYECTO EN VISUAL STUDIO

1. **Abrir Visual Studio**
2. **Dos opciones:**

   **Opción A - Desde el archivo de solución:**
   - Navega a la carpeta del proyecto
   - Doble click en: `SistemaGestionAcademica.sln`

   **Opción B - Desde Visual Studio:**
   - Menú: Archivo > Abrir > Proyecto/Solución
   - Navegar a la carpeta
   - Seleccionar: `SistemaGestionAcademica.sln`
   - Click en "Abrir"

---

## PASO 6: RESTAURAR PAQUETES NUGET

### Método Automático (Recomendado):

1. Visual Studio detectará automáticamente que faltan paquetes
2. Aparecerá un mensaje: "Algunos paquetes NuGet faltan"
3. Click en **"Restaurar"**
4. Se descargarán automáticamente:
   - Newtonsoft.Json (para JSON)
   - **Twilio (para SMS reales)** ✨

### Método Manual:

1. **Desde el Explorador de Soluciones:**
   - Click derecho en el proyecto
   - Seleccionar "Administrar paquetes NuGet..."
   - Click en "Restaurar"

2. **Desde la Consola del Administrador de Paquetes:**
   - Menú: Herramientas > Administrador de paquetes NuGet > Consola
   - Escribir:
     ```
     Update-Package -reinstall
     ```
   - Presionar Enter

---

## PASO 7: COMPILAR EL PROYECTO

1. **Desde el menú:**
   - Menú: Compilar > Compilar solución
   - **O** presiona: `Ctrl + Shift + B`

2. **Verificar que compile correctamente:**
   - En la ventana de "Salida" debe aparecer:
     ```
     ========== Compilar: 1 correctos, 0 incorrectos, 0 actualizados ==========
     ```

### Si hay errores:

- **Error de referencias:**
  ```
  Repetir PASO 6 (Restaurar paquetes NuGet)
  ```

- **Error de sintaxis:**
  ```
  Verificar que todos los archivos .cs estén en la carpeta
  ```

---

## PASO 8: EJECUTAR EL PROGRAMA

### Primera ejecución:

1. **Presiona F5** (ejecutar con depuración)
   - **O** presiona `Ctrl + F5` (ejecutar sin depuración)

2. **Se abrirá una ventana de consola negra**
3. **Verás el menú principal del sistema**

### Si aparece un error de seguridad de Windows:

1. Click en "Más información"
2. Click en "Ejecutar de todas formas"

---

## PASO 9: PRIMER USO DEL SISTEMA

### Probar las funcionalidades:

1. **Registrar una nota de prueba:**
   - Opción: 1 (Gestión de Notas)
   - Opción: 1 (Registrar nueva nota)
   - Llenar datos:
     ```
     Asignatura: Programación
     Descripción: Prueba inicial
     Calificación: 9.0
     Porcentaje: 30
     ```

2. **Verificar que se guardó:**
   - Opción: 2 (Listar notas)
   - Deberías ver la nota registrada

3. **Verificar archivo JSON:**
   - Ir a la carpeta: `bin\Debug\`
   - Buscar archivo: `notas.json`
   - Abrirlo con Bloc de notas
   - Deberías ver los datos en formato JSON

---

## PASO 10: CONFIGURAR ENVÍO DE SMS REALES (OPCIONAL)

### ¿Quieres enviar SMS reales?

El sistema ya está **100% preparado** para enviar SMS usando Twilio.

### Configuración rápida:

1. **Crear cuenta gratis en Twilio:**
   - https://www.twilio.com/try-twilio
   - $15 USD gratis para empezar

2. **Seguir la guía completa:**
   - Abrir archivo: `CONFIGURACION_TWILIO.md`
   - Seguir todos los pasos detallados
   - Configurar credenciales

3. **¡Listo para enviar SMS!**

**Si no configuras Twilio:** El sistema funcionará igual, pero los SMS serán simulados (solo se mostrarán en consola).

---

## PASO 11: UBICACIÓN DE LOS ARCHIVOS EJECUTABLES

Después de compilar, los archivos se generan en:

```
SistemaGestionAcademica\
└── bin\
    ├── Debug\
    │   ├── SistemaGestionAcademica.exe  ← Ejecutable principal
    │   ├── Newtonsoft.Json.dll
    │   ├── notas.json              ← Se crea al usar el sistema
    │   └── evaluaciones.json       ← Se crea al usar el sistema
    └── Release\
        └── SistemaGestionAcademica.exe  ← Versión optimizada
```

### Para crear versión Release (optimizada):

1. En Visual Studio, cambiar de "Debug" a "Release"
2. Menú: Compilar > Compilar solución
3. El ejecutable estará en: `bin\Release\`

---

## 🔧 SOLUCIÓN DE PROBLEMAS COMUNES

### Problema 1: "No se puede abrir el proyecto"
**Solución:**
```
1. Verificar que Visual Studio esté actualizado
2. Actualizar desde: Ayuda > Buscar actualizaciones
```

### Problema 2: "Error de compilación: Newtonsoft.Json no encontrado"
**Solución:**
```
1. Herramientas > Administrador de paquetes NuGet > Consola
2. Ejecutar: Install-Package Newtonsoft.Json -Version 13.0.3
```

### Problema 3: "El programa se cierra inmediatamente"
**Solución:**
```
1. Ejecutar con Ctrl + F5 (sin depuración)
2. La consola permanecerá abierta
```

### Problema 4: "No aparece el menú correctamente"
**Solución:**
```
1. Click derecho en la barra de título de la consola
2. Propiedades > Diseño
3. Ancho: 120
4. Alto: 30
```

### Problema 5: "Error al guardar archivos JSON"
**Solución:**
```
1. Ejecutar Visual Studio como Administrador
2. Click derecho en Visual Studio > Ejecutar como administrador
```

---

## 📁 DISTRIBUCIÓN DEL PROGRAMA

### Para compartir el programa:

1. **Compilar en modo Release:**
   ```
   Cambiar a "Release" > Compilar solución
   ```

2. **Copiar carpeta completa:**
   ```
   Copiar toda la carpeta: bin\Release\
   ```

3. **Archivos necesarios para ejecutar:**
   ```
   ✅ SistemaGestionAcademica.exe
   ✅ Newtonsoft.Json.dll
   ✅ SistemaGestionAcademica.exe.config
   ```

4. **Crear un ZIP con estos archivos**

5. **Instrucciones para el usuario final:**
   ```
   1. Descomprimir el ZIP
   2. Doble click en: SistemaGestionAcademica.exe
   3. ¡Listo!
   ```

---

## 💡 CONSEJOS ÚTILES

### Durante el desarrollo:

✅ **Guardar frecuentemente:**
   - Presiona `Ctrl + S` regularmente

✅ **Hacer copias de seguridad:**
   - Copiar carpeta completa cada cierto tiempo

✅ **Usar control de versiones:**
   - Considerar Git para versionar el código

### Durante el uso:

✅ **Backup de datos:**
   - Copiar `notas.json` y `evaluaciones.json` regularmente

✅ **No borrar archivos DLL:**
   - Necesarios para el funcionamiento

---

## ✅ VERIFICACIÓN FINAL

Marca cada punto cuando lo completes:

- [ ] Visual Studio instalado
- [ ] .NET Framework 4.7.2 instalado
- [ ] Proyecto descomprimido/copiado
- [ ] Proyecto abierto en Visual Studio
- [ ] Paquetes NuGet restaurados
- [ ] Proyecto compilado sin errores
- [ ] Programa ejecutado exitosamente
- [ ] Menú principal visible
- [ ] Nota de prueba registrada
- [ ] Archivo JSON creado

---

## 🎓 ¡LISTO PARA USAR!

Si completaste todos los pasos, el sistema está listo para usar.

**Próximos pasos:**
1. Leer el README.md para entender todas las funcionalidades
2. Explorar cada opción del menú
3. Registrar tus notas y evaluaciones reales
4. Generar reportes de rendimiento

---

## 📞 AYUDA ADICIONAL

Si tienes problemas:

1. Revisar esta guía nuevamente
2. Leer el README.md
3. Consultar documentación de Visual Studio
4. Contactar a los autores del proyecto

---

**¡Éxito con tu proyecto! 🚀**
