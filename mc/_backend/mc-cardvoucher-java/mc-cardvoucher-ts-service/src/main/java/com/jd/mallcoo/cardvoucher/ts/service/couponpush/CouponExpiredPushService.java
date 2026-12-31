package com.jd.mallcoo.cardvoucher.ts.service.couponpush;

import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;

/**
 * 券即将过期消息推送任务
 * <p>
 * 对应 C#: CouponExpiredPushService
 * </p>
 * <p>
 * 注意：此类在原 C# 项目中已被注释掉，保留作为历史参考
 * 如需启用，请取消注释并实现相关逻辑
 * </p>
 */
@Slf4j
@Service
public class CouponExpiredPushService {

    //region 初始化

    ///// <summary>
    ///// 卡券信息服务
    ///// </summary>
    //private static PushHisService phService = new PushHisService();

    //endregion

    //region 启动

    ///// <summary>
    ///// 启动
    ///// </summary>
    ///// <returns></returns>
    //public async Task Start()
    //{
    //    try
    //    {
    //        await phService.ExpiredCouponPush(ConfigHelper.GetPushQueueTime).ConfigureAwait(false);
    //    }
    //    catch (Exception ex)
    //    {
    //        Mallcoo.Extensions.NLogFactory.Instance.Info("CouponExpiredPushService Error，Message：{0}", ex.ToString());
    //    }
    //}

    //endregion
}
