package com.jd.mallcoo.custom.contract.dto.sklongstreet;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;

public class SKMQReturnBonusHistory extends MQReturnBonusHistoryBase {
    private String tagMallid;

    public Long tMallid(){
        return Long.parseLong(tagMallid);
    }


    public String getTagMallid() {
        return tagMallid;
    }

    public void setTagMallid(String tagMallid) {
        this.tagMallid = tagMallid;
    }

    @Override
    public String validate() {
        if(StrUtil.isEmpty(tagMallid)){
            return "目标商场错误";
        }
        try {
            if(tMallid()<=0){
                return "目标mallid错误";
            }
        }catch (Exception ex){
            return "目标mallid错误";
        }
        return super.validate();
    }
}
