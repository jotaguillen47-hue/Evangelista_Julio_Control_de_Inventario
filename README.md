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

### Caso de Prueba 

## Salida
<img width="936" height="497" alt="{323D4933-07B3-4754-B21C-E151EBBD1143}" src="https://github.com/user-attachments/assets/9b71a31e-1411-496e-b445-decdd070fa35" />


## Entrada
<img width="937" height="497" alt="{84F7F2BB-820F-4D70-BB19-DF5A4B69F4EC}" src="https://github.com/user-attachments/assets/620d5d15-b0f9-41e3-8cab-5527bacabbd1" />


### Registro con datos incorrectos

<img width="940" height="496" alt="{C3A07C70-7901-4D6C-B670-D8A41BE4496F}" src="https://github.com/user-attachments/assets/c98d0938-df68-4c4a-9744-3866068ac2dd" />


<img width="933" height="493" alt="{50BED527-BB96-4EA5-ACEB-2FF7518388AD}" src="https://github.com/user-attachments/assets/28a8b174-04f4-47bc-93a1-2fdab8b7da73" />



### Confirmación antes de sacar unidades

<img width="934" height="493" alt="{B845F74D-1688-406E-AD02-C65793ECA41C}" src="https://github.com/user-attachments/assets/63ee0879-b49a-481b-b0d3-419924cffb74" />


### Intento de sacar más de lo que hay

<img width="935" height="498" alt="{060473F8-862B-4053-9CF1-9A1FCA7C4D49}" src="https://github.com/user-attachments/assets/84de9329-8871-44dd-8a18-b2e4954d3b6d" />


### Alerta de reposición

<img width="934" height="495" alt="{6DCAF501-38C7-4880-9CD8-41EF36999DC3}" src="https://github.com/user-attachments/assets/56d1b56e-f523-4698-948b-5873217701f5" />

### salir del programa
<img width="936" height="491" alt="{AB1004E2-69D1-477F-9E50-AC464A77B10A}" src="https://github.com/user-attachments/assets/5a9933a6-64f3-4bf9-a2b8-b16acff35458" />


