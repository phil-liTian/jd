package com.jd.mallcoo.custom.mp.contract.dto.trdchannel;

import java.util.Map;

public class ChannelDescriptionResponse {
    /// <summary>
    /// 渠道名称
    /// </summary>
    public String Name;
    /// <summary>
    /// 能够提供的方法
    /// </summary>
    public Map<String, String> Methods ;
    /// <summary>
    /// 渠道具体对应的类型
    /// </summary>
    public String ChannelType ;
    /// <summary>
    /// 渠道公共参数
    /// </summary>
    public Map<String, String> ChannelParameter ;

    public String ChannelTypeFullName;
    /// <summary>
    /// 渠道描述
    /// </summary>
    public String Description ;
}
