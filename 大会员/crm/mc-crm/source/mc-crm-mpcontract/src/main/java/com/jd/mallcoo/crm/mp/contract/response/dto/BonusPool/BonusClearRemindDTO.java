package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 积分清零提醒规则基本DTO
 *
 * @author gelian
 * @date 2020/9/4 15:32
 */
@ApiModel(value = "积分清零提醒规则基本DTO")
public class BonusClearRemindDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 类型 0:未配置|1:积分清零提醒|2:|积分清零通知
     */
    @ApiModelProperty(value = "类型 0:未配置|1:积分清零提醒|2:|积分清零通知")
    private Integer bcrtype;

    /**
     * 是否开启通知 0:否|1:是
     */
    @ApiModelProperty(value = "是否开启通知 0:否|1:是")
    private Boolean isOpenRemind;

    /**
     * 预提醒提前天数
     */
    @ApiModelProperty(value = "预提醒提前天数")
    private Integer bonusClearDay;

    /**
     * 发送时间
     */
    @ApiModelProperty(value = "发送时间")
    private LocalDateTime sendMsgTime;



    /**
     * 是否本项目独立配置 0:否|1:是
     */
    @ApiModelProperty(value = "是否本项目独立配置 0:否|1:是")
    private Boolean isProjectAloneSetting;

    /**
     * 积分清零提醒子规则
     */
    @ApiModelProperty(value = "积分清零提醒子规则")
    private List<BonusClearRemindItemDTO> bonusClearRemindItemList;




    public List<BonusClearRemindItemDTO> getBonusClearRemindItemList() {
        return bonusClearRemindItemList;
    }

    public void setBonusClearRemindItemList(List<BonusClearRemindItemDTO> bonusClearRemindItemList) {
        this.bonusClearRemindItemList = bonusClearRemindItemList;
    }

    public Boolean getIsProjectAloneSetting() {
        return isProjectAloneSetting;
    }

    public void setIsProjectAloneSetting(Boolean isProjectAloneSetting) {
        this.isProjectAloneSetting = isProjectAloneSetting;
    }

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getBcrtype() {
        return this.bcrtype;
    }

    public void setBcrtype(Integer bcrtype) {
        this.bcrtype = bcrtype;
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
