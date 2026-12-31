package com.jd.mallcoo.mp.common.client.fun.dto.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 根据ID列表获取抽奖信息请求
 * 对应 C#: LotteryParam
 * 字段名必须与 C# 一致（PascalCase），否则 RPC 服务端解析不到
 */
@Data
@Accessors(chain = true)
public class GetLotteryInfoByIDListRequest {

    /** 商场ID */
    @JsonProperty("mallID")
    private Long mallID;

    /** 类型ID列表 */
    @JsonProperty("TypeIDsList")
    private List<TypeID> typeIdList;

    /**
     * 类型ID
     * 对应 C#: TypeIDs
     */
    @Data
    @NoArgsConstructor
    @AllArgsConstructor
    @Accessors(chain = true)
    public static class TypeID {
        /** 业务ID列表 */
        @JsonProperty("BIIDList")
        private List<Long> biidList;
        /** 抽奖类型 */
        @JsonProperty("lotteryType")
        private Integer lotteryType;
    }
}