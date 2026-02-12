# 📱 EJEMPLOS DE USO - ENVÍO DE SMS

## Sistema de Gestión Académica

---

## 🎯 ESCENARIOS DE USO DE SMS

### 1. Recordatorio de Examen Próximo

**Situación:** Tienes un examen de Matemáticas mañana

**Acción en el sistema:**
```
Menú: 4 (Alertas y Recordatorios)
Opción: 3 (Enviar recordatorio por SMS)
Número: +593987654321
```

**SMS que recibirás:**
```
¡Tienes evaluaciones próximas! 

RECORDATORIO DE EVALUACIONES:

- Matemáticas
  Examen: Parcial 2
  Fecha: 08/02/2026
  Días restantes: 1

¡Prepárate con tiempo!
Sistema de Gestión Académica
```

---

### 2. Múltiples Evaluaciones Esta Semana

**Situación:** Tienes 3 exámenes programados

**SMS recibido:**
```
RECORDATORIO DE EVALUACIONES:

- Matemáticas
  Examen: Parcial 2
  Fecha: 08/02/2026
  Días restantes: 1

- Física
  Proyecto: Trabajo Final
  Fecha: 10/02/2026
  Días restantes: 3

- Programación
  Taller: Práctica POO
  Fecha: 12/02/2026
  Días restantes: 5

¡Prepárate con tiempo!
Sistema de Gestión Académica
```

---

### 3. Alerta de Evaluación HOY

**Situación:** Tienes un examen hoy

**SMS urgente:**
```
⚠️ ALERTA URGENTE ⚠️

¡HOY! Matemáticas - Examen: Parcial 2

No olvides:
- Llevar calculadora
- Repasar fórmulas
- Llegar 15 min antes

¡Mucho éxito!
Sistema de Gestión Académica
```

---

## 📊 ESTADÍSTICAS Y REPORTES POR SMS

### Reporte de Promedio Semanal

**Personalización:** Puedes modificar el código para enviar reportes

**Ejemplo de mensaje:**
```
📊 REPORTE SEMANAL

Promedio General: 8.5/10
Estado: APROBADO ✓

Asignaturas:
• Matemáticas: 9.0/10
• Física: 8.0/10
• Programación: 8.5/10

¡Buen rendimiento!
Continúa así.
```

---

## 🔔 ALERTAS AUTOMÁTICAS

### Configuración de Alertas Diarias

**Código para agregar en Program.cs:**

```csharp
// Al inicio del Main()
var alertas = sistemaAlertas.ObtenerAlertasProximas();
if (alertas.Count > 0)
{
    string mensaje = "Alertas del día:\n";
    foreach (var alerta in alertas)
    {
        mensaje += alerta + "\n";
    }
    
    // Enviar SMS automáticamente
    servicioNotificaciones.EnviarSMS("+593987654321", mensaje);
}
```

---

## 💡 CONSEJOS DE ESTUDIO POR SMS

**Mensaje motivacional:**
```
💡 CONSEJO DEL DÍA

📚 Organiza tu tiempo
Dedica al menos 2 horas 
diarias al estudio.

🔄 Repasa regularmente
La repetición espaciada 
mejora la memoria.

¡Tú puedes lograrlo! 💪
Sistema de Gestión Académica
```

---

## 🎓 CONFIRMACIONES DE REGISTRO

### Cuando Registras una Nota

**Posible implementación:**
```
✅ NOTA REGISTRADA

Asignatura: Matemáticas
Descripción: Parcial 1
Calificación: 8.5/10
Porcentaje: 30%

Promedio actual: 8.5/10
Estado: Aprobado ✓
```

---

## 📅 RECORDATORIOS PROGRAMADOS

### Lunes: Planificación Semanal

```
📅 INICIO DE SEMANA

Esta semana tienes:
• 2 exámenes
• 1 proyecto
• 3 tareas

Prioriza tu estudio.
¡Organiza tu tiempo!
```

### Viernes: Resumen Semanal

```
📊 RESUMEN SEMANAL

Notas registradas: 3
Promedio: 8.2/10
Evaluaciones próximas: 2

¡Buen fin de semana!
Descansa y estudia.
```

---

## 🚨 ALERTAS DE RIESGO ACADÉMICO

### Promedio Bajo

```
⚠️ ALERTA ACADÉMICA

Tu promedio en Física 
ha bajado a 5.5/10

Estado: EN RIESGO

Recomendaciones:
• Revisar material
• Consultar con profesor
• Dedicar más tiempo

¡Puedes mejorar! 💪
```

---

## 🎯 METAS Y MOTIVACIÓN

### Mensaje de Ánimo

```
🌟 ¡VAS GENIAL!

Promedio actual: 9.0/10
Posición: TOP 10%

Tu esfuerzo está 
dando resultados.

¡Sigue así! 🚀
```

---

## 🔧 PERSONALIZACIÓN DE MENSAJES

### Editar Mensajes en el Código

**Archivo:** `SistemaAlertas.cs`

**Método:** `GenerarMensajeRecordatorio()`

```csharp
public string GenerarMensajeRecordatorio()
{
    var evaluacionesProximas = gestorDatos.ObtenerEvaluacionesProximas(7);
    
    if (evaluacionesProximas.Count == 0)
        return "No tienes evaluaciones próximas. ¡Aprovecha para repasar!";

    string mensaje = "🔔 RECORDATORIO DE EVALUACIONES:\n\n";
    
    foreach (var evaluacion in evaluacionesProximas)
    {
        mensaje += $"📚 {evaluacion.Asignatura}\n";
        mensaje += $"   {evaluacion.TipoEvaluacion}: {evaluacion.Descripcion}\n";
        mensaje += $"   📅 {evaluacion.FechaEvaluacion.ToShortDateString()}\n";
        
        int dias = evaluacion.DiasRestantes();
        if (dias == 0)
            mensaje += "   ⚠️ ¡ES HOY!\n\n";
        else if (dias == 1)
            mensaje += "   ⚠️ ¡ES MAÑANA!\n\n";
        else
            mensaje += $"   ⏰ Faltan {dias} días\n\n";
    }

    mensaje += "💪 ¡Prepárate con tiempo!\n";
    mensaje += "Sistema de Gestión Académica";

    return mensaje;
}
```

---

## 📱 BUENAS PRÁCTICAS PARA SMS

### ✅ Hacer:

- ✅ Mensajes cortos (máx 160 caracteres idealmente)
- ✅ Incluir emojis para mejor lectura
- ✅ Información clara y concisa
- ✅ Llamados a la acción específicos
- ✅ Enviar en horarios apropiados (8am - 9pm)

### ❌ Evitar:

- ❌ Mensajes muy largos (se fragmentan)
- ❌ Envíos masivos innecesarios
- ❌ Información poco relevante
- ❌ Envíos en horarios inapropiados
- ❌ Usar SMS para datos sensibles

---

## 💰 OPTIMIZACIÓN DE COSTOS

### Consejos para Ahorrar:

1. **Enviar solo alertas importantes**
   - No envíes por cada acción
   - Solo eventos críticos

2. **Combinar mensajes**
   - Un SMS con múltiples alertas
   - En lugar de varios SMS separados

3. **Resúmenes diarios**
   - Un SMS por día con resumen
   - En lugar de SMS por hora

4. **Usar email para información detallada**
   - SMS para alertas urgentes
   - Email para reportes completos

---

## 🌍 MENSAJES INTERNACIONALES

### Adaptar según País

**Ecuador:**
```
¡Hola compañero!
Tienes examen mañana.
¡Dale con todo! 🇪🇨
```

**España:**
```
¡Hola tío!
Tienes examen mañana.
¡A por ello! 🇪🇸
```

**México:**
```
¡Hola compa!
Tienes examen mañana.
¡Échale ganas! 🇲🇽
```

---

## 📊 ESTADÍSTICAS DE USO

### Monitoreo en Twilio

Puedes ver en el Dashboard:
- Cuántos SMS has enviado
- Cuántos se entregaron
- Cuánto crédito queda
- Historial completo

**Acceso:**
1. Dashboard → Monitor → Logs → Messages
2. Ver tabla con todos los SMS enviados

---

## 🔐 PRIVACIDAD Y SEGURIDAD

### Protección de Datos

- 🔒 Twilio cumple con GDPR
- 🔒 Mensajes encriptados en tránsito
- 🔒 No almacena contenido permanentemente
- 🔒 Cumple con regulaciones internacionales

### Recomendaciones:

- No envíes contraseñas por SMS
- No incluyas información bancaria
- Usa para recordatorios solamente
- Respeta privacidad del usuario

---

## 🎉 EJEMPLOS CREATIVOS

### Celebración de Logros

```
🎉 ¡FELICITACIONES!

¡Aprobaste Matemáticas 
con 9.5/10!

Excelente trabajo.
¡Celebra tu éxito! 🌟

Sistema Académico
```

### Motivación Pre-Examen

```
💪 ¡LLEGÓ EL MOMENTO!

Examen de Física hoy.

Recuerda:
✓ Confía en ti
✓ Lee bien cada pregunta
✓ Administra tu tiempo

¡TÚ PUEDES! 🚀
```

---

## 📝 PLANTILLAS PERSONALIZABLES

### Variables Dinámicas

```csharp
string nombre = "Jorge";
string asignatura = "Matemáticas";
double promedio = 8.5;

string mensaje = $"Hola {nombre}! Tu promedio en {asignatura} es {promedio}/10. ¡Buen trabajo!";
```

### Resultado:
```
Hola Jorge! Tu promedio 
en Matemáticas es 8.5/10. 
¡Buen trabajo!
```

---

## 🔔 FRECUENCIA RECOMENDADA

### Alertas Diarias:
- ✅ Una vez en la mañana (8:00 AM)
- ✅ Recordatorio en la tarde (6:00 PM)

### Alertas Semanales:
- ✅ Resumen cada lunes
- ✅ Reporte cada viernes

### Alertas Urgentes:
- ✅ Evaluación el mismo día
- ✅ Promedio en riesgo
- ✅ Fecha límite próxima

---

## 🎓 CASOS DE USO AVANZADOS

### Integración con Calendario

```csharp
// Enviar SMS 24h antes de cada evaluación
foreach (var eval in gestorDatos.ObtenerEvaluaciones())
{
    if (eval.DiasRestantes() == 1)
    {
        string mensaje = $"Mañana: {eval.Asignatura} - {eval.TipoEvaluacion}";
        servicioNotificaciones.EnviarSMS(numeroUsuario, mensaje);
    }
}
```

### Sistema de Confirmación

```csharp
// Pedir confirmación de asistencia
string mensaje = "Tienes examen mañana. Responde SÍ para confirmar asistencia.";
servicioNotificaciones.EnviarSMS(numero, mensaje);
```

---

## ✅ CHECKLIST DE MEJORES PRÁCTICAS

- [ ] Mensajes claros y concisos
- [ ] Solo información relevante
- [ ] Horarios apropiados
- [ ] Emojis para mejor lectura
- [ ] Llamados a la acción
- [ ] Respetar privacidad
- [ ] Monitorear entregas
- [ ] Optimizar costos
- [ ] Personalizar contenido
- [ ] Probar antes de enviar

---

**¡Usa los SMS de forma inteligente para maximizar tu rendimiento académico! 📱📚**
