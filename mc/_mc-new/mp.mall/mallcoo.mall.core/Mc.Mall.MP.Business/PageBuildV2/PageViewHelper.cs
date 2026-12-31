using Mc.Mall.Enum;
using Mc.Mall.MP.Business.PageBuildV2.ViewModel;
using System;
using System.Collections.Generic;
using System.IO;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    /// <summary>
    /// 页面组件的dot/ejs模板
    /// 其中的dot模板是用于生成C端Html；
    /// ejs模板用于后台预览（row的预览也用到dot模板）；
    /// </summary>
    public class PageViewHelper
    {
        private static List<PageItemTmplViewModel> _DotList = null;
        private static List<PageItemTmplViewModel> _EjsList = null;

        #region 老版本
        //public static void Init(string dotJsonFile, string ejsJsonFile)
        //{
        //    if (_DotList == null)
        //    {
        //        _DotList = InitOne(dotJsonFile, "dot");
        //    }
        //    if (_EjsList == null)
        //    {
        //        _EjsList = InitOne(ejsJsonFile, "ejs");
        //    }
        //}
        private static List<PageItemTmplViewModel> InitOne(string jsonFile, string type)
        {
            var errNotFound = string.Format("打不到模板文件({0} json)！", type);
            var errNull = string.Format("模板数据为空({0} json)！", type);

            if (!File.Exists(jsonFile))
            {
                throw new Exception(errNotFound);
            }

            var json = File.ReadAllText(jsonFile);

            var list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PageItemTmplViewModel>>(json);

            if (list == null)
            {
                throw new Exception(errNull);
            }
            return list;
        }

        public static List<PageItemTmplViewModel> GetPageItemTemplates()
        {
            if (_DotList == null)
            {
                throw new Exception("模板数据为空(dot json)，请初始化！");
            }
            return _DotList;
        }

        public static Dictionary<string, string> GetPageItemCodeID()
        {
            var list = GetPageItemTemplates();
            var dict = new Dictionary<string, string>();
            foreach (var t in list)
            {
                dict.Add(((int)t.PageAsse).ToString() + t.ExKey, t.CodeID);
            }
            return dict;
        }

        public static List<PageItemTmplViewModel> GetPageItemTemplates_Ejs()
        {
            if (_EjsList == null)
            {
                throw new Exception("模板数据为空(dot json)，请初始化！");
            }
            return _EjsList;
        }

        public static Dictionary<string, string> GetPageItemEjsID()
        {
            var list = GetPageItemTemplates_Ejs();
            var dict = new Dictionary<string, string>();
            foreach (var t in list)
            {
                dict.Add(((int)t.PageAsse).ToString() + t.ExKey, t.CodeID);
            }
            return dict;
        }

        #endregion

        #region 新版

        public static void InitV2(string dotJsonFile, string ejsJsonFile)
        {
            if (_DotList == null)
            {
                _DotList = InitOne(dotJsonFile, "dot");
            }
            if (_EjsList == null)
            {
                _EjsList = InitOne(ejsJsonFile, "ejs");
            }
        }

        #endregion


    }
}
