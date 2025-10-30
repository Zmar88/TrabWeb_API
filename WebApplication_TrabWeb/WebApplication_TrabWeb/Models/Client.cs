using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebApplication_TrabWeb.Models;

[Table("Client")]
public partial class Client
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("adress")]
    [StringLength(150)]
    [Unicode(false)]
    public string? Adress { get; set; }

    [Column("email")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("phonenumber")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Phonenumber { get; set; }

    [Column("taxid")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Taxid { get; set; }
}
