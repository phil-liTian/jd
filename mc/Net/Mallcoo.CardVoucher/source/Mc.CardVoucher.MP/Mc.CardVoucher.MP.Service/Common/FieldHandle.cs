using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.CardVoucher.MP.Service.Common
{
    /// <summary>
    /// 特殊字段处理
    /// </summary>
    public static class FieldHandle
    {
        #region 场次券类型对于券模板的转换
        /// <summary>
        /// 场次券类型对于券模板的转换
        /// </summary>
        /// <param name="cvr"></param>
        /// <returns></returns>
        public static CardVoucherRule EntranceVoucherConvert(CardVoucherRule cvr)
        {
            if (cvr.Type == CardVoucherType.EntranceVoucher)
            {
                cvr.IndateType = IndateType.Empty;
                cvr.FixedDateBegin = DateTime.MinValue;
                cvr.FixedDateEnd = DateTime.MinValue;
                cvr.DelayEffectiveDays = 0;
                cvr.EffectiveDays = 0;
                cvr.DelayEffectiveTime = TimeSpan.MinValue;
                cvr.EffectiveTime = TimeSpan.MinValue;
                cvr.DateCycleType = DateCycleType.None;
                cvr.DPTList = new List<Entity.DailyPartTime>();
            }
            return cvr;
        }
        #endregion

        public static string XSSReplace(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
            return value.Replace("<script>", HttpUtility.HtmlEncode("<script>")).Replace("</script>", HttpUtility.HtmlEncode("</script>"));
        }
    }
}
