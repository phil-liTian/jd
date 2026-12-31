package com.jd.mallcoo.open.api.web.model.gift.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 新增大礼包机会参数
 */
@Data
public class AddGiftBagChanceParam {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 第三方会员ID(猫酷的外部编号)
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 套餐大礼包ID
     */
    @JsonProperty("PackageRuleID")
    private Long packageRuleID;

    /**
     * 本次增加机会
     */
    @JsonProperty("Count")
    private Integer count;
}
