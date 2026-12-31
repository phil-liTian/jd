package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 券作废（领取撤销）结果
 */
@Data
public class CancelByBusinessIDResult {
    private List<CancelByBusinessIDItem> cancelSendList;
}