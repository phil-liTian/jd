using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 券列表结果
    /// </summary>
    public class GetCouponListResponse : ResponseModel<GetCouponListModel>
    {
    }

    /// <summary>
    /// 券列表
    /// </summary>
    public class GetCouponListModel
    {
        public List<Coupon> data { get; set; }
        public string message { get; set; }
        public int status { get; set; }

        ///// <summary>
        ///// 券列表
        ///// </summary>
        //public List<Coupon> ExchangeRecordList { get; set; }
    }

    /// <summary>
    /// 券
    /// </summary>
    public class Coupon
    {
        public string address { get; set; }
        public List<ApplyShop> applyShop { get; set; }
        public int couponId { get; set; }
        public string couponName { get; set; }
        public string couponNo { get; set; }
        public int couponNoStatus { get; set; }
        public string couponShopName { get; set; }
        public string description { get; set; }

        private string _endTime;
        public string endTime
        {
            get
            {
                if (!string.IsNullOrEmpty(_endTime))
                {
                    return ConvertDateTime(_endTime);
                }
                return _endTime;
            }
            set { _endTime = value; }
        }
        public string phone { get; set; }

        private string _receiveTime;
        public string receiveTime
        {
            get
            {
                if (!string.IsNullOrEmpty(_receiveTime))
                {
                    return ConvertDateTime(_receiveTime);
                }
                return _receiveTime;
            }
            set { _receiveTime = value; }
        }

        private string _startTime;
        public string startTime
        {
            get
            {
                if (!string.IsNullOrEmpty(_startTime))
                {
                    return ConvertDateTime(_startTime);
                }
                return _startTime;
            }
            set { _startTime = value; }
        }
        public string useDescription { get; set; }

        private string _verifyTime;
        public string verifyTime
        {
            get
            {
                if (!string.IsNullOrEmpty(_verifyTime))
                {
                    return ConvertDateTime(_verifyTime);
                }
                return _verifyTime;
            }
            set { _verifyTime = value; }
        }

        public string verifyTimeHHmmss
        {
            get
            {
                if (!string.IsNullOrEmpty(_verifyTime))
                {
                    return ConvertDateTime(_verifyTime,"yyyy.MM.dd HH:mm:ss");
                }
                return _verifyTime;
            }
        }

        public string endTimeHHmmss
        {
            get
            {
                if (!string.IsNullOrEmpty(_endTime))
                {
                    return ConvertDateTime(_endTime, "yyyy.MM.dd HH:mm:ss");
                }
                return _endTime;
            }
        }


        private string ConvertDateTime(string time, string format = "yyyy.MM.dd")
        {
            long unixTimeStamp = 0;
            long.TryParse(time, out unixTimeStamp);
            System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)); // 当地时区
            DateTime dt = startTime.AddMilliseconds(unixTimeStamp);
            return dt.ToString(format);
        }
    }

    public class ApplyShop
    {
        public string shopAddress { get; set; }
        public string shopName { get; set; }
    }
}
