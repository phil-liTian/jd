using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem
{
    /*
       开放平台核销数据 商场核销或者商家核销 核销对象数据
       
        */
    public class OpenVerfyService
    {
        #region 仓储
        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 商场-异步仓储
        ///// </summary>
        //private MallRepositoryAsync mallRep = RepositoryContainer.Resolve<MallRepositoryAsync>();

        ///// <summary>
        ///// 商家-异步仓储
        ///// </summary>
        //private ShopRepositoryReaderAsync shopRep = RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();
        #endregion

        #region GetInstance
        private static readonly Lazy<OpenVerfyService> _lazy = new Lazy<OpenVerfyService>(() => { return new OpenVerfyService(); });
        public static OpenVerfyService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private OpenVerfyService() { }
        #endregion

        #region 判断自动是否全为数字
        /// <summary>
        /// 判断是否Int类型
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool IsInt(string value)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(value, @"^[+-]?\d*$");
        }
        #endregion 

        //public async Task OperatData()
        //{
        //    Stopwatch sw = new Stopwatch();
        //    Console.WriteLine("此为由于车场核销时，核销方的名称是用商场ID或者商家ID替代了，所以需要把之前的数据更改过来");
        //    Console.WriteLine("开始查询总共需要更改记录数量");
        //    var filter = CardVoucherInfoRepositoryAsync.Filter.Gte(nameof(CardVoucherInfo.OperatorTime), Convert.ToDateTime("2017-09-20 10:36:00")) & CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.VerificationSource), Enum.CouponChangeChannelV2.OpenPlatform) & CardVoucherInfoRepositoryAsync.Filter.Eq(nameof(CardVoucherInfo.UseState), Enum.UseCouponState.Used);
        //    var projection = CardVoucherInfoRepositoryAsync.Projection.Include(nameof(CardVoucherInfo.ID)).Include(nameof(CardVoucherInfo.OperatorMallID)).Include(nameof(CardVoucherInfo.OperatorMallName)).Include(nameof(CardVoucherInfo.OperatorShopID)).Include(nameof(CardVoucherInfo.OperatorShopName)).Include(nameof(CardVoucherInfo.Verification));
        //    //var totalCount = await cviRep.CountAsync(filter:filter);
        //    //Console.WriteLine("查询需要处理的数据");
        //    var list = await cviRep.GetListAsync(filter: filter, projection: projection);
        //    Console.WriteLine(string.Format("需要更改的数据共有{0}条", list.Count));
        //    Dictionary<long, string> mallStringList = new Dictionary<long, string>();
        //    Dictionary<long, string> shopStringList = new Dictionary<long, string>();
        //    var index = 0;
        //    foreach (var item in list)
        //    {
        //        index++;
        //        Console.WriteLine(string.Format("开始处理第{0}条数据", index));
        //        if ((int)item.Verification < 1)
        //        {
        //            Console.WriteLine(string.Format("第{0}条数据处理结束，核销方不正确,核销方为{1}", index, item.Verification.Description()));
        //            continue;
        //        }
        //        string writeStr = string.Format("第{0}条数据核销方为{1},修改前商场:{2}", index, item.Verification.Description(), item.OperatorMallName);
        //        var mallName = "";
        //        var shopName = "";
        //        #region 获取商场或商家名称
        //        if (IsInt(item.OperatorMallName))
        //        {
        //            if (mallStringList.Count > 0 && mallStringList.Keys.Contains(item.OperatorMallID))
        //            {
        //                mallName = mallStringList[item.OperatorMallID];
        //            }
        //            if (string.IsNullOrEmpty(mallName))
        //            {
        //                mallName = await mallRep.GetNameByID(mallID: item.OperatorMallID);
        //                if (!string.IsNullOrEmpty(mallName))
        //                {
        //                    mallStringList.Add(item.OperatorMallID, mallName);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            mallName = item.OperatorMallName;
        //        }
        //        if (item.Verification == Enum.VerificationType.ShopVerification)
        //        {
        //            writeStr = writeStr + string.Format(",商家:{0}", item.OperatorShopName);
        //            if (IsInt(item.OperatorShopName))
        //            {
        //                if (shopStringList.Count > 0 && shopStringList.Keys.Contains(item.OperatorShopID))
        //                {
        //                    shopName = shopStringList[item.OperatorShopID];
        //                }
        //                if (string.IsNullOrEmpty(shopName))
        //                {
        //                    shopName = await shopRep.GetByName(shopID: item.OperatorShopID);
        //                    if (!string.IsNullOrEmpty(shopName))
        //                    {
        //                        shopStringList.Add(item.OperatorShopID, shopName);
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                shopName = item.OperatorShopName;
        //            }
        //        }
        //        Console.WriteLine(writeStr);
        //        writeStr = "";
        //        writeStr = writeStr + string.Format("修改后：商场:{0}", mallName);
        //        if (item.Verification == Enum.VerificationType.ShopVerification)
        //        {
        //            writeStr = writeStr + string.Format(",商家:{0}", shopName);
        //        }
        //        #endregion

        //        #region 修改当前记录
        //        await cviRep.ModifyOperatorInfo(id: item.ID, mallName: mallName, shopName: shopName, verfi: (int)item.Verification);
        //        #endregion

        //        Console.WriteLine(writeStr);
        //    }

        //    Console.WriteLine("处理结束");
        //}
    }
}
