package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 登录设置集合查询请求参数类
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class AuthConfigQueryRequest extends BasePageRequest {

    /**
     * 组织类型
     */
    @InList(value = {1, 2, 3}, message = "组织类型参数错误")
    //@NotNull
    private Integer authOrganizationType;

    /**
     * 集团id/商场id
     */
    @Min(value = 1, message = "组织id必须大于0")
    private Long organizationId;

    /**
     * 集团名称/商场名称
     */
    @Length(max = 20, message = "组织名称长度为0到20个字符")
    private String organizationName;

    /**
     * 是否闲置登出
     */
    private Boolean autoLogout;

    /**
     * 是否开启二次验证
     */
    private Boolean auth;

    /**
     * 二次验证类型
     */
    @InList(value = {1, 2}, message = "二次验证类型参数错误")
    private Integer authType;

    /**
     * 拥有的集团id集合
     */
    private List<Long> groupIds;

    /**
     * 拥有的商场id集合
     */
    private List<Long> mallIds;
}
