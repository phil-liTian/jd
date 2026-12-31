package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.Valid;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 更新商场业态列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UpdateCommercialListParam {
    /**
     * 业态列表
     */
    @NotEmpty(message = "业态列表不能为空")
    @Valid
    @JsonProperty("CommercialList")
    private List<CommercialModel> commercialList;
}
