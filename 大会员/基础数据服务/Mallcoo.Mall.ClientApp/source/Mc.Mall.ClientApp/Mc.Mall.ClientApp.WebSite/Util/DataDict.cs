using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    /// <summary>
    /// 数据字典
    /// </summary>
    public class DataDict
    {
        #region 首页模板
        /// <summary>
        /// 首页模板宽高
        /// </summary>
        public static Dictionary<string, TempleteSizeEntity> TempleteSizeDic = new Dictionary<string, TempleteSizeEntity>()
        {
            {"1_1",new TempleteSizeEntity{ ID=1,Width=375,Height=440}},
            {"1_2",new TempleteSizeEntity{ ID=2,Width=375,Height=220}},
            {"1_3",new TempleteSizeEntity{ ID=3,Width=375,Height=220}},

            {"2_1",new TempleteSizeEntity{ ID=1,Width=750,Height=262}},
            {"2_2",new TempleteSizeEntity{ ID=2,Width=375,Height=220}},
            {"2_3",new TempleteSizeEntity{ ID=3,Width=375,Height=220}},

            {"3_1",new TempleteSizeEntity{ ID=3,Width=375,Height=463}},
            {"3_2",new TempleteSizeEntity{ ID=1,Width=375,Height=220}},
            {"3_3",new TempleteSizeEntity{ ID=2,Width=375,Height=220}},
            {"3_4",new TempleteSizeEntity{ ID=3,Width=132,Height=132}},
            {"3_5",new TempleteSizeEntity{ ID=1,Width=132,Height=132}},
            {"3_6",new TempleteSizeEntity{ ID=2,Width=132,Height=132}},
            {"3_7",new TempleteSizeEntity{ ID=2,Width=132,Height=132}},

            {"4_1",new TempleteSizeEntity{ ID=1,Width=300,Height=358}},
            {"4_2",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
            {"4_3",new TempleteSizeEntity{ ID=3,Width=300,Height=170}},

            {"5_1",new TempleteSizeEntity{ ID=1,Width=250,Height=270}},
            {"5_2",new TempleteSizeEntity{ ID=2,Width=250,Height=270}},
            {"5_3",new TempleteSizeEntity{ ID=3,Width=250,Height=270}},

            {"6_1",new TempleteSizeEntity{ ID=1,Width=375,Height=220}},
            {"6_2",new TempleteSizeEntity{ ID=2,Width=375,Height=220}},
            {"6_3",new TempleteSizeEntity{ ID=3,Width=750,Height=262}},

            {"7_1",new TempleteSizeEntity{ ID=1,Width=750,Height=400}},

            //{"8_1",new TempleteSizeEntity{ ID=1,Width=300,Height=358}},
            {"8_1",new TempleteSizeEntity{ ID=1,Width=120,Height=120}},

            {"9_1",new TempleteSizeEntity{ ID=3,Width=375,Height=182}},
            {"9_2",new TempleteSizeEntity{ ID=1,Width=375,Height=388}},
            {"9_3",new TempleteSizeEntity{ ID=2,Width=375,Height=388}},
            {"9_4",new TempleteSizeEntity{ ID=3,Width=375,Height=182}},

            {"12_1",new TempleteSizeEntity{ ID=1,Width=375,Height=424}},
            {"12_2",new TempleteSizeEntity{ ID=2,Width=375,Height=210}},
            {"12_3",new TempleteSizeEntity{ ID=3,Width=375,Height=210}},

            {"13_1",new TempleteSizeEntity{ ID=1,Width=375,Height=210}},
            {"13_2",new TempleteSizeEntity{ ID=2,Width=375,Height=210}},
            {"13_3",new TempleteSizeEntity{ ID=3,Width=375,Height=210}},
            {"13_4",new TempleteSizeEntity{ ID=4,Width=375,Height=210}},

            {"14_1",new TempleteSizeEntity{ ID=1,Width=375,Height=180}},
            {"14_2",new TempleteSizeEntity{ ID=2,Width=375,Height=180}},

            {"16_1",new TempleteSizeEntity{ ID=2,Width=750,Height=210}},

            {"17_1",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_2",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_3",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_4",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_5",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_6",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_7",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_8",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_9",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_10",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_11",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
            {"17_12",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},

            {"22_1",new TempleteSizeEntity{ ID=1,Width=750,Height=434}}
        };
        /// <summary>
        /// 首页模板宽高（2016-12-23调整宽高前备份）
        /// </summary>
        //public static Dictionary<string, TempleteSizeEntity> TempleteSizeDic = new Dictionary<string, TempleteSizeEntity>()
        //{
        //    {"1_1",new TempleteSizeEntity{ ID=1,Width=300,Height=358}},
        //    {"1_2",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
        //    {"1_3",new TempleteSizeEntity{ ID=3,Width=300,Height=170}},

        //    {"2_1",new TempleteSizeEntity{ ID=1,Width=600,Height=210}},
        //    {"2_2",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
        //    {"2_3",new TempleteSizeEntity{ ID=3,Width=300,Height=170}},

        //    {"3_1",new TempleteSizeEntity{ ID=3,Width=300,Height=358}},
        //    {"3_2",new TempleteSizeEntity{ ID=1,Width=300,Height=170}},
        //    {"3_3",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
        //    {"3_4",new TempleteSizeEntity{ ID=3,Width=132,Height=132}},
        //    {"3_5",new TempleteSizeEntity{ ID=1,Width=132,Height=132}},
        //    {"3_6",new TempleteSizeEntity{ ID=2,Width=132,Height=132}},
        //    {"3_7",new TempleteSizeEntity{ ID=2,Width=132,Height=132}},

        //    {"4_1",new TempleteSizeEntity{ ID=1,Width=300,Height=358}},
        //    {"4_2",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
        //    {"4_3",new TempleteSizeEntity{ ID=3,Width=300,Height=170}},

        //    {"5_1",new TempleteSizeEntity{ ID=1,Width=190,Height=270}},
        //    {"5_2",new TempleteSizeEntity{ ID=2,Width=190,Height=270}},
        //    {"5_3",new TempleteSizeEntity{ ID=3,Width=190,Height=270}},

        //    {"6_1",new TempleteSizeEntity{ ID=1,Width=300,Height=170}},
        //    {"6_2",new TempleteSizeEntity{ ID=2,Width=300,Height=170}},
        //    {"6_3",new TempleteSizeEntity{ ID=3,Width=600,Height=210}},

        //    {"7_1",new TempleteSizeEntity{ ID=1,Width=600,Height=400}},

        //    {"8_1",new TempleteSizeEntity{ ID=1,Width=300,Height=358}},

        //    {"9_1",new TempleteSizeEntity{ ID=3,Width=296,Height=144}},
        //    {"9_2",new TempleteSizeEntity{ ID=1,Width=295,Height=305}},
        //    {"9_3",new TempleteSizeEntity{ ID=2,Width=295,Height=305}},
        //    {"9_4",new TempleteSizeEntity{ ID=3,Width=296,Height=144}},

        //    {"12_1",new TempleteSizeEntity{ ID=1,Width=320,Height=362}},
        //    {"12_2",new TempleteSizeEntity{ ID=2,Width=320,Height=180}},
        //    {"12_3",new TempleteSizeEntity{ ID=3,Width=320,Height=180}},

        //    {"13_1",new TempleteSizeEntity{ ID=1,Width=320,Height=180}},
        //    {"13_2",new TempleteSizeEntity{ ID=2,Width=320,Height=180}},
        //    {"13_3",new TempleteSizeEntity{ ID=3,Width=320,Height=180}},
        //    {"13_4",new TempleteSizeEntity{ ID=4,Width=320,Height=180}},

        //    {"14_1",new TempleteSizeEntity{ ID=1,Width=320,Height=180}},
        //    {"14_2",new TempleteSizeEntity{ ID=2,Width=320,Height=180}},

        //    {"16_1",new TempleteSizeEntity{ ID=2,Width=750,Height=210}},

        //    {"17_1",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_2",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_3",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_4",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_5",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_6",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_7",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_8",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_9",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_10",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_11",new TempleteSizeEntity{ ID=2,Width=186,Height=220}},
        //    {"17_12",new TempleteSizeEntity{ ID=2,Width=186,Height=220}}
        //};
        #endregion
    }
    public class TempleteSizeEntity
    {
        /// <summary>
        ///编号
        /// </summary>  
        public long ID;

        /// <summary>
        ///Width
        /// </summary> 
        public int Width;

        /// <summary>
        /// Height
        /// </summary> 
        public int Height;
    }
}