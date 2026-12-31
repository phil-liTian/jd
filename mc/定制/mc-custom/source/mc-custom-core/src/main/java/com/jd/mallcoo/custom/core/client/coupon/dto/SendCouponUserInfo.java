package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-13
 */
public class SendCouponUserInfo {

    /**
     * 事务ID【非必传】
     */
    public String BussinessID ;
    /**
     * 追踪ID【必填】【不可重复】
      */
    public String TraceID ;
    /**
     *   投放ID【必填】
     */
    public Long PICMID ;
    /**
     *  用户ID【必填】
      */
    public Long UserID ;
    /**
     *  用户姓名【选填】
      */
    public String UserName ;
    /**
     *  昵称【选填】
      */
    public String NickName ;
    /**
     *   会员卡号【选填】
      */
    public String CardNo ;
    /**
     *  手机号码【选填】
      */
    public String Mobile ;
    /**
     * 券启用时间【场次券类型专用 且 必填】
      */
    public LocalDateTime EnableTimeC ;
    /**
     *  券过期时间【场次券类型专用 且 必填】
      */
    public LocalDateTime OverdueTimeC ;
    /**
     *  券场次信息描述【场次券类型专用】
      */
    public String EntranceVoucherInfo ;
}
