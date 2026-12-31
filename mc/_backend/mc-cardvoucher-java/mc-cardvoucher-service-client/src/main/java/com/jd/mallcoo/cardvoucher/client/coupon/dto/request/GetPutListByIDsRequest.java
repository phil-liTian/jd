package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID列表获取投放优惠券请求
 */
@Data
@Accessors(chain = true)
public class GetPutListByIDsRequest {
    //
    // 摘要:
    //     集团ID【集团业务必填，否则请勿传入】
    private long GroupID;

    //
    // 摘要:
    //     商场ID【商场业务必填，集团业务请勿传入】
    private long MallID;

    //
    // 摘要:
    //     投放ID集合
    private List<Long> PICMIDList;
}