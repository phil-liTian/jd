package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;
import java.util.List;

/**
 * VPageDraftV2 - 继承VPageV2的纯数据类
 * 注意：原VPageDraftV2中的所有业务方法已迁移到 PageDraftService
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class VPageDraftV2 extends VPageV2 {

    public VPageDraftV2() {
        super();
    }

    public VPageDraftV2(IndexPage page, List<IPageItem> pageItemList, Long mallID, Long userID, String userName) {
        super(page, pageItemList, mallID, userID, userName, LocalDateTime.now());
    }

    // setPage 方法继承自 VPageContext，无需在此处覆盖

    // ==================== 以下为兼容方法，实际不再使用 ====================

    /**
     * @deprecated 请使用 PageDraftService 方法代替
     */
    @Deprecated
    public void initRes(String resListData, String rowResListData,
                        String bottomResListData, String userInfoResListData) {
        // 不再使用
    }

    /**
     * @deprecated 请使用 PageDraftService.setActiveDraft() 方法代替
     */
    @Deprecated
    public void setActive(Long mallID, Long ID, Integer platForm,
                          Integer pageType, String pageSettingName, String appId) {
        throw new UnsupportedOperationException("请使用 PageDraftService.setActiveDraft() 方法代替");
    }

    /**
     * @deprecated 请使用 PagePublishService.setActiveV2() 方法代替
     */
    @Deprecated
    public void setActiveV2(Long mallID, Long ID, Integer platForm,
                             Integer pageType, String pageSettingName, String appId) {
        throw new UnsupportedOperationException("请使用 PagePublishService.setActiveV2() 方法代替");
    }

    /**
     * 将 VPageV2 转换为 VPageDraftV2
     */
    public static VPageDraftV2 convert(VPageV2 vPage) {
        if (vPage == null) {
            return null;
        }
        VPageDraftV2 draft = new VPageDraftV2();
        draft.setPage(vPage.getPage());
        draft.setExItemList(vPage.getExItemList());
        draft.setMallId(vPage.getMallId());
        draft.setUserId(vPage.getUserId());
        draft.setUserName(vPage.getUserName());
        draft.setUpdateTime(vPage.getUpdateTime());
        draft.setIsPubModel(vPage.getIsPubModel());
        draft.setSysResList(vPage.getSysResList());
        draft.setRowResList(vPage.getRowResList());
        draft.setBottomResList(vPage.getBottomResList());
        draft.setUserInfoResList(vPage.getUserInfoResList());
        return draft;
    }
}