package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.annotation.Nullable;

/**
 * 用户列表查询请求类
 *
 * @author damon
 * @date 2020-08-14
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetUserListRequest extends BasePageRequest {

    /**
     * 商场id
     */
    @Nullable
    private Long mallId;

    /**
     * 商户id
     */
    @Nullable
    private Long shopId;

    /**
     * 关键字，会检索用户名、昵称、真实姓名
     */
    @Nullable
    private String keyword;

    /**
     * 账户类型
     */
    @Nullable
    private Integer userType;

    /**
     * 数据状态
     */
    @Nullable
    private Integer status;

    /**
     * 风险账号查询
     */
    @Nullable
    private Integer flag;
}
