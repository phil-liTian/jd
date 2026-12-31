package com.jd.mallcoo.InnerAuth;

import com.jd.mallcoo.mall.pojo.EntityBase;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Data
@Document(collection = "ThirdUser")
public class ThirdUser extends EntityBase {

    /**
     * 关联配置ID
     */
    @Field("ProjectID")
    private long projectId;

    /**
     * 关联配置名称
     */
    @Field("ProjectName")
    private String projectName;

    /**
     * 猫酷用户ID
     */
    @Field("CMSUserID")
    private long cmsUserId;

    /**
     * 猫酷用户账号
     */
    @Field("CMSUserName")
    private String cmsUserName;

    /**
     * 第三方账号
     */
    @Field("AccountID")
    private String accountId;

    /**
     * 真实姓名
     */
    @Field("RealName")
    private String realName;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 用户类型 2 商场用户   8 集团用
     */
    @Field("UserType")
    private Integer userType;

    /**
     * 集团
     */
    @Field("GroupID")
    private long groupId;

    /**
     * 集团名称
     */
    @Field("GroupName")
    private String groupName;

    /**
     * 商场
     */
    @Field("MallIDList")
    private List<Long> mallIDList;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 商户
     */
    @Field("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 第三方角色ID
     */
    @Field("ThirdRoleID")
    private String thirdRoleID;

    /**
     * 第三方角色名称
     */
    @Field("ThirdRoleName")
    private String thirdRoleName;

    /**
     * 猫酷角色ID列表
     */
    @Field("McRoleIDList")
    private List<Long> mcRoleIDList;

    /**
     * 猫酷角色名称
     */
    @Field("McRoleName")
    private String mcRoleName;

    /**
     * 备注
     */
    @Field("Desc")
    private String desc;
}
