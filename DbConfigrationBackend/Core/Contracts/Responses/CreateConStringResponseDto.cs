using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Contracts.Responses
{
    public class CreateConStringResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string EncryptedValue { get; set; } = default!;
    }
}
