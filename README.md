# Gimnasio FitZona - Inscripción

**Nombre:** Daniel Livari Sanchez
**Matrícula:** 2025-3676
**Profesor:** Gamalier Reyes del Carmen
**Materia:** Programación Básica

## Descripción del programa

Sirve para inscribir clientes en el gimnasio FitZona y calcular cuánto debe pagar cada cliente al mes, así se evitan los errores que se cometían cuando se hacía en papel.

El formulario usa Panel y GroupBox para organizar los controles. El cliente escribe sus datos, elige un plan, los servicios que quiere y la forma de pago, y el programa muestra el total.

## Datos de entrada

- Nombre completo
- Teléfono
- Edad (de 14 a 80 años)
- Plan: Básico (RD$ 1,200), Estándar (RD$ 1,800) o Premium (RD$ 2,500)
- Servicios adicionales: Entrenador personal (RD$ 1,000), Casillero (RD$ 300) y Clases de spinning (RD$ 500)
- Forma de pago: Efectivo (5 % de descuento), Tarjeta (3 % de recargo) o Transferencia (sin cambio)

## Proceso

1. Se revisa que el nombre y el teléfono no estén vacíos y que se haya elegido un plan y una forma de pago.
2. Se calcula el subtotal: `plan + servicios adicionales`.
3. Si paga en efectivo se calcula el descuento del 5 %. Si paga con tarjeta se calcula el recargo del 3 %.
4. Se calcula el total: `subtotal - descuento + recargo`.

## Salida

El programa muestra en el resumen el subtotal, el descuento, el recargo y el total a pagar, todos con dos decimales.

Ejemplo: plan Estándar con casillero y spinning pagado en efectivo.

- Subtotal: RD$ 2,600.00
- Descuento: RD$ 130.00
- Recargo: RD$ 0.00
- Total a pagar: RD$ 2,470.00

## Cómo funciona el formulario

- Los servicios están deshabilitados hasta que se elige un plan.
- El resumen está oculto hasta que se hace un cálculo válido.
- Si falta algún dato, sale un mensaje de validación.
- El botón Limpiar deja el formulario como al inicio.
- El botón Salir pregunta si de verdad se quiere salir.

## Capturas

### Estado inicial
![Estado inicial](capturas/estado-inicial.png)

### Cálculo realizado
![Cálculo realizado](capturas/calculo-realizado.png)

### Mensaje de validación
![Mensaje de validación](capturas/validacion.png)

## Cómo ejecutarlo

Abrir el proyecto en Visual Studio y presionar F5.
