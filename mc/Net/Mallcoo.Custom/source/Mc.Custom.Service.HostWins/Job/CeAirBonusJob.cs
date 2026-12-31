using Mc.Custom.Entity;
using Mc.Custom.MP.Repository;
using Mc.Custom.Service.HostWins.Util;
using MongoDB.Driver;
using MongoDB.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Service.HostWins.Job
{
    public class CeAirBonusJob : IJob
    {
        private CeAirBonusRecordRepository ceAirBonusRecordRepository => RepositoryContainer.Resolve<CeAirBonusRecordRepository>();

        private AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();


        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            // 每天凌晨最近两天未上传的数据
            var unDealList = await ceAirBonusRecordRepository.GetListAsync(e => e.Status == Enum.CeAirBonusStatus.BonusReduced && e.ExchangeTime >= DateTime.Now.Date.AddDays(-2));

            if (unDealList.Count > 0)
            {
                // 组装报文
                var transNo = await autoIncrementedRepository.GetSerialNoByMallID("CeAirBonusRecord", "TransNo");
                var ids = unDealList.Select(e => e.ID).ToList();
                var filter = CeAirBonusRecordRepository.Filter.Where(e => ids.Contains(e.ID));
                var updator = Builders<CeAirBonusRecord>.Update.Set(e => e.Status, Enum.CeAirBonusStatus.BonusSynching).Set(e => e.TransNo, transNo).Set(e => e.SyncTime, DateTime.Now);
                try
                {
                    var sFTPHelper = new SFTPHelper("218.80.232.43", "22", "ITIANDIFFP001", "TT1z37yw");
                    // 生成字节流
                    var header = new StringBuilder();
                    header.Append("0101").Append(transNo);
                    // 发送方代码
                    header.Append("ITIANDI".PadRight(20, ' '));
                    // 接收方代码
                    header.Append("CEAEM".PadRight(20, ' '));
                    // 合作伙伴子代码
                    header.Append("00");
                    // 文件建立日期
                    header.Append(DateTime.Now.ToString("yyyyMMdd"));
                    header.Append("01");
                    header.Append("".PadRight(439, ' '));
                    // 内容

                    var contents = new StringBuilder();
                    foreach (var unDeal in unDealList)
                    {
                        if (string.IsNullOrEmpty(unDeal.UserName))
                        {
                            unDeal.UserName = "";
                        }
                        var content = new StringBuilder();
                        // 内容
                        content.Append("02");
                        content.Append("MU".PadRight(3, ' '));
                        content.Append(unDeal.CeCardNo.PadRight(20, ' '));
                        content.Append(unDeal.UserName.PadRight(80, ' '));
                        content.Append("Y");
                        content.Append("01");
                        content.Append(unDeal.ExchangeTime.ToString("yyyyMMdd"));
                        content.Append("01");
                        content.Append("".PadRight(60, ' '));
                        content.Append(unDeal.CeAirBonus.ToString().PadLeft(10, '0'));
                        content.Append("0".PadRight(20, '0'));
                        content.Append("".PadRight(8, ' '));
                        content.Append("0".PadRight(20, '0'));
                        content.Append("A02");
                        content.Append(unDeal.ExchangeNo.PadLeft(16, ' '));
                        content.Append("".PadRight(16, ' '));
                        content.Append("0".PadRight(20, '0'));
                        content.Append("  ");
                        content.Append(unDeal.Gender);

                        content.Append("".PadRight(6, ' '));
                        content.Append("".PadRight(200, ' '));
                        contents.AppendLine(content.ToString());
                    }

                    // 尾部
                    var foot = new StringBuilder();
                    foot.Append("03");
                    foot.Append(unDealList.Count.ToString().PadLeft(9, '0'));
                    foot.Append("0".PadLeft(27, '0'));
                    foot.Append("".PadRight(462, ' '));

                    var txtContent = new StringBuilder();
                    txtContent.AppendLine(header.ToString());
                    txtContent.Append(contents.ToString());
                    txtContent.Append(foot.ToString());
                    sFTPHelper.Post("SEND/ITIANDI.IN", txtContent);
                }
                catch (Exception ex)
                {
                    updator = Builders<CeAirBonusRecord>.Update.Set(e => e.Status, Enum.CeAirBonusStatus.BonusSyncFail).Set(e => e.SyncTime, DateTime.Now);
                    // 不更改状态(可重复执行)
                    Mc.Util.LocalLog.GetInstance.LogError("数据传输异常", ex);
                }
                finally
                {
                    // 更新状态
                    await ceAirBonusRecordRepository.UpdateManyAsync(filter, updator);
                }
            }
        }
    }
}
