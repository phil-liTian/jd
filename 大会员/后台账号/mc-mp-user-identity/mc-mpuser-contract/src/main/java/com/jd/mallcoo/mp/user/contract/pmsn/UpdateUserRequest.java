package com.jd.mallcoo.mp.user.contract.pmsn;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import lombok.Data;
import org.hibernate.validator.constraints.Length;

import javax.annotation.Nullable;
import javax.validation.constraints.Email;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 开设账号请求参数
 *
 * @auth  xyy
 * @date 2020-09-04
 */
@Data
public class UpdateUserRequest {

    /**
     * 账号ID，编辑时赋值，新增时为空
     */
    @Nullable
    private Long id;
    /**
     * 开户账号，区分大小写
     */
    @Length(min = 1, message = "账号不能为空")
    private String name;

    /**
     * 密码，区分大小写
     */
    //@NotNull
    private String password;

    /**
     * 手机号码
     */
    @NotNull
    @IsMobile
    private String mobile;

    /**
     * 邮箱
     */
    @NotNull
    @Email
    private String email;

    /**
     * 用户类型
     */
    @InList(value = {1, 2, 3, 4, 5, 6, 7, 8}, message = "用户类型参数错误")
    private int userType;

    /**
     * 付费类型
     */
    @InList(value = {0, 1, 2,}, message = "付费类型参数错误")
    private int payType;

    /**
     * 昵称
     */
    private String nickName;

    /**
     * 真实姓名
     */
    private String realName;

    /**
     * 公司/单位
     */
    private String company;

    /**
     * 角色id集合
     */
    @NotNull(message = "请选择角色")
    private List<Long> roleIdList;
    /**
     * 集团id集合
     */
    private List<Long> groupIdList;
    /**
     * 组织id集合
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
     * 商户id集合
     */
    private List<Long> shopIdList;

    /**
     * 是否开启数据权限控制
     */
    @JsonProperty("isDataControl")
    private boolean isDataControl;

    /**
     * 开启控制的系统功能点
     */
    private List<Integer> dataControlList;

    /**
     * 是否控制数据查看
     */
    @JsonProperty("isControlQuery")
    private boolean isControlQuery;

    /**
     * 是否控制数据导出
     */
    @JsonProperty("isControlExport")
    private boolean isControlExport;

    /**
     * 多少月内不受控制
     */
    private Integer dataControlByMonth;

    /**
     * 是否开启隐私字段控制
     */
    @JsonProperty("isSensitiveFieldControl")
    private boolean isSensitiveFieldControl;

    /**
     * 需要隐私的字段
     */
    private List<Integer> sensitiveFieldList;

    /**
     * 是否列表查看脱敏
     */
    @JsonProperty("isSensitiveFieldQuery")
    private boolean isSensitiveFieldQuery;

    /**
     * 是否数据导出脱敏
     */
    @JsonProperty("isSensitiveFieldExport")
    private boolean isSensitiveFieldExport;
}
