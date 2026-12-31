using Mc.Park.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public static class CommonUtil
    {
        internal static IDictionary<string, string> GetDictionary(this object source)

        {
            if (source == null) { return new Dictionary<string, string>(); }
            PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(source);
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            for (int i = 0; i < properties.Count; i++)
            {
                dictionary.Add(properties[i].Name, properties[i].GetValue(source).ToString());
            }

            return dictionary;
        }

        internal static string SubStringByLength(this string inputStr, int length)
        {
            string tempStr = "";
            if (string.IsNullOrWhiteSpace(inputStr))
                return tempStr;

            int tempLength = 0;
            CharEnumerator charEnum = inputStr.GetEnumerator();
            while (charEnum.MoveNext())
            {
                tempLength += (charEnum.Current > 0 && charEnum.Current < 255) ? 1 : 2;
                if (tempLength - length > 0)
                {
                    tempStr = inputStr.Substring(0, tempLength);
                    break;
                }
            }

            return tempStr;
        }

        internal static string GetPlaceHolder()
        {
            string placeholder = "-t";
            switch (ConfigUtil.EnvironmentType)
            {
                case 1:
                    placeholder = "-p";
                    break;
                case 2:
                    placeholder = "";
                    break;
                default:
                    placeholder = "-t";
                    break;
            }
            return placeholder;
        }

        internal static string Revert(this double time)
        {
            var days = (time / 60 / 24);
            var daysRound = Math.Floor(days);
            var hours = time / 60 - (24 * daysRound);
            var hoursRound = Math.Floor(hours);
            var minutes = time - (24 * 60 * daysRound) - (60 * hoursRound);
            var minutesRound = Math.Floor(minutes);
            var str = (daysRound > 0 ? daysRound + "天" : "") + (hoursRound > 0 ? hoursRound + "小时" : "") + (minutesRound > 0 ? minutesRound + "分钟" : "");

            return str;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 设置类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="Value"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        /// <summary>
        /// 编码Base64
        /// </summary>
        /// <param name="code_type"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static string EncodeBase64(string code)
        {
            string encode = "";

            byte[] bytes = Encoding.UTF8.GetBytes(code);
            try
            {
                encode = Convert.ToBase64String(bytes);
            }
            catch
            {
                encode = code;
            }
            return encode;
        }

        /// <summary>
        /// 3DES
        /// </summary>
        /// <param name="a_strString"></param>
        /// <param name="a_strKey"></param>
        /// <returns></returns>
        public static string Encrypt3DES(string a_strString, string a_strKey = "3des")
        {
            System.Security.Cryptography.TripleDESCryptoServiceProvider DES = new System.Security.Cryptography.TripleDESCryptoServiceProvider();
            DES.Key = System.Text.ASCIIEncoding.UTF8.GetBytes(a_strKey);
            DES.Mode = System.Security.Cryptography.CipherMode.ECB;
            System.Security.Cryptography.ICryptoTransform DESEncrypt = DES.CreateEncryptor();
            byte[] Buffer = System.Text.ASCIIEncoding.UTF8.GetBytes(a_strString);

            return Convert.ToBase64String(DESEncrypt.TransformFinalBlock(Buffer, 0, Buffer.Length));
        }

        /// <summary>
        /// 是否为车牌
        /// </summary>
        /// <param name="vehicleNumber"></param>
        /// <returns></returns>
        public static bool IsVehicleNumber(string vehicleNumber)
        {
            bool result = false;

            if (vehicleNumber.Length == 7 || vehicleNumber.Length == 8)
            {
                string express = @"(^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳领使]{1,2}$)|([0-9]{6}使)";
                result = System.Text.RegularExpressions.Regex.IsMatch(vehicleNumber, express, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payType"></param>
        /// <returns></returns>
        public static bool IsNosecPayType(PayType payType)
        {
            bool isNosec = false;
            switch (payType)
            {
                case PayType.AliNoSec:
                case PayType.WxNoSec:
                case PayType.WxPointNoSec:
                case PayType.CmbNoSecPay:
                case PayType.JdNoSecPay:
                    isNosec = true;
                    break;
            }
            return isNosec;
        }

        /// <summary>
        /// 获取历史车牌的信息
        /// </summary>
        /// <param name="plateNoList"></param>
        /// <returns></returns>
        public static List<string> GetHistoryPlateNoList(List<Entity.CommonPlate> plateNoList)
        {
            var PlateNoList = new List<string>();
            try
            {
                var plateNoPayedList = plateNoList.Where(x => x.IsPayed).ToList();
                var plateNoPayedListN = plateNoList.Where(x => !x.IsPayed).ToList();
                List<Entity.CommonPlate> plateNoListT = new List<Entity.CommonPlate>();
                for (int i = 0; i < plateNoPayedList.Count && plateNoListT.Count <= 2; i++)
                {
                    if (!string.IsNullOrWhiteSpace(plateNoPayedList[i].PlateNo))
                    {
                        plateNoListT.Add(plateNoPayedList[i]);
                    }
                }
                int getFeePlateNoNum = 0;
                int getFeePlateNoMaxNum = Math.Min((4 - plateNoListT.Count), 3);
                for (int i = 0; i < plateNoPayedListN.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(plateNoPayedListN[i].PlateNo) && plateNoListT.FirstOrDefault(x => x.PlateNo == plateNoPayedListN[i].PlateNo) == null)
                    {
                        plateNoListT.Add(plateNoPayedListN[i]);
                        getFeePlateNoNum++;
                        if (getFeePlateNoNum >= getFeePlateNoMaxNum)
                        {
                            break;
                        }
                    }
                }
                plateNoListT.OrderByDescending(x => x.CreateTime).ToList().ForEach(item =>
                {
                    PlateNoList.Add(item.PlateNo.Replace("-", ""));
                });
            }
            catch { }
            return PlateNoList;
        }

        /// 使用正则判断是否含有汉字
        /// </summary>
        /// <param name="chinese"></param>
        /// <returns></returns>
        public static bool IsChineseByReg(string chinese)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(chinese, @"[\u4e00-\u9fbb]");
        }

        /// <summary>
        /// 判断车牌是否无效
        /// </summary>
        /// <param name="plateNo"></param>
        /// <returns>true：无效</returns>
        public static bool CheckPlateNo(string plateNo)
        {
            bool isFlag = false;
            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                plateNo = plateNo.Trim();
                // 只有一个汉字，返回无效
                // 检查是否含有引号 &
                isFlag = ((plateNo.Length == 1 && IsChineseByReg(plateNo))
                    || (plateNo.IndexOf("\"") > 0 || plateNo.IndexOf("'") > -1 || plateNo.IndexOf("‘") > -1 || plateNo.IndexOf("“") > -1)
                    || plateNo.IndexOf("&") > -1);
            }
            return isFlag;
        }

        // 纯电
        private static List<string> BEVList = new List<string>()
        {
            "D","A","B","C","E"
        };

        // 混电
        private static List<string> HEVList = new List<string>()
        {
            "F","G","H","J","K"
        };

        internal static CarType GetCarType(string plateNo)
        {
            CarType carType = CarType.None;
            if (!string.IsNullOrWhiteSpace(plateNo) && plateNo.Length == 8)
            {
                var plateNoThree = plateNo.Substring(2, 1);
                if (BEVList.Contains(plateNoThree))
                {
                    carType = CarType.BEV;
                }
                else if (HEVList.Contains(plateNoThree))
                {
                    carType = CarType.HEV;
                }
            }

            return carType;
        }

        public static string MaskPhone(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return "";
            }
            if (mobile.Length < 11)
            {
                return mobile;
            }
            else
            {
                return mobile.Substring(0, 3) + "****" + mobile.Substring(7);
            }
        }
    }
}
