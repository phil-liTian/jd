package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 异步分账扩展信息
 */
@Data
public class AsyncSharingDataExtend {

    /**
     * 分账信息
     */
    @JsonProperty("SharingData")
    private List<SharingData> sharingData;
}
