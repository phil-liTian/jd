package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;

/**
 * 新增权限请求参数类
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class InsertPermissionRequest {

    /**
     * 站点id
     */
    @Min(1)
    private int siteId;

    /**
     * 父级权限id，当新增权限组的时候，该字段为 null
     */
    @Min(value = 1, message = "父级权限id必须大于0")
    private Long parentId;

    /**
     * 权限名称
     */
    @NotEmpty
    @Length(min = 1, max = 50, message = "权限名称长度为1到50个字符")
    private String name;

    /**
     * 权限描述
     */
    @NotEmpty
    @Length(min = 1, max = 100, message = "权限名称长度为1到100个字符")
    private String desc;
}
