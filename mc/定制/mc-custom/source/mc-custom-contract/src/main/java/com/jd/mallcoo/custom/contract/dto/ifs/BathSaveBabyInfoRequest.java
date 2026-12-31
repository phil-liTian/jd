package com.jd.mallcoo.custom.contract.dto.ifs;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import java.util.List;

public class BathSaveBabyInfoRequest extends BaseUserIdRequest {
    private List<SaveBabyInfoRequest> babyInfos;

    public List<SaveBabyInfoRequest> getBabyInfos() {
        return babyInfos;
    }

    public void setBabyInfos(List<SaveBabyInfoRequest> babyInfos) {
        this.babyInfos = babyInfos;
    }

    @Override
    public String validate() {
        if(babyInfos==null||babyInfos.size()==0){
            return "请录入宝贝信息";
        }
        for (SaveBabyInfoRequest babyInfo : babyInfos) {
           var msg= babyInfo.validate();
           if(!StrUtil.isEmpty(msg)){
                return String.format("第%d个宝贝信息错误：%s",babyInfos.indexOf(babyInfo)+1,msg);
           }
        }
        return super.validate();
    }
}
