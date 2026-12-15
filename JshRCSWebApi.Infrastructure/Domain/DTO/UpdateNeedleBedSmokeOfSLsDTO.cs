using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class UpdateNeedleBedSmokeOfSLsDTO
    {
        public string UniqueCoding { get; set; }

        public List<string> SLCodeList { get; set; }
    }
}
