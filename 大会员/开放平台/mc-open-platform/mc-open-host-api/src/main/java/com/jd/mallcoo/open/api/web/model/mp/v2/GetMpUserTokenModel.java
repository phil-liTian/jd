package com.jd.mallcoo.open.api.web.model.mp.v2;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 获取Token和用户信息接口返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserTokenModel {

    /**
     * 猫酷后台用户ID
     */
    private Long cmsUserID;

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserId;

    /**
     * 用户名
     */
    private String name;

    /**
     * 用户昵称
     */
    private String nickName;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 邮箱
     */
    private String email;

    /**
     * 所属公司
     */
    private String company;

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 商户ID
     */
    private Long shopID;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 权限列表
     */
    private List<Permission> permissionList = new ArrayList<>();

    /**
     * 用户身份
     */
    private Integer identityType;

    /**
     * 用户Token
     */
    private String userToken;
}
