using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CLINICA.Domain.Entities;

public class TakeExam
{
    public int takeExamId { get; set; }
    public int PatientId  { get; set; }
    public int MedicId  { get; set; }
    public int State  { get; set; }
    public DateTime AuditCreateDate { get; set; }
    public IEnumerable<TakeExamDetail?> TakeExamDetails { get; set; } = null!;
}
