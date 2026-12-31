package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;

import java.util.List;

@Data
public class ThirdAccountListRequest extends BasePageRequest {

    /**
     * 账户名称
     */
    @JsonProperty("AccountName")
    private String accountName;

    /**
     * 账户类型
     *
     * <p>枚举类型: AccountType</p>
     * <p>枚举值: 1-集团账号, 2-单商场账号, 4-多商场账号</p>
     */
    @JsonProperty("AccountType")
    private Integer accountType;

    /**
     * 账户状态
     *
     * <p>枚举类型: AccountStatus</p>
     * <p>枚举值: 1-待激活, 2-已激活, -1-激活失败</p>
     */
    @JsonProperty("AccountStatus")
    private Integer accountStatus;

    /**
     * 项目ID
     */
    @JsonProperty("ProConfigIdList")
    private List<Long> proConfigIdList;

}
