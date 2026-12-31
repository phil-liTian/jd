using Mc.Content.Entity.Survey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Survey.Business
{
    public class WenJuanInterface
    {
        public static string Login(string userName, string email)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", userName);
            data.Add("nickname", DateTime.Now.Second.ToString());
            data.Add("ctime", DateTime.Now.ToString("yyyy-mm-dd HH:MM"));
            data.Add("email", email);
            data.Add("mobile", "");

            return Util.GetUrl("/openapi/login/?", data);
        }

        public static List<SurveyItem> GetList(string userName)
        {
            List<SurveyItem> list = new List<SurveyItem>();
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", userName);
            data.Add("type", "survey");
            data.Add("page", "1");
            data.Add("num", "2000");

            var url = Util.GetUrl("/openapi/proj_list/?", data);
            var result = Util.GetResult(url);
            try
            {
                list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SurveyItem>>(result);
            } catch (Exception e) 
            {
                return list;
            }

            return list;
        }
        public static string Create(string userName)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", userName);
            data.Add("type", "survey");

            return Util.GetUrl("/openapi/create/?", data);
        }
        public static string GetChart(string userName, string wenJuanID)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", userName);
            data.Add("proj_id", wenJuanID);

            return Util.GetUrl("/openapi/basic_chart/?", data);
        }

        public static string GetSurveyUrl(string mallcooUser, string wenJuanID, string redirect_uri)
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", mallcooUser);
            data.Add("proj_id", wenJuanID);
            data.Add("redirect_uri", redirect_uri);

            return Util.GetUrl("/s/" + wenJuanID + "/?", data);
        }

        public static string Detail(long mallcooUser, string wenJuanID, string userName, string dataType = "json")
        {
            Dictionary<string, string> data = new Dictionary<string, string>();
            data.Add("user", userName);
            data.Add("proj_id", wenJuanID);
            data.Add("respondent", mallcooUser.ToString());
            data.Add("datatype", dataType);

            return Util.GetUrl("/openapi/detail?", data);
        }
    }
}