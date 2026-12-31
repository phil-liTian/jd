using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    /// <summary>
    /// 批量新增搜索记录
    /// </summary>
    public class AddSearchKeys : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 搜索记录
        /// </summary>
        public List<AddSearchKey> SearchProducts { get; set; }
        public override string verify()
        {
            if (SearchProducts==null&&SearchProducts.Count == 0)
            {
                return "未传入关键字！";
            }
            foreach(var item in SearchProducts)
            {
                if (!string.IsNullOrEmpty(item.verify()))
                {
                    return item.verify();
                }
            }
            if (UID == 0)
            {
                return "用户id不能为0";
            }
            if (Mallid == 0)
            {
                return "Mallid不能为0";
            }
            return base.verify();
        }
    }
    /// <summary>
    /// 单条搜索记录
    /// </summary>
    public class AddSearchKey
    {
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string SearchKey { get; set; }
        /// <summary>
        /// 搜索时间戳
        /// </summary>
        public long? LSearchTime { get; set; }
        /// <summary>
        /// 查询时间
        /// 只需传入LSearchTime即可
        /// </summary>
        public DateTime? SearchTime
        {
            get
            {
                if (LSearchTime.HasValue)
                {
                    return  new DateTime(1970, 1, 1).AddMilliseconds(LSearchTime.Value);
                }
                return null;
            }
        }
        public string verify()
        {
            if (string.IsNullOrEmpty(SearchKey))
            {
                return "搜索关键字不能为空";
            }
            return null;
        }
    }

    public class GetSearchKey : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 需要的数量
        /// </summary>
        public int NeedCount { get; set; } = 4;
    }
}
