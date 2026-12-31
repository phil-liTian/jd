package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 修改微信审核状态接口参数
 */
@Data
@Schema(description = "修改微信审核状态接口参数")
public class UpdateWXCheckStateParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 微信CardID
     */
    @Schema(description = "微信CardID")
    @JsonProperty("wxCardID")
    private String wxCardID;

    /**
     * 审核状态
     *
     * <p>枚举类型: CheckState</p>
     * <p>枚举值: 0-无意义的, 1-微信待审核, 2-审核成功, 3-审核失败, 4-待投放, 5-已投放, 6-违规下架, 7-审核中, 8-微信新增失败, 9-微信修改失败, 10-微信库存同步失败</p>
     */
    @Schema(description = "审核状态")
    @JsonProperty("wxCheckState")
    private Integer wxCheckState;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("mallID")
    private Long mallID;
}
