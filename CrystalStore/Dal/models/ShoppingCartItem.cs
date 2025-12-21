using System;
using System.Collections.Generic;

namespace Dal.models;

public partial class ShoppingCartItem
{
    public int CartItemId { get; set; }

    public int CartId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public virtual ShoppingCartHeader Cart { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
