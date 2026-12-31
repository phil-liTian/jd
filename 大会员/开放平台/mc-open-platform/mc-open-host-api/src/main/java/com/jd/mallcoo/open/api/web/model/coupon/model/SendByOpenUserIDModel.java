package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * [通过用户ID发券接口]返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SendByOpenUserIDModel {

    /**
     * 事务ID
     */
    private String bussinessID;

    /**
     * 追踪ID
     */
    private String traceID;

    /**
     * 用户ID
     */
    private String openUserID;

    /**
     * 投放ID
     */
    private String picmid;

    /**
     * 领券返回状态
     */
    private Integer code;

    /**
     * 券是否领取成功
     */
    private Boolean isSuccess;

    /**
     * 失败原因
     */
    private String failReason;

    /**
     * 验证码
     */
    private String vCode;

    /**
     * 启用时间
     */
    private Date enableTime;

    /**
     * 过期时间
     */
    private Date overdueTime;
}
