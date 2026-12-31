package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.bind.param;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券码绑定用户参数
 */
@Data
@Schema(description = "券码绑定用户参数")
public class BindUserByVCodeParam extends LappBaseParam {

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    private String vCode;
}
