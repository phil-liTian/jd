package com.jd.mallcoo.mp.mp.contract.response.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 枚举值VO
 *
 * @author mallcoo
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@Schema(description = "枚举值")
public class DataSourceEnumVO {

    @Schema(description = "编码")
    private Integer code;

    @Schema(description = "描述")
    private String desc;
}
