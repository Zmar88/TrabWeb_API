using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication_TrabWeb.Models;

[Table("Invoice")]
public partial class Invoice
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("type")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Type { get; set; }

    [Column("clientid")]
    public int? Clientid { get; set; }

    [Column("date", TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [Column("notes")]
    [StringLength(250)]
    [Unicode(false)]
    public string? Notes { get; set; }
}
