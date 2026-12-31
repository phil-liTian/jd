using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Shared.Tools.DataConvertHandler
{
    public interface IDataSerializeHandler
    {
        byte[] Serialize(object obj);
        T Deserialize<T>(byte[] data);
    }
}
