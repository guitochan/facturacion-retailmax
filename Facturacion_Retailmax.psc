Algoritmo Facturacion_Retailmax
	Definir codigo, nombProduc Como Caracter
	Definir cant, numProductos Como Entero
	Definir precioUnitario, subTotalProducto, totalBruto, montoDescuento, montoIGV, totalFinal Como Real
	
	Repetir
		Escribir "Codigo del Producto (0 para finalizar): "
		Leer codigo
		
		Si codigo <> "0" Entonces
			Escribir "Nombre del producto: "
			Leer nombProduc
			Escribir "Ingrese la cantidad requerida: "
			Leer cant
			Escribir "Precio Unitario: "
			Leer precioUnitario
			
			subTotalProducto = CalcularSubtotal(cant, precioUnitario)
			totalBruto = totalBruto + subTotalProducto
			numProductos = numProductos + 1
			
			Escribir "Subtotal: S/." subTotalProducto
		FinSi
		
	Hasta Que codigo = "0"
	
	montoDescuento = CalcularDescuento(totalBruto)
	montoIGV = CalcularIGV(totalBruto - montoDescuento)
	totalFinal = (totalBruto - montoDescuento) + montoIGV
	
	MostrarTicket(numProductos, totalBruto, montoDescuento, montoIGV, totalFinal)
	
FinAlgoritmo

Funcion subtotal <- CalcularSubtotal(cantidad, prcUnit)
	subtotal = cantidad * prcUnit
FinFuncion

Funcion descuento <- CalcularDescuento(montoTotal)
	Si montoTotal > 300 Entonces
		descuento = montoTotal * 0.10
	SiNo
		Si montoTotal > 150 Entonces
			descuento = montoTotal * 0.05
		SiNo
			descuento = 0
		FinSi
	FinSi
FinFuncion

Funcion igv <- CalcularIGV(monto_Total)
	igv = monto_Total * 0.18
FinFuncion

Funcion MostrarTicket(_numProductos, _totalBruto, _montoDescuento, _montoIGV, _totalFinal)
	Escribir "============================================================="
	Escribir "============== TICKET DE COMPRA - RETAILMAX ================="
	Escribir "============================================================="
	Escribir "Productos Comprados: " _numProductos
	Escribir "Sub-Total Bruto: S/." _totalBruto
	Escribir "Descuento Aplicado: S/." _montoDescuento
	Escribir "IGV (18%): S/." _montoIGV
	Escribir "============================================================="
	Escribir "Total a Pagar: " _totalFinal
	
FinFuncion
	