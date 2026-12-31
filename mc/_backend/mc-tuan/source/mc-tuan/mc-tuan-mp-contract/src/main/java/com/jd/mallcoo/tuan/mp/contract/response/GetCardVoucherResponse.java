package com.jd.mallcoo.tuan.mp.contract.response;

import lombok.Data;

import java.util.List;

@Data
public class GetCardVoucherResponse {
    private List<GoodsInfoDto> goodsInfoList;
}
