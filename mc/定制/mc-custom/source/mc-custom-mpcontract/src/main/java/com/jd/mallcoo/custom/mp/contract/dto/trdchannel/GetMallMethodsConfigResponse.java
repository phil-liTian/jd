package com.jd.mallcoo.custom.mp.contract.dto.trdchannel;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;
import java.util.Map;

public class GetMallMethodsConfigResponse {
    public Long ID ;
    /// <summary>
    /// 商场id
    /// </summary>
    @JsonProperty("MallID")
    public Long MallId ;

    /// <summary>
    /// 渠道服务类完整名称
    /// </summary>
    public String ChannelTypeFullName ;

    /// <summary>
    /// 服务渠道公共参数
    /// </summary>
    public Map<String, String> ChannelParameter ;

    /// <summary>
    /// 使用该渠道的方法
    /// </summary>
    public List<String> Methods ;
    /// <summary>
    /// 是否删除
    /// </summary>
    public Boolean IsDel ;
    /// <summary>
    /// 渠道名称
    /// </summary>
    public String ChannelName ;

    public Long getId() {
        return ID;
    }

    public void setId(Long id) {
        this.ID = id;
    }

    public Long getMallID() {
        return MallId;
    }

    public void setMallID(Long mallID) {
        MallId = mallID;
    }
}
