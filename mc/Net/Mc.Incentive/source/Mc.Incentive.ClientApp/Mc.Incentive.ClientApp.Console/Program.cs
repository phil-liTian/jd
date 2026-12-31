using Mc.Incentive.ClientApp.Console.Core;
//using Mc.Incentive.ClientApp.Service._201704;
using Mc.Incentive.Entity._201704;
using Mc.Incentive.Repository;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.Console
{
    //class Program
    //{
        ///// <summary>
        ///// 临时满赠服务
        ///// </summary>
        //private static TempIncentiveService tiService = new TempIncentiveService();

        ///// <summary>
        ///// 商场ID
        ///// </summary>
        //private static long MallID { get; set; } = 0;

        ///// <summary>
        ///// 满赠规则ID
        ///// </summary>
        //private static long IRID { get; set; } = 0;

        ///// <summary>
        ///// 满赠规则名称
        ///// </summary>
        //private static string IRName { get; set; }

        //static void Main(string[] args)
        //{
        //    #region 初始化卡卷接口服务

        //    var cvServiceRpc = new RpcHttpClient(WebConfig.Service_Coupon);
        //    Mc.CardVoucher.Service.Client.APIClient.Init(cvServiceRpc);

        //    #endregion

        //    InitTempIncentiveData();
        //}

        ///// <summary>
        ///// 初始化临时满赠数据
        ///// </summary>
        //private static void InitTempIncentiveData()
        //{
        //    System.Console.WriteLine("欢迎进入【临时满赠系统数据初始化系统】！");
        //    System.Console.WriteLine("使用系统须知：切记系统如果提示只能输入数字如果输入啦非数字的字符进入系统，则系统将崩溃之前所未完成的操作都将失效！！！一切请按照系统提示进行操作，否则后果自负！！！");
        //    System.Console.WriteLine("");
        //    System.Console.WriteLine("");
        //    System.Console.WriteLine("");
        //    System.Console.WriteLine("");
        //    System.Console.WriteLine("请选择需要进入的数据初始化流程：1：满赠规则新增流程  2：满赠券规则投放流程");
        //    bool IsAdd = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;
        //    if (IsAdd)
        //    {
        //        #region 【满赠规则新增流程】

        //        System.Console.WriteLine("欢迎进入【满赠规则新增流程】！");
        //        System.Console.WriteLine("");
        //        System.Console.WriteLine("");
        //        var entity = new IncentiveRule_201704();
        //        System.Console.WriteLine("请输入满赠名称：");
        //        entity.Name = System.Console.ReadLine();
        //        IRName = entity.Name;


        //        System.Console.WriteLine("请输入参与满赠的商场ID【只能输入数字，必须为正整数】：");
        //        entity.MallID = Convert.ToInt32(System.Console.ReadLine());

        //        System.Console.WriteLine("请输入满赠的开始时间（格式为：yyyy-MM-dd HH:mm:ss）[不输入则从当天开始]：");
        //        var beginTime = System.Console.ReadLine();
        //        if (string.IsNullOrWhiteSpace(beginTime))
        //        {
        //            entity.BeginTime = DateTime.Now.Date;
        //        }
        //        else
        //        {
        //            entity.BeginTime = Convert.ToDateTime(beginTime);
        //        }

        //        System.Console.WriteLine("请输入满赠的结束时间（格式为：yyyy-MM-dd HH:mm:ss）[不输入则30天后结束]：");
        //        var endTime = System.Console.ReadLine();
        //        if (string.IsNullOrWhiteSpace(endTime))
        //        {
        //            entity.EndTime = DateTime.Now.Date.AddDays(30);
        //        }
        //        else
        //        {
        //            entity.EndTime = Convert.ToDateTime(endTime);
        //        }

        //        System.Console.WriteLine("是否为新用户专享：1：是  2：否");
        //        entity.IsNewUser = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;

        //        System.Console.WriteLine("即将录入满赠金额与发券数量（满赠金额与数量是可以录入多个的）：");

        //        var ruleList = new List<Rule_201704>();
        //        AddRule(ref ruleList);
        //        entity.RuleList = ruleList;

        //        System.Console.WriteLine("");
        //        System.Console.WriteLine("---------------");
        //        System.Console.WriteLine("满赠规则信息确认：");
        //        System.Console.WriteLine("满赠名称：{0}", entity.Name);
        //        System.Console.WriteLine("商场ID：{0}", entity.MallID);
        //        System.Console.WriteLine("开始时间：{0}", entity.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"));
        //        System.Console.WriteLine("结束时间：{0}", entity.EndTime.ToString("yyyy-MM-dd HH:mm:ss"));
        //        System.Console.WriteLine("是否为新用户专享：{0}", entity.IsNewUser ? "是" : "否");

        //        foreach (var item in entity.RuleList)
        //        {
        //            System.Console.WriteLine("满【{0}】元，赠【{1}】张券", item.Money, item.SendCouponCount);
        //        }

        //        System.Console.WriteLine("---------------");
        //        System.Console.WriteLine("");

        //        System.Console.WriteLine("是否新增：1：新增  2：不新增");
        //        IsAdd = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;
        //        if (IsAdd)
        //        {
        //            MallID = entity.MallID;
        //            tiService.AddIncentiveRule(entity);

        //            IRID = entity.ID;
        //            System.Console.WriteLine("新增成功！满赠规则ID为【{0}】", entity.ID);
        //            System.Console.WriteLine("");
        //            System.Console.WriteLine("切记【满赠规则ID】很重要，是接下来投放券时候必须输入的值，一定要记下来哦！");
        //            System.Console.WriteLine("");
        //            System.Console.WriteLine("三次回车之后重新进入新增流程，无需进入新关闭窗口！");
        //            System.Console.ReadLine();
        //            System.Console.ReadLine();
        //            System.Console.ReadLine();

        //            #region 重新进入【临时满赠系统数据初始化系统】

        //            System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //            System.Console.WriteLine("10");
        //            System.Console.WriteLine("9");
        //            System.Console.WriteLine("8");
        //            System.Console.WriteLine("7");
        //            System.Console.WriteLine("6");
        //            System.Console.WriteLine("5");
        //            System.Console.WriteLine("4");
        //            System.Console.WriteLine("3");
        //            System.Console.WriteLine("2");
        //            System.Console.WriteLine("1");
        //            InitTempIncentiveData();

        //            #endregion
        //        }
        //        else
        //        {
        //            #region 重新进入【临时满赠系统数据初始化系统】

        //            System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //            System.Console.WriteLine("10");
        //            System.Console.WriteLine("9");
        //            System.Console.WriteLine("8");
        //            System.Console.WriteLine("7");
        //            System.Console.WriteLine("6");
        //            System.Console.WriteLine("5");
        //            System.Console.WriteLine("4");
        //            System.Console.WriteLine("3");
        //            System.Console.WriteLine("2");
        //            System.Console.WriteLine("1");
        //            InitTempIncentiveData();

        //            #endregion
        //        }

        //        #endregion
        //    }
        //    else
        //    {
        //        #region 【满赠券规则投放流程】

        //        System.Console.WriteLine("欢迎进入【满赠券规则投放流程】！");
        //        System.Console.WriteLine("");
        //        System.Console.WriteLine("");
        //        var entity = new CouponPutInInfo_201704();

        //        #region 获取MallID

        //        System.Console.WriteLine("请输入商场ID【只能输入数字，必须为正整数】：");
        //        if (MallID > 0)
        //        {
        //            System.Console.WriteLine("系统检测到你刚刚使用的MallID为【{0}】,请问是否继续使用。如需继续使用直接回车即可！", MallID);
        //        }
        //        string mallid = System.Console.ReadLine();
        //        if (string.IsNullOrEmpty(mallid))
        //        {
        //            entity.MallID = MallID;
        //        }
        //        else
        //        {
        //            entity.MallID = Convert.ToInt32(mallid);
        //            MallID = entity.MallID;
        //        }

        //        #endregion

        //        #region 获取满赠规则ID

        //        System.Console.WriteLine("请输入满赠规则ID【只能输入数字，必须为正整数】：");
        //        if (IRID > 0)
        //        {
        //            System.Console.WriteLine("系统检测到输入（新增）的满赠规则ID为【{0}】,请问是否直接使用。如需继续使用直接回车即可！", IRID);
        //        }
        //        string irid = System.Console.ReadLine();
        //        if (string.IsNullOrEmpty(irid))
        //        {
        //            entity.IRID = IRID;
        //        }
        //        else
        //        {
        //            entity.IRID = Convert.ToInt32(irid);
        //            IRID = entity.IRID;
        //        }

        //        #endregion

        //        #region 获取满赠规则名称

        //        System.Console.WriteLine("请输入满赠规则名称：");
        //        if (!string.IsNullOrEmpty(IRName))
        //        {
        //            System.Console.WriteLine("系统检测到输入（新增）的满赠规则名称为【{0}】,请问是否直接使用。如需继续使用直接回车即可！", IRName);
        //        }
        //        string irname = System.Console.ReadLine();
        //        if (!string.IsNullOrEmpty(irname))
        //        {
        //            IRName = irname;
        //        }

        //        #endregion

        //        System.Console.WriteLine("请输入券规则ID【只能输入数字，必须为正整数】：");
        //        entity.CVRID = Convert.ToInt32(System.Console.ReadLine());

        //        System.Console.WriteLine("请输入投放的库存总数【只能输入数字，必须为正整数】：");
        //        int StoreCount = Convert.ToInt32(System.Console.ReadLine());


        //        System.Console.WriteLine("是否开启每人无限领取：1：开启  2：不开启");
        //        bool IsEPMaxGetInfinite = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;

        //        //每人最多领取数量（输入数字正整数）
        //        int EPMaxGet = 0;
        //        if (!IsEPMaxGetInfinite)
        //        {
        //            System.Console.WriteLine("请输入每人最多领取数量【只能输入数字，必须为正整数】：");
        //            EPMaxGet = Convert.ToInt32(System.Console.ReadLine());
        //        }

        //        System.Console.WriteLine("是否开启每日无限领取：1：开启  2：不开启");
        //        bool IsEDMaxGetInfinite = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;

        //        //每日最多领取数量
        //        int EDMaxGet = 0;
        //        if (!IsEDMaxGetInfinite)
        //        {
        //            System.Console.WriteLine("请输入每日最多领取数量【只能输入数字，必须为正整数】：");
        //            EDMaxGet = Convert.ToInt32(System.Console.ReadLine());
        //        }

        //        System.Console.WriteLine("");
        //        System.Console.WriteLine("---------------");
        //        System.Console.WriteLine("券规则投放信息确认：");
        //        System.Console.WriteLine("商场ID：{0}", entity.MallID);
        //        System.Console.WriteLine("满赠规则ID：{0}", entity.IRID);
        //        System.Console.WriteLine("满赠规则名称：{0}", IRName);
        //        System.Console.WriteLine("券规则ID：{0}", entity.CVRID);
        //        System.Console.WriteLine("投放库存总数：{0}", StoreCount);
        //        System.Console.WriteLine("每人无限领取：{0}", IsEPMaxGetInfinite ? "开启" : "不开启");
        //        if (!IsEPMaxGetInfinite)
        //        {
        //            System.Console.WriteLine("每人最多领取数量：{0}", EPMaxGet);
        //        }
        //        System.Console.WriteLine("每日无限领取：{0}", IsEDMaxGetInfinite ? "开启" : "不开启");
        //        if (!IsEDMaxGetInfinite)
        //        {
        //            System.Console.WriteLine("每日最多领取数量：{0}", EDMaxGet);
        //        }
        //        System.Console.WriteLine("---------------");
        //        System.Console.WriteLine("");


        //        System.Console.WriteLine("是否开始投放：1：投放  2：不投放");
        //        IsAdd = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;
        //        if (IsAdd)
        //        {
        //            //查询券规则是否存在
        //            var cvr = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCVRByMallIDAndIDSync(new CardVoucher.ContractModel.CouponCVRSearchParam() { CVRID = entity.CVRID, MallID = entity.MallID });
        //            if (cvr.Code != CardVoucher.Enum.Code.Success || cvr.Data == null)
        //            {
        //                System.Console.WriteLine("券规则ID错误！3次回车之后将重新启动系统...");

        //                System.Console.ReadLine();
        //                System.Console.ReadLine();
        //                System.Console.ReadLine();

        //                #region 重新进入【临时满赠系统数据初始化系统】

        //                System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //                System.Console.WriteLine("10");
        //                System.Console.WriteLine("9");
        //                System.Console.WriteLine("8");
        //                System.Console.WriteLine("7");
        //                System.Console.WriteLine("6");
        //                System.Console.WriteLine("5");
        //                System.Console.WriteLine("4");
        //                System.Console.WriteLine("3");
        //                System.Console.WriteLine("2");
        //                System.Console.WriteLine("1");
        //                InitTempIncentiveData();

        //                #endregion
        //            }

        //            entity.CouponName = cvr.Data.Name;
        //            entity.CouponRuleNo = cvr.Data.RuleNo;
        //            entity.CouponType = (int)cvr.Data.Type;

        //            //新增满赠券投放数据
        //            tiService.AddCouponPutInInfo(entity);

        //            var apiParam = new List<CardVoucher.ContractModel.PutInCoupon>();
        //            apiParam.Add(new CardVoucher.ContractModel.PutInCoupon()
        //            {
        //                CardVoucherRuleID = entity.CVRID,
        //                MallID = entity.MallID,
        //                PutInChannelID = 14,
        //                StoreCount = StoreCount,
        //                IsEPMaxGetInfinite = IsEPMaxGetInfinite,
        //                EPMaxGet = EPMaxGet,
        //                IsEDMaxGetInfinite = IsEDMaxGetInfinite,
        //                EDMaxGet = EDMaxGet,
        //                ThirdPartyID = IRID,
        //                ThirdPartyName = IRName,
        //                ThirdPartyItemID = entity.ID,
        //                UpdateID = 12538,
        //                UpdateName = "杨江军",
        //                CreateID = 12538,
        //                CreateName = "杨江军",
        //                CreateTime = DateTime.Now,
        //                Type = cvr.Data.Type
        //            });
        //            //开始投放
        //            var apiResult = Mc.CardVoucher.Service.Client.APIClient.GetInstance.InitPutInSyncV2(apiParam);
        //            if (apiResult.Code == CardVoucher.Enum.Code.Success)
        //            {
        //                var data = apiResult.Data[(IRID + entity.ID).ToString()];
        //                if (data.Code == CardVoucher.Enum.Code.Success)
        //                {
        //                    entity.PICMID = Convert.ToInt64(data.Data);
        //                    //更新投放ID
        //                    tiService.ModifyCouponPutInInfo(entity);
        //                    System.Console.WriteLine("投放成功！投放ID为【{0}】，3次回车之后将重新启动系统...", data.Data);

        //                    System.Console.ReadLine();
        //                    System.Console.ReadLine();
        //                    System.Console.ReadLine();

        //                    #region 重新进入【临时满赠系统数据初始化系统】

        //                    System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //                    System.Console.WriteLine("10");
        //                    System.Console.WriteLine("9");
        //                    System.Console.WriteLine("8");
        //                    System.Console.WriteLine("7");
        //                    System.Console.WriteLine("6");
        //                    System.Console.WriteLine("5");
        //                    System.Console.WriteLine("4");
        //                    System.Console.WriteLine("3");
        //                    System.Console.WriteLine("2");
        //                    System.Console.WriteLine("1");
        //                    InitTempIncentiveData();

        //                    #endregion
        //                }
        //            }
        //            else
        //            {
        //                System.Console.WriteLine("投放失败！3次回车之后将重新启动系统...");

        //                System.Console.ReadLine();
        //                System.Console.ReadLine();
        //                System.Console.ReadLine();

        //                #region 重新进入【临时满赠系统数据初始化系统】

        //                System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //                System.Console.WriteLine("10");
        //                System.Console.WriteLine("9");
        //                System.Console.WriteLine("8");
        //                System.Console.WriteLine("7");
        //                System.Console.WriteLine("6");
        //                System.Console.WriteLine("5");
        //                System.Console.WriteLine("4");
        //                System.Console.WriteLine("3");
        //                System.Console.WriteLine("2");
        //                System.Console.WriteLine("1");
        //                InitTempIncentiveData();

        //                #endregion
        //            }
        //        }
        //        else
        //        {
        //            #region 重新进入【临时满赠系统数据初始化系统】

        //            System.Console.WriteLine("即将重新进入【临时满赠系统数据初始化系统】...");
        //            System.Console.WriteLine("10");
        //            System.Console.WriteLine("9");
        //            System.Console.WriteLine("8");
        //            System.Console.WriteLine("7");
        //            System.Console.WriteLine("6");
        //            System.Console.WriteLine("5");
        //            System.Console.WriteLine("4");
        //            System.Console.WriteLine("3");
        //            System.Console.WriteLine("2");
        //            System.Console.WriteLine("1");
        //            InitTempIncentiveData();

        //            #endregion
        //        }

        //        #endregion
        //    }
        //}

        ///// <summary>
        ///// 新增满赠与发券数量的关联关系
        ///// </summary>
        ///// <param name="ruleList"></param>
        //public static void AddRule(ref List<Rule_201704> ruleList)
        //{
        //    System.Console.WriteLine("请输入满赠金额（就是满多少钱才能触发满赠）【只能输入数字】：");
        //    double money = Convert.ToDouble(System.Console.ReadLine());

        //    System.Console.WriteLine("请输入发券数量【只能输入数字】：");
        //    int sendCouponCount = Convert.ToInt32(System.Console.ReadLine());

        //    ruleList.Add(new Rule_201704() { Money = money, SendCouponCount = sendCouponCount });

        //    System.Console.WriteLine("是否继续增加满赠金额与券投放数量：1：是 2：否");
        //    var isAdd = Convert.ToInt32(System.Console.ReadLine()) == 1 ? true : false;
        //    if (isAdd)
        //    {
        //        AddRule(ref ruleList);
        //    }
        //}
    //}
}
