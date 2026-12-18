# Control de Inventario

## Nombre

Julio Evangelista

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

Existencia actual, valor del inventario y mensajes de alerta (Error, Warning, Question e Information).

## Capturas

### Producto registrado

![Producto registrado](capturas/producto-registrado.png)

### Campos inválidos

![Campos inválidos](capturas/campos-invalidos.png)

### Entrada aplicada

![Entrada aplicada](capturas/entrada.png)

### Salida con confirmación

![Salida con confirmación](capturas/salida-confirmacion.png)

### Salida mayor que la existencia

![Salida mayor que la existencia](capturas/salida-error.png)

### Producto por reponer

![Producto por reponer](capturas/reponer.png)
