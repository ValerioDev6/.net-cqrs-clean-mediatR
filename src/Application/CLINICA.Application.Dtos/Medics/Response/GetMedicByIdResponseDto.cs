using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CLINICA.Application.Dtos.Medics.Response
{
    public class GetMedicByIdResponseDto
    {
        public int MedicId { get; set; }
        public string Names { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MotherMaidenName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public int DocumentTypeId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public int SpecialtyId { get; set; }
        public int State { get; set; }
        public DateTime AuditCreateDate { get; set; }
    }
}