package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 南京光环来宾楼 - 保存壁画空间图文条目请求
 *
 * @author liuxiaoqing45
 */
public class SaveMuralSpaceImageItemsRequest extends BaseMallIDRequest {

    /**
     * 图文条目完整列表（顺序由数组下标决定）
     */
    private List<ImageItem> imageItems;

    public List<ImageItem> getImageItems() { return imageItems; }
    public void setImageItems(List<ImageItem> imageItems) { this.imageItems = imageItems; }

    /**
     * 图文条目
     */
    public static class ImageItem {

        /**
         * 图片地址（必填）
         */
        private String imageUrl;

        /**
         * 标题
         */
        private String title;

        /**
         * 副标题
         */
        private String subtitle;

        public String getImageUrl() { return imageUrl; }
        public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

        public String getTitle() { return title; }
        public void setTitle(String title) { this.title = title; }

        public String getSubtitle() { return subtitle; }
        public void setSubtitle(String subtitle) { this.subtitle = subtitle; }
    }
}