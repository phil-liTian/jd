package com.jd.mallcoo.custom.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-13
 */
public class SendCouponModel {
    /**
     *  商场ID
     */
    public long MallID;

    /**
     *   事务ID
     */
    public String BussinessID;

    /**
     *  追踪ID
      */  
    public String TraceID;

    /**
     *  投放ID
      */ 
    public String PICMID;

    /**
     *  领券返回状态
      */ 
    public int Code;

    /**
     *  领券返回状态描述
      */  
    public String CodeMsg;

    /**
     *   券ID
      */  
    public long CVIID;

    /**
     *  券规则ID
     */
    public long CVRID;

    /**
     *  券码展示方式
      */  
    public int ShowType;

    /**
     * 验证码
      */  
    public String VCode;

    /**
     * 启用时间
      */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime EnableTime;

    /**
     *  过期时间
      */
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime OverdueTime;
}
