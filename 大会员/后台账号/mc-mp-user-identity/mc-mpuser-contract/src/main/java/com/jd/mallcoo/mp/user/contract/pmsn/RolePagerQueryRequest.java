package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;

/**
 * 角色列表分页查询请求参数类
 *
 * @author damon
 * @date 2020-08-16
 */
@Data
public class RolePagerQueryRequest extends BasePageRequest {

    /**
     * 角色类型
     */
    @InList(value = {1, 2, 3}, message = "角色类型参数错误")
    private Integer roleType;

    /**
     * 集团id
     */
    @Min(value = 1, message = "集团id必须大于0")
    private Long groupId;

    /**
     * 商场id
     */
    @Min(value = 1, message = "商场id必须大于0")
    private Long mallId;

    /**
     * 查询关键字
     */
    @Length(max = 20, message = "关键字长度为1到20个字符")
    private String keyword;
}
