using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace NorthwindIntegral.Models;

[ModelMetadataType(typeof(ProductMetadata))]
public partial class Product { }

public class ProductMetadata
{
    [Display(Name = "Nombre del producto")]
    public string ProductName { get; set; } = null!;

    [Range(0, 99999999.99, ErrorMessage = "El precio debe estar entre 0 y 99.999.999,99")]
    [Display(Name = "Precio unitario")]
    public decimal? UnitPrice { get; set; }

    [Range(0, 32767, ErrorMessage = "El stock debe estar entre 0 y 32767")]
    [Display(Name = "Unidades en stock")]
    public short? UnitsInStock { get; set; }

    [Range(0, 32767, ErrorMessage = "Valor fuera de rango")]
    [Display(Name = "Unidades en pedido")]
    public short? UnitsOnOrder { get; set; }

    [Range(0, 32767, ErrorMessage = "Valor fuera de rango")]
    [Display(Name = "Nivel de reorden")]
    public short? ReorderLevel { get; set; }
}

[ModelMetadataType(typeof(OrderDetailMetadata))]
public partial class OrderDetail { }

public class OrderDetailMetadata
{
    [Range(0, 99999999.99, ErrorMessage = "Precio fuera de rango")]
    [Display(Name = "Precio unitario")]
    public decimal UnitPrice { get; set; }

    [Range(1, 32767, ErrorMessage = "La cantidad debe ser al menos 1")]
    [Display(Name = "Cantidad")]
    public short Quantity { get; set; }

    [Range(0, 1, ErrorMessage = "El descuento debe estar entre 0 y 1 (por ejemplo 0.15)")]
    [Display(Name = "Descuento")]
    public decimal Discount { get; set; }
}

[ModelMetadataType(typeof(OrderMetadata))]
public partial class Order { }

public class OrderMetadata
{
    [Range(0, 99999999.99, ErrorMessage = "El flete no puede ser negativo")]
    [Display(Name = "Flete")]
    public decimal? Freight { get; set; }
}

[ModelMetadataType(typeof(CustomerMetadata))]
public partial class Customer { }

public class CustomerMetadata
{
    [RegularExpression("^[A-Za-z0-9]{5}$", ErrorMessage = "El código debe tener exactamente 5 letras o números")]
    [Display(Name = "Código de cliente")]
    public string CustomerId { get; set; } = null!;
}

[ModelMetadataType(typeof(UsStateMetadata))]
public partial class UsState { }

public class UsStateMetadata
{
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "La abreviatura debe tener 2 letras")]
    [Display(Name = "Abreviatura")]
    public string? StateAbbr { get; set; }
}
