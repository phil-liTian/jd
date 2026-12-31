using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Enum.Task;
using Mc.Park.Service.AuthEnterTask;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 第三方免密入场通知任务
    /// </summary>
    public class AuthChannelsEnterNodeTaskService : BasicParkService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="authChannels"></param>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <param name="inTime"></param>
        /// <param name="bindCarID"></param>
        /// <param name="globalSerailNumber"></param>
        /// <returns></returns>
        public async Task AddTask(List<AuthChannel> authChannels, long mallID, long parkID, string plateNo
            , DateTime inTime, string bindCarID, string globalSerailNumber, string ThirdPayParkID, int delayTime)
        {
            try
            {
                // 入场时间不在指定范围内不接受处理
                if (DateTime.Now.AddHours(-5) > inTime)
                {
                    return;
                }
                if (authChannels.Count > 0)
                {
                    List<AuthChannelsEnterNodeTask> authChannelsEnterNodeTasks = new List<AuthChannelsEnterNodeTask>();
                    authChannels.ForEach(item =>
                    {
                        if (IsNeedAdd(item))
                        {
                            authChannelsEnterNodeTasks.Add(new AuthChannelsEnterNodeTask()
                            {
                                MallID = mallID,
                                ParkID = parkID,
                                ThirdPayParkID = ThirdPayParkID,
                                PlateNo = plateNo,
                                InTime = inTime,
                                BindCarID = bindCarID,
                                GlobalSerialNumber = globalSerailNumber,
                                AuthChannel = item,
                                DelayTime = delayTime
                            });
                        }
                    });
                    if (authChannelsEnterNodeTasks.Count > 0)
                    {
                        await authChannelsEnterNodeTaskRepo.InsertBatchAsync(authChannelsEnterNodeTasks);
                    }
                }
            }
            catch{
            }
        }


        #region

        /// <summary>
        /// 渠道是否需要进行任务添加
        /// </summary>
        /// <param name="authChannel"></param>
        /// <returns></returns>
        private bool IsNeedAdd(AuthChannel authChannel)
        {
            List<AuthChannel> needAuthChannel = new List<AuthChannel>()
            {
                AuthChannel.WeiXinPay,
                AuthChannel.WXPayPointPark,
                AuthChannel.AliPay
            };

            return needAuthChannel.Contains(authChannel);
        }

        #endregion

        #region

        public async Task AuthEnterTask()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderList(DateTime.Now.AddHours(-24), list, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }


        /// <summary>
        /// 设置Task重试
        /// </summary>
        /// <param name="item"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        private async Task HandleErrorInfo(AuthChannelsEnterNodeTask item, string Message, int maxCount = 2)
        {
            var entityT = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                            x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Inc(u => u.RunCount, 1)
                            .Set(u => u.Error, Message)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

            // 超过执行次数，直接设置为已完成
            if (entityT.RunCount > maxCount)
            {
                await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(m => m.ProcessState, ProcessState.Completed));
            }
        }

        #endregion


        /// <summary>
        /// 设置任务状态
        /// </summary>
        /// <param name="authChannelsEnterNodeTask"></param>
        /// <param name="processState"></param>
        /// <returns></returns>
        public async Task CloseTask(AuthChannelsEnterNodeTask authChannelsEnterNodeTask, ProcessState processState = ProcessState.Completed)
        {
            await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == authChannelsEnterNodeTask.ID, x => x.Set(m => m.ProcessState, processState)
            .Set(m => m.UpdateTime, DateTime.Now));
        }

        #region 

        public async Task AuthEnterTaskWX()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region
            // 12029,10226,10431,11311,11517,10952,11842,11850,11361,12017,12019,11984,11726,12023,11732,12096,10015,11150
            mallIDlist.Add(12029);
            mallIDlist.Add(10226);
            //mallIDlist.Add(10431);
            mallIDlist.Add(11311);
            mallIDlist.Add(11517);
            mallIDlist.Add(10952);
            mallIDlist.Add(11842);
            mallIDlist.Add(11850);
            ////mallIDlist.Add(11361);
            ////mallIDlist.Add(12017);
            ////mallIDlist.Add(12019);
            ////mallIDlist.Add(11984);
            ////mallIDlist.Add(11726);
            ////mallIDlist.Add(12023);
            ////mallIDlist.Add(11732);
            ////mallIDlist.Add(12096);
            ////mallIDlist.Add(10015);
            ////mallIDlist.Add(11150); 
            mallIDlist.Add(10003);
            //12096,12059,12053,12029,12023,12019,12017,11984,11850,11842,11744,11732,11726,11702,11517,11454,11407,11361,11311,
            //11259,11150,11027,10975,10952,10733,10431,10239,10238,10226,10015,,10009, 10008,10005,10003
            mallIDlist.Add(12053);
            mallIDlist.Add(11744);
            mallIDlist.Add(11702);
            mallIDlist.Add(11454);
            mallIDlist.Add(11407);
            mallIDlist.Add(11259);
            mallIDlist.Add(11027);
            mallIDlist.Add(10975);
            mallIDlist.Add(10733);
            mallIDlist.Add(10239);
            mallIDlist.Add(10238);

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }


        public async Task AuthEnterTaskAli()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region
            // 12029,10226,10431,11311,11517,10952,11842,11850,11361,12017,12019,11984,11726,12023,11732,12096,10015,11150
             //mallIDlist.Add(12029);
             //mallIDlist.Add(10226);
             //mallIDlist.Add(10431);
             //mallIDlist.Add(11311);
             //mallIDlist.Add(11517);
             //mallIDlist.Add(10952);
             //mallIDlist.Add(11842);
             //mallIDlist.Add(11850);
             mallIDlist.Add(11361);
            // mallIDlist.Add(12017);
             mallIDlist.Add(12019);
             // mallIDlist.Add(11984);
            // mallIDlist.Add(11726);
             mallIDlist.Add(12023);
             //mallIDlist.Add(11732);
             mallIDlist.Add(12096);
             mallIDlist.Add(10015);
             mallIDlist.Add(11150);

            //12010,11482,11254,11253,11152,11131,11125,10745,10652,10649,10565,10560,10534,10346
            //,10345,10260,10201,10169,10131,10061,10059,10057,10016,10015,10009, 10008,10005
            mallIDlist.Add(12010);
            mallIDlist.Add(11254);
            mallIDlist.Add(11253);
            mallIDlist.Add(10565);
            mallIDlist.Add(10346);
            mallIDlist.Add(10345);
            mallIDlist.Add(10169);
            mallIDlist.Add(10061);
            mallIDlist.Add(10057);

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }


        public async Task AuthEnterTaskJD()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region
            // 12029,10226,10431,11311,11517,10952,11842,11850,11361,12017,12019,11984,11726,12023,11732,12096,10015,11150
            //mallIDlist.Add(12029);
            //mallIDlist.Add(10226);
            //mallIDlist.Add(10431);
            //mallIDlist.Add(11311);
            //mallIDlist.Add(11517);
            //mallIDlist.Add(10952);
            //mallIDlist.Add(11842);
            //mallIDlist.Add(11850);
            //mallIDlist.Add(11361);
            mallIDlist.Add(12017);
            //mallIDlist.Add(12019);
            mallIDlist.Add(11984);
            mallIDlist.Add(11726);
            //mallIDlist.Add(12023);
            mallIDlist.Add(11732);
            //mallIDlist.Add(12096);
            //mallIDlist.Add(10015);
            mallIDlist.Add(10431);
            mallIDlist.Add(12059);

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-24), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        public async Task AuthEnterTaskCMB()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region 
            // 10131,10560,10649,10652,10201,10534,10005,10260,10059,10745,10016,11482
            mallIDlist.Add(11131);
            mallIDlist.Add(11152);
            mallIDlist.Add(11125);
            mallIDlist.Add(10131);
            mallIDlist.Add(10560);
            mallIDlist.Add(10649);
            mallIDlist.Add(10652);
            mallIDlist.Add(10201);
            mallIDlist.Add(10534);



            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-24), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        public async Task AuthEnterTaskWXPoint()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region

            mallIDlist.Add(10005);
            mallIDlist.Add(10260);
            mallIDlist.Add(10059);
            mallIDlist.Add(10745);
            mallIDlist.Add(10016);
            mallIDlist.Add(11482);
            mallIDlist.Add(10523);

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-24), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }

        /// <summary>
        /// 微信2.0
        /// </summary>
        /// <returns></returns>
        public async Task AuthEnterTaskWXLast()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region

            // 3
            // [10026,10089,10133,10164,10218,10223,10228,10248,10271,10276,10317,10348,10440,10471,10472,10518,10533
            // ,10548,10620,10649,10655,10657,10659,10724, 10775,10777, 10831,10840,10885,10915,10924,10954,11041
            // ,11080, 11105,11127,11134,11151,11165,11190,11217,11309,11343,11451,11471,11472,11482,11487,11522
            // ,11529,11553,11613,11704]


            // 2
            //10011, 10026,10060,10089,10133,10169,10223,10229,10245,10276,10277,10278,10317,10402,10435
            //,10440,10469,10471,10484,10533,10568,10571,10624, 10639,10653

            #region

            mallIDlist.Add(10011); 
            mallIDlist.Add(10026);
            mallIDlist.Add(10060);
            mallIDlist.Add(10089);
            mallIDlist.Add(10133);
            mallIDlist.Add(10169);
            mallIDlist.Add(10223);
            mallIDlist.Add(10229);
            mallIDlist.Add(10245);
            mallIDlist.Add(10271);
            mallIDlist.Add(10276);
            mallIDlist.Add(10277);
            mallIDlist.Add(10317);
            mallIDlist.Add(10367);
            mallIDlist.Add(10402);
            mallIDlist.Add(10435);
            mallIDlist.Add(10440);
            mallIDlist.Add(10469);
            mallIDlist.Add(10471);
            mallIDlist.Add(10533);
            mallIDlist.Add(10568);
            mallIDlist.Add(10624);
            mallIDlist.Add(10639);
            mallIDlist.Add(10653);
            mallIDlist.Add(10654);
            mallIDlist.Add(10656);

            #endregion

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }


        /// <summary>
        /// 微信2.0
        /// </summary>
        /// <returns></returns>
        public async Task AuthEnterTaskWXLast1()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region

            // 10654,10656,10658,10669,10673,10675,10679,10681, 10683,10690,
            // 10692,10694,10698,10700,10702,10704,10706,10708,10710,10724,10735,10737,10743,10752,10754,10760,10764
            #region

           
            mallIDlist.Add(10658);
            mallIDlist.Add(10669);  
            mallIDlist.Add(10673);
            mallIDlist.Add(10681);
            mallIDlist.Add(10683);
            mallIDlist.Add(10690);
            mallIDlist.Add(10692);
            mallIDlist.Add(10694);
            mallIDlist.Add(10698);
            mallIDlist.Add(10700);
            mallIDlist.Add(10702);
            mallIDlist.Add(10704);
            mallIDlist.Add(10706);
            mallIDlist.Add(10724);
            mallIDlist.Add(10735);
            mallIDlist.Add(10737);
            mallIDlist.Add(10743);
            mallIDlist.Add(10752);
            mallIDlist.Add(10754);
            mallIDlist.Add(10760);
            mallIDlist.Add(10764); 
            mallIDlist.Add(10775);
            mallIDlist.Add(10743);
            mallIDlist.Add(10752);
            mallIDlist.Add(10754);
            mallIDlist.Add(10760);
            mallIDlist.Add(10764);
            mallIDlist.Add(10775);

            #endregion

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }


        /// <summary>
        /// 微信2.0
        /// </summary>
        /// <returns></returns>
        public async Task AuthEnterTaskWXLast2()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region

            //11108,11127,11151,11165,11166,11170,11190,11192,11206,11217,11219,11220,11241,11262,11273,11278,11309,11319,11330

            #region

            mallIDlist.Add(11108);
            mallIDlist.Add(11127);
            mallIDlist.Add(11151);
            mallIDlist.Add(11165);
            mallIDlist.Add(11166);
            mallIDlist.Add(11170);
            mallIDlist.Add(11190);
            mallIDlist.Add(11192);
            mallIDlist.Add(11206);
            mallIDlist.Add(11217);
            mallIDlist.Add(11219);
            mallIDlist.Add(11220);
            mallIDlist.Add(11241);
            mallIDlist.Add(11262);
            mallIDlist.Add(11273);
            mallIDlist.Add(11278);
            mallIDlist.Add(11309);
            mallIDlist.Add(11319);

            //10933,10954,10965,10981,10985,11019,11037,11064,11066,11067,11070,11080
            mallIDlist.Add(10933);
            mallIDlist.Add(10954);
            mallIDlist.Add(10965);
            mallIDlist.Add(10981);
            mallIDlist.Add(10985);
            mallIDlist.Add(11037);
            mallIDlist.Add(11064);
            mallIDlist.Add(11066);
            mallIDlist.Add(11067);
            mallIDlist.Add(11070);
            mallIDlist.Add(11080);

            #endregion

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message, 2);
                }
            }
        }



        /// <summary>
        /// 微信2.0
        /// </summary>
        /// <returns></returns>
        public async Task AuthEnterTaskWXLast3()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            List<long> mallIDlist = new List<long>();
            #region

            //,11384,11410,11451,11471,11472,11487,11522,11529,11548,11563,11591,11613,11666,11668,11744,11772
            #region

            mallIDlist.Add(11384);
            mallIDlist.Add(11410);
            mallIDlist.Add(11451);
            mallIDlist.Add(11471);
            mallIDlist.Add(11472);
            mallIDlist.Add(11487);
            mallIDlist.Add(11522);
            mallIDlist.Add(11529);
            mallIDlist.Add(11548);
            mallIDlist.Add(11563);
            mallIDlist.Add(11591);
            mallIDlist.Add(11613);
            mallIDlist.Add(11666);
            mallIDlist.Add(11668);
            mallIDlist.Add(11744);
            mallIDlist.Add(11772);

            //10776,10782,10797,10801,10813,10839,10847,10849,10859,10866,10909,10926
            
            mallIDlist.Add(10776);
            mallIDlist.Add(10782);
            mallIDlist.Add(10797);
            mallIDlist.Add(10801);
            mallIDlist.Add(10813);
            mallIDlist.Add(10839);
            mallIDlist.Add(10849);
            mallIDlist.Add(10859);
            mallIDlist.Add(10866);
            mallIDlist.Add(10909);
            mallIDlist.Add(10926);


            #endregion

            #endregion
            var isProduct = ConfigUtil.EnvironmentType == 2;
            var taskList = await authChannelsEnterNodeTaskRepo.GetOrderListByMallIDs(DateTime.Now.AddHours(-12), list, mallIDlist, isProduct);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    var entity = await authChannelsEnterNodeTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }

                    var iHandle = await AuthEnterTaskFactory.CreateAuthEnterHandle(item.AuthChannel);
                    if (iHandle != null)
                    {
                        var temp = await iHandle.EventHandle(item);
                        if (!temp.Item1)
                        {
                            await HandleErrorInfo(item, temp.Item2, (item.AuthChannel == AuthChannel.WeiXinPay ? 0 : 2));
                        }
                    }
                    else
                    {
                        await HandleErrorInfo(item, $"未实现{item.AuthChannel.GetDesc()}渠道入场", 0);
                    }

                }
                catch (Exception ex)
                {
                    await HandleErrorInfo(item, ex.Message);
                }
            }
        }
        
        
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task AuthEnterTaskClear()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Completed
            };
            var isProduct = ConfigUtil.EnvironmentType == 2;
            if (isProduct)
            {
                var dateMin = DateTime.Now.AddDays(-3);
                var dateMax = DateTime.Now.AddDays(-2);
                var taskList = await authChannelsEnterNodeTaskRepo.GetClearOrderList(dateMin, dateMax, list);
                if (taskList?.Count > 0)
                {
                    var ids = taskList.Select(x => x.ID).ToList();
                    await authChannelsEnterNodeTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID));
                }
            }
            else
            {
                var dateMin = DateTime.Now.AddYears(-1);
                var dateMax = DateTime.Now.AddDays(-2);
                var taskList = await authChannelsEnterNodeTaskRepo.GetClearOrderList(dateMin, dateMax, list);
                if (taskList?.Count > 0)
                {
                    var ids = taskList.Select(x => x.ID).ToList();
                    await authChannelsEnterNodeTaskRepo.DeleteManyAsync(x => ids.Contains(x.ID));
                }
            }
        }

        #endregion
    }
}
