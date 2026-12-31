package com.jd.mallcoo.open.api.web.model.mp.v3;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 通过用户ID获取用户信息接口返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMpUserByOpenUserIDModel {

    /**
     * 猫酷用户ID
     */
    private Long id;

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
     * 头像
     */
    private String avatar;

    /**
     * 角色列表
     */
    private List<Long> roleIDList;

    /**
     * 角色名称，以逗号分隔
     */
    private String roleName;

    /**
     * 集团ID
     */
    private List<Long> groupIDList;

    /**
     * 私有化CRM集团ID
     */
    private List<Long> privateCRMGroupIDList;

    /**
     * 用户集团信息
     */
    private List<MallGroupSimpleModel> userMallGroupList = new ArrayList<>();

    /**
     * 商场主数据ID
     */
    private List<Long> mainMallIDList;

    /**
     * 猫库商场ID
     */
    private List<Long> mcMallIDList;

    /**
     * 对外商场ID
     */
    private List<Long> mallIDList;

    /**
     * 私有化CRM商场ID
     */
    private List<Long> privateCRMMallIDList;

    /**
     * 用户商场信息
     */
    private List<MallSimpleModel> userMallList = new ArrayList<>();

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 商户ID
     */
    private List<Long> shopIDList;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 用户身份
     */
    private Integer identityType;

    /**
     * 状态,1:正常，0：未启用，-1：禁用
     */
    private Integer status;
}
