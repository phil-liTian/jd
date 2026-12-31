package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageContext;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.PagePublishService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.PageDraftService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class PagePublishHelper {

    @Autowired
    private PagePrepareHelper pagePrepareHelper;

    @Autowired
    private PageSaveHelper pageSaveHelper;

    @Autowired
    private PublishBuilderV2 publishBuilder;

    @Autowired
    private PagePublishService pagePublishService;

    @Autowired
    private PageDraftService pageDraftService;

    public VPageV2 saveAndPublish(String pageData, String strPageItemList, String resListData,
                                  String rowResListData, String bottomResListData, String userInfoResListData,
                                  List<String> htmlList, String remark, boolean bLog, boolean isAddMall,
                                  Long mallID, Long userID, String userName, String appId,
                                  PageJsonSettings settings) {
        boolean isPublish = true;
        VPageDraftV2 vPageDraft = pageSaveHelper.saveDraft(pageData, strPageItemList, resListData,
                rowResListData, bottomResListData, userInfoResListData, isPublish, false, isAddMall,
                mallID, userID, userName, appId, settings);

        VPageV2 vPage = pagePrepareHelper.preparePage(vPageDraft, mallID, userID, userName, appId);
        pagePublishService.savePublishedPage(vPage);

        if (bLog) {
            pagePublishService.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);

        try {
            publishBuilder.saveDraftPlusPageJsonV2(vPageDraft, settings, userID, userName, appId);
        } catch (Exception e) {
            // ignore
        }

        return vPage;
    }

    public void publish(Long mallID, Long pageDraftID, List<String> htmlList, String remark,
                         PlatForm syncPlatForm, String syncName, boolean bLog,
                         Long userID, String userName, String appId, PageJsonSettings settings) {
        VPageV2 aVPageDraft = pagePrepareHelper.preparePageDraft(mallID, pageDraftID, userID, userName);
        VPageDraftV2 vPageDraft = (VPageDraftV2) aVPageDraft;

        if (syncPlatForm != null) {
            vPageDraft.getPage().setPlatForm(syncPlatForm.getCode());
        }

        Integer platForm = vPageDraft.getPage().getPlatForm();
        Integer platType = vPageDraft.getPage().getPageType();
        vPageDraft.setActive(mallID, pageDraftID, platForm, platType, syncName, appId);

        VPageV2 vPage = pagePrepareHelper.preparePage(vPageDraft, mallID, userID, userName, appId);
        pagePublishService.savePublishedPage(vPage);

        if (bLog) {
            pagePublishService.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);
    }

    public void publish(Long mallID, VPageDraftV2 vPageDraft, List<String> htmlList, String remark,
                        PlatForm syncPlatForm, String syncName, boolean bLog,
                        Long userID, String userName, String appId, PageJsonSettings settings) {
        if (syncPlatForm != null) {
            vPageDraft.getPage().setPlatForm(syncPlatForm.getCode());
        }

        Integer platForm = vPageDraft.getPage().getPlatForm();
        Integer platType = vPageDraft.getPage().getPageType();
        vPageDraft.setActive(mallID, vPageDraft.getPage().getId(), platForm, platType, syncName, appId);

        VPageV2 vPage = pagePrepareHelper.preparePage(vPageDraft, mallID, userID, userName, appId);

        pagePublishService.savePublishedPage(vPage);

        if (bLog) {
            pagePublishService.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);
    }

    public void publishV2(Long mallID, Long pageDraftID, List<String> htmlList, String remark,
                           PageType syncPageType, PlatForm syncPlatForm, String syncName,
                           boolean bLog, String pageGuid, boolean isPublish,
                           Long userID, String userName, String appId, PageJsonSettings settings) {
        VPageV2 aVPageDraft = pagePrepareHelper.preparePageDraftV2(mallID, pageDraftID, pageGuid, isPublish, userID, userName);
        VPageDraftV2 vPageDraft = VPageDraftV2.convert(aVPageDraft);

        Integer platForm = syncPlatForm.getCode();
        Integer platType = syncPageType.getCode();
        pagePublishService.setActiveV2(vPageDraft, mallID, pageDraftID, platForm, platType, syncName, appId);

        VPageV2 vPage = pagePrepareHelper.preparePage(vPageDraft, mallID, userID, userName, appId);
        pagePublishService.savePublishedPage(vPage);

        if (bLog) {
            pagePublishService.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);

        // TODO: 删除缓存
    }

    public VPageV2 saveAndPublishV2(String pageData, String strPageItemList, String resListData,
                                    String rowResListData, String bottomResListData, String userInfoResListData,
                                    List<String> htmlList, String remark, boolean bLog,
                                    Long mallID, Long userID, String userName, String appId,
                                    PageJsonSettings settings) {
        boolean isPublish = true;
        VPageDraftV2 vPageDraft = pageSaveHelper.saveDraftV2(pageData, strPageItemList, resListData,
                rowResListData, bottomResListData, userInfoResListData, htmlList, isPublish, false,
                0L, 0L, mallID, userID, userName, appId, settings);

        VPageV2 vPage = pagePrepareHelper.preparePage(vPageDraft, mallID, userID, userName, appId);
        pagePublishService.savePublishedPage(vPage);

        if (bLog) {
            pagePublishService.addPageLog(vPage.getPage(), remark);
        }

        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);

        return vPage;
    }
}