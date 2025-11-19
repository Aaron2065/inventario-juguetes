export interface Product {
  id?: number;
  nombre: string;
  descripcion?: string;
  restriccionEdad?: number | null;
  compania: string;
  precio: number;
  imagen?: string | null;
}
