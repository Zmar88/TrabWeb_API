using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication_TrabWeb.Models;

[Table("invoice_line")]
public partial class InvoiceLine
{
    [Key]
    [Column("idline")]
    public int Idline { get; set; }

    [Column("quantity", TypeName = "decimal(18, 2)")]
    public decimal? Quantity { get; set; }

    [Column("nameproduct")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Nameproduct { get; set; }

    [Column("price", TypeName = "decimal(18, 2)")]
    public decimal? Price { get; set; }

    [Column("idinvoice")]
    public int? Idinvoice { get; set; }

    [Column("idproduct")]
    public int? Idproduct { get; set; }
}
