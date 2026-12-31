package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;

/**
 * 更新权限参数类
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class UpdatePermissionRequest {

    /**
     * 父级权限id
     */
    @Min(1)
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
