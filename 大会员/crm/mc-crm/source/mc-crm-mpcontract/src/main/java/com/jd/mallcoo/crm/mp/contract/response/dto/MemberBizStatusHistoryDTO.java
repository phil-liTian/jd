package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 会员冻结解冻记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("会员冻结解冻记录")
public class MemberBizStatusHistoryDTO {
    /**
     * 记录id
     */
    @ApiModelProperty(value = "记录id")
    private Long id;
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态，1-解冻，2-冻结")
    private Integer busStatus;
    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;

    /**
     * 操作时间
     */
    @ApiModelProperty(value = "操作时间")
    private LocalDateTime createTime;

    /**
     * 操作人id
     */
    @ApiModelProperty(value = "操作人id")
    private Long createrId;

    /**
     * 操作人名称
     */
    @ApiModelProperty(value = "操作人名称")
    private String creater;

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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getBusStatus() {
        return busStatus;
    }

    public void setBusStatus(Integer busStatus) {
        this.busStatus = busStatus;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }
}
