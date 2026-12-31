package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

/**
 * @Autor： ygm
 * @date： 2022/2/25
 * @description：
 */
public class UpdateUserManagerReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "更新类型(1：恢复 2：冻结 3：编辑 4：删除)")
    private Integer updateType;

    @ApiModelProperty(value = "ID")
    private Long id;

    /**
     * 所属角色
     */
    @ApiModelProperty(value = "所属角色")
    private Integer roleType;

    /**
     * 联系方式
     */
    @ApiModelProperty(value = "联系方式")
    private String phone;

    @Override
    public String validate() {
        if (updateType == null) {
            throw new BizException(-1, "更新类型不能为空");
        }
        if (id == null) {
            throw new BizException(-1, "ID不能为空");
        }
        if (updateType == 3) {
            if (roleType == null) {
                throw new BizException(-1, "所属角色不能为空");
            }
            if (StringUtils.isBlank(phone)) {
                throw new BizException(-1, "联系方式不能为空");
            }
        }
        return null;
    }

    public Integer getRoleType() {
        return roleType;
    }

    public void setRoleType(Integer roleType) {
        this.roleType = roleType;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
