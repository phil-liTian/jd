package com.jd.mallcoo.custom.core.client.fun.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class SendUserChanceItem {

    /**
     *  抽奖ID
     */
    public long LotteryID ;
    /**
     *  抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐
     */
    public int LotteryType ;
    /**
     * 赠送机会次数
     */
    public int Count ;
}
