package com.jd.mallcoo.cardvoucher.contract.dto.mp.grouprule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 判断指定集团券已发券数量是否超过限制
 */
@Data
@Schema(description = "判断指定集团券已发券数量是否超过限制")
public class IsJoinMallCanUpdateModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 已发券数量
     */
    @JsonProperty("SendCount")
    @Schema(description = "已发券数量")
    private Long sendCount;

    /**
     * 是否可以做变更
     */
    @JsonProperty("IsCanUpdate")
    @Schema(description = "是否可以做变更")
    private Boolean isCanUpdate;

    /**
     * 券模板ID集合
     */
    @JsonProperty("CVRIDList")
    @Schema(description = "券模板ID集合")
    private List<Long> cvridList;
}
