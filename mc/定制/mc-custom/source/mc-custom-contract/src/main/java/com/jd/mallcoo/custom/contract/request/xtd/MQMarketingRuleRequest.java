package com.jd.mallcoo.custom.contract.request.xtd;

import cn.hutool.core.date.DateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-09-06
 */
public class MQMarketingRuleRequest{
    /**
     * 计划ID
     */
    public long PlanID ;
    public long MallID ;
    public long UserID ;
    /**
     * 时间
     */
    public DateTime MarDate ;
    /**
     * 次数
     */
    public int SendCount ;
    /**
     * 场景
     */
    public String Sence;
    /**
     * 计划名称
     */
    public String PlanName ;
    /**
     * 事件code （ConsumeBonus|CRM会员消费积分，PointModify|积分变更）
     */
    public String EventName;
}
