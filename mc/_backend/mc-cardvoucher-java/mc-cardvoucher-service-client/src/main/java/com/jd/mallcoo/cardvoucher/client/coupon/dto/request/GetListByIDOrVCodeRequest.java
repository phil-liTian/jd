package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID或验证码获取列表请求
 */
@Data
@Accessors(chain = true)
public class GetListByIDOrVCodeRequest {
    private Long MallID;
    private Long CVIID;
    private String VCode;
}