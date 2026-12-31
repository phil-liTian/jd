using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.General.Kuaidi100.SDK.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK
{
    /// <summary>
    /// 单号智能识别
    /// </summary>
    public class AutoNumberService
    {
        #region GetInstance
        private static Lazy<AutoNumberService> _lazy = new Lazy<AutoNumberService>(() => { return new AutoNumberService(); });
        public static AutoNumberService GetInstance
        {
            get { return _lazy.Value; }
        }
        private AutoNumberService() { }
        #endregion
        /// <summary>
        /// 单号智能识别
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<AutoNumberResponse> GetAutoNumber(string num)
        {
            var request = new AutoNumberRequest();
            request.num = num;
            try
            {
                var result =await HttpClientHelper.ExecuteForList<AutoNumberResponse>(request);
                if (result.Count > 0)
                {
                    return result.FirstOrDefault();
                }
            }
            catch (Exception e)
            {
            }

            return null;
        }
    }
}
