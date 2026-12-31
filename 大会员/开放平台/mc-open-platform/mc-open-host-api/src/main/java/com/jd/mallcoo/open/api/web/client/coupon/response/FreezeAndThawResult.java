package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 券冻结/解冻结果
 */
@Data
public class FreezeAndThawResult {
    private Boolean isSuccess;
    private List<FreezeAndThawItem> freezeAndThawList;
}