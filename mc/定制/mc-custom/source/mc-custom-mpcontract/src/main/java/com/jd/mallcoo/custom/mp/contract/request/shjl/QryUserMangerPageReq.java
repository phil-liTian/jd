package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/2/25
 * @description：
 */
public class QryUserMangerPageReq extends BasePageRequest {

    /**
     * 账号
     */
    @ApiModelProperty(value = "账号")
    private Long userId;

    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    private String userName;

    /**
     * 商家名称
     */
    @ApiModelProperty(value = "商家名称")
    private String storeName;

    /**
     * 所属角色
     */
    @ApiModelProperty(value = "所属角色")
    private Integer roleType;
    
    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        return null;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public Integer getRoleType() {
        return roleType;
    }

    public void setRoleType(Integer roleType) {
        this.roleType = roleType;
    }
}
