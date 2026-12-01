using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindIntegral.Models;

[Table("employee_territories")]
[PrimaryKey(nameof(EmployeeId), nameof(TerritoryId))]
public partial class EmployeeTerritory
{
    [Column("employee_id")]
    public short EmployeeId { get; set; }

    [Column("territory_id")]
    [StringLength(20)]
    public string TerritoryId { get; set; } = null!;

    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey(nameof(TerritoryId))]
    public virtual Territory Territory { get; set; } = null!;
}
