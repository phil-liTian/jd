package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券规则变更对象
 */
@Data
public class RuleChangeNotifyMqModel {

    /**
     * 集团ID（集团券有值）
     */
    @JsonProperty("GroupID")
    private Long groupId;

    /**
     * 商场ID（商场中的券有值）
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 券模板ID
     */
    @JsonProperty("RuleID")
    private Long ruleId;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNo")
    private String ruleNo;

    /**
     * 所有投放业务PICID集合（如果没有值，则表示该券模板没有在任何一个业务投放过）
     */
    @JsonProperty("PICIDList")
    private List<Long> picIdList;

    /**
     * 变更时间
     */
    @JsonProperty("ChangeTime")
    private Long changeTime;
}
