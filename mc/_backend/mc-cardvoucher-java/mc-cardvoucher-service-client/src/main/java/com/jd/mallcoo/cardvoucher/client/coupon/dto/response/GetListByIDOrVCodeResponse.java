package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.entity.GetListByIDOrVCode_Out;
import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID或验证码获取列表响应
 */
@Data
@Accessors(chain = true)
public class GetListByIDOrVCodeResponse {
    private List<GetListByIDOrVCode_Out> getListByIDOrVCodeList;
    
}