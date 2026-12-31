package com.jd.mallcoo.track.vmModel;

import com.jd.mallcoo.track.message.mq.enums.TrackMarkType;
import lombok.Data;

/**
 * 页面视图信息模型类，存储页面埋点的标识和来源信息。
 */
@Data
public class PageViewInfo {

    /**
     * 标识类型
     */
    private TrackMarkType Type;

    /**
     * 标识内容
     */
    private String Mark;

    /**
     * 上一页标识
     */
    private String PreMark;

    /**
     * 应用容器来源
     */
    private Long ContainerSource;

    /**
     * 应用数据来源
     */
    private Long Source;

    /**
     * 上一页应用数据来源
     */
    private Long PreSource;
}
