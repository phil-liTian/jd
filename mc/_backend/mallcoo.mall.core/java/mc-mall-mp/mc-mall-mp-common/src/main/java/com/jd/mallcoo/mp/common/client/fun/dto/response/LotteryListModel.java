package com.jd.mallcoo.mp.common.client.fun.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 抽奖列表模型
 * 对应 C#: PluginModel
 * 字段名必须与 C# 一致（PascalCase），否则 RPC 反序列化失败
 */
@Data
@Accessors(chain = true)
public class LotteryListModel {

    /** 抽奖列表 */
    @JsonProperty("ListModel")
    private List<LotteryInfoModel> list;

    /** 总数 */
    @JsonProperty("count")
    private Long total;
}