package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 页面操作门面 Service - 对应 .NET VPage + VPageDraft 的完整方法集
 *
 * <p>草稿操作（{@link VPageDraft}）委托给 {@link VPageDraftService}；
 * 发布操作（{@link VPage}）委托给 {@link VPageService}。
 * 不再依赖 VModel 层，VModel 层后续可删除。
 */
@Service
public class PageService {

    private final VPageDraftService draftService;
    private final VPageService publishService;

    @Autowired
    public PageService(VPageDraftService draftService, VPageService publishService) {
        this.draftService = draftService;
        this.publishService = publishService;
    }

    // =========================================================================
    // 草稿表操作（VPageDraft）
    // =========================================================================

    /**
     * 按 pageID 读取草稿
     * 对应 .NET: VPageDraft.GetVPage(mallID, pageID)
     */
    public VPageDraft getDraftPage(long mallID, long pageID) {
        return draftService.getDraftPage(mallID, pageID);
    }

    /**
     * 读取草稿（V2，Verson=2，清空 PlatForm）
     * 对应 .NET: VPageDraft.GetNewVPage(mallID, pageID, pageGuid, isPublish)
     */
    public VPageDraft getNewDraftPage(long mallID, long pageID, String pageGuid, boolean isPublish) {
        return draftService.getNewDraftPage(mallID, pageID, pageGuid, isPublish);
    }

    /**
     * 复制草稿，按 guidList 过滤 PageApplyPlatformList
     * 对应 .NET: VPageDraft.CopyNewVPage(mallID, pageID, pageGuid, guidList)
     */
    public VPageDraft copyDraftPage(long mallID, long pageID, String pageGuid, List<String> guidList) {
        return draftService.copyDraftPage(mallID, pageID, pageGuid, guidList);
    }

    /**
     * 保存草稿（写主表 + 各组件子表）
     * 对应 .NET: VPageDraft.Save(isCopyDraft)
     */
    public void saveDraft(VPageDraft vPageDraft, boolean isCopyDraft) {
        draftService.saveDraft(vPageDraft, isCopyDraft);
    }

    /**
     * 设置草稿为激活状态（V1，批量置同商场其他草稿未激活）
     * 对应 .NET: VPageDraft.SetActive
     */
    public void setDraftActive(VPageDraft vPageDraft, Long mallID, Long id,
                               Integer platForm, Integer pageType, String pageSettingName, String appId) {
        draftService.setActive(vPageDraft, mallID, id, platForm, pageType, pageSettingName, appId);
    }

    /**
     * 设置草稿为激活状态（V2，只修改当前草稿）
     * 对应 .NET: VPageDraft.SetActiveV2
     */
    public void setDraftActiveV2(VPageDraft vPageDraft, Long mallID, Long id,
                                 Integer platForm, Integer pageType, String pageSettingName, String appId) {
        draftService.setActiveV2(vPageDraft, mallID, id, platForm, pageType, pageSettingName, appId);
    }

    /**
     * 添加草稿页面操作日志
     * 对应 .NET: VPageDraft.AddPageLog
     */
    public void addDraftPageLog(IndexPage page, String remark) {
        draftService.addPageLog(page, remark);
    }

    // =========================================================================
    // 发布表操作（VPage）
    // =========================================================================

    /**
     * 按平台+页面类型读取已发布页面
     * 对应 .NET: VPage.GetVPage(mallID, platForm, pageType)
     */
    public VPage getPublishedPage(long mallID, Integer platForm, Integer pageType) {
        return publishService.getPublishedPage(mallID, platForm, pageType);
    }

    /**
     * 保存到发布表（写主表 + 各组件子表）
     * 对应 .NET: VPage.Save(isCopyDraft)
     */
    public void save(VPage vPage, boolean isCopyDraft) {
        publishService.save(vPage, isCopyDraft);
    }

    /**
     * 仅保存发布主表（ID 复用场景，不重写组件子表）
     * 对应 .NET 发布流程中 PreparePublish 之后只需同步主表的调用
     */
    public void savePublishedPage(VPage vPage) {
        publishService.saveContainer(vPage);
    }

    /**
     * 添加发布页面操作日志
     * 对应 .NET: VPage.AddPageLog
     */
    public void addPageLog(IndexPage page, String remark) {
        publishService.addPageLog(page, remark);
    }
}
