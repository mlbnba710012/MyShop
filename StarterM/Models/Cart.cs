using System;
using System.Collections.Generic;

namespace StarterM.Models;

public partial class Cart
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public int ProductId { get; set; }

    public int Amount { get; set; }

    public virtual Member Member { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
