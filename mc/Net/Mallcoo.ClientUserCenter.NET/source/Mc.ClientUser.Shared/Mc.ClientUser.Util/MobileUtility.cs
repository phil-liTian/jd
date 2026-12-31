using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    public class MobileUtility
    {
        // 创建PhoneNumberUtil实例
        static readonly PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();

        /// <summary>
        /// 国际手机号标准格式处理方法
        ///a. 如果是国内的，比如是18600001111, 或者是+861860000111
        // b. 如果是国际手机号，会是+852999999
        // c. 其它类型不支持，如不带+号但是带了国际区号的手机号861860000111、852999999
        /// </summary>
        /// <param name="orginMobile"></param>
        /// <returns></returns>
        public static string FormatInternationalPhoneNumber(string originMobile)
        {
            try
            {
                //场景一：走/WinxinNotify/UserOpenCardNotify通知过来，创建写入WxMemberUserSNSInfo时的mobile字段是+85299999这样的，需要转成852-999999
                if (originMobile.StartsWith("+"))
                {
                    // 解析电话号码
                    PhoneNumber phoneNumber = phoneUtil.Parse(originMobile, null);         
                    
                    if(phoneNumber.HasCountryCode && phoneNumber.CountryCode>0)
                    {

                        if (phoneNumber.CountryCode == 86)
                        {
                            // 如果是中国的手机号码，直接返回原号码（去除国际区号）
                            return phoneNumber.NationalNumber.ToString();
                        }
                        else {
                            // 对于国际手机号码，格式化为 "国家码-号码" 的形式
                            return $"{phoneNumber.CountryCode}-{phoneNumber.NationalNumber}";
                        }
                    }
                    else
                    {
                        return originMobile;
                    }

                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogInfo("转换手机号失败："+ex);
                return originMobile;
            }

            return originMobile;
        }

        public static MobileDetailModel GetMobileDetail(string mobile)
        {
            MobileDetailModel mobileDetailModel = new MobileDetailModel(mobile);

            if (string.IsNullOrWhiteSpace(mobile))
            {
                return null;
            }
            //if(phoneUtil.IsValidNumber)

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
                    PhoneNumber res = phoneUtil.Parse(mobile, null);
                    mobileDetailModel.Prefix = res.CountryCode.ToString();
                    mobileDetailModel.Mobile = res.NationalNumber.ToString();
                }
                catch (Exception)
                {
                    // 处理失败，则默认返回
                }
            }else{
                try
                {
                    PhoneNumber res = phoneUtil.Parse("+86"+mobile, null);//默认国内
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
