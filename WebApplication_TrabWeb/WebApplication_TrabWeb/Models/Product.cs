using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication_TrabWeb.Models;

public partial class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("reference")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Reference { get; set; }

    [Column("name")]
    [StringLength(250)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("description")]
    [StringLength(250)]
    [Unicode(false)]
    public string? Description { get; set; }

    [Column("price", TypeName = "decimal(18, 2)")]
    public decimal? Price { get; set; }
}
