package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户业务池返回信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("用户业务池返回信息")
public class BusinessPoolWrapper2DTO {
    /**
     * 业务池id
     */
    @ApiModelProperty("主键")
    private Long id;
    /**
     * 集团id
     */
    @ApiModelProperty("集团id")
    private Long groupId;
    /**
     * 业务池类型，0-未配置，1-会员池，2-积分池，3-会员积分池
     */
    @ApiModelProperty("业务池类型，0-未配置，1-会员池，2-积分池，3-会员积分池")
    private Integer businessType;
    /**
     * 业务池名称
     */
    @ApiModelProperty("业务池名称")
    private String name;
    /**
     * 用户id
     */
    @ApiModelProperty("用户id")
    private Long userId;
    /**
     * 会员等级设置id
     */
    @ApiModelProperty("会员等级设置id")
    private Long memberCardConfigId;
    /**
     * 会员等级名称
     */
    @ApiModelProperty("会员等级名称")
    private String cardTitle;
    /**
     * 会员等级
     */
    @ApiModelProperty("会员等级")
    private String cardLevel;
    /**
     * 会员卡号
     */
    @ApiModelProperty("会员卡号")
    private String cardNo;
    /**
     * 剩余可用积分
     */
    @ApiModelProperty("剩余可用积分")
    private BigDecimal bonus;
    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    private LocalDateTime createTime;
    /**
     * 开卡时间
     */
    @ApiModelProperty("开卡时间")
    private LocalDateTime registerTime;
    /**
     * 会员状态
     */
    @ApiModelProperty("会员状态")
    private Integer bizStatus;
    /**
     * 业务池包含的项目信息
     */
    @ApiModelProperty("业务池包含的项目信息")
    private List<ProjectBaseDTO> projects;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public String getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(String cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getRegisterTime() {
        return registerTime;
    }

    public void setRegisterTime(LocalDateTime registerTime) {
        this.registerTime = registerTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public List<ProjectBaseDTO> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBaseDTO> projects) {
        this.projects = projects;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
