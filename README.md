# Control de Inventario

## Nombre

Julio Cesar Evangelista Guillen

## Matrícula

2026-1599

## Descripción

Este programa fue desarrollado en C# (Windows Forms) para controlar el inventario de un producto. Permite registrar sus datos, aplicar entradas y salidas de unidades, y calcular automáticamente la existencia actual y el valor del inventario.

## Datos de Entrada

- Código del producto
- Nombre del producto
- Costo
- Existencia
- Mínimo
- Movimiento (cantidad)
- Tipo de movimiento: Entrada o Salida

## Proceso

- Valida que el código tenga exactamente 3 dígitos.
- Valida que el producto no esté vacío.
- Valida que el costo sea un decimal mayor que 0.
- Valida que la existencia sea un entero de 0 en adelante.
- Valida que el mínimo sea un entero mayor que 0.
- Valida que el movimiento sea un entero mayor que 0.
- Una salida no puede superar la existencia.
- Pide confirmación antes de aplicar una salida.
- Avisa que el producto se debe reponer cuando la existencia es menor o igual al mínimo.
- Calcula Valor del Inventario = Existencia × Costo.

## Salida

Existencia actual, valor del inventario y mensajes de alerta.

## Capturas

### Prueba con el producto Aceite (código 102)

<img width="932" height="501" alt="{B53AC838-1C49-4004-81BE-DC73D469C7A8}" src="https://github.com/user-attachments/assets/4f67a177-b161-4da1-a805-3be514a907f5" />

<img width="935" height="490" alt="{32EC2A2F-41A7-4119-B825-146CCF4D7081}" src="https://github.com/user-attachments/assets/28524571-5b73-4ffb-87ba-bb63b878dad5" />

### Registro con datos incorrectos

<img width="943" height="498" alt="{8F9958FF-7040-49CA-B384-5F64263432BA}" src="https://github.com/user-attachments/assets/51dfa1ae-72fb-46cd-8a00-e30b6135fd3e" />

<img width="940" height="502" alt="{EB95B3C6-82D5-4972-AEE9-219DFE731291}" src="https://github.com/user-attachments/assets/16415fbc-7750-406c-8ab8-e59991eda67e" />

### Entrada de 5 unidades



### Confirmación antes de sacar unidades

<img width="939" height="497" alt="{74DC021A-9314-4B76-9DE0-26021C60A968}" src="https://github.com/user-attachments/assets/f1b24355-3574-46d4-a26c-600ed1ee58e9" />

### Intento de sacar más de lo que hay

<img width="937" height="496" alt="{5276FDB7-3DAE-4854-9E0D-11FC5074AEF1}" src="https://github.com/user-attachments/assets/9d6f77b7-bf86-4c81-a955-d07b77e5bcfd" />

### Alerta de reposición

<img width="935" height="495" alt="{745476B5-6D9F-4152-819C-0F34573F9B30}" src="https://github.com/user-attachments/assets/8d0a14e9-ba72-4e68-9f60-4bbb2dc45ab5" />
