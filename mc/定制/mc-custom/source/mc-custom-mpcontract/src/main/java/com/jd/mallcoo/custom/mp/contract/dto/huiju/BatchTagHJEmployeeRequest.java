package com.jd.mallcoo.custom.mp.contract.dto.huiju;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class BatchTagHJEmployeeRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "是否为所有已认证用户打标签（true=所有，false=指定楼栋）")
    private Boolean allUsers = false;

    @ApiModelProperty(value = "指定楼栋名称，当allUsers为false时必填")
    private String officeName;

    public Boolean getAllUsers() {
        return allUsers;
    }

    public void setAllUsers(Boolean allUsers) {
        this.allUsers = allUsers;
    }

    public String getOfficeName() {
        return officeName;
    }

    public void setOfficeName(String officeName) {
        this.officeName = officeName;
    }
}
