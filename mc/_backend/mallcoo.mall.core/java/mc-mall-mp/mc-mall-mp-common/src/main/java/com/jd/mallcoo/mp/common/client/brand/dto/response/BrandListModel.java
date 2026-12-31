package com.jd.mallcoo.mp.common.client.brand.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 品牌列表模型
 * 对应 C#: BrandListResult
 */
@Data
@Accessors(chain = true)
public class BrandListModel {
    
    /** 品牌列表 */
    private List<BrandItemModel> list;
    
    /** 总数 */
    private Long total;
    
    /**
     * 品牌项模型
     */
    @Data
    @Accessors(chain = true)
    public static class BrandItemModel {
        
        /** 品牌ID */
        private Long brandID;
        
        /** 品牌名称 */
        private String brandName;
        
        /** 品牌Logo */
        private String brandLogo;
        
        /** 状态 */
        private Integer status;
    }
}