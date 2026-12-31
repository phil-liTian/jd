package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.LocalDateTime;

/**
 * CRM积分处理结果通知参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BonusVerifyInformParam {

    /**
     * 引用ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Integer bonus;

    /**
     * 当前积分
     */
    @JsonProperty("CurrentBonus")
    private Integer currentBonus;

    /**
     * 积分审核时间
     */
    @JsonProperty("BonusVerifyTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime bonusVerifyTime;

    /**
     * 积分动作
     */
    @JsonProperty("BonusAction")
    private Integer bonusAction;

    /**
     * 描述
     */
    @JsonProperty("Desc")
    private String desc;

    /**
     * 积分审核状态
     */
    @JsonProperty("BonusVerifyStatus")
    private Integer bonusVerifyStatus;

    /**
     * 异步状态
     */
    @JsonProperty("AsyncStatus")
    private Integer asyncStatus;
}
