package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class JmBounActionMappingListRequest extends BasePageRequestV2 {
    private Integer mallcooActionKey;
    private Long taskId;
    private Long accountId;

    public Integer getMallcooActionKey() {
        return mallcooActionKey;
    }

    public void setMallcooActionKey(Integer mallcooActionKey) {
        this.mallcooActionKey = mallcooActionKey;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    public Long getAccountId() {
        return accountId;
    }

    public void setAccountId(Long accountId) {
        this.accountId = accountId;
    }
}
