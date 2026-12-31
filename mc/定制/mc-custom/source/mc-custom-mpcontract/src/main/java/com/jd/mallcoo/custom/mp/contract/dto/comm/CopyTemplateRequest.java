package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.util.List;

public class CopyTemplateRequest extends IdRequest {
    private List<Long> targetMallId;

    public List<Long> getTargetMallId() {
        return targetMallId;
    }

    public void setTargetMallId(List<Long> targetMallId) {
        this.targetMallId = targetMallId;
    }

    @Override
    public String validate() {
        if(targetMallId==null||targetMallId.size()==0){
            return "目标商场id不能为空";
        }
        return super.validate();
    }
}
