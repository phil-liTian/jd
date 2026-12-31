package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 新增角色请求参数类
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class InsertRoleRequest {

    /**
     * 角色类型
     */
    @InList(value = {1, 2, 3}, message = "角色类型参数错误")
    private int roleType;

    /**
     * 集团id，当角色类型为2时，该字段必须传值
     */
    @Min(1)
    private Long groupId;

    /**
     * 商场id，当角色类型为3时，该字段必须传值
     */
    @Min(1)
    private Long mallId;

    /**
     * 角色名称
     */
    @NotEmpty
    @Length(max = 20, message = "角色名称长度为1到20个字符")
    private String name;

    /**
     * 角色描述
     */
    @Length(min = 1, max = 50, message = "角色描述长度为1到50个字符")
    private String desc;

    /**
     * 角色拥有的站点id集合
     */
    @NotEmpty(message = "站点不能为空！")
    private List<Integer> siteIds;

    /**
     * 角色拥有的权限id集合
     */
    @NotEmpty(message = "权限点不能为空！")
    private List<Long> permissionIds;
}
