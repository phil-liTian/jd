package com.jd.mallcoo.open.api.web.model.clientuser;

import lombok.Data;
import java.util.List;

/**
 * 消费积分列表响应
 */
@Data
public class ConsumeBonusListResponse {
    private Long count;
    private Long pagingID;
    private List<ConsBonusDetail> consBonusDetailList;
}
