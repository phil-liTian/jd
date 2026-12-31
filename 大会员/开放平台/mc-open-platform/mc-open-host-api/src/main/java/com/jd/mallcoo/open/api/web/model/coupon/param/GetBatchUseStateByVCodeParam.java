package com.jd.mallcoo.open.api.web.model.coupon.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 根据券码批量查询券状态接口
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetBatchUseStateByVCodeParam {

    /**
     * 券码集合
     */
    @JsonProperty("VCodeList")
    private List<String> vCodeList;
}
