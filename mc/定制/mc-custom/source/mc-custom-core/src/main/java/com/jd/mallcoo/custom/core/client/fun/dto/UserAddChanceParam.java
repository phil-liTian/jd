package com.jd.mallcoo.custom.core.client.fun.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-23
 */
public class UserAddChanceParam {
    /**
     *   唯一值
     */
    public String TracID ;
    /**
     *商场ID
     */
    public long MallID ;
    /**
     * 渠道编号 1|白得
     */
    public int ChannelNo ;
    /**
     *  业务渠道ID
     */
    public String ChannelBusinessID ;
    /**
     *  业务渠道名称
     */
    public String ChannelBusinessName ;
    /**
     *  发放对象集合[多人次多活动]
     */
    public List<SendUserChance> SendUserChances ;
}
