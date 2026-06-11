export interface ItemDetalle {
  productoId: number;
  cantidad: number;
  precioUnitario: number; // Viene de la tabla Producto
  subtotal: number;       // Calculado: cantidad * precioUnitario
}