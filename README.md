# Vladimir-Corielan-Jose-Reservas-Hotel

Examen Practico Final


 
**Matrícula:** 2025-2527  


# Hotel Brisas del Este - Reservas (`frmReservas`)


## Descripción del programa
App de escritorio en Windows Forms (`frmReservas`) para el Hotel Brisas del Este (habitaciones 101 al 120). Calcula el costo de cada reserva, valida los datos con `ErrorProvider` y `MessageBox`, y lleva la cuenta de las reservas y los ingresos.

## Datos de entrada, proceso y salida

### Entradas
- **Huésped (`TxtHuesped`):** nombre de quien reserva, sin números ni símbolos y no vacío.
- **Teléfono (`txtTelefono`):** 10 dígitos (se aceptan guiones).
- **Habitación (`txtHabitacion`):** entero del `101` al `120`.
- **Tipo (`cboTipo`):** `Sencilla` (RD$ 2,000), `Doble` (RD$ 3,200) o `Suite` (RD$ 5,500) por noche.
- **Noches (`txtNoches`):** entero del `1` al `30`.

### Proceso
- Valida los campos con `ErrorProvider` y avisa si hay algún error y sea mas facil de detectar .
- Calcula el importe (tarifa × noches, con 10% de descuento desde 5 noches), el ITBIS (18%) y el total (`importe + itbis`).
- Si son más de 15 noches, pide confirmación de gerencia.
- **Registrar:** muestra los montos, suma 1 al contador, acumula el total y desactiva el botón.
- **Nueva reserva:** limpia los campos y reactiva **Registrar**, sin perder el contador ni los ingresos.

### Salida
- Importe, ITBIS y total de la reserva actual.
- Reservas realizadas e ingresos acumulados en `RD$` pesos moneda local dominicana
- Mensajes de `MessageBox` y marcas de `ErrorProvider` cuando hay datos malos.

## Capturas de pantalla

### Estado inicial / formulario
<img width="1110" height="593" alt="image" src="https://github.com/user-attachments/assets/830a325b-37cd-4996-af54-702ed341eda5" />

### Validación con ErrorProvider y alertas
<img width="1265" height="631" alt="image" src="https://github.com/user-attachments/assets/66be7ece-64b7-4885-bba4-5d6baeee771e" />


### Reserva registrada y acumulados
<img width="1341" height="648" alt="image" src="https://github.com/user-attachments/assets/b4522fa7-c635-4784-8ee4-d40f63035c06" />

<img width="1322" height="663" alt="image" src="https://github.com/user-attachments/assets/d297b54b-50dd-4cb9-8821-047150f0b94d" />

### Confirmación de la gerencia  si pasa de mas de 15 noches de estadía 

<img width="1181" height="616" alt="image" src="https://github.com/user-attachments/assets/acbafded-6cb2-43ad-8dda-d27b34843bec" />


