package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/7/15 11:38
 * @Desc TODO
 */
@Data
public class GetConsumeConfigModel {
    /**
     * 项目ID
     * 唯一标识一个项目的编号
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 消费后可兑积分的有效天数
     * 表示顾客消费后多少天内可以兑换积分
     */
    @JsonProperty("ConsumeDay")
    private int consumeDay;

    /**
     * 自助积分页提示文案
     * 显示在自助积分页面上的提示信息
     */
    @JsonProperty("ConsumeDesc")
    private String consumeDesc;

    /**
     * 自助积分分页中间文案
     * 显示在自助积分页面中间位置的说明文字
     */
    @JsonProperty("ConsumeCenterDesc")
    private String consumeCenterDesc;

    /**
     * 自助积分分页中间文案超链接地址
     * 中间文案可点击跳转的URL链接
     */
    @JsonProperty("ConsumeCenterDescURL")
    private String consumeCenterDescURL;
}
