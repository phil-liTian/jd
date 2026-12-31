using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Repository.Ado.TypeHandle
{
    public class LongListTypeHandler : SqlMapper.TypeHandler<List<long>>
    {
        public override void SetValue(IDbDataParameter parameter, List<long> value)
        {
            parameter.Value = JsonConvert.SerializeObject(value);
        }

        public override List<long> Parse(object value)
        {
            return JsonConvert.DeserializeObject<List<long>>(value.ToString());
        }
    }
}
