using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    /// <summary>
    /// 正则匹配常用表
    /// </summary>
    public class MatchData
    {
        #region 判断字符串是否为手机号码格式
        /// <summary>
        /// 判断字符串是否为手机号码格式
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static bool IsMobile(string mobile)
        {
            String mobilePattern = @"^[1-9][0-9]{10}$";
            Regex regex = new Regex(mobilePattern, RegexOptions.IgnoreCase);

            return (regex.Match(mobile).Success);
        }
        #endregion

        #region 判断字符串是否为EMAIL格式
        /// <summary>
        /// 判断字符串是否为EMAIL格式
        /// </summary>
        /// <param name="email">邮箱字符串</param>
        /// <returns></returns>
        public static bool IsEmail(String email)
        {
            String EmailPattern = @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$";
            Regex regex = new Regex(EmailPattern, RegexOptions.IgnoreCase);

            return (regex.Match(email).Success);
        }
        #endregion

        #region 判断是否是合法的身份证号
        /// <summary>
        /// 判断是否是合法的身份证号
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        public static bool IsValidIDNum(string cid)
        {
            if (string.IsNullOrEmpty(cid))
            {
                return false;
            }

            cid = cid.ToLower().Replace("Ｘ", "x").Replace("ｘ", "x");
            int IDCount = 0;
            for(int i = 0; i < cid.Length; i++)
            {
                var cc = cid[0];
                if (cid[i] == cc)
                {
                    IDCount += 1;
                }
            }

            if (cid.Length == 8)//香港、澳门
            {
                return IsValideIDNumHK(cid);
            }
            else if (cid.Length == 10)//台湾
            {
                return IsValideIDNumTW(cid);
            }
            else if (cid.Length == 15)
            {
                if (IDCount == 15)
                {
                    return false;
                }
                return IsValideIDNum15(cid);
            }
            else if (cid.Length != 18)
            {
                return false;
            }
            if (IDCount == 15)
            {
                return false;
            }

            string[] aCity = new string[] { null, null, null, null, null, null, null, null, null, null, null, "北京", "天津", "河北", "山西", "内蒙古", null, null, null, null, null, "辽宁", "吉林", "黑龙江", null, null, null, null, null, null, null, "上海", "江苏", "浙江", "安微", "福建", "江西", "山东", null, null, null, "河南", "湖北", "湖南", "广东", "广西", "海南", null, null, null, "重庆", "四川", "贵州", "云南", "西藏", null, null, null, null, null, null, "陕西", "甘肃", "青海", "宁夏", "新疆", null, null, null, null, null, "台湾", null, null, null, null, null, null, null, null, null, "香港", "澳门", null, null, null, null, null, null, null, null, "国外" };
            double iSum = 0;

            System.Text.RegularExpressions.Regex rg = new System.Text.RegularExpressions.Regex(@"^\d{17}(\d|x)$");
            System.Text.RegularExpressions.Match mc = rg.Match(cid);
            if (!mc.Success)
            {
                return false;
            }

            cid = cid.Replace("x", "a");
            if (aCity[int.Parse(cid.Substring(0, 2))] == null)
            {
                return false;
            }
            try
            {
                DateTime.Parse(cid.Substring(6, 4) + "-" + cid.Substring(10, 2) + "-" + cid.Substring(12, 2));
            }
            catch
            {
                return false;
            }
            for (int i = 17; i >= 0; i--)
            {
                iSum += (System.Math.Pow(2, i) % 11) * int.Parse(cid[17 - i].ToString(), System.Globalization.NumberStyles.HexNumber);

            }
            if (iSum % 11 != 1)
                return false;

            return true;
            //return (aCity[int.Parse(cid.Substring(0, 2))] + "," + cid.Substring(6, 4) + "-" + cid.Substring(10, 2) + "-" + cid.Substring(12, 2) + "," + (int.Parse(cid.Substring(16, 1)) % 2 == 1 ? "男" : "女"));
        }

        /// <summary>
        /// 15位身份证号验证
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        private static bool IsValideIDNum15(string cid)
        {
            string[] aCity = new string[] { null, null, null, null, null, null, null, null, null, null, null, "北京", "天津", "河北", "山西", "内蒙古", null, null, null, null, null, "辽宁", "吉林", "黑龙江", null, null, null, null, null, null, null, "上海", "江苏", "浙江", "安微", "福建", "江西", "山东", null, null, null, "河南", "湖北", "湖南", "广东", "广西", "海南", null, null, null, "重庆", "四川", "贵州", "云南", "西藏", null, null, null, null, null, null, "陕西", "甘肃", "青海", "宁夏", "新疆", null, null, null, null, null, "台湾", null, null, null, null, null, null, null, null, null, "香港", "澳门", null, null, null, null, null, null, null, null, "国外" };

            cid = cid.ToLower();

            System.Text.RegularExpressions.Regex rg = new System.Text.RegularExpressions.Regex(@"^\d{15}$");
            System.Text.RegularExpressions.Match mc = rg.Match(cid);
            if (!mc.Success)
            {
                return false;
            }

            cid = cid.Replace("x", "a");
            if (int.Parse(cid.Substring(0, 2)) > aCity.Length)
            {
                return false;//非法地区
            }
            if (aCity[int.Parse(cid.Substring(0, 2))] == null)
            {
                return false;//非法地区
            }
            try
            {
                DateTime.Parse(cid.Substring(6, 2) + "-" + cid.Substring(8, 2) + "-" + cid.Substring(10, 2));
            }
            catch
            {
                return false;//非法生日
            }
            return true;
        }

        /// <summary>
        /// 8位身份证号验证(香港身份证)
        /// 暂时不做验证（已做JS验证）
        /// </summary>
        /// <param name="cid"></param>
        /// <returns></returns>
        private static bool IsValideIDNumHK(string cid)
        {
            return true;
        }

        private static bool IsValideIDNumTW(string cid)
        {
            return true;
        }
        #endregion
    }
}
