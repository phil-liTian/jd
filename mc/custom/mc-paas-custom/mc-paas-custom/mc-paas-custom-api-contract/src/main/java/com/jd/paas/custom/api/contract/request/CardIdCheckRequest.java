package com.jd.paas.custom.api.contract.request;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 16:40
 * @Desc TODO
 */
@Data
public class CardIdCheckRequest extends BaseMallIdRequest {

    private String name;

    private String cardNo;

    private String idCard;
    /**
     * 是否校验会员
     */
    private boolean checkMember = true;
}
