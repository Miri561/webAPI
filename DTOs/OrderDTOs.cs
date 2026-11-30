using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDTOs(int id, int userId, DateOnly Date, int Sum, ICollection<OrderItemDTOs> Orderitems);
    public record OrderDTOsResponse(int id, int userId, DateOnly Date, int Sum, ICollection<OrderItemDTOs> Orderitems);

}
/*

public int Id { get; set; }

public int UserId { get; set; }

public DateOnly Date { get; set; }

public int Sum { get; set; }

public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

public virtual User User { get; set; }*/