using Business.Abstract;
using River.Core.Utilities.Securities.Encryption;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class EncryptionManager : IEncryptionService
    {
        public string Encrypt(string plainText) => SecurityText.Encrypt(plainText);
    }
}
