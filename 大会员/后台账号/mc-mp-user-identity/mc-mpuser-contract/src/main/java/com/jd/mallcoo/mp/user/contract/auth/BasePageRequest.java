package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 17:15
 */
@Data
public class BasePageRequest {
    /**
     * 条数
     */
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    public BasePageRequest() {
        pageSize = 10;
        pageIndex = 1;
    }
}
