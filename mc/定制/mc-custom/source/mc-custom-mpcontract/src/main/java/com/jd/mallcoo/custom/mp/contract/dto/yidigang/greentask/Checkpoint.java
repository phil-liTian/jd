package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class Checkpoint implements ICustomValidate {
    /**
     * 打卡点位奖励的绿意值
     */
    
    private Integer greenValue;
    /**
     * 点位名称
     */
    
    private String pointName;
    /**
     * 点位id
     */
    
    private String pointId;
    /**
     * 奖励id
     */
    private Long rewardId;

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    public Integer getGreenValue() {
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    @Override
    public String validate() {
        if(greenValue==null||greenValue<=0){
            return "点位配置的奖励绿意值错误";
        }
        if(StrUtil.isEmpty(pointName)){
            return "点位名称不能为空";
        }
        if(StrUtil.isEmpty(pointId)){
            return "点位ID不能为空";
        }
        return null;
    }
}
