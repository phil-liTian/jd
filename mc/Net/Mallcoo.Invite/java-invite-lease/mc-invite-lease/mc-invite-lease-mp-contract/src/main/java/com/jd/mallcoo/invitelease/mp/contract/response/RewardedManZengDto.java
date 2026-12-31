package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 奖励满赠DTO
 * @author mallcoo
 */
@Schema(description = "奖励满赠DTO")
public class RewardedManZengDto extends BaseDTO {

    @Schema(description = "满赠活动id")
    @JsonProperty("IBRID")
    private Integer ibrId;

    @Schema(description = "满赠活动名称")
    @JsonProperty("IBRName")
    private String ibrName;

    @Schema(description = "奖励数量")
    @JsonProperty("Count")
    private Integer count;

    public Integer getIbrId() {
        return ibrId;
    }

    public void setIbrId(Integer ibrId) {
        this.ibrId = ibrId;
    }

    public String getIbrName() {
        return ibrName;
    }

    public void setIbrName(String ibrName) {
        this.ibrName = ibrName;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}