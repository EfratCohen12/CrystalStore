using System;
using System.Collections.Generic;

namespace Dal.models;

public partial class ShoppingCartHeader
{
    public int CartId { get; set; }

    public int CustomerId { get; set; }

    public DateTime StartDate { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<ShoppingCartItem> ShoppingCartItems { get; set; } = new List<ShoppingCartItem>();
}
