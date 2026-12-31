package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 修改积分清零提醒规则基本DTO
 * @author gelian
 * @date 2020/9/12 16:44
 */
@ApiModel(value = "修改积分清零提醒规则基本DTO")
public class UpdateBonusClearRemindDTO {
    /**
     * 是否开启通知 0:否|1:是
     */
    @ApiModelProperty(value = "是否开启通知 0:否|1:是")
    private Boolean isOpenRemind;



    @ApiModelProperty(value = "是否本项目独立配置 0:否|1:是")
    private  Boolean isProjectAloneSetting;

    /**
     * 预提醒提前天数
     */
    @ApiModelProperty(value = "预提醒提前天数")
    private Integer bonusClearDay;

    /**
     * 发送时间（HH:mm:ss）
     */
    @ApiModelProperty(value = "发送时间（HH:mm:ss）")
    private LocalDateTime sendMsgTime;

    @ApiModelProperty(value = "积分清零提醒子规则", required = true)
    private  List<BonusClearRemindItemDTO> bonusClearRemindItemList;

    public List<BonusClearRemindItemDTO> getBonusClearRemindItemList() {
        return bonusClearRemindItemList;
    }

    public void setBonusClearRemindItemList(List<BonusClearRemindItemDTO> bonusClearRemindItemList) {
        this.bonusClearRemindItemList = bonusClearRemindItemList;
    }

    public Boolean getIsProjectAloneSetting() {
        return isProjectAloneSetting;
    }

    public void setIsProjectAloneSetting(Boolean projectAloneSetting) {
        isProjectAloneSetting = projectAloneSetting;
    }

    public Boolean getIsOpenRemind() {
        return this.isOpenRemind;
    }

    public void setIsOpenRemind(Boolean openRemind) {
        this.isOpenRemind = openRemind;
    }

    public Integer getBonusClearDay() {
        return this.bonusClearDay;
    }

    public void setBonusClearDay(Integer bonusClearDay) {
        this.bonusClearDay = bonusClearDay;
    }

    public LocalDateTime getSendMsgTime() {
        return this.sendMsgTime;
    }

    public void setSendMsgTime(LocalDateTime sendMsgTime) {
        this.sendMsgTime = sendMsgTime;
    }
}
