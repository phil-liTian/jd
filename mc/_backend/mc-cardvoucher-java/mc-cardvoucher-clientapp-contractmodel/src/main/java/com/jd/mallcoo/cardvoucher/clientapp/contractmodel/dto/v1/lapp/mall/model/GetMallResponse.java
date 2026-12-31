package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappResponse;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取商场信息响应
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetMallResponse extends LappResponse<MallModel> {
}
