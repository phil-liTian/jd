package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 滚动屏-焦点图
 * 对应C#: FocusPhotos
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FocusPhotos")
public class FocusPhotos extends BasePageItem {

    public FocusPhotos() {
        setPageAsse(PageAsse.FocusPhotos.getCode());
        setVideoType(0);
    }

    /**
     * 滚屏集样式
     */
    @Field("FocusPhotoStyle")
    @JsonProperty("FocusPhotoStyle")
    private Integer focusPhotoStyle;

    /**
     * 最终是否全屏
     */
    @Field("IsFull")
    @JsonProperty("IsFull")
    private Boolean isFull;

    /**
     * 是否开启弧形
     */
    @Field("IsBow")
    @JsonProperty("IsBow")
    private Boolean isBow;

    /**
     * 活动集合
     */
    @Field("PhotoInfoList")
    @JsonProperty("PhotoInfoList")
    private List<PhotoInfo> photoInfoList;

    /**
     * 显示宽度
     */
    @Field("DisplayWidth")
    @JsonProperty("DisplayWidth")
    private Double displayWidth;

    /**
     * 显示高度
     */
    @Field("DisplayHeight")
    @JsonProperty("DisplayHeight")
    private Double displayHeight;

    /**
     * 商场名字
     */
    @Field("MallName")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 商户ID
     */
    @Field("ShopID")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 商户名字
     */
    @Field("ShopName")
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 是否万象城回迁数据
     */
    @Field("IsWxcImport")
    @JsonProperty("IsWxcImport")
    private Boolean isWxcImport;

    /**
     * 视频类型
     */
    @Field("VideoType")
    @JsonProperty("VideoType")
    private Integer videoType;

    /**
     * 视频
     */
    @Field("FocusVideo")
    @JsonProperty("FocusVideo")
    private String focusVideo;

    /**
     * 视频封面图
     */
    @Field("VideoCover")
    @JsonProperty("VideoCover")
    private String videoCover;

    /**
     * CSS属性集
     */
    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;
}
