using Dapper.FluentMap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity.DtoMapper
{
    /// <summary>
    /// dapper map init
    /// </summary>
    public class MapInit
    {
        /// <summary>
        /// 注册映射关系
        /// </summary>
        public static void Init()
        {
            FluentMapper.Initialize(config =>
            {
                config.AddMap(new CardVoucherInfoMap());
            });
        }
    }
}
