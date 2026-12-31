package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQConsumeBonusBase;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

public class YDGConsumeBonus extends MQConsumeBonusBase {
    private String customActions;

    public String getCustomActions() {
        return customActions;
    }

    public void setCustomActions(String customActions) {
        this.customActions = customActions;
    }


    public List<Integer> getActionType() {
        if (StrUtil.isEmpty(customActions)) {
            return new ArrayList<>();
        }
        return Arrays.stream(customActions.split("\\|")).map(Integer::valueOf).collect(Collectors.toList());
    }
}
