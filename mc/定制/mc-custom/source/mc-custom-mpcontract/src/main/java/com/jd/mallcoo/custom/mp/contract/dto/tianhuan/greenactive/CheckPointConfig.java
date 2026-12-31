package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;



import cn.hutool.core.util.StrUtil;

import java.time.LocalDateTime;
import java.util.List;

public class CheckPointConfig extends ActiveBase {
    private LocalDateTime begin, end;

    public void initActiveTime(LocalDateTime begin, LocalDateTime end) {
        this.begin = begin;
        this.end = end;
    }

    /**
     * 打卡阶段
     */

    private List<CheckPointStep> checkPointSteps;

    public List<CheckPointStep> getCheckPointSteps() {
        return checkPointSteps;
    }

    public void setCheckPointSteps(List<CheckPointStep> checkPointSteps) {
        this.checkPointSteps = checkPointSteps;
    }

    @Override
    protected String validateV2() {
        if (checkPointSteps == null || checkPointSteps.isEmpty()) {
            return "打卡阶段不能为空";
        }
        String msg = null;

        for (CheckPointStep checkPointStep : checkPointSteps) {
            msg = checkPointStep.validate();
            if (!StrUtil.isBlank(msg)) {
                return msg;
            }
            if (checkPointStep.getBegin().isBefore(begin) || checkPointStep.getEnd().isAfter(end)) {
                return "打卡阶段时间不能超出活动时间范围";
            }
            if (checkPointSteps.stream().anyMatch(x ->
                    (x.getBegin().isBefore(checkPointStep.getBegin()) && x.getEnd().isAfter(checkPointStep.getBegin())) ||
                            x.getBegin().isBefore(checkPointStep.getEnd()) && x.getEnd().isAfter(checkPointStep.getEnd()))) {
                return "打卡阶段时间不能重叠";

            }

        }
        return super.validateV2();
    }
}
