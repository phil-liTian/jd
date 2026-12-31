using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PhoneNumbers;

namespace Mc.Park.Service
{
    public static class MobileDetailHelper
    {
        private static readonly PhoneNumberUtil PhoneNumberUtil = PhoneNumberUtil.GetInstance();

        public static MobileDetailModel GetMobileDetail(string mobile)
        {
            MobileDetailModel mobileDetailModel = new MobileDetailModel(mobile);

            if (string.IsNullOrWhiteSpace(mobile))
            {
                return mobileDetailModel;
            }

            if (mobile.Contains("-"))
            {
                try
                {
                    // 含有-表示是国际手机号
                    string[] mobileElems = mobile.Split('-');
                    if (mobileElems.Length != 2)
                    {
                        // 不识别的国际手机号格式，暂时不予处理
                        return mobileDetailModel;
                    }
                    mobileDetailModel.Prefix = mobileElems[0];
                    mobileDetailModel.Mobile = mobileElems[1];
                }
                catch (Exception)
                {
                    // 处理失败，则默认返回
                }
            }
            else if (mobile.StartsWith("+"))
            {
                try
                {
                    PhoneNumber res = PhoneNumberUtil.Parse(mobile, null);
                    mobileDetailModel.Prefix = res.CountryCode.ToString();
                    mobileDetailModel.Mobile = res.NationalNumber.ToString();
                }
                catch (Exception)
                {
                    // 处理失败，则默认返回
                }
            }

            return mobileDetailModel;
        }
    }

    public class MobileDetailModel
    {
        public string Mobile { get; set; }
        public string Prefix { get; set; }

        // 构造函数
        public MobileDetailModel(string mobile)
        {
            Mobile = mobile;
            Prefix = "86";
        }
    }

}
