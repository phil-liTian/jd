package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * 发布Builder
 * TODO: 需要完整实现业务逻辑
 */
@Component
public class PublishBuilderV2 {

    /**
     * 发布
     * TODO: 实现发布逻辑
     */
    public void publish(Object vPage, List<String> htmlList, PageJsonSettings settings, 
            Long userID, String userName, String appId) {
        // TODO: 实现发布逻辑
    }

    /**
     * 保存草稿增强版PageJson V2
     * TODO: 实现保存逻辑
     */
    public void saveDraftPlusPageJsonV2(Object vPage, PageJsonSettings settings, 
            Long userID, String userName, String appId) {
        // TODO: 实现保存逻辑
    }

    /**
     * 保存页面JSON V2
     * TODO: 实现保存页面JSON逻辑
     */
    public void savePageJsonV2(Object vPageDraft, PageJsonSettings settings, 
            Long userID, String userName, String appId) {
        // TODO: 实现保存页面JSON逻辑
    }

    /**
     * 保存页面JSON
     * TODO: 实现保存页面JSON逻辑
     */
    public void savePageJson(Object vPage, PageJsonSettings settings, 
            Long userID, String userName, String appId) {
        // TODO: 实现保存页面JSON逻辑
    }
}
