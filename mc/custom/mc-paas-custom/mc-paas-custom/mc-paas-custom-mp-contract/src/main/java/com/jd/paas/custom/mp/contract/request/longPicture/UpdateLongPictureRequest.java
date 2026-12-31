package com.jd.paas.custom.mp.contract.request.longPicture;

import com.fasterxml.jackson.annotation.JsonFormat;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Data
public class UpdateLongPictureRequest {
    /**
     * 主键
     */
    private long id;

    /**
     * 商场ID
     */
    private long mallId;

    /**
     * 商户名称
     */
    private String shopName;

    /**
     * 商户ID
     */
    private long shopId;

    /**
     * 商户logo
     */
    private String shopLogo;

    /**
     * 商户楼层铺位号
     */
    private String shopDoorNo;

    /**
     * 展示标题
     */
    private String title;

    /**
     * 外部链接
     */
    private String outerLinkUrl;

    /**
     * 是否删除
     */
    private boolean hasDel;

    /**
     * 展示时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeStart;

    /**
     * 展示时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showTimeEnd;

    /**
     * 展示图片
     */
    private String photo;
}
