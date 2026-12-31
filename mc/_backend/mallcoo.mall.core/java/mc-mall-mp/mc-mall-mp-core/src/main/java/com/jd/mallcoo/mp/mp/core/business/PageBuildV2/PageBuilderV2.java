package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.Map;

@Component
public class PageBuilderV2 {

    @Autowired
    private PageSaveHelper pageSaveHelper;

    @Autowired
    private PagePublishHelper pagePublishHelper;

    @Autowired
    private PagePrepareHelper pagePrepareHelper;

    private Long mallID;
    private Long userID;
    private String userName;
    private PageJsonSettings settings;
    private String appId;

    public PageBuilderV2() {
    }

    public PageBuilderV2(Long mallID, Long userID, String userName, PageJsonSettings settings, String appId) {
        this.mallID = mallID;
        this.userID = userID;
        this.userName = userName;
        this.settings = settings;
        this.appId = appId;
    }

    public PageBuilderV2(Long mallID, Long userID, String userName, PageJsonSettings settings) {
        this(mallID, userID, userName, settings, "");
    }

    public VPageDraftV2 saveDraft(String pageData, String strPageItemList, String resListData,
                                  String rowResListData, String bottomResListData, String userInfoResListData,
                                  boolean isPublish, boolean isNew, boolean isAddMall) {
        return pageSaveHelper.saveDraft(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, isPublish, isNew, isAddMall,
                mallID, userID, userName, appId, settings);
    }

    public VPageDraftV2 saveDraft(String pageData, String strPageItemList, String resListData,
                                  String rowResListData, String bottomResListData, String userInfoResListData) {
        return saveDraft(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, false, false, false);
    }

    public Map<Integer, Long> copyAndSaveDraft(Long mallID, Long pageDraftID, String settingName, List<PlatForm> platForms) {
        return pageSaveHelper.copyAndSaveDraft(mallID, pageDraftID, settingName, platForms, userID, userName, appId, settings);
    }

    public VPageDraftV2 copyAndSaveDraftExt(Long mallID, Long pageDraftID, String settingName, PlatForm platForm) {
        return pageSaveHelper.copyAndSaveDraftExt(mallID, pageDraftID, settingName, platForm, userID, userName, appId, settings);
    }

    public VPageV2 saveAndPublish(String pageData, String strPageItemList, String resListData,
                                  String rowResListData, String bottomResListData, String userInfoResListData,
                                  List<String> htmlList, String remark, boolean bLog, boolean isAddMall) {
        return pagePublishHelper.saveAndPublish(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, htmlList, remark, bLog, isAddMall,
                mallID, userID, userName, appId, settings);
    }

    public void publish(Long mallID, Long pageDraftID, List<String> htmlList, String remark,
                         PlatForm syncPlatForm, String syncName, boolean bLog) {
        pagePublishHelper.publish(mallID, pageDraftID, htmlList, remark, syncPlatForm, syncName, bLog,
                userID, userName, appId, settings);
    }

    public void publish(Long mallID, VPageDraftV2 vPageDraft, List<String> htmlList, String remark,
                        PlatForm syncPlatForm, String syncName, boolean bLog) {
        pagePublishHelper.publish(mallID, vPageDraft, htmlList, remark, syncPlatForm, syncName, bLog,
                userID, userName, appId, settings);
    }

    public VPageV2 preparePageDraft(Long mallID, Long pageID) {
        return pagePrepareHelper.preparePageDraft(mallID, pageID, userID, userName);
    }

    public VPageV2 preparePage(Long mallID, PlatForm platForm, PageType pageType) {
        return pagePrepareHelper.preparePage(mallID, platForm, pageType, userID, userName);
    }

    public VPageV2 preparePageDraftV2(Long mallID, Long pageID, String pageGuid, boolean isPublish) {
        return pagePrepareHelper.preparePageDraftV2(mallID, pageID, pageGuid, isPublish, userID, userName);
    }

    public VPageV2 copyPreparePageDraftV2(Long mallID, Long pageID, String pageGuid, List<String> guidList) {
        return pagePrepareHelper.copyPreparePageDraftV2(mallID, pageID, pageGuid, guidList, userID, userName);
    }

    public Map<Integer, Long> newVersionCopyAndSaveDraft(Long mallID, Long pageDraftID, String settingName,
                                                          List<PlatForm> platForms, List<String> guidList) {
        return pageSaveHelper.newVersionCopyAndSaveDraft(mallID, pageDraftID, settingName, platForms, guidList,
                userID, userName, appId, settings);
    }

    public VPageDraftV2 saveDraftV2(String pageData, String strPageItemList, String resListData,
                                    String rowResListData, String bottomResListData, String userInfoResListData,
                                    List<String> htmlList, boolean isPublish, boolean isNew,
                                    long pageId, long buoySysid) {
        return pageSaveHelper.saveDraftV2(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, htmlList, isPublish, isNew, pageId, buoySysid,
                mallID, userID, userName, appId, settings);
    }

    public void publishV2(Long mallID, Long pageDraftID, List<String> htmlList, String remark,
                           PageType syncPageType, PlatForm syncPlatForm, String syncName,
                           boolean bLog, String pageGuid, boolean isPublish) {
        pagePublishHelper.publishV2(mallID, pageDraftID, htmlList, remark, syncPageType, syncPlatForm,
                syncName, bLog, pageGuid, isPublish, userID, userName, appId, settings);
    }

    public VPageV2 saveAndPublishV2(String pageData, String strPageItemList, String resListData,
                                    String rowResListData, String bottomResListData, String userInfoResListData,
                                    List<String> htmlList, String remark, boolean bLog) {
        return pagePublishHelper.saveAndPublishV2(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, htmlList, remark, bLog,
                mallID, userID, userName, appId, settings);
    }

    public PagePrepareHelper.Tuple2<Integer, Boolean> declareShopWaterfallFlowCount(String strPageItemList) {
        return pagePrepareHelper.declareShopWaterfallFlowCount(strPageItemList);
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public PageJsonSettings getSettings() {
        return settings;
    }

    public void setSettings(PageJsonSettings settings) {
        this.settings = settings;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public PageSaveHelper getPageSaveHelper() {
        return pageSaveHelper;
    }

    public void setPageSaveHelper(PageSaveHelper pageSaveHelper) {
        this.pageSaveHelper = pageSaveHelper;
    }

    public PagePublishHelper getPagePublishHelper() {
        return pagePublishHelper;
    }

    public void setPagePublishHelper(PagePublishHelper pagePublishHelper) {
        this.pagePublishHelper = pagePublishHelper;
    }

    public PagePrepareHelper getPagePrepareHelper() {
        return pagePrepareHelper;
    }

    public void setPagePrepareHelper(PagePrepareHelper pagePrepareHelper) {
        this.pagePrepareHelper = pagePrepareHelper;
    }
}