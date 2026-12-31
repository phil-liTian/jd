package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import cn.hutool.core.util.StrUtil;

public class SettledDetailRequest extends  ShopExcitationBase {

    private Long taskId;
    private String taskImplement;

    public String getTaskImplement() {
        return taskImplement;
    }

    public void setTaskImplement(String taskImplement) {
        this.taskImplement = taskImplement;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    @Override
    public String validate() {
        if(StrUtil.isEmpty(taskImplement)){
            return  "账期不能为空";
        }
        return super.validate();
    }
}
