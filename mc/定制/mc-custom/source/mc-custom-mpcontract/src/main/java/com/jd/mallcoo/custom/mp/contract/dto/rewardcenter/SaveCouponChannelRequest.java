package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.util.List;

public class SaveCouponChannelRequest extends IdRequest {
    private String channelName;
    private Long channelId;
    private List<Long> mallIds;

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public List<Long> getMallIds() {
        return mallIds;
    }

    public void setMallIds(List<Long> mallIds) {
        this.mallIds = mallIds;
    }

    @Override
    public String validate() {
       if(StrUtil.isEmpty(channelName)){
           return "渠道名称不能为空";
       }
       if(channelId==null||channelId==0){
           return "渠道id错误";
       }
       if(mallIds==null||mallIds.isEmpty()){
           return "请选择适用商场";
       }
        return super.validate();
    }
}
