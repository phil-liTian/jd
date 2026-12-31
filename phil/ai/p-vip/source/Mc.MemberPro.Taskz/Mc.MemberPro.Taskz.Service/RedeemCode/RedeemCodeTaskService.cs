using Mc.HF.ContractModels;
using Mc.MemberPro.Code;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Taskz.Repository;
using Mc.UniqueCode.Client;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 兑换码相关
    /// </summary>
    public class RedeemCodeTaskService
    {
        #region 仓储
        private readonly Redis_MemberProRepository redisRep;

        private RedeemCodeService redeemCodeService;

        public RedeemCodeTaskService(Redis_MemberProRepository redis_MemberProRepository, RedeemCodeService redeemCodeService)
        {
            this.redisRep = redis_MemberProRepository;
            this.redeemCodeService = redeemCodeService;
        }

        #endregion


        /// <summary>
        /// redis 前缀
        /// </summary>
        private readonly string LOCKKEY_PREFIX = "RedeemCode";

        #region 兑换码自动修复补全任务

        private const int _redeemAutoFixLimt = 1000; //每次获取数据条数

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string REDEEMAUTO_LOCKKEY = "RedeemAutoFix";

        /// <summary>
        /// 兑换码自动修复补全任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> RedeemAutoFix()
        {
            var result = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(REDEEMAUTO_LOCKKEY, LOCKKEY_PREFIX, 10);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"订单过期[OrderExpire]:redis锁中");
                    return result;
                }
                var traceId = LogUtil.GetInstance.GetTraceId();
                #region 基本数据获取及校验
                //获取需要自动修复补全的兑换码任务
                var NullCodeList = await redeemCodeService.GetNullCodeList(_redeemAutoFixLimt);
                if (NullCodeList == null || NullCodeList.Count() == 0)
                {
                    redisRep.LockRelease(REDEEMAUTO_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"兑换码自动修复补全任务[RedeemAutoFix]:未获取到可执行数据", traceId);
                    return result;
                }
                #endregion
                LogUtil.GetInstance.LogInfo($"兑换码自动修复补全任务[RedeemAutoFix]:获取到可执行数据——{JsonConvert.SerializeObject(NullCodeList)}", traceId);

                //获取对应的RedeemCode数据
                List<long> redeemCodeIds = NullCodeList.Select(x => x.RedeemCodeID).Distinct().ToList();
                var redeemCodeList = await redeemCodeService.GetListByIds(redeemCodeIds);

                //仅处理CreateDetailStatus=Completed已完成、Expired过期的数据
                redeemCodeList = redeemCodeList.Where(x => x.CreateDetailStatus == Enum.CreateDetailStatus.Completed || x.CreateDetailStatus == Enum.CreateDetailStatus.Expired).ToList();
                redeemCodeIds = redeemCodeList.Select(x => x.ID).Distinct().ToList();
                NullCodeList = NullCodeList.Where(x => redeemCodeIds.Contains(x.RedeemCodeID)).ToList();
                if (NullCodeList == null || NullCodeList.Count() == 0)
                {
                    LogUtil.GetInstance.LogInfo($"兑换码自动修复补全任务[RedeemAutoFix]:过滤后数据为空", traceId);
                    redisRep.LockRelease(REDEEMAUTO_LOCKKEY, LOCKKEY_PREFIX);
                    return result;
                }
                LogUtil.GetInstance.LogInfo($"兑换码自动修复补全任务[RedeemAutoFix]:过滤后数据——{JsonConvert.SerializeObject(NullCodeList)}", traceId);
                await BulkUpdateCode(NullCodeList, traceId);

                //#region 开始执行下一批
                //if (NullCodeList.Count >= _redeemAutoFixLimt)
                //{
                //    System.Threading.Thread.Sleep(10);
                //    await RedeemAutoFix();
                //}
                //#endregion

                redisRep.LockRelease(REDEEMAUTO_LOCKKEY, LOCKKEY_PREFIX);
                return result;
            }
            catch (Exception ex)
            {
                redisRep.LockRelease(REDEEMAUTO_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"兑换码自动修复补全任务[RedeemAutoFix]", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        #endregion

        #region 兑换码自动生成Task

        private int _redeemCodeGenerateLimit = 1; //暂定每次处理一条兑换码生成记录 
        private int _redeemCodeGeneratecount = 100;//每批次最大创建兑换码数量,注意：该值不可以过小，否则在处理很慢，最大线程数量会有限制


        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string REDEEMCODEGENERATE_LOCKKEY = "RedeemCodeGenerate";

        /// <summary>
        /// 兑换码自动生成Task
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> RedeemCodeGenerate()
        {
            var res = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(REDEEMCODEGENERATE_LOCKKEY, LOCKKEY_PREFIX, 60 * 60);
                if (!isLocked)
                {
                    res.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"兑换码自动生成Task[RedeemCodeGenerate]:redis锁中");
                    return res;
                }
                #region 1.获取激活状态下的兑换码生成任务列表

                if (_redeemCodeGenerateLimit != 1)
                {
                    // 暂定每次处理一条兑换码生成记录,考虑到服务器处理能力，每次仅处理一个任务数据;
                    // 因为每次一条兑换码生成记录，可能对应要处理上千上万条的数据量
                    // 后期业务量增多，服务器能力提升后，可考虑优化该方法
                    _redeemCodeGenerateLimit = 1;
                }

                string traceId = LogUtil.GetInstance.GetTraceId();

                List<Entity.RedeemCodeGenerateTask> redeemCodeGenerateTaskList = await redeemCodeService.GetRedeemCodeGenerateTask(_redeemCodeGenerateLimit);
                if (redeemCodeGenerateTaskList == null || redeemCodeGenerateTaskList.Count == 0)
                {
                    redisRep.LockRelease(REDEEMCODEGENERATE_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"兑换码自动生成Task[RedeemCodeGenerate]:未查询到可执行数据", traceId);
                    return res;
                }

                Entity.RedeemCodeGenerateTask redeemCodeGenerateTask = redeemCodeGenerateTaskList[0];
                bool isValidGenerate = true;
                #endregion

                #region 2.获取兑换码生成记录 -- 根据兑换码生成任务的RedeemCodeID && MallID 获取对应商场下的兑换码

                Entity.RedeemCode redeemCode = await redeemCodeService.GetRedeemCode(redeemCodeGenerateTask.MallID, (long)redeemCodeGenerateTask.RedeemCodeID);
                if (redeemCode == null)
                {
                    isValidGenerate = false;
                    //完成任务
                    await redeemCodeService.TaskComplete(new List<string>() { redeemCodeGenerateTask.ID }, redeemCode.ID);

                    //计入错误日志
                    LogUtil.GetInstance.LogError($"兑换码自动生成Task[RedeemCodeGenerate]:RedeemCodeGenerate Fail 未找到商场{redeemCodeGenerateTask.MallID} 下兑换码记录{redeemCodeGenerateTask.RedeemCodeID}", traceId);
                }

                #endregion

                #region 兑换码自动生成数量校验

                //获取已经生成的兑换码明细数量
                long createdCount = redeemCodeService.GetRedeemCodeDetailCode(redeemCodeGenerateTask.MallID,
                    (long)redeemCodeGenerateTask.RedeemCodeID);

                if (redeemCode.Count <= (int)createdCount)//如果应生成数量小于或者等于已创建数量
                {
                    isValidGenerate = false;
                    //完成任务
                    await redeemCodeService.TaskComplete(new List<string>() { redeemCodeGenerateTask.ID }, redeemCode.ID);

                    //计入错误日志
                    LogUtil.GetInstance.LogError($"兑换码自动生成Task[RedeemCodeGenerate]:RedeemCodeGenerate Fail 兑换码数量{createdCount}已经达到或超出限制{redeemCode.Count}", traceId);
                }

                #endregion

                #region 多线程 批量生成兑换码

                bool result = isValidGenerate ? await BulkGenerateCode((redeemCode.Count - (int)createdCount), redeemCode, traceId) : false;

                if (result == false)
                {
                    LogUtil.GetInstance.LogError($"兑换码自动生成Task[RedeemCodeGenerate]:RedeemCodeGenerate Fail 生成兑换码明细失败", traceId);
                }
                else
                {
                    await redeemCodeService.TaskComplete(new List<string>() { redeemCodeGenerateTask.ID }, redeemCode.ID);
                }

                #endregion

                //#region 开始执行下一批

                //if (IsCompleted(redeemCode.Count, redeemCodeGenerateTask.MallID, (long)redeemCodeGenerateTask.RedeemCodeID))
                //{
                //    System.Threading.Thread.Sleep(20);
                //    await RedeemCodeGenerate();
                //}

                //#endregion

                redisRep.LockRelease(REDEEMCODEGENERATE_LOCKKEY, LOCKKEY_PREFIX);
                return res;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(REDEEMCODEGENERATE_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"兑换码自动生成Task[RedeemCodeGenerate]", ex);
                res.Code = (int)CodeEnum.Error;
                res.Message = ex.Message;
                return res;
            }
        }

        #region 私有方法


        /// <summary>
        /// 防止后期多商场同时生成大批量兑换码时，线程过大，导致系统崩溃，必须再该批次完成之后，才进行下一批
        /// </summary>
        /// <param name="totalCount"></param>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID"></param>
        /// <returns></returns>
        private bool IsCompleted(int totalCount, long mallID, long redeemCodeID)
        {
            long createdCount = redeemCodeService.GetRedeemCodeDetailCode(mallID, redeemCodeID);

            if (createdCount >= totalCount)
                return true;

            System.Threading.Thread.Sleep(1000);
            return IsCompleted(totalCount, mallID, redeemCodeID);
        }

        /// <summary>
        ///  批量创建兑换码
        /// </summary>
        /// <param name="totalCount">兑换码生成总数量</param>
        /// <param name="redeemCode">兑换码生成记录数据</param>
        /// <returns></returns>
        private async Task<bool> BulkGenerateCode(int totalCount, RedeemCode redeemCode, string traceId)
        {
            //if (_count < 1000)
            //{
            //    _count = 1000;//每批次最小值1000
            //}

            if (totalCount <= 0)
                return false;

            int perCount = totalCount > _redeemCodeGeneratecount ? _redeemCodeGeneratecount : totalCount;//每批次处理数量
            int loopTime = (totalCount - 1) / _redeemCodeGeneratecount + 1;//循环次数  
            int lastLoopCount = _redeemCodeGeneratecount < totalCount ? (totalCount - (loopTime - 1) * _redeemCodeGeneratecount) : totalCount;
            for (int i = 0; i < loopTime; i++)
            {
                List<RedeemCodeDetail> redeemCodeDetailList = new List<RedeemCodeDetail>();

                int maxCount = (i == loopTime - 1) ? lastLoopCount : perCount;

                for (int j = 0; j < maxCount; j++)
                {
                    RedeemCodeDetail redeemCodeDetail = new RedeemCodeDetail()
                    {
                        MallID = redeemCode.MallID,
                        RedeemCodeID = redeemCode.ID,
                        RedeemCodeStatus = RedeemCodeStatus.NotRedeem,
                        ExpireTime = redeemCode.ExpireTime,
                        EnableTime = DateTime.Now,
                        SkuID = redeemCode.SkuID
                    };
                    redeemCodeDetailList.Add(redeemCodeDetail);
                }

                //批量新增兑换码明细 - 同步
                redeemCodeService.RedeemCodeDetailAddBatch(redeemCodeDetailList);

                //更新兑换码明细中唯一码
                await BulkUpdateCode(redeemCodeDetailList, traceId);
            }

            return true;
        }

        /// <summary>
        /// 批量更新兑换码明细的兑换码Code
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        public async Task BulkUpdateCode(List<RedeemCodeDetail> redeemCodeDetailList, string traceId)
        {
            List<long> rcdIDList = redeemCodeDetailList.Select(A => A.ID).ToList();

            try
            {
                var ReturnData = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UCodeType.RedeemCode, rcdIDList, UniqueCode.ServiceModel.UCodeCategory.Num10);
                if (ReturnData == null || ReturnData.Code != UniqueCode.Code.CodeEnum.Success)
                {
                    LogUtil.GetInstance.LogError($"兑换码自动修复补全任务[RedeemAutoFix]:GetUniqueCodeByIDsAsync获取唯一码失败", traceId);
                    return;
                }
                Dictionary<long, string> uniqueCodeMap = new Dictionary<long, string>();
                foreach (var rcd in redeemCodeDetailList)
                {
                    if (!ReturnData.Data.ContainsKey(rcd.ID))
                    {
                        continue;
                    }
                    uniqueCodeMap.Add(rcd.ID, "999" + ReturnData.Data[rcd.ID]);//兑换码CD前添加前缀999
                }

                bool res = await redeemCodeService.RedeemCodeUpdateBatch(redeemCodeDetailList, uniqueCodeMap);

                if (res == false)
                {
                    LogUtil.GetInstance.LogError($"兑换码自动修复补全任务[RedeemAutoFix]:BulkUpdateCode Fail 批量更新兑换码明细的兑换码Code失败", traceId);
                }

            }
            catch (Exception ex)
            {
                //ucode调用报错后，会有补偿任务补全兑换码
                LogUtil.GetInstance.LogError($"兑换码自动修复补全任务[RedeemAutoFix]:批量更新兑换码明细的兑换码Code失败", ex, traceId);
                return;
            }

        }

        #endregion

        #endregion

        #region 兑换码自动过期任务

        private const int _redeemCodeDetailExpirelimit = 1000; //每次获取数据条数

        /// <summary>
        /// redis 锁值
        /// </summary>
        private readonly string REDEEMCODEDETAIL_LOCKKEY = "RedeemCodeDetailExpire";
        /// <summary>
        /// 兑换码自动过期任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> RedeemCodeDetailExpire()
        {
            var result = new JobResponse();
            try
            {

                bool isLocked = redisRep.LockeTake(REDEEMCODEDETAIL_LOCKKEY, LOCKKEY_PREFIX, 60);
                if (!isLocked)
                {
                    result.Message = "正在执行中...";
                    LogUtil.GetInstance.LogInfo($"兑换码自动过期任务[RedeemCodeDetailExpire]:redis锁中");
                    return result;
                }
                string traceId = LogUtil.GetInstance.GetTraceId();
                #region 基本数据获取及校验
                //获取需要过期的兑换码任务
                var redeemCodeExpireList = await redeemCodeService.GetRedeemCodeDetailExpire(_redeemCodeDetailExpirelimit);
                if (redeemCodeExpireList == null || redeemCodeExpireList.Count == 0)
                {
                    redisRep.LockRelease(REDEEMCODEDETAIL_LOCKKEY, LOCKKEY_PREFIX);
                    LogUtil.GetInstance.LogInfo($"兑换码自动过期任务[RedeemCodeDetailExpire]:未获取到可执行数据", traceId);
                    return result;
                }
                #endregion
                LogUtil.GetInstance.LogInfo($"兑换码自动过期任务[RedeemCodeDetailExpire]:获取到可执行数据——{JsonConvert.SerializeObject(redeemCodeExpireList)}", traceId);
                //批量过期兑换码明细
                List<long> ExpireRedeemCodeDetailList = redeemCodeExpireList.Select(A => A.ID).ToList();
                await redeemCodeService.RedeemCodeDetailExpire(ExpireRedeemCodeDetailList);

                //#region 开始执行下一批
                //if (redeemCodeExpireList.Count >= _redeemCodeDetailExpirelimit)
                //{
                //    System.Threading.Thread.Sleep(10);
                //    await RedeemCodeDetailExpire();
                //}
                //#endregion
                redisRep.LockRelease(REDEEMCODEDETAIL_LOCKKEY, LOCKKEY_PREFIX);
                return result;

            }
            catch (Exception ex)
            {
                redisRep.LockRelease(REDEEMCODEDETAIL_LOCKKEY, LOCKKEY_PREFIX);
                LogUtil.GetInstance.LogError($"兑换码自动过期任务[RedeemCodeDetailExpire]", ex);
                result.Code = (int)CodeEnum.Error;
                result.Message = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// 兑换码自动过期任务
        /// </summary>
        /// <returns></returns>
        public async Task RedeemCodeExpire()
        {
            #region 基本数据获取及校验
            //获取需要过期的兑换码任务
            var redeemCodeExpireList = await redeemCodeService.GetRedeemCodeExpire(_redeemCodeDetailExpirelimit);
            if (redeemCodeExpireList == null || redeemCodeExpireList.Count == 0)
            {
                return;
            }
            #endregion

            //批量过期兑换码生成记录
            List<long> ExpireRedeemCodeList = redeemCodeExpireList.Select(A => A.ID).Distinct().ToList();
            await redeemCodeService.RedeemCodeExpire(ExpireRedeemCodeList);

            #region 开始执行下一批
            if (redeemCodeExpireList.Count >= _redeemCodeDetailExpirelimit)
            {
                System.Threading.Thread.Sleep(10);
                await RedeemCodeExpire();
            }
            #endregion
        }

        #endregion
    }
}
