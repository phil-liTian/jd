package com.jd.mallcoo.mp.user.domain;

import com.jd.mallcoo.mp.user.enums.PayTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import lombok.Data;
import lombok.NonNull;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 新增用户类，用于承载数据
 *
 * @author damon
 * @date 2020-08-20
 */
@Data
public class UserChange {
    /**
     * 账号
     */
    @NonNull
    private String name;

    /**
     * 昵称
     */
    private String nickName;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 密码
     */
    @NonNull
    private String password;

    /**
     * 确认密码
     */
    @NonNull
    private String checkPassword;

    /**
     * 手机号码
     */
    @NonNull
    private String mobile;

    /**
     * 邮箱
     */
    @NonNull
    private String email;

    /**
     * 用户类型
     */
    @NonNull
    private UserTypeEnum userType;

    /**
     * 支付类型
     */
    @NonNull
    private PayTypeEnum payType;

    /**
     * 公司或单位名称
     */
    private String company;

    /**
     * 角色id集合
     */
    @NotEmpty
    private List<Long> roleIds;

    /**
     * 集团id集合
     */
    private List<Long> groupIds;

    /**
     * 子集团id集合
     */
    private List<Long> subGroupIds;

    /**
     * 商场id集合
     */
    private List<Long> mallIds;

    /**
     * 商户id集合
     */
    private List<Long> shopIds;


    /**
     * 角色名称
     */
    private String roleName;
    /**
     * 集团id集合
     */
    private List<Long> groupIdList;
    /**
     * 组织ID集合
     */
    private List<Long> orgIdList;
    /**
     * 组织名称
     */
    private String orgName;

    /**
     * 商场id集合
     */
    private List<Long> mallIdList;
    /**
     * 角色名称
     */
    private String mallName;
    /**
     * 商户id集合
     */
    private List<Long> shopIdList;
    /**
     * 角色名称
     */
    private String shopName;



    public UserChange() {
    }

    /**
     * @param name          账号
     * @param nickName      昵称
     * @param realName      真实姓名
     * @param password      密码
     * @param checkPassword 确认密码
     * @param mobile        手机号码
     * @param email         邮箱
     * @param userType      用户类型
     * @param payType       支付类型
     * @param company       公司或单位名称
     * @param roleIds       角色id集合
     * @param groupIds      集团id集合
     * @param subGroupIds   子集团id集合
     * @param mallIds       商场id集合
     * @param shopIds       商户id集合
     */
    public UserChange(String name, String nickName, String realName, String password, String checkPassword, String mobile, String email, UserTypeEnum userType, PayTypeEnum payType, String company, List<Long> roleIds, List<Long> groupIds, List<Long> subGroupIds, List<Long> mallIds, List<Long> shopIds) {
        this.name = name;
        this.nickName = nickName;
        this.realName = realName;
        this.password = password;
        this.checkPassword = checkPassword;
        this.mobile = mobile;
        this.email = email;
        this.userType = userType;
        this.payType = payType;
        this.company = company;
        this.roleIds = roleIds;
        this.groupIds = groupIds;
        this.subGroupIds = subGroupIds;
        this.mallIds = mallIds;
        this.shopIds = shopIds;
    }
}
