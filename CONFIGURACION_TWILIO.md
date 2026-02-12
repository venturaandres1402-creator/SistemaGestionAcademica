# 📱 GUÍA DE CONFIGURACIÓN DE TWILIO PARA SMS REALES

## Sistema de Gestión Académica

---

## 🎯 OBJETIVO

Configurar Twilio para que el Sistema de Gestión Académica pueda enviar SMS REALES a tu teléfono móvil.

---

## 📋 REQUISITOS PREVIOS

✅ Conexión a Internet  
✅ Tarjeta de crédito/débito (para verificación - Twilio da crédito gratis)  
✅ Número de teléfono móvil para verificación  
✅ Correo electrónico  

---

## PASO 1: CREAR CUENTA EN TWILIO (GRATIS)

### 1.1 Registrarse

1. Ve a: **https://www.twilio.com/try-twilio**
2. Click en **"Sign up"** (Registrarse)
3. Llenar el formulario:
   ```
   Email: tu_email@gmail.com
   Contraseña: [crear contraseña segura]
   ```
4. Click en **"Start your free trial"**

### 1.2 Verificar Email

1. Revisa tu correo electrónico
2. Click en el enlace de verificación
3. Serás redirigido al dashboard de Twilio

### 1.3 Verificar Número de Teléfono

1. Ingresa tu número de teléfono móvil:
   ```
   Ejemplo Ecuador: +593987654321
   Formato: +[código país][número sin 0 inicial]
   ```
2. Recibirás un código SMS de verificación
3. Ingresa el código en Twilio
4. Click en **"Submit"**

### 1.4 Configurar Cuenta

Twilio te preguntará:
- ¿Para qué usarás Twilio? → **"Notifications, Alerts"**
- ¿Qué quieres construir? → **"Other"**
- ¿Lenguaje de programación? → **"C# / .NET"**

---

## PASO 2: OBTENER CREDENCIALES

### 2.1 Ir al Dashboard

1. Después del registro, verás el **Dashboard de Twilio**
2. En la parte superior derecha, busca:

```
╔═══════════════════════════════════════════════════╗
║  Account Info                                     ║
║  ───────────────────────────────────────────────  ║
║  Account SID: ACxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx  ║
║  Auth Token:  [Show] ●●●●●●●●●●●●●●●●●●●●●●●●●  ║
╚═══════════════════════════════════════════════════╝
```

### 2.2 Copiar Credenciales

1. **Account SID:**
   - Copiar el código completo (empieza con "AC")
   - Ejemplo: `ACa1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6`

2. **Auth Token:**
   - Click en **"Show"** (ícono de ojo)
   - Copiar el token completo
   - Ejemplo: `1234567890abcdef1234567890abcdef`

### 2.3 Guardar Credenciales

**IMPORTANTE:** Guarda estas credenciales en un lugar seguro. Las necesitarás para configurar el proyecto.

---

## PASO 3: OBTENER NÚMERO DE TELÉFONO TWILIO

### 3.1 Solicitar Número

1. En el menú lateral, click en **"Phone Numbers"**
2. Click en **"Get a number"** o **"Get your first Twilio phone number"**
3. Twilio te asignará automáticamente un número
4. Click en **"Choose this number"**

### 3.2 Verificar Número Asignado

Tu número será algo como:
```
+1 (555) 123-4567     (USA)
+44 7700 900123       (UK)
```

**Formato E.164:** `+15551234567`

Este es el número DESDE el cual se enviarán los SMS.

---

## PASO 4: VERIFICAR CRÉDITO GRATIS

### 4.1 Revisar Balance

1. En el Dashboard, busca:
   ```
   Trial Balance: $15.00
   ```

2. Este crédito es GRATIS y te permite:
   - Enviar aproximadamente 500 SMS
   - Suficiente para probar y usar el sistema

### 4.2 Limitaciones de Cuenta Trial

⚠️ **IMPORTANTE:** En modo trial:
- Solo puedes enviar SMS a números verificados
- Debes verificar cada número que quieras recibir SMS

### 4.3 Verificar Números Adicionales

Para recibir SMS en otros números:

1. Dashboard → **"Phone Numbers"** → **"Verified Caller IDs"**
2. Click en **"Add a new number"**
3. Ingresar número de teléfono
4. Recibir código de verificación
5. Confirmar código

---

## PASO 5: CONFIGURAR EL PROYECTO

### 5.1 Abrir ServicioNotificaciones.cs

En Visual Studio:
1. Abrir: `ServicioNotificaciones.cs`
2. Buscar las líneas:

```csharp
private string twilioAccountSid = "TU_ACCOUNT_SID_AQUI";
private string twilioAuthToken = "TU_AUTH_TOKEN_AQUI";
private string twilioPhoneNumber = "+1234567890";
```

### 5.2 Reemplazar con tus Credenciales

```csharp
private string twilioAccountSid = "ACa1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6";  // Tu Account SID
private string twilioAuthToken = "1234567890abcdef1234567890abcdef";     // Tu Auth Token
private string twilioPhoneNumber = "+15551234567";                        // Tu número Twilio
```

### 5.3 Guardar Cambios

Presiona `Ctrl + S` para guardar el archivo.

---

## PASO 6: INSTALAR PAQUETE NUGET TWILIO

### Método 1: Administrador de Paquetes (Interfaz Gráfica)

1. En Visual Studio:
   - Click derecho en el proyecto
   - **"Administrar paquetes NuGet"**
   
2. En la pestaña **"Examinar"**:
   - Buscar: `Twilio`
   - Seleccionar: **Twilio** (el paquete oficial)
   - Versión: 6.18.0 o superior
   - Click en **"Instalar"**

3. Aceptar cambios cuando aparezca el diálogo

### Método 2: Consola del Administrador de Paquetes

1. Menú: **Herramientas** → **Administrador de paquetes NuGet** → **Consola**

2. Ejecutar:
   ```
   Install-Package Twilio
   ```

3. Esperar a que se instale (puede tardar 1-2 minutos)

### Verificar Instalación

En el Explorador de Soluciones, expandir **"Referencias"**.  
Deberías ver: `Twilio`

---

## PASO 7: COMPILAR Y PROBAR

### 7.1 Compilar el Proyecto

1. Menú: **Compilar** → **Recompilar solución**
2. Verificar que compile sin errores

### 7.2 Ejecutar el Sistema

1. Presionar **F5** para ejecutar
2. Navegar al menú de alertas:
   ```
   Opción: 4 (Alertas y Recordatorios)
   Opción: 3 (Enviar recordatorio por SMS)
   ```

### 7.3 Enviar SMS de Prueba

1. Ingresar número de teléfono verificado:
   ```
   Formato internacional: +593987654321
   ```

2. El sistema enviará el SMS

3. ¡Deberías recibir el mensaje en tu teléfono!

---

## 📱 FORMATOS DE NÚMEROS TELEFÓNICOS

### Formato E.164 (Requerido por Twilio)

Todos los números deben estar en formato E.164:

```
+[código país][número sin 0 inicial]
```

### Ejemplos por País:

| País     | Número Local    | Formato E.164    |
|----------|-----------------|------------------|
| Ecuador  | 0987654321      | +593987654321    |
| USA      | (555) 123-4567  | +15551234567     |
| México   | 55 1234 5678    | +525512345678    |
| Colombia | 300 123 4567    | +573001234567    |
| Perú     | 987 654 321     | +51987654321     |
| España   | 612 34 56 78    | +34612345678     |

### Validación en el Sistema

El sistema validará automáticamente que el número:
- Empiece con `+`
- Tenga entre 10 y 15 dígitos
- Esté en formato E.164

---

## 💰 COSTOS Y LÍMITES

### Cuenta Trial (Gratis)

✅ **Crédito inicial:** $15.00 USD  
✅ **Costo por SMS:** ~$0.0075 USD (varía por país)  
✅ **Cantidad aproximada:** ~2000 SMS  
✅ **Validez:** No expira mientras la cuenta esté activa  

### Limitaciones Trial

⚠️ Solo números verificados pueden recibir SMS  
⚠️ Mensaje incluye "Sent from your Twilio trial account"  

### Actualizar a Cuenta Paga (Opcional)

Para enviar a cualquier número sin restricciones:

1. Dashboard → **"Upgrade"**
2. Agregar método de pago
3. ¡Sin SMS de prueba en los mensajes!
4. Enviar a cualquier número

---

## 🔧 SOLUCIÓN DE PROBLEMAS

### Error: "The number +593XXXXXXXX is unverified"

**Problema:** Intentas enviar a un número no verificado en modo trial.

**Solución:**
1. Dashboard → Phone Numbers → Verified Caller IDs
2. Verificar el número destino

---

### Error: "Authentication Error - No credentials provided"

**Problema:** Credenciales no configuradas o incorrectas.

**Solución:**
1. Verificar que copiaste bien Account SID y Auth Token
2. NO incluir espacios ni caracteres extra
3. Usar las credenciales del Dashboard actual

---

### Error: "Invalid 'To' Phone Number"

**Problema:** Formato de número incorrecto.

**Solución:**
1. Usar formato E.164: `+593987654321`
2. Incluir el símbolo `+`
3. No usar espacios, guiones ni paréntesis

---

### Error: "Insufficient credit"

**Problema:** Se acabó el crédito.

**Solución:**
1. Dashboard → Billing
2. Agregar crédito o actualizar a cuenta paga

---

### SMS no llega

**Posibles causas:**
1. **Número bloqueado por operadora**
   - Algunos operadores bloquean SMS de servicios internacionales
   
2. **Demora en red**
   - Esperar hasta 5 minutos
   
3. **Número incorrecto**
   - Verificar formato E.164

**Solución:**
1. Revisar Dashboard → Monitor → Logs → Messages
2. Verificar estado del mensaje
3. Intentar con otro número

---

## 📊 MONITOREO DE MENSAJES

### Ver Historial de SMS

1. Dashboard → **"Monitor"** → **"Logs"** → **"Messages"**

2. Verás tabla con:
   ```
   To          | From         | Status    | Date
   +593XXXXXX  | +1555XXXXX   | delivered | Feb 7, 2026
   ```

### Estados Posibles:

- ✅ **delivered** - Entregado exitosamente
- ⏳ **sent** - Enviado, esperando confirmación
- ⏳ **queued** - En cola de envío
- ❌ **failed** - Falló el envío
- ❌ **undelivered** - No se pudo entregar

---

## 🔐 SEGURIDAD

### Proteger tus Credenciales

⚠️ **NUNCA** compartas tus credenciales  
⚠️ **NUNCA** las subas a GitHub público  
⚠️ **NUNCA** las incluyas en capturas de pantalla  

### Buenas Prácticas:

1. **Usar variables de entorno:**
   ```csharp
   string accountSid = Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID");
   ```

2. **Usar archivo de configuración separado:**
   ```xml
   <appSettings>
     <add key="TwilioAccountSid" value="ACxxxx" />
   </appSettings>
   ```

3. **No versionar credenciales:**
   - Agregar a `.gitignore`

---

## 📞 SOPORTE DE TWILIO

### Documentación Oficial:

- **Guía rápida C#:** https://www.twilio.com/docs/sms/quickstart/csharp
- **API Reference:** https://www.twilio.com/docs/libraries/csharp
- **FAQs:** https://support.twilio.com/

### Soporte:

- **Email:** help@twilio.com
- **Chat:** Disponible en el Dashboard
- **Documentos:** https://www.twilio.com/docs

---

## ✅ CHECKLIST DE VERIFICACIÓN

Antes de enviar tu primer SMS, verifica:

- [ ] Cuenta de Twilio creada
- [ ] Email verificado
- [ ] Número de teléfono verificado
- [ ] Account SID copiado
- [ ] Auth Token copiado
- [ ] Número Twilio obtenido
- [ ] Credenciales configuradas en el código
- [ ] Paquete NuGet Twilio instalado
- [ ] Proyecto compilado sin errores
- [ ] Número destino verificado (si estás en trial)

---

## 🎉 ¡PRUEBA FINAL!

### Envía tu Primer SMS Real:

1. **Ejecutar el programa**
2. **Ir a:** Menú 4 → Opción 3
3. **Ingresar tu número:** +593XXXXXXXXX
4. **Esperar confirmación**
5. **¡Revisar tu teléfono!** 📱

---

## 🌟 CONSEJOS ADICIONALES

### Personalizar Mensajes

Puedes modificar el contenido en `SistemaAlertas.cs`:

```csharp
public string GenerarMensajeRecordatorio()
{
    // Personaliza aquí el mensaje
    string mensaje = "¡Hola estudiante! ...";
    return mensaje;
}
```

### Programar Envíos Automáticos

Para enviar SMS automáticamente cada día:
1. Usar Windows Task Scheduler
2. Ejecutar el programa a cierta hora
3. Automatizar el envío

---

## 🎓 CONCLUSIÓN

¡Felicidades! Ahora tu Sistema de Gestión Académica puede enviar SMS REALES.

**Usos recomendados:**
- Recordatorios de exámenes
- Alertas de evaluaciones próximas
- Notificaciones de promedios bajos
- Confirmaciones de registro de notas

---

**¡Éxito con tu proyecto! 📚📱**

---

**Última actualización:** Febrero 2026  
**Versión Twilio:** 6.18.0  
**Compatible con:** .NET Framework 4.7.2+
