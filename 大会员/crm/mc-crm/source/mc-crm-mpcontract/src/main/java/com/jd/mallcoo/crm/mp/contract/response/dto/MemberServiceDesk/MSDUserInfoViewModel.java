package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import com.jd.mallcoo.crm.common.annotations.ZeroToNull;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.CustomJumpConfigDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 会员客服台-用户资料model
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "会员客服台-用户资料model")
public class MSDUserInfoViewModel {

    @ApiModelProperty(value = "key")
    private String key;

    @ApiModelProperty(value = "value")
    private String value;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
