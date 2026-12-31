package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 17:11
 */
@Data
public class BasePageModel<T> {

    /**
     * 数据总数
     */
    @JsonProperty("TotalCount")
    private long totalCount ;

    /**
     * 查询结果
     */
    @JsonProperty("DataList")
    private List<T> dataList ;
}
