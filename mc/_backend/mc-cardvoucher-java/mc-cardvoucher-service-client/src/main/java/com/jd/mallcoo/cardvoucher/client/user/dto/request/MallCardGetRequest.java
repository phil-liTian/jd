package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场会员卡请求
 */
@Data
@Accessors(chain = true)
public class MallCardGetRequest {

    /**
     * 商场ID
     */
    private Long MallID;

    /**
     * 用户ID
     */
    private Long UserID;

    /**
     * 卡号
     */
    private String CardNO;

    /**
     * 手机
     */
    private String Mobile;

    /**
     * 是否获取实时积分
     */
    private Boolean ISRealBonus;

    /**
     * 是否获取会员卡升降级信息
     */
    private Boolean IsCardDegree;

    /**
     * 是否只返回第三方CRM数据
     */
    private Boolean IsOnlyThirdCRM;

    /**
     * 是否返回动态二维码
     */
    private Boolean IsDynamicCode;

    /**
     * 是否不同步会员信息
     */
    private Boolean IsNotSyncMemberInfo;

    public MallCardGetRequest() {
        this.IsDynamicCode = true;
    }
}