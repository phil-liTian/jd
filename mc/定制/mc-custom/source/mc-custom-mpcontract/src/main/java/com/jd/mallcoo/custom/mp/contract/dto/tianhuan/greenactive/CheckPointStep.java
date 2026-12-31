package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;



import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

import java.time.LocalDateTime;
import java.util.List;

public class CheckPointStep implements ICustomValidate {

    private Long stepId;
    /**
     * 阶段开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 阶段结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;
    /**
     * 打卡点位
     */
    
    private List<Point> points;
    /**
     * 奖励id
     */
    
    private Long rewardId;

    public Long getStepId() {
        return stepId;
    }

    public void setStepId(Long stepId) {
        this.stepId = stepId;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }

    public List<Point> getPoints() {
        return points;
    }

    public void setPoints(List<Point> points) {
        this.points = points;
    }

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    @Override
    public String validate() {
        if((begin==null||end==null)||begin.isAfter(end)){
            return "打卡阶段时间设置错误";
        }
        if(rewardId==null||rewardId<=0){
            return "打卡阶段奖励不能为空";
        }
        for (Point point : points) {
          String msg=  point.validate();
          if(!StrUtil.isBlank(msg)){
              return msg;
          }
        }
        return null;
    }
}
