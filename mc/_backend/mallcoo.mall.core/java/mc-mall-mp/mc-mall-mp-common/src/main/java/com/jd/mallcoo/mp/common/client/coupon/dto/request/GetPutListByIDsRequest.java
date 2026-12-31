package com.jd.mallcoo.mp.common.client.coupon.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 根据ID列表获取投放列表请求
 * 对应 C#: PutIn.GetPutListByIDsParam
 */
@Data
@Accessors(chain = true)
public class GetPutListByIDsRequest {

    /** 商场ID */
    @JsonProperty("MallID")
    private Long mallID;

    /** 投放ID列表 */
    @JsonProperty("PICMIDList")
    private List<Long> putInIDs;
}
