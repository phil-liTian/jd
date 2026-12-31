﻿using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Shared;
using Mc.CardVoucher.MP.Service;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 刷新券模板上的PICMList,新增字段CardVoucherID
    /// </summary>
    public class MPCouponRulePICMListFlush
    {
        #region GetInstance
        private static Lazy<MPCouponRulePICMListFlush> _lazy => new Lazy<MPCouponRulePICMListFlush>(() => { return new MPCouponRulePICMListFlush(); });
        public static MPCouponRulePICMListFlush GetInstance => _lazy.Value;
        private MPCouponRulePICMListFlush() { }
        #endregion

        #region Init
        

        private MPPutInCouponRuleRepositoryAsync MPCouponRuleRepAsync => RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();

        private PutInCouponManageRepositoryAsync PutInCouponRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();
        #endregion

        //每页获取的数量
        private const int PAGE_SIZE = 3000;

        Stopwatch sw = new Stopwatch();

        public async Task FlushPICMList()
        {
            Console.WriteLine("开始处理，预计耗时 50 秒");
            sw.Restart();

            try
            {
                //刷新券模板ID 到 后台发券模板表PICMList上
                await MPCouponRulePICMListHandle(1);

                sw.Stop();
                Console.WriteLine("恭喜，数据处理完成，共耗时“{0}”秒", ((double) sw.ElapsedMilliseconds / 1000));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        private async Task MPCouponRulePICMListHandle(int pageIndex)
        {
            Console.WriteLine(string.Format("当前开始处理第“{0}”页的数据", pageIndex));

            #region 获取需要刷新的后台券模板集合
            int skipCount = (pageIndex - 1) * PAGE_SIZE;
            List<MPPutInCouponRule> mpCouponRuleList = await MPCouponRuleRepAsync.GetListAsync(filterExp: null, includeFieldExp: p => new { p.ID, p.MallID, p.PICMList }, limit: PAGE_SIZE, skip: skipCount);
            if (mpCouponRuleList == null || mpCouponRuleList.Count == 0)
            {
                Console.WriteLine("再无数据需要处理，递归结束");
                return;
            }
            #endregion

            #region 获取所有券投放信息集合
            List<long> PICMIDList = new List<long>();

            mpCouponRuleList.Select(x => x.PICMList).ToList().ForEach(p=> {
    p.ForEach(m =>
                {
                            if (PICMIDList.Contains(m.PutInCouponManageID) == false)
                                {
            PICMIDList.Add(m.PutInCouponManageID);
                                }
                        });
                });
            
            List<PutInCouponManage> putInCouponManageList = await PutInCouponRepAsync.GetListAsync(x => PICMIDList.Contains(x.ID), p => new { p.CardVoucherRuleID });
            #endregion

            #region 刷新数据

            foreach (var mpCouponRule in mpCouponRuleList)
            {
                foreach (var picm in mpCouponRule.PICMList)
                {
                    var relatePutInCouponManage = putInCouponManageList.Where(x => x.ID == picm.PutInCouponManageID).FirstOrDefault();

                    if (relatePutInCouponManage != null)
                    {
                        await MPCouponRuleRepAsync.UpdatePICMRuleID(mpCouponRule.ID, picm.PutInCouponManageID, relatePutInCouponManage.CardVoucherRuleID);
                    }

                }
            }

            Console.WriteLine(string.Format("本批次共处理“{0}”条数据", mpCouponRuleList.Count));

            #endregion

            #region 开始处理下一批数据
            pageIndex++;
            await MPCouponRulePICMListHandle(pageIndex);
            #endregion
        }
    }
}