using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Contracts.Requests
{
    public class CreateConStringRequestDto
    {
        public string Name { get; set; }
        public string ServerName { get; set; }
        public string Catalog { get; set; }
        public string IdPart { get; set; }
        public string Password { get; set; }
        public int ConnectionTimeout { get; set; }
        public bool MultipleActiveResultSets { get; set; }
        public bool TrustedConnection { get; set; }

    }
}
