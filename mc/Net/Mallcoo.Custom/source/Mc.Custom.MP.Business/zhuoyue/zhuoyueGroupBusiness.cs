using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhuoYueGroup;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.zhuoyue
{
    public class zhuoyueGroupBusiness : BaseBusiness
    {
        class zhuoyueEncryptCode
        {
            public string EncryptCode { get; set; }
            public string RedirectUrl { get; set; }
        }
        class voucherInfo
        {
            public string voucherid { get; set; }
            public string vouchercode { get; set; }
            /// <summary>
            /// 商品条码
            /// </summary>
            public string barcode { get; set; }
            /// <summary>
            /// 兑换码有效期 时间戳
            /// </summary>
            public long deadline { get; set; }
            /// <summary>
            /// 退款时间 0=未退款 时间戳
            /// </summary>
            public string refundtime { get; set; }
            /// <summary>
            /// 兑换时间 0=未兑换 时间戳
            /// </summary>
            public string exchangedtime { get; set; }
            /// <summary>
            /// 领取时间时间戳
            /// </summary>
            public string receivedtime { get; set; }
            /// <summary>
            /// 商品名称
            /// </summary>
            public string name { get; set; }
        }
        class ZhuoyueCreateCoupon
        {
            public string VoucherID { get; set; }
            public string BarCode { get; set; }
            public string OpenID { get; set; }
        }
        private static MLong_CustomRepostory<ZhuoYueCoupon> ZhuoYueCouponRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ZhuoYueCoupon>>();

       private static MString_CustomRepostory<ZhuoYueExchangeLog> mString_CustomRepostory => RepositoryContainer.Resolve<MString_CustomRepostory<ZhuoYueExchangeLog>>();

        public async Task<Tuple<List<ZhuoYueExchangeLog>, long>> SearchZhuoYueCouponLog(long mallid, string VoucherID, string VoucherCode,string ReceiptNo, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<ZhuoYueExchangeLog, bool>> filter = x => x.MallID == mallid;
            if (!string.IsNullOrEmpty(VoucherID))
            {
                filter = filter.And(x => x.VoucherID.Contains(VoucherID));
            }
            if (!string.IsNullOrEmpty(VoucherCode))
            {
                filter = filter.And(x => x.VoucherCode.Contains(VoucherCode));
            }
            if (!string.IsNullOrEmpty(ReceiptNo))
            {
                filter = filter.And(x => x.ReceiptNo.Contains(ReceiptNo));
            }
            return await mString_CustomRepostory.TupleList(filter, null, x => x.CreateTime, SortType.Descending, null, null, pageIndex, pageSize);
        }
        public async Task<Tuple<List<ZhuoYueCoupon>, long>> SearchZhuoYueCoupon(long mallid, string CouponNo, int? status, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<ZhuoYueCoupon, bool>> filter = x => x.MallID == mallid;
            if (status.HasValue)
            {
                filter = filter.And(x => x.Status == status.Value);
            }
            if (!string.IsNullOrEmpty(CouponNo))
            {
                filter = filter.And(x => x.CouponNo.Contains(CouponNo));
            }
            return await ZhuoYueCouponRepostory.TupleList(filter, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<(bool, string)> unLock()
        {
            var data = await Mc.Custom.Client.APIClient.GetInstance.RemoveRedisData(new ClientApp.Service.ContractModel.RedisRequest()
            {
                Key = "ZhuoYueCoupon_produce"
            });
            return (data.Code == 1, data.Message);
        }

        public  DateTime ConvertLongDateTime(long d)
        {
            DateTime dtStart = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            long lTime = long.Parse(d + "0000");
            TimeSpan toNow = new TimeSpan(lTime);
            DateTime dtResult = dtStart.Add(toNow);
            return dtResult;
        }
        public async Task<(bool, string)> CreateZhuoYueCoupon(long mallid, int count)
        {
            //if (count > 1000)
            //{
            //    return (false, "为系统稳定运行，每次生成券数量需不大于1000");
            //}
            var redisdata = await Mc.Custom.Client.APIClient.GetInstance.GetRedisData(new ClientApp.Service.ContractModel.RedisRequest()
            {
                Key = "ZhuoYueCoupon_produce"
            });

            if (redisdata != null && redisdata.Code == 1 && !string.IsNullOrEmpty(redisdata.Data))
            {
                return (false, "券正在异步生成中，请稍后再试");
            }
            var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallid,
                ConfigKey = "zhuoyue_CreateCoupon"
            });
            if (config.Code == 1 && config.Data != null && !string.IsNullOrEmpty(config.Data.ConfigValue))
            {
                ZhuoyueCreateCoupon conf = Newtonsoft.Json.JsonConvert.DeserializeObject<ZhuoyueCreateCoupon>(config.Data.ConfigValue);
                if (conf != null)
                {
                    //Task.Run(async () =>
                    //{
                    await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new ClientApp.Service.ContractModel.RedisRequest
                    {
                        Key = "ZhuoYueCoupon_produce",
                        Minutes = 60 * 24 * 10,
                        Value = "1"
                    });
                    HttpClient client = new HttpClient();
                    for (var i = 0; i < count; i++)
                    {
                        var data = MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = mallid,
                            Method = "ActivityVoucherReceiveUrl",
                            Args = new List<string> {
                                    Newtonsoft.Json.JsonConvert.SerializeObject(new { VoucherID=conf.VoucherID,BarCode=conf.BarCode,OpenID=conf.OpenID})
                                   }
                        });
                        if (data.Code == 1)
                        {
                            zhuoyueEncryptCode EncryptCode = Newtonsoft.Json.JsonConvert.DeserializeObject<zhuoyueEncryptCode>(data.Data);
                            var tryindex = 0;
                            again:
                            try
                            {
                                tryindex += 1;
                                var data2 = MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                                {
                                    MallID = mallid,
                                    Method = "GetActivityVoucherCode",
                                    Args = new List<string> {
                                            Newtonsoft.Json.JsonConvert.SerializeObject(new { VoucherID=conf.VoucherID,EncryptCode=EncryptCode.EncryptCode})
                                        }
                                });
                                voucherInfo info = Newtonsoft.Json.JsonConvert.DeserializeObject<voucherInfo>(data2.Data);
                                var entity = new ZhuoYueCoupon()
                                {
                                    CouponNo = info.vouchercode,
                                    deadline = ConvertLongDateTime(info.deadline),
                                    EncryptCode = EncryptCode.EncryptCode,
                                    MallID = mallid,
                                    RedirectUrl = EncryptCode.RedirectUrl,
                                    Status = 1,
                                    MallName = CurrentUser.MallName,
                                };
                                entity = DefaultVal<ZhuoYueCoupon>(entity);
                                await ZhuoYueCouponRepostory.InsertAsync(entity);
                                await client.GetStringAsync(entity.RedirectUrl);
                            }
                            catch(Exception ex)
                            {
                                if (tryindex > 3)
                                {
                                    continue;
                                }
                                goto again;
                            }

                        }
                    }
                    client.Dispose();
                    await Mc.Custom.Client.APIClient.GetInstance.RemoveRedisData(new ClientApp.Service.ContractModel.RedisRequest()
                    {
                        Key = "ZhuoYueCoupon_produce"
                    });
                    //});
                }
            }
            return (true, "券生成完成");
        }

        public async Task<Tuple<List<ZhuoYueCoupon>, long>> downloadZhuoYueCoupon(long mallid, string CouponNo, int? status, int count)
        {
            var redisdata = await Mc.Custom.Client.APIClient.GetInstance.GetRedisData(new ClientApp.Service.ContractModel.RedisRequest()
            {
                Key = "ZhuoYueCoupon_download"
            });
            if (redisdata != null && redisdata.Code == 1 && !string.IsNullOrEmpty(redisdata.Data))
            {
                throw new Exception("有未完成的下载更新任务");
            }
            Expression<Func<ZhuoYueCoupon, bool>> filter = x => x.MallID == mallid;
            if (status.HasValue)
            {
                filter = filter.And(x => x.Status == status.Value);
            }
            if (!string.IsNullOrEmpty(CouponNo))
            {
                filter = filter.And(x => x.CouponNo.Contains(CouponNo));
            }
            var data = await ZhuoYueCouponRepostory.TupleList(filter, null, x => x.ID, SortType.Descending, null, null, 1, count);
            Task.Run(async () =>
            {
                await Mc.Custom.Client.APIClient.GetInstance.SetRedisData(new ClientApp.Service.ContractModel.RedisRequest
                {
                    Key = "ZhuoYueCoupon_download",
                    Minutes = 60 * 24 * 10,
                    Value = "1"
                });
                foreach (var item in data.Item1)
                {
                    if (item.Status == 1)
                    {
                        item.Status = 2;
                        await ZhuoYueCouponRepostory.FindOneAndUpdateAsync(x => x.ID == item.ID, item);
                    }
                }
                await Mc.Custom.Client.APIClient.GetInstance.RemoveRedisData(new ClientApp.Service.ContractModel.RedisRequest()
                {
                    Key = "ZhuoYueCoupon_download"
                });
            });
            return data;
        }

    }
}
