using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication_TrabWeb.Models;

[Table("Products_old")]
public partial class ProductsOld
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("reference")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Reference { get; set; }

    [Column("name")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("description")]
    [StringLength(250)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("price", TypeName = "decimal(18, 2)")]
    public decimal? Price { get; set; }
}
