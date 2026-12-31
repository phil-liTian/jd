package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.annotation.Nullable;

/**
 * 用户导出请求参数
 *
 * @author xyy
 * @date 2020-09-03
 */
@Data
public class ExportUserRequest {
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
}
