using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
{
    /// <summary>
    /// 转换
    /// </summary>
    public static class ModelConvertJson
    {
        #region 数据对象转换（json为中介）
        /// <summary>
        /// 数据对象转换
        /// </summary>
        /// <typeparam name="TIn"></typeparam>
        /// <typeparam name="TOut"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static TOut ConvertModel<TIn, TOut>(TIn data)
            where TIn : class, new()
            where TOut : class, new()
        {
            TOut result = new TOut();

            if (data == null)
                return null;

            string srcDataString = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            result = Newtonsoft.Json.JsonConvert.DeserializeObject<TOut>(srcDataString);
            return result;
        }
        #endregion
    }
}
