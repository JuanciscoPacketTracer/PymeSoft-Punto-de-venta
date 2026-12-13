# -*- coding: utf-8 -*-
"""Generate the PymeSoft inventory seed from the supplied product list."""
from pathlib import Path

CATEGORIES = {
    "SABRITAS_BOTANAS": 1,
    "GALLETAS": 2,
    "PANES": 3,
    "VERDURAS": 4,
    "FRITURAS_MANDADO": 5,
    "NEVERA_HELADOS": 6,
    "BEBIDAS": 7,
    "DULCES": 8,
    "CIGARROS_OTROS": 9,
}

# (product name, category code, brand, [(presentation, sale unit id, content qty, content unit id)])
U = {
    "PIEZA": 1, "KILO": 2, "GRAMO": 3, "CIEN_GRAMOS": 4, "LITRO": 5,
    "MILILITRO": 6, "PAQUETE": 7, "ROLLO": 8, "CAJETILLA": 9,
    "BOLSA": 10, "CAJA": 11, "BOTELLA": 12, "LATA": 13, "VASO": 14,
    "TAPA": 15, "FRASCO": 16, "BARRA": 17, "SOBRE": 18,
}

PRODUCTS = [
    # 1. Sabritas y Botanas
    ("Papas Sabritas Original", "SABRITAS_BOTANAS", "Sabritas", [
        ("Bolsa 45 g", "PIEZA", 45, "GRAMO"), ("Bolsa 105 g", "PIEZA", 105, "GRAMO")]),
    ("Papas Sabritas Adobadas", "SABRITAS_BOTANAS", "Sabritas", [
        ("Bolsa 45 g", "PIEZA", 45, "GRAMO"), ("Bolsa 105 g", "PIEZA", 105, "GRAMO")]),
    ("Doritos Nacho", "SABRITAS_BOTANAS", "Doritos", [
        ("Bolsa 62 g", "PIEZA", 62, "GRAMO"), ("Bolsa 120 g", "PIEZA", 120, "GRAMO")]),
    ("Doritos Flamin Hot", "SABRITAS_BOTANAS", "Doritos", [
        ("Bolsa 62 g", "PIEZA", 62, "GRAMO"), ("Bolsa 120 g", "PIEZA", 120, "GRAMO")]),
    ("Cheetos Torciditos", "SABRITAS_BOTANAS", "Cheetos", [
        ("Bolsa 52 g", "PIEZA", 52, "GRAMO"), ("Bolsa 110 g", "PIEZA", 110, "GRAMO")]),
    ("Cheetos Bolitas", "SABRITAS_BOTANAS", "Cheetos", [
        ("Bolsa 52 g", "PIEZA", 52, "GRAMO"), ("Bolsa 110 g", "PIEZA", 110, "GRAMO")]),
    ("Fritos Limón y Sal", "SABRITAS_BOTANAS", "Fritos", [
        ("Bolsa 55 g", "PIEZA", 55, "GRAMO")]),
    ("Ruffles Queso", "SABRITAS_BOTANAS", "Ruffles", [
        ("Bolsa 55 g", "PIEZA", 55, "GRAMO"), ("Bolsa 120 g", "PIEZA", 120, "GRAMO")]),
    ("Chicharrones Sabritas", "SABRITAS_BOTANAS", "Sabritas", [
        ("Bolsa 55 g", "PIEZA", 55, "GRAMO")]),
    ("Cacahuates Japoneses", "SABRITAS_BOTANAS", "Sabritas", [
        ("Bolsa 55 g", "PIEZA", 55, "GRAMO"), ("Bolsa 100 g", "PIEZA", 100, "GRAMO")]),
    ("Cacahuates Enchilados", "SABRITAS_BOTANAS", "Sabritas", [
        ("Bolsa 55 g", "PIEZA", 55, "GRAMO")]),

    # 2. Galletas
    ("Galletas Marías", "GALLETAS", "Marías", [
        ("Paquete 144 g", "PIEZA", 144, "GRAMO"), ("Rollo", "ROLLO", None, None)]),
    ("Galletas Emperador Chocolate", "GALLETAS", "Emperador", [
        ("Paquete 91 g", "PIEZA", 91, "GRAMO")]),
    ("Galletas Emperador Vainilla", "GALLETAS", "Emperador", [
        ("Paquete 91 g", "PIEZA", 91, "GRAMO")]),
    ("Galletas Chokis", "GALLETAS", "Chokis", [
        ("Paquete 90 g", "PIEZA", 90, "GRAMO")]),
    ("Galletas Oreo", "GALLETAS", "Oreo", [
        ("Paquete 114 g", "PIEZA", 114, "GRAMO")]),
    ("Galletas Principe", "GALLETAS", "Principe", [
        ("Paquete 95 g", "PIEZA", 95, "GRAMO")]),
    ("Galletas Saladas / Crackers", "GALLETAS", "Crackers", [
        ("Paquete 120 g", "PIEZA", 120, "GRAMO")]),
    ("Galletas Animalitos", "GALLETAS", "Animalitos", [
        ("Bolsa 200 g", "PIEZA", 200, "GRAMO")]),
    ("Galletas Surtido Rico", "GALLETAS", "Surtido Rico", [
        ("Caja 500 g", "PIEZA", 500, "GRAMO")]),

    # 3. Panes
    ("Pan Blanco Bimbo", "PANES", "Bimbo", [
        ("Bolsa 680 g", "PIEZA", 680, "GRAMO")]),
    ("Pan Integral Bimbo", "PANES", "Bimbo", [
        ("Bolsa 680 g", "PIEZA", 680, "GRAMO")]),
    ("Pan Dulce Surtido", "PANES", None, [
        ("Pieza individual", "PIEZA", None, None)]),
    ("Conchas", "PANES", None, [
        ("Pieza individual", "PIEZA", None, None)]),
    ("Donas Azucaradas", "PANES", None, [
        ("Pieza", "PIEZA", None, None), ("Paquete 2 piezas", "PIEZA", 2, "PIEZA")]),
    ("Roles de Canela", "PANES", None, [
        ("Paquete 2 piezas", "PIEZA", 2, "PIEZA")]),
    ("Pan para Hot Dog", "PANES", "Bimbo", [
        ("Paquete 8 piezas", "PIEZA", 8, "PIEZA")]),
    ("Pan para Hamburguesa", "PANES", "Bimbo", [
        ("Paquete 8 piezas", "PIEZA", 8, "PIEZA")]),
    ("Tortillas de Harina", "PANES", None, [
        ("Paquete 10 piezas", "PIEZA", 10, "PIEZA")]),

    # 4. Verduras
    ("Jitomate", "VERDURAS", None, [
        ("A granel (kilo)", "KILO", None, None), ("Pieza", "PIEZA", None, None)]),
    ("Cebolla Blanca", "VERDURAS", None, [
        ("A granel (kilo)", "KILO", None, None), ("Pieza", "PIEZA", None, None)]),
    ("Papa Blanca", "VERDURAS", None, [
        ("A granel (kilo)", "KILO", None, None)]),
    ("Zanahoria", "VERDURAS", None, [
        ("A granel (kilo)", "KILO", None, None)]),
    ("Chile Serrano", "VERDURAS", None, [
        ("Kilo", "KILO", None, None), ("100 g", "CIEN_GRAMOS", 100, "GRAMO")]),
    ("Chile Jalapeño", "VERDURAS", None, [
        ("Kilo", "KILO", None, None), ("100 g", "CIEN_GRAMOS", 100, "GRAMO")]),
    ("Limón", "VERDURAS", None, [
        ("Kilo", "KILO", None, None), ("Pieza", "PIEZA", None, None)]),
    ("Aguacate", "VERDURAS", None, [
        ("Pieza", "PIEZA", None, None), ("Kilo", "KILO", None, None)]),
    ("Repollo", "VERDURAS", None, [("Pieza", "PIEZA", None, None)]),
    ("Lechuga", "VERDURAS", None, [("Pieza", "PIEZA", None, None)]),
    ("Pepino", "VERDURAS", None, [("Pieza", "PIEZA", None, None)]),

    # 5. Frituras y Mandado
    ("Chicharrones de Harina", "FRITURAS_MANDADO", None, [
        ("Bolsa 100 g", "PIEZA", 100, "GRAMO"), ("Bolsa 200 g", "PIEZA", 200, "GRAMO")]),
    ("Frituras de Maíz", "FRITURAS_MANDADO", None, [
        ("Bolsa 100 g", "PIEZA", 100, "GRAMO")]),
    ("Avena Quaker", "FRITURAS_MANDADO", "Quaker", [
        ("Bolsa 400 g", "PIEZA", 400, "GRAMO"), ("Bolsa 800 g", "PIEZA", 800, "GRAMO")]),
    ("Arroz", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Frijol Pinto", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Azúcar", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Sal", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Aceite Vegetal", "FRITURAS_MANDADO", None, [
        ("Botella 900 ml", "PIEZA", 900, "MILILITRO"), ("Botella 1 L", "PIEZA", 1, "LITRO")]),
    ("Harina de Maíz Maseca", "FRITURAS_MANDADO", "Maseca", [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Harina de Trigo", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),
    ("Latas de Atún en Agua", "FRITURAS_MANDADO", None, [
        ("Lata 140 g", "PIEZA", 140, "GRAMO")]),
    ("Latas de Atún en Aceite", "FRITURAS_MANDADO", None, [
        ("Lata 140 g", "PIEZA", 140, "GRAMO")]),
    ("Sardinas", "FRITURAS_MANDADO", None, [
        ("Lata 120 g", "PIEZA", 120, "GRAMO")]),
    ("Frijoles Refritos Lata", "FRITURAS_MANDADO", None, [
        ("Lata 430 g", "PIEZA", 430, "GRAMO")]),
    ("Sopa Maruchan", "FRITURAS_MANDADO", "Maruchan", [
        ("Vaso 64 g", "PIEZA", 64, "GRAMO")]),
    ("Leche Entera", "FRITURAS_MANDADO", None, [
        ("Tetrapack 1 L", "PIEZA", 1, "LITRO")]),
    ("Huevo", "FRITURAS_MANDADO", None, [
        ("Tapa 30 piezas", "PIEZA", 30, "PIEZA"), ("Kilo", "KILO", None, None)]),
    ("Café Soluble", "FRITURAS_MANDADO", None, [
        ("Frasco 100 g", "PIEZA", 100, "GRAMO"), ("Frasco 200 g", "PIEZA", 200, "GRAMO")]),
    ("Papel Higiénico", "FRITURAS_MANDADO", None, [
        ("Paquete 4 rollos", "PIEZA", 4, "ROLLO")]),
    ("Jabón de Baño", "FRITURAS_MANDADO", None, [
        ("Barra 150 g", "PIEZA", 150, "GRAMO")]),
    ("Detergente", "FRITURAS_MANDADO", None, [
        ("Bolsa 1 kg", "PIEZA", 1, "KILO")]),

    # 6. Nevera y Helados
    ("Paleta Magnum Clásica", "NEVERA_HELADOS", "Magnum", [
        ("Pieza 80 ml", "PIEZA", 80, "MILILITRO")]),
    ("Paleta Magnum Almendras", "NEVERA_HELADOS", "Magnum", [
        ("Pieza 80 ml", "PIEZA", 80, "MILILITRO")]),
    ("Paleta Cornetto", "NEVERA_HELADOS", "Cornetto", [
        ("Pieza 100 ml", "PIEZA", 100, "MILILITRO")]),
    ("Paleta Solero", "NEVERA_HELADOS", "Solero", [
        ("Pieza 90 ml", "PIEZA", 90, "MILILITRO")]),
    ("Helado Holanda Bote", "NEVERA_HELADOS", "Holanda", [
        ("Bote 1 L", "PIEZA", 1, "LITRO")]),
    ("Helado Nestlé Bote", "NEVERA_HELADOS", "Nestlé", [
        ("Bote 1 L", "PIEZA", 1, "LITRO")]),
    ("Paleta de Hielo Surtida", "NEVERA_HELADOS", None, [
        ("Pieza 70 ml", "PIEZA", 70, "MILILITRO")]),
    ("Paleta de Leche Surtida", "NEVERA_HELADOS", None, [
        ("Pieza 70 ml", "PIEZA", 70, "MILILITRO")]),
    ("Bolis / Hielitos", "NEVERA_HELADOS", None, [
        ("Bolsa individual", "PIEZA", None, None)]),

    # 7. Bebidas
    ("Coca-Cola", "BEBIDAS", "Coca-Cola", [
        ("Lata 355 ml", "PIEZA", 355, "MILILITRO"),
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO"),
        ("Botella 1.25 L", "PIEZA", 1.25, "LITRO"),
        ("Botella 2.5 L", "PIEZA", 2.5, "LITRO")]),
    ("Coca-Cola Sin Azúcar", "BEBIDAS", "Coca-Cola", [
        ("Lata 355 ml", "PIEZA", 355, "MILILITRO"),
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO")]),
    ("Pepsi", "BEBIDAS", "Pepsi", [
        ("Lata 355 ml", "PIEZA", 355, "MILILITRO"),
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO"),
        ("Botella 2 L", "PIEZA", 2, "LITRO")]),
    ("Pepsi Black", "BEBIDAS", "Pepsi", [
        ("Lata 355 ml", "PIEZA", 355, "MILILITRO")]),
    ("Fanta Naranja", "BEBIDAS", "Fanta", [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO")]),
    ("Sprite", "BEBIDAS", "Sprite", [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO")]),
    ("Manzanita Sol", "BEBIDAS", "Manzanita Sol", [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO")]),
    ("Jugos Jumex", "BEBIDAS", "Jumex", [
        ("Tetrapack 1 L", "PIEZA", 1, "LITRO"), ("Lata 355 ml", "PIEZA", 355, "MILILITRO")]),
    ("Jugos Del Valle", "BEBIDAS", "Del Valle", [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO"), ("Botella 1 L", "PIEZA", 1, "LITRO")]),
    ("Néctar Boing", "BEBIDAS", "Boing", [
        ("Tetrapack 500 ml", "PIEZA", 500, "MILILITRO"), ("Tetrapack 1 L", "PIEZA", 1, "LITRO")]),
    ("Agua Natural", "BEBIDAS", None, [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO"), ("Botella 1 L", "PIEZA", 1, "LITRO")]),
    ("Agua Mineral", "BEBIDAS", None, [
        ("Botella 600 ml", "PIEZA", 600, "MILILITRO")]),
    ("Bebida Energética", "BEBIDAS", None, [
        ("Lata 473 ml", "PIEZA", 473, "MILILITRO")]),
    ("Cerveza", "BEBIDAS", None, [
        ("Lata 355 ml", "PIEZA", 355, "MILILITRO"), ("Caguama", "PIEZA", 940, "MILILITRO")]),

    # 8. Dulces
    ("Paletas Payaso", "DULCES", None, [("Pieza", "PIEZA", None, None)]),
    ("Paletas Tutsi Pop", "DULCES", None, [("Pieza", "PIEZA", None, None)]),
    ("Chicles Trident", "DULCES", "Trident", [
        ("Paquete 5 piezas", "PIEZA", 5, "PIEZA")]),
    ("Chicles Bubbaloo", "DULCES", "Bubbaloo", [("Pieza", "PIEZA", None, None)]),
    ("Gomitas Panditas", "DULCES", "Panditas", [
        ("Bolsa 100 g", "PIEZA", 100, "GRAMO")]),
    ("Gomitas Lombrices", "DULCES", None, [
        ("Bolsa 100 g", "PIEZA", 100, "GRAMO")]),
    ("Chocolates Carlos V", "DULCES", "Carlos V", [
        ("Pieza 20 g", "PIEZA", 20, "GRAMO")]),
    ("Chocolates Snickers", "DULCES", "Snickers", [
        ("Pieza 48 g", "PIEZA", 48, "GRAMO")]),
    ("Mazapán", "DULCES", "De la Rosa", [
        ("Pieza 28 g", "PIEZA", 28, "GRAMO")]),
    ("Tamarindos", "DULCES", None, [
        ("Pieza", "PIEZA", None, None), ("Bolsa", "BOLSA", None, None)]),
    ("Dulces Surtidos a Granel", "DULCES", None, [
        ("Pieza", "PIEZA", None, None), ("100 g", "CIEN_GRAMOS", 100, "GRAMO")]),

    # 9. Cigarros y Otros
    ("Marlboro Rojo", "CIGARROS_OTROS", "Marlboro", [
        ("Cajetilla 20 piezas", "CAJETILLA", 20, "PIEZA"), ("Pieza suelta", "PIEZA", None, None)]),
    ("Marlboro Gold", "CIGARROS_OTROS", "Marlboro", [
        ("Cajetilla 20 piezas", "CAJETILLA", 20, "PIEZA"), ("Pieza suelta", "PIEZA", None, None)]),
    ("Camel", "CIGARROS_OTROS", "Camel", [
        ("Cajetilla 20 piezas", "CAJETILLA", 20, "PIEZA"), ("Pieza suelta", "PIEZA", None, None)]),
    ("Pall Mall", "CIGARROS_OTROS", "Pall Mall", [
        ("Cajetilla 20 piezas", "CAJETILLA", 20, "PIEZA"), ("Pieza suelta", "PIEZA", None, None)]),
    ("Benson", "CIGARROS_OTROS", "Benson", [
        ("Cajetilla 20 piezas", "CAJETILLA", 20, "PIEZA"), ("Pieza suelta", "PIEZA", None, None)]),
    ("Encendedor", "CIGARROS_OTROS", None, [("Pieza", "PIEZA", None, None)]),
    ("Hojas Blancas Tamaño Carta", "CIGARROS_OTROS", None, [
        ("Paquete 100 hojas", "PAQUETE", 100, "PIEZA"), ("Pieza", "PIEZA", None, None)]),
    ("Hojas Blancas Tamaño Oficio", "CIGARROS_OTROS", None, [
        ("Paquete 100 hojas", "PAQUETE", 100, "PIEZA"), ("Pieza", "PIEZA", None, None)]),
    ("Cuadernos", "CIGARROS_OTROS", None, [("Pieza", "PIEZA", None, None)]),
    ("Plumas / Lápices", "CIGARROS_OTROS", None, [("Pieza", "PIEZA", None, None)]),
    ("Pilas AA / AAA", "CIGARROS_OTROS", None, [
        ("Par AA (2 piezas)", "PIEZA", 2, "PIEZA"), ("Par AAA (2 piezas)", "PIEZA", 2, "PIEZA")]),
]


def esc(value):
    if value is None:
        return "NULL"
    return "'" + str(value).replace("\\", "\\\\").replace("'", "''") + "'"


def main():
    lines = []
    lines.append("-- Inventario inicial generado a partir de la lista de productos.")
    lines.append("-- Los precios y existencias quedan en cero; se capturan en la operación.")
    lines.append("")
    lines.append("INSERT INTO `productos` (`id`, `sku`, `nombre`, `categoria_id`, `marca`, `descripcion`, `activo`) VALUES")
    product_rows = []
    presentation_rows = []
    for index, (name, category, brand, presentations) in enumerate(PRODUCTS, start=1):
        sku = f"P{index:03d}"
        product_rows.append(
            f"({index}, '{sku}', {esc(name)}, {CATEGORIES[category]}, {esc(brand)}, NULL, 1)"
        )
        for pindex, (pname, unit, qty, content_unit) in enumerate(presentations, start=1):
            psku = f"{sku}-{pindex:02d}"
            presentation_rows.append(
                "({product_id}, '{psku}', {pname}, {unit}, {qty}, {content_unit}, 0.00, 0.00, 0.000, 0.000, 0.000, {default}, 1)".format(
                    product_id=index,
                    psku=psku,
                    pname=esc(pname),
                    unit=U[unit],
                    qty="NULL" if qty is None else qty,
                    content_unit="NULL" if content_unit is None else U[content_unit],
                    default=1 if pindex == 1 else 0,
                )
            )
    lines.append(",\n".join(product_rows) + ";")
    lines.append("")
    lines.append("INSERT INTO `presentaciones` (`producto_id`, `sku`, `nombre`, `unidad_id`, `contenido_cantidad`, `contenido_unidad_id`, `precio_compra`, `precio_venta`, `stock`, `stock_min`, `stock_max`, `predeterminada`, `activo`) VALUES")
    lines.append(",\n".join(presentation_rows) + ";")
    lines.append("")
    lines.append("-- Proveedor general por defecto para cada presentación.")
    lines.append("INSERT INTO `producto_proveedores` (`producto_id`, `presentacion_id`, `proveedor_id`, `codigo_proveedor`, `precio_compra`, `predeterminado`)")
    lines.append("SELECT `producto_id`, `id`, 1, NULL, 0.00, 1 FROM `presentaciones`;")
    lines.append("")

    output = Path(__file__).with_name("inventory_seed.sql")
    output.write_text("\n".join(lines), encoding="utf-8")
    print(f"products={len(PRODUCTS)} presentations={len(presentation_rows)}")
    print(output)


if __name__ == "__main__":
    main()
