package com.jd.mallcoo.mp.user.pmsn.core.domain;

import com.jd.mallcoo.mp.user.contract.pmsn.UpdateUserRequest;
import com.jd.mallcoo.mp.user.enums.PayTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import lombok.Data;
import lombok.NonNull;
import org.apache.commons.lang3.StringUtils;

import javax.validation.constraints.NotEmpty;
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
     * 账号ID
     */
    private Long id;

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
    /**
     * 数据权限
     */
    private DataPermissionChange dataPermission;


    public UserChange(UpdateUserRequest request) {
        this.name = request.getName();
        this.nickName = request.getNickName();
        this.realName = request.getRealName();

        if(StringUtils.isNoneBlank(request.getPassword())) {
            this.password = request.getPassword();
        }

        this.mobile = request.getMobile();
        this.email = request.getEmail();
        this.userType = UserTypeEnum.getEnum(request.getUserType());
        this.payType = PayTypeEnum.getEnum(request.getPayType());
        this.company = request.getCompany();
        this.roleIds = request.getRoleIdList();
        this.groupIdList = request.getGroupIdList();
        this.orgIdList = request.getOrgIdList();
        this.orgName = request.getOrgName();
        this.mallIdList = request.getMallIdList();
        this.shopIdList = request.getShopIdList();
        this.dataPermission = new DataPermissionChange(request);
    }
}
