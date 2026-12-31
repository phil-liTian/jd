package com.jd.mallcoo.invitelease.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 满赠子规则Model
 * @author liuxiaoqing45
 * @date 2025-12-24
 */
@Data
@Schema(description = "满赠子规则Model")
public class GetRuleAdvancedModelDto {
    
    /**
     * 满赠子规则ID
     */
    @Schema(description = "满赠子规则ID")
    public long IARID;
    
    /**
     * 满赠子规则名称
     */
    @Schema(description = "满赠子规则名称")
    public String IARName;
}