package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 获取投放ID列表结果
 */
@Data
public class GetPICMIDByAPPIDResult {
    private List<String> picmIDList;
}