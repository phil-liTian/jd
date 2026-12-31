using EmitMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.Util
{
    /// <summary>
    /// 实体映射辅助
    /// </summary>
    public class EmitMapperHelpper
    {
        public static TOut ConvertObject<Tin, TOut>(Tin inData)
        {
            return EmitMapper.Helper.ModelConvertHelper.ConvertObject<Tin, TOut>(inData);
        }
    }
}
