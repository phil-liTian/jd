package com.jd.mallcoo.custom.core.client.fun.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class SendUserChance {
    /**
     * 用户ID【赠送给】
     */
    public long UserID ;
    /**
     *  发放抽奖机会集合
     */
    public List<SendUserChanceItem> SendUserChanceItems ;
}
