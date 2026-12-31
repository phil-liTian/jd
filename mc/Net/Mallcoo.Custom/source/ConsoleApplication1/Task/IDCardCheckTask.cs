using CustomConsole.Util;
using Mallcoo.Core.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class IDCardCheckTask
    {
        public static void CheckIDCards()
        {
            var filePath = @"C:\Users\PHQ\Desktop\定制相关文档\西河村村民.xlsx";
            var data = ExcelHelper.ExcelToDataTable("checkcard", filePath, true);
            var dt = new DataTable();
            // 标题
            dt.Columns.Add("姓名", typeof(string));
            dt.Columns.Add("身份证号", typeof(string));
            dt.Columns.Add("失败原因", typeof(string));

            foreach (DataRow row in data.Rows)
            {
                var name = row[3];
                var idcard = row[5].ToString();
                if(string.IsNullOrEmpty(idcard))
                {
                    continue;
                }
                var ckf = ValidIDCard(idcard);
                if(!ckf.Item1)
                {
                    DataRow dr = dt.NewRow();
                    dr["姓名"] = name;
                    dr["身份证号"] = idcard;
                    dr["失败原因"] = ckf.Item2;
                    Console.WriteLine($"姓名:{name},身份证:{idcard},失败:{ckf.Item2}");
                    dt.Rows.Add(dr);
                }
            }
            ExcelHelper.DataTableToExcel(dt, "check", @"C:\Users\PHQ\Desktop\定制相关文档\" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls");//+ "\\" 

        }

        public static Tuple<bool, string> ValidIDCard(string idcard)
        {
            var citys = new Dictionary<int, string>
            {
                {11,"北京"},{12,"天津"},{13,"河北"},{14,"山西"},{15,"内蒙古"},{21,"辽宁"},{22,"吉林"},{23,"黑龙江"},{31,"上海"},{32,"江苏"},{33,"浙江"},{34,"安徽"},{35,"福建"},{36,"江西"},{37,"山东"},{41,"河南"},{42,"湖北"},{43,"湖南"},{44,"广东"},{45,"广西"},{46,"海南"},{50,"重庆"},{51,"四川"},{52,"贵州"},{53,"云南"},{54,"西藏"},{61,"陕西"},{62,"甘肃"},{63,"青海"},{64,"宁夏"},{65,"新疆"},{71,"台湾"},{81,"香港"},{82,"澳门"},{91,"国外"}
            };
            if(string.IsNullOrEmpty(idcard))
            {
                return new Tuple<bool, string>(false, "身份证号未录入");
            }
            idcard = idcard.Trim().Trim('\'').Trim('‘').ToUpper();
            if (string.IsNullOrEmpty(idcard))
            {
                return new Tuple<bool, string>(true, "");            }
            if (!Regex.IsMatch(idcard, "^\\d{6}(18|19|20)?\\d{2}(0[1-9]|1[012])(0[1-9]|[12]\\d|3[01])\\d{3}(\\d|X)$"))
            {
                return new Tuple<bool, string>(false, "身份证号格式错误");
            }
            if (!citys.ContainsKey(Convert.ToInt32(idcard.Substring(0, 2))))
            {
                return new Tuple<bool, string>(false, "地址编码错误");
            }
            if(idcard.Count() == 18)
            {
                string[] arrVarifyCode = ("1,0,x,9,8,7,6,5,4,3,2").Split(',');
                string[] Wi = ("7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2").Split(',');
                char[] Ai = idcard.Remove(17).ToCharArray();
                int sum = 0;
                for (int i = 0; i < 17; i++)
                {
                    sum += int.Parse(Wi[i]) * int.Parse(Ai[i].ToString());
                }
                int y = -1;
                Math.DivRem(sum, 11, out y);
                if (arrVarifyCode[y] != idcard.Substring(17, 1).ToLower())
                {
                    return new Tuple<bool, string>(false,"校验位错误");
                }
            }
            return new Tuple<bool, string>(true, "");
        }
    }
}
