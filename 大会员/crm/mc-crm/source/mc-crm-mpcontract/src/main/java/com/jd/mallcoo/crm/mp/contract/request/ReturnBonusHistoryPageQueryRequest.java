package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ReturnBonusHistoryPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(1)
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 会员卡号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 商户id
     */
    @Min(1)
    @ApiModelProperty(value = "商户id")
    private Long shopId;
    /**
     * 操作渠道
     */
    //@InList(value = {0, 1, 2, 3, 4, 5, 6, 7, 8})
    @ApiModelProperty(value = "操作渠道，0:未设置|1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|7:买单|8:云闪付")
    private Integer channel;
    /**
     * 处理状态
     */
    @InList(value = {0, 1, 2, 3})
    @ApiModelProperty(value = "处理状态，0:未设置|1:处理中|2:成功|3:失败")
    private Integer syncState;
    /**
     * 起始消费时间
     */
    @ApiModelProperty(value = "起始消费时间")
    private LocalDateTime tradeTimeStart;
    /**
     * 截止消费时间
     */
    @ApiModelProperty(value = "截止消费时间")
    private LocalDateTime tradeTimeEnd;
    /**
     * 起始退货时间
     */
    @ApiModelProperty(value = "起始退货时间")
    private LocalDateTime createTimeStart;
    /**
     * 截止退货时间
     */
    @ApiModelProperty(value = "截止退货时间")
    private LocalDateTime createTimeEnd;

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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public Integer getSyncState() {
        return syncState;
    }

    public void setSyncState(Integer syncState) {
        this.syncState = syncState;
    }

    public LocalDateTime getTradeTimeStart() {
        return tradeTimeStart;
    }

    public void setTradeTimeStart(LocalDateTime tradeTimeStart) {
        this.tradeTimeStart = tradeTimeStart;
    }

    public LocalDateTime getTradeTimeEnd() {
        return tradeTimeEnd;
    }

    public void setTradeTimeEnd(LocalDateTime tradeTimeEnd) {
        this.tradeTimeEnd = tradeTimeEnd;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}
