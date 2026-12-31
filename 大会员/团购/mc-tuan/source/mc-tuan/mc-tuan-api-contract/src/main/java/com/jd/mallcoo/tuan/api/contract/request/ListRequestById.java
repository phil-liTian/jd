package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.base.UserRequestBase;
import lombok.Data;

@Data
public class ListRequestById extends UserRequestBase {
    /**
     * 查询数量
     */
    @JsonProperty("Count")
    private int count;

    /**
     * 最后一条记录Id
     */
    @JsonProperty("CutId")
    private String cutId;

    /**
     * 性能诊断标签
     */
    @JsonProperty("_diag")
    private boolean diag;

    /**
     * 订单状态
     */
    @JsonProperty("OrderStatus")
    private String orderStatus;

    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    private Integer dataSource;

    /**
     * 第几页
     */
    @JsonProperty("PageIndex")
    private int pageIndex;
}
