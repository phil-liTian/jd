using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.CmbPay;
using Mc.PayCenter.SDK.PayUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 招行一网通
    /// </summary>
    public class CmbDataBuilder
    {
        /// <summary>
        /// 组装提交的html
        /// </summary>
        public static string BuildSubmitForm<T>(CmbRequestModel<T> request, string postUrl) where T : ICmbRequestData, new()
        {
            StringBuilder html = new StringBuilder();
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendFormat("<meta http-equiv=\"Content-Type\" content=\"text/html; charset={0}\" />", "UTF-8");
            html.AppendLine("</head>");
            html.AppendLine("<body onload=\"OnLoadSubmit();\">");
            html.AppendFormat("<form id=\"pay_form\" action=\"{0}\" method=\"post\">", postUrl);

            html.AppendFormat("<input type=\"hidden\" name=\"{0}\" id=\"{0}\" value=\'{1}\' />", "jsonRequestData", Newtonsoft.Json.JsonConvert.SerializeObject(request));
            html.AppendFormat("<input type=\"hidden\" name=\"{0}\" id=\"{0}\" value=\'{1}\' />", "charset", "UTF-8");

            html.AppendLine("</form>");
            html.AppendLine("<script type=\"text/javascript\">");
            html.AppendLine("<!--");
            html.AppendLine("function OnLoadSubmit()");
            html.AppendLine("{");
            html.AppendLine("document.getElementById(\"pay_form\").submit();");
            html.AppendLine("}");
            html.AppendLine("//-->");
            html.AppendLine("</script>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            string result = html.ToString();
            return result;
        }

        /// <summary>
        /// 组装提交招行的json文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string BuildJson<T>(CmbRequestModel<T> request) where T : ICmbRequestData, new()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(request, settings: new Newtonsoft.Json.JsonSerializerSettings()
            {
                TypeNameHandling = new Newtonsoft.Json.TypeNameHandling()
                {

                }
            });
        }

        /// <summary>
        /// 转行成对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonData"></param>
        /// <returns></returns>
        public static T ConvertFromJson<T>(string jsonData, bool fromCalback = true)
        {
            if (fromCalback)
            {
                jsonData = System.Web.HttpUtility.UrlDecode(jsonData.Split('=')[1]);
            }
            return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(jsonData);
        }

        /// <summary>
        /// 字符串转模型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="content"></param>
        /// <returns></returns>
        public static List<RefundOrderQueryResultEntity> ConvertToList(string content)
        {
            List<RefundOrderQueryResultEntity> result = new List<RefundOrderQueryResultEntity>();
            string[] list = Regex.Split(content, "\r\n");
            // branchNo,`merchantNo,`date,`orderNo,`bankSerialNo,`merchantSerialNo,`orderStatus,`currency,`amount,`fee,`acceptDate,`acceptTime,`bankDate,`bankTime,`desc\r\n0755,`000054,`20161105,`1336480523,`16322749300000000020,`123456789,`210,`10,`0.01,`0.00,`20161227,`160330,`20161227,`160330,`aaa
            //orderStatus bankSerialNo amount bankDate bankTime
            for (var i = 0; i < list.Length; i++)
            {
                if (i == 0) { continue; }
                string[] itemList = Regex.Split(list[i], ",`");
                result.Add(new RefundOrderQueryResultEntity()
                {
                    orderStatus = itemList[6],
                    bankSerialNo = itemList[4],
                    amount = itemList[8],
                    bankDate = itemList[12],
                    bankTime = itemList[13]
                });
            }
            return result;
        }

    }
}
