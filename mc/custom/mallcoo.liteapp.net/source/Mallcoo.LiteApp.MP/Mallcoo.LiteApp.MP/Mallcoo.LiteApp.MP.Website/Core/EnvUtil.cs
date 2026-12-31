using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Core
{
    /// <summary>
    /// 此方法为新版通用码中环境的字符的解释
    /// </summary>
    public class EnvUtil
    {
        /// <summary>
        /// 获取环境字符串
        /// </summary>
        /// <param name="envType">1、微信 2、支付宝 3、云闪付</param>
        /// <returns></returns>
        public static List<string> getEnvList(int envType)
        {
            List<string> result = new List<string>();
            string[] allValue = new string[] { "00", "01", "10", "11" };
            foreach (var item1 in allValue)
            {
                string item = "";
                string newItem1 = item1;
                if (envType == 3)
                {
                    newItem1 = "11";
                }
                //item += newItem1;
                foreach (var item2 in allValue)
                {
                    string newItem2 = item2;
                    if (envType == 2)
                    {
                        newItem2 = "11";
                    }
                    //item += newItem2;
                    foreach (var item3 in allValue)
                    {
                        string newItem3 = item3;
                        if (envType == 1)
                        {
                            newItem3 = "11";
                        }
                        //item += newItem3;
                        result.Add(Convert.ToInt32(newItem1 + newItem2 + newItem3, 2).ToString());
                        if (envType == 1)
                        {
                            break;
                        }
                    }
                    if (envType == 2)
                    {
                        break;
                    }
                }
                if (envType == 3)
                {
                    break;
                }
            }

            return result;
        }
    }
}