package com.jd.mallcoo.custom.mp.contract.dto.trdchannel;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.util.List;
import java.util.Map;

public class EditMallMethodsConfigRequest extends IdRequest {
    /// <summary>
    /// 渠道服务类完整名称
    /// </summary>
    public String ChannelTypeFullName;

    /// <summary>
    /// 服务渠道公共参数
    /// </summary>
    public Map<String, String> ChannelParameter;

    /// <summary>
    /// 使用该渠道的方法
    /// </summary>
    public List<String> Methods;
    /// <summary>
    /// 是否删除
    /// </summary>
    public Boolean IsDel;
    /// <summary>
    /// 渠道名称
    /// </summary>
    public String ChannelName ;
}
