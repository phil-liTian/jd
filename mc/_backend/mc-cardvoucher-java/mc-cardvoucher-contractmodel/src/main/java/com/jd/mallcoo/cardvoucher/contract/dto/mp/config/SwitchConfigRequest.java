package com.jd.mallcoo.cardvoucher.contract.dto.mp.config;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 开关配置
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "开关配置请求参数")
public class SwitchConfigRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 开关名（用来区分不同的开关）
     */
    @Schema(description = "开关名（用来区分不同的开关）")
    @JsonProperty("TypeName")
    private String typeName;

    /**
     * 开关状态
     */
    @Schema(description = "开关状态")
    @JsonProperty("SwitchState")
    private String switchState;

    /**
     * 描述
     */
    @Schema(description = "描述")
    @JsonProperty("Desc")
    private String desc;
}
