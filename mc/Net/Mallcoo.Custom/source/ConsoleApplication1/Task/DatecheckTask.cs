using CustomConsole.Util;
using Mallcoo.Core.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CustomConsole.Task
{
    public class DatecheckTask
    {
        public static void ImportDate(int year)
        {
            var dt = new DataTable();
            // 标题
            dt.Columns.Add("日期", typeof(string));
            dt.Columns.Add("农历日期", typeof(string));
            dt.Columns.Add("周几", typeof(string));
            dt.Columns.Add("宜", typeof(string));
            dt.Columns.Add("忌", typeof(string));
            dt.Columns.Add("是否工作日", typeof(string));
            dt.Columns.Add("日期类型", typeof(string));
            dt.Columns.Add("假期", typeof(string));
            dt.Columns.Add("请假建议", typeof(string));
            for (int i = 1; i < 13; i++)
            {
                var month = i;
                WebClient client = new WebClient();
                var res = client.DownloadString($"https://sp0.baidu.com/8aQDcjqpAAV3otqbppnN2DJv/api.php?query={year}年{month}月&resource_id=6018&format=json");
                var dayModel = Newtonsoft.Json.JsonConvert.DeserializeObject<DayResponse>(res);



                var row_date = dayModel.data[0];
                foreach (var row in row_date.almanac)
                {
                    var date_o = DateTime.ParseExact(row.date, "yyyy-M-d", System.Globalization.CultureInfo.CurrentCulture);
                    var week = ChineseDate.CaculateWeekDay(date_o).ToString();
                    var dateModel = new DateModel
                    {
                        Date = date_o.ToString("yyyy-MM-dd"),
                        Yi = row.suit,
                        Ji = row.avoid,
                        Week = ChineseDate.CaculateWeekDay(date_o).ToString(),
                        NLDate = ChineseDate.GetChineseDateTime(date_o),
                        IsWorkDay = ((week == "0" || week == "6") ? "否" : "是"),
                        DayType = ((week != "0" && week != "6") ? "工作日" : "周末"),
                    };
                    // 放假信息
                    foreach (var holiday in row_date.holiday)
                    {
                        var curr_holiday = holiday.list.FirstOrDefault(e => e.date == row.date);
                        if (curr_holiday != null)
                        {
                            if (curr_holiday.status != "1")
                            {
                                dateModel.IsWorkDay = "是";
                                dateModel.DayType = "补班";
                            }
                            else
                            {
                                dateModel.IsWorkDay = "否";
                                dateModel.DayType = holiday.name;
                                dateModel.Suggest = holiday.rest;
                                dateModel.Tips = holiday.desc;
                            }
                        }
                    }
                    DataRow dr = dt.NewRow();
                    dr["日期"] = dateModel.Date;
                    dr["农历日期"] = dateModel.NLDate;
                    dr["周几"] = dateModel.Week;
                    dr["宜"] = dateModel.Yi;
                    dr["忌"] = dateModel.Ji;
                    dr["是否工作日"] = dateModel.IsWorkDay;
                    dr["日期类型"] = dateModel.DayType;
                    dr["假期"] = dateModel.Tips;
                    dr["请假建议"] = dateModel.Suggest;
                    Console.WriteLine($"姓名:{dateModel.Date},身份证:{dateModel.Week},失败:{dateModel.DayType}");
                    dt.Rows.Add(dr);
                }
            }
            ExcelHelper.DataTableToExcel(dt, "check", @"C:\Users\PHQ\Desktop\定制相关文档\" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".xls");//+ "\\" 
        }
    }



    public class DayResponse
    {
        public string status { get; set; }
        public string t { get; set; }
        public string set_cache_time { get; set; }
        public Datum[] data { get; set; }
    }

    public class Datum
    {
        public int StdStg { get; set; }
        public int StdStl { get; set; }
        public string _update_time { get; set; }
        public string cambrian_appid { get; set; }
        public Almanac[] almanac { get; set; }
        public Holiday[] holiday { get; set; }
        public Holidaylist[] holidaylist { get; set; }
        public string key { get; set; }
        public string selectday { get; set; }
        public string url { get; set; }
        public string loc { get; set; }
        public int SiteId { get; set; }
        public int _version { get; set; }
        public int _select_time { get; set; }
        public string clicklimit { get; set; }
        public string ExtendedLocation { get; set; }
        public string OriginQuery { get; set; }
        public string tplt { get; set; }
        public string resourceid { get; set; }
        public string fetchkey { get; set; }
        public int role_id { get; set; }
        public int disp_type { get; set; }
        public string appinfo { get; set; }
    }

    public class Almanac
    {
        public string avoid { get; set; }
        public string date { get; set; }
        public string suit { get; set; }
    }

    public class Holiday
    {
        public string desc { get; set; }
        public string festival { get; set; }
        public List[] list { get; set; }
        public int listnumbaidu { get; set; }
        public string name { get; set; }
        public string rest { get; set; }
    }

    public class List
    {
        public string date { get; set; }
        public string status { get; set; }
    }

    public class Holidaylist
    {
        public string name { get; set; }
        public string startday { get; set; }
    }

    public class DateModel
    {
        public string Date { get; set; }
        public string NLDate { get; set; }
        public string Week { get; set; }
        public string Yi { get; set; }
        public string Ji { get; set; }
        public string IsWorkDay { get; set; }
        public string DayType { get; set; }
        public string Tips { get; set; }
        public string Suggest { get; set; }
    }
}
