package com.jd.paas.custom.mp.contract.request;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/17 15:59
 * @Desc TODO
 */
@Data
public class ShopDataListRequest extends BaseMallIdRequest {
    private String keyWord;
}
