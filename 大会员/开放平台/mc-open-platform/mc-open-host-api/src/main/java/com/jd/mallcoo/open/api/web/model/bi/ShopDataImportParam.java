package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商家数据导入参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopDataImportParam {
    /**
     * 商家数据
     */
    @JsonProperty("ShopData")
    private String shopData;
}
