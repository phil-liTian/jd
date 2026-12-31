package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.LocalDateTime;

/**
 * CRM积分变更事件参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ModifyVipBonusMQParam {

    /**
     * 引用ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 获得积分
     */
    @JsonProperty("GetBonus")
    private Integer getBonus;

    /**
     * 变更后积分
     */
    @JsonProperty("AfterBonus")
    private Integer afterBonus;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    /**
     * 卡引用ID (V1)
     */
    @JsonProperty("CardRefID")
    private String cardRefID;

    /**
     * 第三方卡ID (V3)
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 积分动作
     */
    @JsonProperty("BonusAction")
    private Integer bonusAction;
}
