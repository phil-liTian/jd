package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 会员资料
 *
 * @author zzc
 */
@ApiModel(value = "会员信息")
public class MemberDTO extends DTOBase {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    @ApiModelProperty(value = "会员池ID")
    private Long memberPoolId;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    /**
     * 数据来源 from datadic biz_enum_value
     */
    @ApiModelProperty(value = "数据来源，取值：1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17")
    private Long datasource;

    /**
     * 业务ID
     */
    @ApiModelProperty(value = "业务ID")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @ApiModelProperty(value = "业务参数")
    private String businessSourceData;

    /**
     * 来源系统 from datadic biz_enum_value
     */
    @ApiModelProperty(value = "来源系统，取值：1,2,3,4")
    private Long originSystem;

    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 卡等级ID
     */
    @ApiModelProperty(value = "卡等级ID")
    private Long memberCardConfigId;

    /**
     * 卡等级名称
     */
    @ApiModelProperty(value = "卡等级名称")
    private String title;

    /**
     * 卡级level
     */
    @ApiModelProperty(value = "卡级level")
    private Integer cardLevel;


    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getDatasource() {
        return datasource;
    }

    public void setDatasource(Long datasource) {
        this.datasource = datasource;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Long getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Long originSystem) {
        this.originSystem = originSystem;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }
}
