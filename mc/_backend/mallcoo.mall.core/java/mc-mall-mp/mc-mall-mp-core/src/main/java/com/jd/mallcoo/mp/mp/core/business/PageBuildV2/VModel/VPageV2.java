package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * VPageV2 - 纯数据类，继承VPageContext
 * 注意：原VPageV2中的所有业务逻辑已迁移到 PageDraftService 或 PagePublishService
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class VPageV2 extends VPageContext {

    public VPageV2() {
        super();
    }

    public VPageV2(IndexPage page, List<IPageItem> pageItemList, Long mallID, Long userID, String userName, LocalDateTime updateTime) {
        super(page, pageItemList, mallID, userID, userName, updateTime);
    }

    public VPageV2(IndexPage page, List<IPageItem> pageItemList, Long mallID, Long userID, String userName) {
        super(page, pageItemList, mallID, userID, userName);
    }

    // ==================== 以下为兼容方法，实际不再使用 ====================

    /**
     * @deprecated 请使用 PageDraftService.getDraftPage() 方法代替
     */
    @Deprecated
    public VPageV2 getVPage(long mallID, long pageID) {
        throw new UnsupportedOperationException("请使用 PageDraftService.getDraftPage() 方法代替");
    }

    /**
     * @deprecated 请使用 PagePublishService.getPublishedPage() 方法代替
     */
    @Deprecated
    public VPageV2 getVPage(long mallID, Integer platForm, Integer pageType) {
        throw new UnsupportedOperationException("请使用 PagePublishService.getPublishedPage() 方法代替");
    }

    /**
     * @deprecated 请使用 PagePublishService.savePublishedPage() 方法代替
     */
    @Deprecated
    public void save(boolean isCopyDraft) {
        throw new UnsupportedOperationException("请使用 PagePublishService.savePublishedPage() 方法代替");
    }

    /**
     * @deprecated 请使用 PagePublishService.addPageLog() 方法代替
     */
    @Deprecated
    public void addPageLog(IndexPage page, String remark) {
        throw new UnsupportedOperationException("请使用 PagePublishService.addPageLog() 方法代替");
    }
}