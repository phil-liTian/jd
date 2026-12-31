using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 付款银行
    /// </summary>
    public enum PayBankType :int
    {
        /// <summary>
        /// 未提供银行信息
        /// </summary>
        [Description("未提供银行信息")]
        None = -1,
        /// <summary>
        /// 未知银行
        /// </summary>
        [Description("未知银行")]
        UnKnow = 0,
        /// <summary>
        ///其他（银行卡以外）
        /// </summary>
        [Description("其他（银行卡以外）")]
        OTHERS = 1,
        /// <summary>
        ///工商银行（借记卡）
        /// </summary>
        [Description("工商银行（借记卡）")]
        ICBC_DEBIT = 2,
        /// <summary>
        ///工商银行（信用卡）
        /// </summary>
        [Description("工商银行（信用卡）")]
        ICBC_CREDIT = 3,
        /// <summary>
        ///农业银行（借记卡）
        /// </summary>
        [Description("农业银行（借记卡）")]
        ABC_DEBIT = 4,
        /// <summary>
        ///农业银行（信用卡）
        /// </summary>
        [Description("农业银行（信用卡）")]
        ABC_CREDIT = 5,
        /// <summary>
        ///邮储银行（信用卡）
        /// </summary>
        [Description("邮储银行（信用卡）")]
        PSBC_CREDIT = 6,
        /// <summary>
        ///邮储银行（借记卡）
        /// </summary>
        [Description("邮储银行（借记卡）")]
        PSBC_DEBIT = 7,
        /// <summary>
        ///建设银行（借记卡）
        /// </summary>
        [Description("建设银行（借记卡）")]
        CCB_DEBIT = 8,
        /// <summary>
        ///建设银行（信用卡）
        /// </summary>
        [Description("建设银行（信用卡）")]
        CCB_CREDIT = 9,
        /// <summary>
        ///招商银行（借记卡）
        /// </summary>
        [Description("招商银行（借记卡）")]
        CMB_DEBIT = 10,
        /// <summary>
        ///招商银行（信用卡）
        /// </summary>
        [Description("招商银行（信用卡）")]
        CMB_CREDIT = 11,
        /// <summary>
        ///中国银行（借记卡）
        /// </summary>
        [Description("中国银行（借记卡）")]
        BOC_DEBIT = 12,
        /// <summary>
        ///中国银行（信用卡）
        /// </summary>
        [Description("中国银行（信用卡）")]
        BOC_CREDIT = 13,
        /// <summary>
        ///交通银行（借记卡）
        /// </summary>
        [Description("交通银行（借记卡）")]
        COMM_DEBIT = 14,
        /// <summary>
        ///交通银行（信用卡）
        /// </summary>
        [Description("交通银行（信用卡）")]
        COMM_CREDIT = 15,
        /// <summary>
        ///浦发银行（借记卡）
        /// </summary>
        [Description("浦发银行（借记卡）")]
        SPDB_DEBIT = 16,
        /// <summary>
        ///浦发银行（信用卡）
        /// </summary>
        [Description("浦发银行（信用卡）")]
        SPDB_CREDIT = 17,
        /// <summary>
        ///广发银行（借记卡）
        /// </summary>
        [Description("广发银行（借记卡）")]
        GDB_DEBIT = 18,
        /// <summary>
        ///广发银行（信用卡）
        /// </summary>
        [Description("广发银行（信用卡）")]
        GDB_CREDIT = 19,
        /// <summary>
        ///民生银行（借记卡）
        /// </summary>
        [Description("民生银行（借记卡）")]
        CMBC_DEBIT = 20,
        /// <summary>
        ///民生银行（信用卡）
        /// </summary>
        [Description("民生银行（信用卡）")]
        CMBC_CREDIT = 21,
        /// <summary>
        ///平安银行（借记卡）
        /// </summary>
        [Description("平安银行（借记卡）")]
        PAB_DEBIT = 22,
        /// <summary>
        ///平安银行（信用卡）
        /// </summary>
        [Description("平安银行（信用卡）")]
        PAB_CREDIT = 23,
        /// <summary>
        ///光大银行（借记卡）
        /// </summary>
        [Description("光大银行（借记卡）")]
        CEB_DEBIT = 24,
        /// <summary>
        ///光大银行（信用卡）
        /// </summary>
        [Description("光大银行（信用卡）")]
        CEB_CREDIT = 25,
        /// <summary>
        ///兴业银行（借记卡）
        /// </summary>
        [Description("兴业银行（借记卡）")]
        CIB_DEBIT = 26,
        /// <summary>
        ///兴业银行（信用卡）
        /// </summary>
        [Description("兴业银行（信用卡）")]
        CIB_CREDIT = 27,
        /// <summary>
        ///中信银行（借记卡）
        /// </summary>
        [Description("中信银行（借记卡）")]
        CITIC_DEBIT = 28,
        /// <summary>
        ///中信银行（信用卡）
        /// </summary>
        [Description("中信银行（信用卡）")]
        CITIC_CREDIT = 29,
        /// <summary>
        ///上海银行（借记卡）
        /// </summary>
        [Description("上海银行（借记卡）")]
        BOSH_DEBIT = 30,
        /// <summary>
        ///上海银行（信用卡）
        /// </summary>
        [Description("上海银行（信用卡）")]
        BOSH_CREDIT = 31,
        /// <summary>
        ///安徽省农村信用社联合社（信用卡）
        /// </summary>
        [Description("安徽省农村信用社联合社（信用卡）")]
        AHRCUB_CREDIT = 32,
        /// <summary>
        ///安徽省农村信用社联合社（借记卡）
        /// </summary>
        [Description("安徽省农村信用社联合社（借记卡）")]
        AHRCUB_DEBIT = 33,
        /// <summary>
        ///百信银行（借记卡）
        /// </summary>
        [Description("百信银行（借记卡）")]
        AIB_DEBIT = 34,
        /// <summary>
        ///鞍山银行（借记卡）
        /// </summary>
        [Description("鞍山银行（借记卡）")]
        ASCB_DEBIT = 35,
        /// <summary>
        ///盘山安泰村镇银行（借记卡）
        /// </summary>
        [Description("盘山安泰村镇银行（借记卡）")]
        ATRB_DEBIT = 36,
        /// <summary>
        ///沧州银行（信用卡）
        /// </summary>
        [Description("沧州银行（信用卡）")]
        BCZ_CREDIT = 37,
        /// <summary>
        ///沧州银行（借记卡）
        /// </summary>
        [Description("沧州银行（借记卡）")]
        BCZ_DEBIT = 38,
        /// <summary>
        ///保定银行（借记卡）
        /// </summary>
        [Description("保定银行（借记卡）")]
        BDB_DEBIT = 39,
        /// <summary>
        ///鄞州银行（信用卡）
        /// </summary>
        [Description("鄞州银行（信用卡）")]
        BEEB_CREDIT = 40,
        /// <summary>
        ///鄞州银行（借记卡）
        /// </summary>
        [Description("鄞州银行（借记卡）")]
        BEEB_DEBIT = 41,
        /// <summary>
        ///贵州银行（借记卡）
        /// </summary>
        [Description("贵州银行（借记卡）")]
        BGZB_DEBIT = 42,
        /// <summary>
        ///河北银行（信用卡）
        /// </summary>
        [Description("河北银行（信用卡）")]
        BHB_CREDIT = 43,
        /// <summary>
        ///河北银行（借记卡）
        /// </summary>
        [Description("河北银行（借记卡）")]
        BHB_DEBIT = 44,
        /// <summary>
        ///北京农商行（信用卡）
        /// </summary>
        [Description("北京农商行（信用卡）")]
        BJRCB_CREDIT = 45,
        /// <summary>
        ///北京农商行（借记卡）
        /// </summary>
        [Description("北京农商行（借记卡）")]
        BJRCB_DEBIT = 46,
        /// <summary>
        ///江西银行（信用卡）
        /// </summary>
        [Description("江西银行（信用卡）")]
        BNC_CREDIT = 47,
        /// <summary>
        ///江西银行（借记卡）
        /// </summary>
        [Description("江西银行（借记卡）")]
        BNC_DEBIT = 48,
        /// <summary>
        ///北京银行（信用卡）
        /// </summary>
        [Description("北京银行（信用卡）")]
        BOB_CREDIT = 49,
        /// <summary>
        ///北京银行（借记卡）
        /// </summary>
        [Description("北京银行（借记卡）")]
        BOB_DEBIT = 50,
        /// <summary>
        ///北部湾银行（信用卡）
        /// </summary>
        [Description("北部湾银行（信用卡）")]
        BOBBG_CREDIT = 51,
        /// <summary>
        ///北部湾银行（借记卡）
        /// </summary>
        [Description("北部湾银行（借记卡）")]
        BOBBG_DEBIT = 52,
        /// <summary>
        ///成都银行（借记卡）
        /// </summary>
        [Description("成都银行（借记卡）")]
        BOCD_DEBIT = 53,
        /// <summary>
        ///承德银行（借记卡）
        /// </summary>
        [Description("承德银行（借记卡）")]
        BOCDB_DEBIT = 54,
        /// <summary>
        ///中银富登村镇银行（借记卡）
        /// </summary>
        [Description("中银富登村镇银行（借记卡）")]
        BOCFB_DEBIT = 55,
        /// <summary>
        ///焦作中旅银行（借记卡）
        /// </summary>
        [Description("焦作中旅银行（借记卡）")]
        BOCTS_DEBIT = 56,
        /// <summary>
        ///东莞银行（信用卡）
        /// </summary>
        [Description("东莞银行（信用卡）")]
        BOD_CREDIT = 57,
        /// <summary>
        ///东莞银行（借记卡）
        /// </summary>
        [Description("东莞银行（借记卡）")]
        BOD_DEBIT = 58,
        /// <summary>
        ///抚顺银行（借记卡）
        /// </summary>
        [Description("抚顺银行（借记卡）")]
        BOFS_DEBIT = 59,
        /// <summary>
        ///海南银行（借记卡）
        /// </summary>
        [Description("海南银行（借记卡）")]
        BOHN_DEBIT = 60,
        /// <summary>
        ///内蒙古银行（信用卡）
        /// </summary>
        [Description("内蒙古银行（信用卡）")]
        BOIMCB_CREDIT = 61,
        /// <summary>
        ///内蒙古银行（借记卡）
        /// </summary>
        [Description("内蒙古银行（借记卡）")]
        BOIMCB_DEBIT = 62,
        /// <summary>
        ///济宁银行（借记卡）
        /// </summary>
        [Description("济宁银行（借记卡）")]
        BOJN_DEBIT = 63,
        /// <summary>
        ///嘉兴银行（借记卡）
        /// </summary>
        [Description("嘉兴银行（借记卡）")]
        BOJX_DEBIT = 64,
        /// <summary>
        ///洛阳银行（借记卡）
        /// </summary>
        [Description("洛阳银行（借记卡）")]
        BOLB_DEBIT = 65,
        /// <summary>
        ///廊坊银行（借记卡）
        /// </summary>
        [Description("廊坊银行（借记卡）")]
        BOLFB_DEBIT = 66,
        /// <summary>
        ///宁夏银行（信用卡）
        /// </summary>
        [Description("宁夏银行（信用卡）")]
        BONX_CREDIT = 67,
        /// <summary>
        ///宁夏银行（借记卡）
        /// </summary>
        [Description("宁夏银行（借记卡）")]
        BONX_DEBIT = 68,
        /// <summary>
        ///平顶山银行（借记卡）
        /// </summary>
        [Description("平顶山银行（借记卡）")]
        BOPDS_DEBIT = 69,
        /// <summary>
        ///盘锦银行（借记卡）
        /// </summary>
        [Description("盘锦银行（借记卡）")]
        BOPJ_DEBIT = 70,
        /// <summary>
        ///青海银行（信用卡）
        /// </summary>
        [Description("青海银行（信用卡）")]
        BOQHB_CREDIT = 71,
        /// <summary>
        ///青海银行（借记卡）
        /// </summary>
        [Description("青海银行（借记卡）")]
        BOQHB_DEBIT = 72,
        /// <summary>
        ///绍兴银行（借记卡）
        /// </summary>
        [Description("绍兴银行（借记卡）")]
        BOSXB_DEBIT = 73,
        /// <summary>
        ///石嘴山银行（借记卡）
        /// </summary>
        [Description("石嘴山银行（借记卡）")]
        BOSZS_DEBIT = 74,
        /// <summary>
        ///唐山银行（借记卡）
        /// </summary>
        [Description("唐山银行（借记卡）")]
        BOTSB_DEBIT = 75,
        /// <summary>
        ///张家口银行（信用卡）
        /// </summary>
        [Description("张家口银行（信用卡）")]
        BOZ_CREDIT = 76,
        /// <summary>
        ///张家口银行（借记卡）
        /// </summary>
        [Description("张家口银行（借记卡）")]
        BOZ_DEBIT = 77,
        /// <summary>
        ///包商银行（信用卡）
        /// </summary>
        [Description("包商银行（信用卡）")]
        BSB_CREDIT = 78,
        /// <summary>
        ///包商银行（借记卡）
        /// </summary>
        [Description("包商银行（借记卡）")]
        BSB_DEBIT = 79,
        /// <summary>
        ///营口银行（借记卡）
        /// </summary>
        [Description("营口银行（借记卡）")]
        BYK_DEBIT = 80,
        /// <summary>
        ///渤海银行（借记卡）
        /// </summary>
        [Description("渤海银行（借记卡）")]
        CBHB_DEBIT = 81,
        /// <summary>
        ///长安银行（信用卡）
        /// </summary>
        [Description("长安银行（信用卡）")]
        CCAB_CREDIT = 82,
        /// <summary>
        ///长安银行（借记卡）
        /// </summary>
        [Description("长安银行（借记卡）")]
        CCAB_DEBIT = 83,
        /// <summary>
        ///成都农商银行（借记卡）
        /// </summary>
        [Description("成都农商银行（借记卡）")]
        CDRCB_DEBIT = 84,
        /// <summary>
        ///花旗银行（信用卡）
        /// </summary>
        [Description("花旗银行（信用卡）")]
        CITIB_CREDIT = 85,
        /// <summary>
        ///花旗银行（借记卡）
        /// </summary>
        [Description("花旗银行（借记卡）")]
        CITIB_DEBIT = 86,
        /// <summary>
        ///江苏长江商业银行（借记卡）
        /// </summary>
        [Description("江苏长江商业银行（借记卡）")]
        CJCCB_DEBIT = 87,
        /// <summary>
        ///重庆银行（信用卡）
        /// </summary>
        [Description("重庆银行（信用卡）")]
        CQB_CREDIT = 88,
        /// <summary>
        ///重庆银行（借记卡）
        /// </summary>
        [Description("重庆银行（借记卡）")]
        CQB_DEBIT = 89,
        /// <summary>
        ///重庆农村商业银行（信用卡）
        /// </summary>
        [Description("重庆农村商业银行（信用卡）")]
        CQRCB_CREDIT = 90,
        /// <summary>
        ///重庆农村商业银行（借记卡）
        /// </summary>
        [Description("重庆农村商业银行（借记卡）")]
        CQRCB_DEBIT = 91,
        /// <summary>
        ///重庆三峡银行（借记卡）
        /// </summary>
        [Description("重庆三峡银行（借记卡）")]
        CQTGB_DEBIT = 92,
        /// <summary>
        ///珠海华润银行（信用卡）
        /// </summary>
        [Description("珠海华润银行（信用卡）")]
        CRB_CREDIT = 93,
        /// <summary>
        ///珠海华润银行（借记卡）
        /// </summary>
        [Description("珠海华润银行（借记卡）")]
        CRB_DEBIT = 94,
        /// <summary>
        ///长沙银行（信用卡）
        /// </summary>
        [Description("长沙银行（信用卡）")]
        CSCB_CREDIT = 95,
        /// <summary>
        ///长沙银行（借记卡）
        /// </summary>
        [Description("长沙银行（借记卡）")]
        CSCB_DEBIT = 96,
        /// <summary>
        ///常熟农商银行（信用卡）
        /// </summary>
        [Description("常熟农商银行（信用卡）")]
        CSRCB_CREDIT = 97,
        /// <summary>
        ///常熟农商银行（借记卡）
        /// </summary>
        [Description("常熟农商银行（借记卡）")]
        CSRCB_DEBIT = 98,
        /// <summary>
        ///三湘银行（借记卡）
        /// </summary>
        [Description("三湘银行（借记卡）")]
        CSXB_DEBIT = 99,
        /// <summary>
        ///朝阳银行（信用卡）
        /// </summary>
        [Description("朝阳银行（信用卡）")]
        CYCB_CREDIT = 100,
        /// <summary>
        ///朝阳银行（借记卡）
        /// </summary>
        [Description("朝阳银行（借记卡）")]
        CYCB_DEBIT = 101,
        /// <summary>
        ///浙商银行（信用卡）
        /// </summary>
        [Description("浙商银行（信用卡）")]
        CZB_CREDIT = 102,
        /// <summary>
        ///浙商银行（借记卡）
        /// </summary>
        [Description("浙商银行（借记卡）")]
        CZB_DEBIT = 103,
        /// <summary>
        ///稠州银行（信用卡）
        /// </summary>
        [Description("稠州银行（信用卡）")]
        CZCB_CREDIT = 104,
        /// <summary>
        ///稠州银行（借记卡）
        /// </summary>
        [Description("稠州银行（借记卡）")]
        CZCB_DEBIT = 105,
        /// <summary>
        ///长治银行（借记卡）
        /// </summary>
        [Description("长治银行（借记卡）")]
        CZCCB_DEBIT = 106,
        /// <summary>
        ///丹东银行（信用卡）
        /// </summary>
        [Description("丹东银行（信用卡）")]
        DANDONGB_CREDIT = 107,
        /// <summary>
        ///丹东银行（借记卡）
        /// </summary>
        [Description("丹东银行（借记卡）")]
        DANDONGB_DEBIT = 108,
        /// <summary>
        ///星展银行（借记卡）
        /// </summary>
        [Description("星展银行（借记卡）")]
        DBSB_DEBIT = 109,
        /// <summary>
        ///大城舜丰村镇银行（借记卡）
        /// </summary>
        [Description("大城舜丰村镇银行（借记卡）")]
        DCSFRB_DEBIT = 110,
        /// <summary>
        ///德惠敦银村镇银行（借记卡）
        /// </summary>
        [Description("德惠敦银村镇银行（借记卡）")]
        DHDYB_DEBIT = 111,
        /// <summary>
        ///调兵山惠民村镇银行（借记卡）
        /// </summary>
        [Description("调兵山惠民村镇银行（借记卡）")]
        DHRB_DEBIT = 112,
        /// <summary>
        ///大连银行（信用卡）
        /// </summary>
        [Description("大连银行（信用卡）")]
        DLB_CREDIT = 113,
        /// <summary>
        ///大连银行（借记卡）
        /// </summary>
        [Description("大连银行（借记卡）")]
        DLB_DEBIT = 114,
        /// <summary>
        ///大连农商行（借记卡）
        /// </summary>
        [Description("大连农商行（借记卡）")]
        DLRCB_DEBIT = 115,
        /// <summary>
        ///东莞农商银行（信用卡）
        /// </summary>
        [Description("东莞农商银行（信用卡）")]
        DRCB_CREDIT = 116,
        /// <summary>
        ///东莞农商银行（借记卡）
        /// </summary>
        [Description("东莞农商银行（借记卡）")]
        DRCB_DEBIT = 117,
        /// <summary>
        ///大新银行（借记卡）
        /// </summary>
        [Description("大新银行（借记卡）")]
        DSB_DEBIT = 118,
        /// <summary>
        ///大同银行（借记卡）
        /// </summary>
        [Description("大同银行（借记卡）")]
        DTCCB_DEBIT = 119,
        /// <summary>
        ///东营银行（信用卡）
        /// </summary>
        [Description("东营银行（信用卡）")]
        DYB_CREDIT = 120,
        /// <summary>
        ///东营银行（借记卡）
        /// </summary>
        [Description("东营银行（借记卡）")]
        DYB_DEBIT = 121,
        /// <summary>
        ///长城华西银行（借记卡）
        /// </summary>
        [Description("长城华西银行（借记卡）")]
        DYCCB_DEBIT = 122,
        /// <summary>
        ///东营莱商村镇银行（借记卡）
        /// </summary>
        [Description("东营莱商村镇银行（借记卡）")]
        DYLSB_DEBIT = 123,
        /// <summary>
        ///德州银行（借记卡）
        /// </summary>
        [Description("德州银行（借记卡）")]
        DZB_DEBIT = 124,
        /// <summary>
        ///达州银行（借记卡）
        /// </summary>
        [Description("达州银行（借记卡）")]
        DZCCB_DEBIT = 125,
        /// <summary>
        ///鼎业村镇银行（借记卡）
        /// </summary>
        [Description("鼎业村镇银行（借记卡）")]
        EDRB_DEBIT = 126,
        /// <summary>
        ///玉山银行（借记卡）
        /// </summary>
        [Description("玉山银行（借记卡）")]
        ESUNB_DEBIT = 127,
        /// <summary>
        ///富邦华一银行（借记卡）
        /// </summary>
        [Description("富邦华一银行（借记卡）")]
        FBB_DEBIT = 128,
        /// <summary>
        ///富滇银行（信用卡）
        /// </summary>
        [Description("富滇银行（信用卡）")]
        FDB_CREDIT = 129,
        /// <summary>
        ///富滇银行（借记卡）
        /// </summary>
        [Description("富滇银行（借记卡）")]
        FDB_DEBIT = 130,
        /// <summary>
        ///福建海峡银行（信用卡）
        /// </summary>
        [Description("福建海峡银行（信用卡）")]
        FJHXB_CREDIT = 131,
        /// <summary>
        ///福建海峡银行（借记卡）
        /// </summary>
        [Description("福建海峡银行（借记卡）")]
        FJHXB_DEBIT = 132,
        /// <summary>
        ///福建农信银行（信用卡）
        /// </summary>
        [Description("福建农信银行（信用卡）")]
        FJNX_CREDIT = 133,
        /// <summary>
        ///福建农信银行（借记卡）
        /// </summary>
        [Description("福建农信银行（借记卡）")]
        FJNX_DEBIT = 134,
        /// <summary>
        ///阜新银行（信用卡）
        /// </summary>
        [Description("阜新银行（信用卡）")]
        FUXINB_CREDIT = 135,
        /// <summary>
        ///阜新银行（借记卡）
        /// </summary>
        [Description("阜新银行（借记卡）")]
        FUXINB_DEBIT = 136,
        /// <summary>
        ///费县梁邹村镇银行（借记卡）
        /// </summary>
        [Description("费县梁邹村镇银行（借记卡）")]
        FXLZB_DEBIT = 137,
        /// <summary>
        ///贵安新区发展村镇银行（借记卡）
        /// </summary>
        [Description("贵安新区发展村镇银行（借记卡）")]
        GADRB_DEBIT = 138,
        /// <summary>
        ///广东华兴银行（借记卡）
        /// </summary>
        [Description("广东华兴银行（借记卡）")]
        GDHX_DEBIT = 139,
        /// <summary>
        ///南粤银行（信用卡）
        /// </summary>
        [Description("南粤银行（信用卡）")]
        GDNYB_CREDIT = 140,
        /// <summary>
        ///南粤银行（借记卡）
        /// </summary>
        [Description("南粤银行（借记卡）")]
        GDNYB_DEBIT = 141,
        /// <summary>
        ///广东农信银行（借记卡）
        /// </summary>
        [Description("广东农信银行（借记卡）")]
        GDRCU_DEBIT = 142,
        /// <summary>
        ///桂林银行（信用卡）
        /// </summary>
        [Description("桂林银行（信用卡）")]
        GLB_CREDIT = 143,
        /// <summary>
        ///桂林银行（借记卡）
        /// </summary>
        [Description("桂林银行（借记卡）")]
        GLB_DEBIT = 144,
        /// <summary>
        ///桂林国民村镇银行（借记卡）
        /// </summary>
        [Description("桂林国民村镇银行（借记卡）")]
        GLGMCB_DEBIT = 145,
        /// <summary>
        ///广州农商银行（信用卡）
        /// </summary>
        [Description("广州农商银行（信用卡）")]
        GRCB_CREDIT = 146,
        /// <summary>
        ///广州农商银行（借记卡）
        /// </summary>
        [Description("广州农商银行（借记卡）")]
        GRCB_DEBIT = 147,
        /// <summary>
        ///甘肃银行（借记卡）
        /// </summary>
        [Description("甘肃银行（借记卡）")]
        GSB_DEBIT = 148,
        /// <summary>
        ///甘肃农信（借记卡）
        /// </summary>
        [Description("甘肃农信（借记卡）")]
        GSNX_DEBIT = 149,
        /// <summary>
        ///广阳舜丰村镇银行（借记卡）
        /// </summary>
        [Description("广阳舜丰村镇银行（借记卡）")]
        GSRB_DEBIT = 150,
        /// <summary>
        ///广西农信（信用卡）
        /// </summary>
        [Description("广西农信（信用卡）")]
        GXNX_CREDIT = 151,
        /// <summary>
        ///广西农信（借记卡）
        /// </summary>
        [Description("广西农信（借记卡）")]
        GXNX_DEBIT = 152,
        /// <summary>
        ///贵阳银行（信用卡）
        /// </summary>
        [Description("贵阳银行（信用卡）")]
        GYCB_CREDIT = 153,
        /// <summary>
        ///贵阳银行（借记卡）
        /// </summary>
        [Description("贵阳银行（借记卡）")]
        GYCB_DEBIT = 154,
        /// <summary>
        ///广州银行（信用卡）
        /// </summary>
        [Description("广州银行（信用卡）")]
        GZCB_CREDIT = 155,
        /// <summary>
        ///广州银行（借记卡）
        /// </summary>
        [Description("广州银行（借记卡）")]
        GZCB_DEBIT = 156,
        /// <summary>
        ///赣州银行（信用卡）
        /// </summary>
        [Description("赣州银行（信用卡）")]
        GZCCB_CREDIT = 157,
        /// <summary>
        ///赣州银行（借记卡）
        /// </summary>
        [Description("赣州银行（借记卡）")]
        GZCCB_DEBIT = 158,
        /// <summary>
        ///贵州农信（借记卡）
        /// </summary>
        [Description("贵州农信（借记卡）")]
        GZNX_DEBIT = 159,
        /// <summary>
        ///海南农信（信用卡）
        /// </summary>
        [Description("海南农信（信用卡）")]
        HAINNX_CREDIT = 160,
        /// <summary>
        ///海南农信（借记卡）
        /// </summary>
        [Description("海南农信（借记卡）")]
        HAINNX_DEBIT = 161,
        /// <summary>
        ///韩亚银行（借记卡）
        /// </summary>
        [Description("韩亚银行（借记卡）")]
        HANAB_DEBIT = 162,
        /// <summary>
        ///湖北银行（信用卡）
        /// </summary>
        [Description("湖北银行（信用卡）")]
        HBCB_CREDIT = 163,
        /// <summary>
        ///湖北银行（借记卡）
        /// </summary>
        [Description("湖北银行（借记卡）")]
        HBCB_DEBIT = 164,
        /// <summary>
        ///湖北农信（信用卡）
        /// </summary>
        [Description("湖北农信（信用卡）")]
        HBNX_CREDIT = 165,
        /// <summary>
        ///湖北农信（借记卡）
        /// </summary>
        [Description("湖北农信（借记卡）")]
        HBNX_DEBIT = 166,
        /// <summary>
        ///邯郸银行（借记卡）
        /// </summary>
        [Description("邯郸银行（借记卡）")]
        HDCB_DEBIT = 167,
        /// <summary>
        ///河北农信（借记卡）
        /// </summary>
        [Description("河北农信（借记卡）")]
        HEBNX_DEBIT = 168,
        /// <summary>
        ///恒丰银行（信用卡）
        /// </summary>
        [Description("恒丰银行（信用卡）")]
        HFB_CREDIT = 169,
        /// <summary>
        ///恒丰银行（借记卡）
        /// </summary>
        [Description("恒丰银行（借记卡）")]
        HFB_DEBIT = 170,
        /// <summary>
        ///汉口银行（信用卡）
        /// </summary>
        [Description("汉口银行（信用卡）")]
        HKB_CREDIT = 171,
        /// <summary>
        ///汉口银行（借记卡）
        /// </summary>
        [Description("汉口银行（借记卡）")]
        HKB_DEBIT = 172,
        /// <summary>
        ///东亚银行（信用卡）
        /// </summary>
        [Description("东亚银行（信用卡）")]
        HKBEA_CREDIT = 173,
        /// <summary>
        ///东亚银行（借记卡）
        /// </summary>
        [Description("东亚银行（借记卡）")]
        HKBEA_DEBIT = 174,
        /// <summary>
        ///海口联合农商银行（借记卡）
        /// </summary>
        [Description("海口联合农商银行（借记卡）")]
        HKUB_DEBIT = 175,
        /// <summary>
        ///葫芦岛银行（借记卡）
        /// </summary>
        [Description("葫芦岛银行（借记卡）")]
        HLDCCB_DEBIT = 176,
        /// <summary>
        ///和龙敦银村镇银行（借记卡）
        /// </summary>
        [Description("和龙敦银村镇银行（借记卡）")]
        HLDYB_DEBIT = 177,
        /// <summary>
        ///黑龙江农信社（借记卡）
        /// </summary>
        [Description("黑龙江农信社（借记卡）")]
        HLJRCUB_DEBIT = 178,
        /// <summary>
        ///哈密银行（借记卡）
        /// </summary>
        [Description("哈密银行（借记卡）")]
        HMCCB_DEBIT = 179,
        /// <summary>
        ///河南农信（借记卡）
        /// </summary>
        [Description("河南农信（借记卡）")]
        HNNX_DEBIT = 180,
        /// <summary>
        ///哈尔滨银行（信用卡）
        /// </summary>
        [Description("哈尔滨银行（信用卡）")]
        HRBB_CREDIT = 181,
        /// <summary>
        ///哈尔滨银行（借记卡）
        /// </summary>
        [Description("哈尔滨银行（借记卡）")]
        HRBB_DEBIT = 182,
        /// <summary>
        ///保德慧融村镇银行（借记卡）
        /// </summary>
        [Description("保德慧融村镇银行（借记卡）")]
        HRCB_DEBIT = 183,
        /// <summary>
        ///华融湘江银行（信用卡）
        /// </summary>
        [Description("华融湘江银行（信用卡）")]
        HRXJB_CREDIT = 184,
        /// <summary>
        ///华融湘江银行（借记卡）
        /// </summary>
        [Description("华融湘江银行（借记卡）")]
        HRXJB_DEBIT = 185,
        /// <summary>
        ///徽商银行（信用卡）
        /// </summary>
        [Description("徽商银行（信用卡）")]
        HSB_CREDIT = 186,
        /// <summary>
        ///徽商银行（借记卡）
        /// </summary>
        [Description("徽商银行（借记卡）")]
        HSB_DEBIT = 187,
        /// <summary>
        ///恒生银行（借记卡）
        /// </summary>
        [Description("恒生银行（借记卡）")]
        HSBC_DEBIT = 188,
        /// <summary>
        ///汇丰银行（信用卡）
        /// </summary>
        [Description("汇丰银行（信用卡）")]
        HSBCC_CREDIT = 189,
        /// <summary>
        ///汇丰银行（借记卡）
        /// </summary>
        [Description("汇丰银行（借记卡）")]
        HSBCC_DEBIT = 190,
        /// <summary>
        ///衡水银行（借记卡）
        /// </summary>
        [Description("衡水银行（借记卡）")]
        HSCB_DEBIT = 191,
        /// <summary>
        ///新疆汇和银行（借记卡）
        /// </summary>
        [Description("新疆汇和银行（借记卡）")]
        HUIHEB_DEBIT = 192,
        /// <summary>
        ///湖南农信（借记卡）
        /// </summary>
        [Description("湖南农信（借记卡）")]
        HUNNX_DEBIT = 193,
        /// <summary>
        ///湖商村镇银行（借记卡）
        /// </summary>
        [Description("湖商村镇银行（借记卡）")]
        HUSRB_DEBIT = 194,
        /// <summary>
        ///华夏银行（信用卡）
        /// </summary>
        [Description("华夏银行（信用卡）")]
        HXB_CREDIT = 195,
        /// <summary>
        ///华夏银行（借记卡）
        /// </summary>
        [Description("华夏银行（借记卡）")]
        HXB_DEBIT = 196,
        /// <summary>
        ///杭州银行（信用卡）
        /// </summary>
        [Description("杭州银行（信用卡）")]
        HZB_CREDIT = 197,
        /// <summary>
        ///杭州银行（借记卡）
        /// </summary>
        [Description("杭州银行（借记卡）")]
        HZB_DEBIT = 198,
        /// <summary>
        ///湖州银行（借记卡）
        /// </summary>
        [Description("湖州银行（借记卡）")]
        HZCCB_DEBIT = 199,
        /// <summary>
        ///企业银行（借记卡）
        /// </summary>
        [Description("企业银行（借记卡）")]
        IBKB_DEBIT = 200,
        /// <summary>
        ///晋城银行（借记卡）
        /// </summary>
        [Description("晋城银行（借记卡）")]
        JCB_DEBIT = 201,
        /// <summary>
        ///晋城银行（信用卡）
        /// </summary>
        [Description("晋城银行（信用卡）")]
        JCBK_CREDIT = 202,
        /// <summary>
        ///上海嘉定洪都村镇银行（借记卡）
        /// </summary>
        [Description("上海嘉定洪都村镇银行（借记卡）")]
        JDHDB_DEBIT = 203,
        /// <summary>
        ///景德镇市商业银行（借记卡）
        /// </summary>
        [Description("景德镇市商业银行（借记卡）")]
        JDZCCB_DEBIT = 204,
        /// <summary>
        ///金华银行（信用卡）
        /// </summary>
        [Description("金华银行（信用卡）")]
        JHCCB_CREDIT = 205,
        /// <summary>
        ///金华银行（借记卡）
        /// </summary>
        [Description("金华银行（借记卡）")]
        JHCCB_DEBIT = 206,
        /// <summary>
        ///九江银行（信用卡）
        /// </summary>
        [Description("九江银行（信用卡）")]
        JJCCB_CREDIT = 207,
        /// <summary>
        ///九江银行（借记卡）
        /// </summary>
        [Description("九江银行（借记卡）")]
        JJCCB_DEBIT = 208,
        /// <summary>
        ///吉林银行（信用卡）
        /// </summary>
        [Description("吉林银行（信用卡）")]
        JLB_CREDIT = 209,
        /// <summary>
        ///吉林银行（借记卡）
        /// </summary>
        [Description("吉林银行（借记卡）")]
        JLB_DEBIT = 210,
        /// <summary>
        ///吉林农信（借记卡）
        /// </summary>
        [Description("吉林农信（借记卡）")]
        JLNX_DEBIT = 211,
        /// <summary>
        ///江南农商行（信用卡）
        /// </summary>
        [Description("江南农商行（信用卡）")]
        JNRCB_CREDIT = 212,
        /// <summary>
        ///江南农商行（借记卡）
        /// </summary>
        [Description("江南农商行（借记卡）")]
        JNRCB_DEBIT = 213,
        /// <summary>
        ///江阴农商行（信用卡）
        /// </summary>
        [Description("江阴农商行（信用卡）")]
        JRCB_CREDIT = 214,
        /// <summary>
        ///江阴农商行（借记卡）
        /// </summary>
        [Description("江阴农商行（借记卡）")]
        JRCB_DEBIT = 215,
        /// <summary>
        ///江苏银行（信用卡）
        /// </summary>
        [Description("江苏银行（信用卡）")]
        JSB_CREDIT = 216,
        /// <summary>
        ///江苏银行（借记卡）
        /// </summary>
        [Description("江苏银行（借记卡）")]
        JSB_DEBIT = 217,
        /// <summary>
        ///晋商银行（信用卡）
        /// </summary>
        [Description("晋商银行（信用卡）")]
        JSHB_CREDIT = 218,
        /// <summary>
        ///晋商银行（借记卡）
        /// </summary>
        [Description("晋商银行（借记卡）")]
        JSHB_DEBIT = 219,
        /// <summary>
        ///江苏农信（信用卡）
        /// </summary>
        [Description("江苏农信（信用卡）")]
        JSNX_CREDIT = 220,
        /// <summary>
        ///江苏农信（借记卡）
        /// </summary>
        [Description("江苏农信（借记卡）")]
        JSNX_DEBIT = 221,
        /// <summary>
        ///临朐聚丰村镇银行（借记卡）
        /// </summary>
        [Description("临朐聚丰村镇银行（借记卡）")]
        JUFENGB_DEBIT = 222,
        /// <summary>
        ///西昌金信村镇银行（借记卡）
        /// </summary>
        [Description("西昌金信村镇银行（借记卡）")]
        JXB_DEBIT = 223,
        /// <summary>
        ///江西农信（借记卡）
        /// </summary>
        [Description("江西农信（借记卡）")]
        JXNXB_DEBIT = 224,
        /// <summary>
        ///晋中银行（信用卡）
        /// </summary>
        [Description("晋中银行（信用卡）")]
        JZB_CREDIT = 225,
        /// <summary>
        ///晋中银行（借记卡）
        /// </summary>
        [Description("晋中银行（借记卡）")]
        JZB_DEBIT = 226,
        /// <summary>
        ///锦州银行（信用卡）
        /// </summary>
        [Description("锦州银行（信用卡）")]
        JZCB_CREDIT = 227,
        /// <summary>
        ///锦州银行（借记卡）
        /// </summary>
        [Description("锦州银行（借记卡）")]
        JZCB_DEBIT = 228,
        /// <summary>
        ///天津金城银行（借记卡）
        /// </summary>
        [Description("天津金城银行（借记卡）")]
        KCBEB_DEBIT = 229,
        /// <summary>
        ///昆仑银行（信用卡）
        /// </summary>
        [Description("昆仑银行（信用卡）")]
        KLB_CREDIT = 230,
        /// <summary>
        ///昆仑银行（借记卡）
        /// </summary>
        [Description("昆仑银行（借记卡）")]
        KLB_DEBIT = 231,
        /// <summary>
        ///昆山农商（借记卡）
        /// </summary>
        [Description("昆山农商（借记卡）")]
        KRCB_DEBIT = 232,
        /// <summary>
        ///梅州客商银行（借记卡）
        /// </summary>
        [Description("梅州客商银行（借记卡）")]
        KSHB_DEBIT = 233,
        /// <summary>
        ///库尔勒市商业银行（借记卡）
        /// </summary>
        [Description("库尔勒市商业银行（借记卡）")]
        KUERLECB_DEBIT = 234,
        /// <summary>
        ///陵城圆融村镇银行（借记卡）
        /// </summary>
        [Description("陵城圆融村镇银行（借记卡）")]
        LCYRB_DEBIT = 235,
        /// <summary>
        ///历城圆融村镇银行（借记卡）
        /// </summary>
        [Description("历城圆融村镇银行（借记卡）")]
        LICYRB_DEBIT = 236,
        /// <summary>
        ///龙江银行（借记卡）
        /// </summary>
        [Description("龙江银行（借记卡）")]
        LJB_DEBIT = 237,
        /// <summary>
        ///山东兰陵村镇银行（借记卡）
        /// </summary>
        [Description("山东兰陵村镇银行（借记卡）")]
        LLB_DEBIT = 238,
        /// <summary>
        ///柳林汇泽村镇银行（借记卡）
        /// </summary>
        [Description("柳林汇泽村镇银行（借记卡）")]
        LLHZCB_DEBIT = 239,
        /// <summary>
        ///辽宁农信（借记卡）
        /// </summary>
        [Description("辽宁农信（借记卡）")]
        LNNX_DEBIT = 240,
        /// <summary>
        ///凉山州商业银行（借记卡）
        /// </summary>
        [Description("凉山州商业银行（借记卡）")]
        LPCB_DEBIT = 241,
        /// <summary>
        ///钟山凉都村镇银行（借记卡）
        /// </summary>
        [Description("钟山凉都村镇银行（借记卡）")]
        LPSBLVB_DEBIT = 242,
        /// <summary>
        ///临商银行（信用卡）
        /// </summary>
        [Description("临商银行（信用卡）")]
        LSB_CREDIT = 243,
        /// <summary>
        ///临商银行（借记卡）
        /// </summary>
        [Description("临商银行（借记卡）")]
        LSB_DEBIT = 244,
        /// <summary>
        ///乐山市商业银行（借记卡）
        /// </summary>
        [Description("乐山市商业银行（借记卡）")]
        LSCCB_DEBIT = 245,
        /// <summary>
        ///柳州银行（借记卡）
        /// </summary>
        [Description("柳州银行（借记卡）")]
        LUZB_DEBIT = 246,
        /// <summary>
        ///莱商银行（借记卡）
        /// </summary>
        [Description("莱商银行（借记卡）")]
        LWB_DEBIT = 247,
        /// <summary>
        ///辽阳银行（借记卡）
        /// </summary>
        [Description("辽阳银行（借记卡）")]
        LYYHB_DEBIT = 248,
        /// <summary>
        ///兰州银行（信用卡）
        /// </summary>
        [Description("兰州银行（信用卡）")]
        LZB_CREDIT = 249,
        /// <summary>
        ///兰州银行（借记卡）
        /// </summary>
        [Description("兰州银行（借记卡）")]
        LZB_DEBIT = 250,
        /// <summary>
        ///泸州市商业银行（借记卡）
        /// </summary>
        [Description("泸州市商业银行（借记卡）")]
        LZCCB_DEBIT = 251,
        /// <summary>
        ///闵行上银村镇银行（借记卡）
        /// </summary>
        [Description("闵行上银村镇银行（借记卡）")]
        MHBRB_DEBIT = 252,
        /// <summary>
        ///民泰银行（信用卡）
        /// </summary>
        [Description("民泰银行（信用卡）")]
        MINTAIB_CREDIT = 253,
        /// <summary>
        ///民泰银行（借记卡）
        /// </summary>
        [Description("民泰银行（借记卡）")]
        MINTAIB_DEBIT = 254,
        /// <summary>
        ///牟平胶东村镇银行（借记卡）
        /// </summary>
        [Description("牟平胶东村镇银行（借记卡）")]
        MPJDRB_DEBIT = 255,
        /// <summary>
        ///绵阳市商业银行（借记卡）
        /// </summary>
        [Description("绵阳市商业银行（借记卡）")]
        MYCCB_DEBIT = 256,
        /// <summary>
        ///宁波银行（信用卡）
        /// </summary>
        [Description("宁波银行（信用卡）")]
        NBCB_CREDIT = 257,
        /// <summary>
        ///宁波银行（借记卡）
        /// </summary>
        [Description("宁波银行（借记卡）")]
        NBCB_DEBIT = 258,
        /// <summary>
        ///宁波通商银行（借记卡）
        /// </summary>
        [Description("宁波通商银行（借记卡）")]
        NCB_DEBIT = 259,
        /// <summary>
        ///南洋商业银行（借记卡）
        /// </summary>
        [Description("南洋商业银行（借记卡）")]
        NCBCB_DEBIT = 260,
        /// <summary>
        ///四川天府银行（借记卡）
        /// </summary>
        [Description("四川天府银行（借记卡）")]
        NCCB_DEBIT = 261,
        /// <summary>
        ///南京银行（信用卡）
        /// </summary>
        [Description("南京银行（信用卡）")]
        NJCB_CREDIT = 262,
        /// <summary>
        ///南京银行（借记卡）
        /// </summary>
        [Description("南京银行（借记卡）")]
        NJCB_DEBIT = 263,
        /// <summary>
        ///宁津胶东村镇银行（借记卡）
        /// </summary>
        [Description("宁津胶东村镇银行（借记卡）")]
        NJJDRB_DEBIT = 264,
        /// <summary>
        ///内江兴隆村镇银行（借记卡）
        /// </summary>
        [Description("内江兴隆村镇银行（借记卡）")]
        NJXLRB_DEBIT = 265,
        /// <summary>
        ///内蒙古农信（借记卡）
        /// </summary>
        [Description("内蒙古农信（借记卡）")]
        NMGNX_DEBIT = 266,
        /// <summary>
        ///南宁江南国民村镇银行（借记卡）
        /// </summary>
        [Description("南宁江南国民村镇银行（借记卡）")]
        NNGMB_DEBIT = 267,
        /// <summary>
        ///辽宁振兴银行（借记卡）
        /// </summary>
        [Description("辽宁振兴银行（借记卡）")]
        NUB_DEBIT = 268,
        /// <summary>
        ///南阳村镇银行（借记卡）
        /// </summary>
        [Description("南阳村镇银行（借记卡）")]
        NYCCB_DEBIT = 269,
        /// <summary>
        ///华侨永亨银行（借记卡）
        /// </summary>
        [Description("华侨永亨银行（借记卡）")]
        OCBCWHCB_DEBIT = 270,
        /// <summary>
        ///鄂托克旗汇泽村镇银行（借记卡）
        /// </summary>
        [Description("鄂托克旗汇泽村镇银行（借记卡）")]
        OHVB_DEBIT = 271,
        /// <summary>
        ///鄂尔多斯银行（信用卡）
        /// </summary>
        [Description("鄂尔多斯银行（信用卡）")]
        ORDOSB_CREDIT = 272,
        /// <summary>
        ///鄂尔多斯银行（借记卡）
        /// </summary>
        [Description("鄂尔多斯银行（借记卡）")]
        ORDOSB_DEBIT = 273,
        /// <summary>
        ///平坝鼎立村镇银行（借记卡）
        /// </summary>
        [Description("平坝鼎立村镇银行（借记卡）")]
        PBDLRB_DEBIT = 274,
        /// <summary>
        ///大洼恒丰村镇银行（借记卡）
        /// </summary>
        [Description("大洼恒丰村镇银行（借记卡）")]
        PJDWHFB_DEBIT = 275,
        /// <summary>
        ///浦江嘉银村镇银行（借记卡）
        /// </summary>
        [Description("浦江嘉银村镇银行（借记卡）")]
        PJJYRB_DEBIT = 276,
        /// <summary>
        ///攀枝花银行（借记卡）
        /// </summary>
        [Description("攀枝花银行（借记卡）")]
        PZHCCB_DEBIT = 277,
        /// <summary>
        ///青岛银行（信用卡）
        /// </summary>
        [Description("青岛银行（信用卡）")]
        QDCCB_CREDIT = 278,
        /// <summary>
        ///青岛银行（借记卡）
        /// </summary>
        [Description("青岛银行（借记卡）")]
        QDCCB_DEBIT = 279,
        /// <summary>
        ///秦皇岛银行（借记卡）
        /// </summary>
        [Description("秦皇岛银行（借记卡）")]
        QHDB_DEBIT = 280,
        /// <summary>
        ///齐河胶东村镇银行（借记卡）
        /// </summary>
        [Description("齐河胶东村镇银行（借记卡）")]
        QHJDRB_DEBIT = 281,
        /// <summary>
        ///青海农信（借记卡）
        /// </summary>
        [Description("青海农信（借记卡）")]
        QHNX_DEBIT = 282,
        /// <summary>
        ///衢江上银村镇银行（借记卡）
        /// </summary>
        [Description("衢江上银村镇银行（借记卡）")]
        QJSYB_DEBIT = 283,
        /// <summary>
        ///齐鲁银行（信用卡）
        /// </summary>
        [Description("齐鲁银行（信用卡）")]
        QLB_CREDIT = 284,
        /// <summary>
        ///齐鲁银行（借记卡）
        /// </summary>
        [Description("齐鲁银行（借记卡）")]
        QLB_DEBIT = 285,
        /// <summary>
        ///青隆村镇银行（借记卡）
        /// </summary>
        [Description("青隆村镇银行（借记卡）")]
        QLVB_DEBIT = 286,
        /// <summary>
        ///齐商银行（信用卡）
        /// </summary>
        [Description("齐商银行（信用卡）")]
        QSB_CREDIT = 287,
        /// <summary>
        ///齐商银行（借记卡）
        /// </summary>
        [Description("齐商银行（借记卡）")]
        QSB_DEBIT = 288,
        /// <summary>
        ///泉州银行（信用卡）
        /// </summary>
        [Description("泉州银行（信用卡）")]
        QZCCB_CREDIT = 289,
        /// <summary>
        ///泉州银行（借记卡）
        /// </summary>
        [Description("泉州银行（借记卡）")]
        QZCCB_DEBIT = 290,
        /// <summary>
        ///长子县融汇村镇银行（借记卡）
        /// </summary>
        [Description("长子县融汇村镇银行（借记卡）")]
        RHCB_DEBIT = 291,
        /// <summary>
        ///任丘村镇银行（借记卡）
        /// </summary>
        [Description("任丘村镇银行（借记卡）")]
        RQCZB_DEBIT = 292,
        /// <summary>
        ///瑞信村镇银行（借记卡）
        /// </summary>
        [Description("瑞信村镇银行（借记卡）")]
        RXYHB_DEBIT = 293,
        /// <summary>
        ///日照银行（借记卡）
        /// </summary>
        [Description("日照银行（借记卡）")]
        RZB_DEBIT = 294,
        /// <summary>
        ///渣打银行（信用卡）
        /// </summary>
        [Description("渣打银行（信用卡）")]
        SCB_CREDIT = 295,
        /// <summary>
        ///渣打银行（借记卡）
        /// </summary>
        [Description("渣打银行（借记卡）")]
        SCB_DEBIT = 296,
        /// <summary>
        ///四川农信（借记卡）
        /// </summary>
        [Description("四川农信（借记卡）")]
        SCNX_DEBIT = 297,
        /// <summary>
        ///顺德农商行（信用卡）
        /// </summary>
        [Description("顺德农商行（信用卡）")]
        SDEB_CREDIT = 298,
        /// <summary>
        ///顺德农商行（借记卡）
        /// </summary>
        [Description("顺德农商行（借记卡）")]
        SDEB_DEBIT = 299,
        /// <summary>
        ///山东农信（借记卡）
        /// </summary>
        [Description("山东农信（借记卡）")]
        SDRCU_DEBIT = 300,
        /// <summary>
        ///商河汇金村镇银行（借记卡）
        /// </summary>
        [Description("商河汇金村镇银行（借记卡）")]
        SHHJB_DEBIT = 301,
        /// <summary>
        ///新韩银行（借记卡）
        /// </summary>
        [Description("新韩银行（借记卡）")]
        SHINHAN_DEBIT = 302,
        /// <summary>
        ///上海华瑞银行（借记卡）
        /// </summary>
        [Description("上海华瑞银行（借记卡）")]
        SHRB_DEBIT = 303,
        /// <summary>
        ///盛京银行（信用卡）
        /// </summary>
        [Description("盛京银行（信用卡）")]
        SJB_CREDIT = 304,
        /// <summary>
        ///盛京银行（借记卡）
        /// </summary>
        [Description("盛京银行（借记卡）")]
        SJB_DEBIT = 305,
        /// <summary>
        ///苏宁银行（借记卡）
        /// </summary>
        [Description("苏宁银行（借记卡）")]
        SNB_DEBIT = 306,
        /// <summary>
        ///遂宁银行（借记卡）
        /// </summary>
        [Description("遂宁银行（借记卡）")]
        SNCCB_DEBIT = 307,
        /// <summary>
        ///四平铁西敦银村镇银行（借记卡）
        /// </summary>
        [Description("四平铁西敦银村镇银行（借记卡）")]
        SPDYB_DEBIT = 308,
        /// <summary>
        ///上饶银行（借记卡）
        /// </summary>
        [Description("上饶银行（借记卡）")]
        SRB_DEBIT = 309,
        /// <summary>
        ///上海农商银行（信用卡）
        /// </summary>
        [Description("上海农商银行（信用卡）")]
        SRCB_CREDIT = 310,
        /// <summary>
        ///上海农商银行（借记卡）
        /// </summary>
        [Description("上海农商银行（借记卡）")]
        SRCB_DEBIT = 311,
        /// <summary>
        ///苏州银行（信用卡）
        /// </summary>
        [Description("苏州银行（信用卡）")]
        SUZB_CREDIT = 312,
        /// <summary>
        ///苏州银行（借记卡）
        /// </summary>
        [Description("苏州银行（借记卡）")]
        SUZB_DEBIT = 313,
        /// <summary>
        ///山西农信（借记卡）
        /// </summary>
        [Description("山西农信（借记卡）")]
        SXNX_DEBIT = 314,
        /// <summary>
        ///陕西信合（借记卡）
        /// </summary>
        [Description("陕西信合（借记卡）")]
        SXXH_DEBIT = 315,
        /// <summary>
        ///深圳农商银行（信用卡）
        /// </summary>
        [Description("深圳农商银行（信用卡）")]
        SZRCB_CREDIT = 316,
        /// <summary>
        ///深圳农商银行（借记卡）
        /// </summary>
        [Description("深圳农商银行（借记卡）")]
        SZRCB_DEBIT = 317,
        /// <summary>
        ///泰安银行（信用卡）
        /// </summary>
        [Description("泰安银行（信用卡）")]
        TACCB_CREDIT = 318,
        /// <summary>
        ///泰安银行（借记卡）
        /// </summary>
        [Description("泰安银行（借记卡）")]
        TACCB_DEBIT = 319,
        /// <summary>
        ///太仓农商行（借记卡）
        /// </summary>
        [Description("太仓农商行（借记卡）")]
        TCRCB_DEBIT = 320,
        /// <summary>
        ///天津银行（信用卡）
        /// </summary>
        [Description("天津银行（信用卡）")]
        TJB_CREDIT = 321,
        /// <summary>
        ///天津银行（借记卡）
        /// </summary>
        [Description("天津银行（借记卡）")]
        TJB_DEBIT = 322,
        /// <summary>
        ///天津滨海农商行（信用卡）
        /// </summary>
        [Description("天津滨海农商行（信用卡）")]
        TJBHB_CREDIT = 323,
        /// <summary>
        ///天津滨海农商行（借记卡）
        /// </summary>
        [Description("天津滨海农商行（借记卡）")]
        TJBHB_DEBIT = 324,
        /// <summary>
        ///天津华明村镇银行（借记卡）
        /// </summary>
        [Description("天津华明村镇银行（借记卡）")]
        TJHMB_DEBIT = 325,
        /// <summary>
        ///天津宁河村镇银行（借记卡）
        /// </summary>
        [Description("天津宁河村镇银行（借记卡）")]
        TJNHVB_DEBIT = 326,
        /// <summary>
        ///铁岭银行（借记卡）
        /// </summary>
        [Description("铁岭银行（借记卡）")]
        TLB_DEBIT = 327,
        /// <summary>
        ///铁岭新星村镇银行（借记卡）
        /// </summary>
        [Description("铁岭新星村镇银行（借记卡）")]
        TLVB_DEBIT = 328,
        /// <summary>
        ///图们敦银村镇银行（借记卡）
        /// </summary>
        [Description("图们敦银村镇银行（借记卡）")]
        TMDYB_DEBIT = 329,
        /// <summary>
        ///天津农商（信用卡）
        /// </summary>
        [Description("天津农商（信用卡）")]
        TRCB_CREDIT = 330,
        /// <summary>
        ///天津农商（借记卡）
        /// </summary>
        [Description("天津农商（借记卡）")]
        TRCB_DEBIT = 331,
        /// <summary>
        ///台州银行（信用卡）
        /// </summary>
        [Description("台州银行（信用卡）")]
        TZB_CREDIT = 332,
        /// <summary>
        ///台州银行（借记卡）
        /// </summary>
        [Description("台州银行（借记卡）")]
        TZB_DEBIT = 333,
        /// <summary>
        ///大华银行（借记卡）
        /// </summary>
        [Description("大华银行（借记卡）")]
        UOB_DEBIT = 334,
        /// <summary>
        ///联合村镇银行（借记卡）
        /// </summary>
        [Description("联合村镇银行（借记卡）")]
        URB_DEBIT = 335,
        /// <summary>
        ///村镇银行（借记卡）
        /// </summary>
        [Description("村镇银行（借记卡）")]
        VBCB_DEBIT = 336,
        /// <summary>
        ///武安村镇银行（借记卡）
        /// </summary>
        [Description("武安村镇银行（借记卡）")]
        WACZB_DEBIT = 337,
        /// <summary>
        ///友利银行（借记卡）
        /// </summary>
        [Description("友利银行（借记卡）")]
        WB_DEBIT = 338,
        /// <summary>
        ///微众银行（借记卡）
        /// </summary>
        [Description("微众银行（借记卡）")]
        WEB_DEBIT = 339,
        /// <summary>
        ///蓝海银行（借记卡）
        /// </summary>
        [Description("蓝海银行（借记卡）")]
        WEGOB_DEBIT = 340,
        /// <summary>
        ///潍坊银行（信用卡）
        /// </summary>
        [Description("潍坊银行（信用卡）")]
        WFB_CREDIT = 341,
        /// <summary>
        ///潍坊银行（借记卡）
        /// </summary>
        [Description("潍坊银行（借记卡）")]
        WFB_DEBIT = 342,
        /// <summary>
        ///威海商业银行（信用卡）
        /// </summary>
        [Description("威海商业银行（信用卡）")]
        WHB_CREDIT = 343,
        /// <summary>
        ///威海商业银行（借记卡）
        /// </summary>
        [Description("威海商业银行（借记卡）")]
        WHB_DEBIT = 344,
        /// <summary>
        ///武汉农商行（信用卡）
        /// </summary>
        [Description("武汉农商行（信用卡）")]
        WHRC_CREDIT = 345,
        /// <summary>
        ///武汉农商行（借记卡）
        /// </summary>
        [Description("武汉农商行（借记卡）")]
        WHRC_DEBIT = 346,
        /// <summary>
        ///芜湖圆融村镇银行（借记卡）
        /// </summary>
        [Description("芜湖圆融村镇银行（借记卡）")]
        WHRYVB_DEBIT = 347,
        /// <summary>
        ///吴江农商行（信用卡）
        /// </summary>
        [Description("吴江农商行（信用卡）")]
        WJRCB_CREDIT = 348,
        /// <summary>
        ///吴江农商行（借记卡）
        /// </summary>
        [Description("吴江农商行（借记卡）")]
        WJRCB_DEBIT = 349,
        /// <summary>
        ///乌鲁木齐银行（信用卡）
        /// </summary>
        [Description("乌鲁木齐银行（信用卡）")]
        WLMQB_CREDIT = 350,
        /// <summary>
        ///乌鲁木齐银行（借记卡）
        /// </summary>
        [Description("乌鲁木齐银行（借记卡）")]
        WLMQB_DEBIT = 351,
        /// <summary>
        ///无锡农商行（信用卡）
        /// </summary>
        [Description("无锡农商行（信用卡）")]
        WRCB_CREDIT = 352,
        /// <summary>
        ///无锡农商行（借记卡）
        /// </summary>
        [Description("无锡农商行（借记卡）")]
        WRCB_DEBIT = 353,
        /// <summary>
        ///乌海银行（借记卡）
        /// </summary>
        [Description("乌海银行（借记卡）")]
        WUHAICB_DEBIT = 354,
        /// <summary>
        ///温州银行（信用卡）
        /// </summary>
        [Description("温州银行（信用卡）")]
        WZB_CREDIT = 355,
        /// <summary>
        ///温州银行（借记卡）
        /// </summary>
        [Description("温州银行（借记卡）")]
        WZB_DEBIT = 356,
        /// <summary>
        ///温州民商（借记卡）
        /// </summary>
        [Description("温州民商（借记卡）")]
        WZMSB_DEBIT = 357,
        /// <summary>
        ///西安银行（信用卡）
        /// </summary>
        [Description("西安银行（信用卡）")]
        XAB_CREDIT = 358,
        /// <summary>
        ///西安银行（借记卡）
        /// </summary>
        [Description("西安银行（借记卡）")]
        XAB_DEBIT = 359,
        /// <summary>
        ///许昌新浦村镇银行（借记卡）
        /// </summary>
        [Description("许昌新浦村镇银行（借记卡）")]
        XCXPB_DEBIT = 360,
        /// <summary>
        ///大连鑫汇村镇银行（借记卡）
        /// </summary>
        [Description("大连鑫汇村镇银行（借记卡）")]
        XHB_DEBIT = 361,
        /// <summary>
        ///安顺西航南马村镇银行（借记卡）
        /// </summary>
        [Description("安顺西航南马村镇银行（借记卡）")]
        XHNMB_DEBIT = 362,
        /// <summary>
        ///厦门国际银行（借记卡）
        /// </summary>
        [Description("厦门国际银行（借记卡）")]
        XIB_DEBIT = 363,
        /// <summary>
        ///安徽新安银行（借记卡）
        /// </summary>
        [Description("安徽新安银行（借记卡）")]
        XINANB_DEBIT = 364,
        /// <summary>
        ///新疆银行（借记卡）
        /// </summary>
        [Description("新疆银行（借记卡）")]
        XJB_DEBIT = 365,
        /// <summary>
        ///夏津胶东村镇银行（借记卡）
        /// </summary>
        [Description("夏津胶东村镇银行（借记卡）")]
        XJJDRB_DEBIT = 366,
        /// <summary>
        ///新疆农信银行（借记卡）
        /// </summary>
        [Description("新疆农信银行（借记卡）")]
        XJRCCB_DEBIT = 367,
        /// <summary>
        ///厦门银行（信用卡）
        /// </summary>
        [Description("厦门银行（信用卡）")]
        XMCCB_CREDIT = 368,
        /// <summary>
        ///厦门银行（借记卡）
        /// </summary>
        [Description("厦门银行（借记卡）")]
        XMCCB_DEBIT = 369,
        /// <summary>
        ///元氏信融村镇银行（借记卡）
        /// </summary>
        [Description("元氏信融村镇银行（借记卡）")]
        XRTB_DEBIT = 370,
        /// <summary>
        ///邢台银行（信用卡）
        /// </summary>
        [Description("邢台银行（信用卡）")]
        XTB_CREDIT = 371,
        /// <summary>
        ///邢台银行（借记卡）
        /// </summary>
        [Description("邢台银行（借记卡）")]
        XTB_DEBIT = 372,
        /// <summary>
        ///新网银行（借记卡）
        /// </summary>
        [Description("新网银行（借记卡）")]
        XWB_DEBIT = 373,
        /// <summary>
        ///新乡银行（借记卡）
        /// </summary>
        [Description("新乡银行（借记卡）")]
        XXCB_DEBIT = 374,
        /// <summary>
        ///兴县汇泽村镇银行（借记卡）
        /// </summary>
        [Description("兴县汇泽村镇银行（借记卡）")]
        XXHZCB_DEBIT = 375,
        /// <summary>
        ///新乡新兴村镇银行（借记卡）
        /// </summary>
        [Description("新乡新兴村镇银行（借记卡）")]
        XXRB_DEBIT = 376,
        /// <summary>
        ///信阳平桥中原村镇银行（借记卡）
        /// </summary>
        [Description("信阳平桥中原村镇银行（借记卡）")]
        XYPQZYCB_DEBIT = 377,
        /// <summary>
        ///西藏银行（借记卡）
        /// </summary>
        [Description("西藏银行（借记卡）")]
        XZB_DEBIT = 378,
        /// <summary>
        ///雅安市商业银行（借记卡）
        /// </summary>
        [Description("雅安市商业银行（借记卡）")]
        YACCB_DEBIT = 379,
        /// <summary>
        ///宜宾商业银行（借记卡）
        /// </summary>
        [Description("宜宾商业银行（借记卡）")]
        YBCCB_DEBIT = 380,
        /// <summary>
        ///营口沿海银行（借记卡）
        /// </summary>
        [Description("营口沿海银行（借记卡）")]
        YKCB_DEBIT = 381,
        /// <summary>
        ///亿联银行（借记卡）
        /// </summary>
        [Description("亿联银行（借记卡）")]
        YLB_DEBIT = 382,
        /// <summary>
        ///云南红塔银行（信用卡）
        /// </summary>
        [Description("云南红塔银行（信用卡）")]
        YNHTB_CREDIT = 383,
        /// <summary>
        ///云南红塔银行（借记卡）
        /// </summary>
        [Description("云南红塔银行（借记卡）")]
        YNHTB_DEBIT = 384,
        /// <summary>
        ///云南农信（信用卡）
        /// </summary>
        [Description("云南农信（信用卡）")]
        YNRCCB_CREDIT = 385,
        /// <summary>
        ///云南农信（借记卡）
        /// </summary>
        [Description("云南农信（借记卡）")]
        YNRCCB_DEBIT = 386,
        /// <summary>
        ///阳泉市商业银行（借记卡）
        /// </summary>
        [Description("阳泉市商业银行（借记卡）")]
        YQCCB_DEBIT = 387,
        /// <summary>
        ///玉泉蒙银村镇银行（借记卡）
        /// </summary>
        [Description("玉泉蒙银村镇银行（借记卡）")]
        YQMYRB_DEBIT = 388,
        /// <summary>
        ///黄河农商银行（信用卡）
        /// </summary>
        [Description("黄河农商银行（信用卡）")]
        YRRCB_CREDIT = 389,
        /// <summary>
        ///黄河农商银行（借记卡）
        /// </summary>
        [Description("黄河农商银行（借记卡）")]
        YRRCB_DEBIT = 390,
        /// <summary>
        ///烟台银行（借记卡）
        /// </summary>
        [Description("烟台银行（借记卡）")]
        YTB_DEBIT = 391,
        /// <summary>
        ///沂源博商村镇银行（借记卡）
        /// </summary>
        [Description("沂源博商村镇银行（借记卡）")]
        YYBSCB_DEBIT = 392,
        /// <summary>
        ///遵义新蒲长征村镇银行（借记卡）
        /// </summary>
        [Description("遵义新蒲长征村镇银行（借记卡）")]
        ZCRB_DEBIT = 393,
        /// <summary>
        ///自贡银行（借记卡）
        /// </summary>
        [Description("自贡银行（借记卡）")]
        ZGB_DEBIT = 394,
        /// <summary>
        ///北京中关村银行（借记卡）
        /// </summary>
        [Description("北京中关村银行（借记卡）")]
        ZGCB_DEBIT = 395,
        /// <summary>
        ///庄河汇通村镇银行（借记卡）
        /// </summary>
        [Description("庄河汇通村镇银行（借记卡）")]
        ZHCB_DEBIT = 396,
        /// <summary>
        ///沾化青云村镇银行（借记卡）
        /// </summary>
        [Description("沾化青云村镇银行（借记卡）")]
        ZHQYTB_DEBIT = 397,
        /// <summary>
        ///紫金农商银行（借记卡）
        /// </summary>
        [Description("紫金农商银行（借记卡）")]
        ZJB_DEBIT = 398,
        /// <summary>
        ///兰溪越商银行（借记卡）
        /// </summary>
        [Description("兰溪越商银行（借记卡）")]
        ZJLXRB_DEBIT = 399,
        /// <summary>
        ///浙江农信（信用卡）
        /// </summary>
        [Description("浙江农信（信用卡）")]
        ZJRCUB_CREDIT = 400,
        /// <summary>
        ///浙江农信（借记卡）
        /// </summary>
        [Description("浙江农信（借记卡）")]
        ZJRCUB_DEBIT = 401,
        /// <summary>
        ///浙江泰隆银行（信用卡）
        /// </summary>
        [Description("浙江泰隆银行（信用卡）")]
        ZJTLCB_CREDIT = 402,
        /// <summary>
        ///浙江泰隆银行（借记卡）
        /// </summary>
        [Description("浙江泰隆银行（借记卡）")]
        ZJTLCB_DEBIT = 403,
        /// <summary>
        ///张家港农商行（信用卡）
        /// </summary>
        [Description("张家港农商行（信用卡）")]
        ZRCB_CREDIT = 404,
        /// <summary>
        ///张家港农商行（借记卡）
        /// </summary>
        [Description("张家港农商行（借记卡）")]
        ZRCB_DEBIT = 405,
        /// <summary>
        ///中山小榄村镇银行（借记卡）
        /// </summary>
        [Description("中山小榄村镇银行（借记卡）")]
        ZSXKCCB_DEBIT = 406,
        /// <summary>
        ///中原银行（信用卡）
        /// </summary>
        [Description("中原银行（信用卡）")]
        ZYB_CREDIT = 407,
        /// <summary>
        ///中原银行（借记卡）
        /// </summary>
        [Description("中原银行（借记卡）")]
        ZYB_DEBIT = 408,
        /// <summary>
        ///郑州银行（信用卡）
        /// </summary>
        [Description("郑州银行（信用卡）")]
        ZZB_CREDIT = 409,
        /// <summary>
        ///郑州银行（借记卡）
        /// </summary>
        [Description("郑州银行（借记卡）")]
        ZZB_DEBIT = 410,
        /// <summary>
        ///枣庄银行（借记卡）
        /// </summary>
        [Description("枣庄银行（借记卡）")]
        ZZCCB_DEBIT = 411,
        /// <summary>
        ///DINERSCLUD
        /// </summary>
        [Description("DINERSCLUD")]
        DINERSCLUD = 412,
        /// <summary>
        ///MASTERCARD
        /// </summary>
        [Description("MASTERCARD")]
        MASTERCARD = 413,
        /// <summary>
        ///VISA
        /// </summary>
        [Description("VISA")]
        VISA = 414,
        /// <summary>
        ///AMERICANEXPRESS
        /// </summary>
        [Description("AMERICANEXPRESS")]
        AMERICANEXPRESS = 415,
        /// <summary>
        ///DISCOVER
        /// </summary>
        [Description("DISCOVER")]
        DISCOVER = 416,
    }
}
