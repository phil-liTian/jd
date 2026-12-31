package com.jd.mallcoo.mp.mp.core.business.PageBuildV2;

import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.PageDraftService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel.VPageDraftV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Component
public class PageSaveHelper {

    @Autowired
    private PagePrepareHelper pagePrepareHelper;

    @Autowired
    private PublishBuilderV2 publishBuilder;

    @Autowired
    private PageDraftService pageDraftService;

    private static final List<PageAsse> PAGE_ASSE_LIST = new ArrayList<>(Arrays.asList(
            PageAsse.Member, PageAsse.LongGraph, PageAsse.DyLongGraph,
            PageAsse.Integral, PageAsse.Discount, PageAsse.Activity, PageAsse.GoodsFlow
    ));

    public VPageDraftV2 saveDraft(String pageData, String strPageItemList, String resListData,
                                  String rowResListData, String bottomResListData, String userInfoResListData,
                                  boolean isPublish, boolean isNew, boolean isAddMall,
                                  Long mallID, Long userID, String userName, String appId,
                                  PageJsonSettings settings) {
        VPageDraftV2 vPageDraft = pagePrepareHelper.preparePageDraft(pageData, strPageItemList, resListData,
                rowResListData, bottomResListData, userInfoResListData, isPublish, isNew, isAddMall,
                mallID, userID, userName, appId);

        pageDraftService.saveDraft(vPageDraft, false);

        if (isPublish) {
            vPageDraft.setActive(vPageDraft.getPage().getMallID(), vPageDraft.getPage().getId(),
                    vPageDraft.getPage().getPlatForm(), vPageDraft.getPage().getPageType(),
                    null, appId);
        }

        return vPageDraft;
    }

    public Map<Integer, Long> copyAndSaveDraft(Long mallID, Long pageDraftID, String settingName,
                                                List<PlatForm> platForms, Long userID, String userName, String appId,
                                                PageJsonSettings settings) {
        VPageV2 aVPageDraft = pagePrepareHelper.preparePageDraft(mallID, pageDraftID, userID, userName);
        VPageDraftV2 vPageDraft = VPageDraftV2.convert(aVPageDraft);
        Map<Integer, Long> copyIdDict = new HashMap<>();

        for (PlatForm platForm : platForms) {
            copy(vPageDraft, settingName, platForm, appId);

            pageDraftService.saveDraft(vPageDraft, true);

            copyIdDict.put(platForm.getCode(), vPageDraft.getPage().getId());
        }
        return copyIdDict;
    }

    public VPageDraftV2 copyAndSaveDraftExt(Long mallID, Long pageDraftID, String settingName,
                                            PlatForm platForm, Long userID, String userName, String appId,
                                            PageJsonSettings settings) {
        VPageV2 aVPageDraft = pagePrepareHelper.preparePageDraft(mallID, pageDraftID, userID, userName);
        VPageDraftV2 vPageDraft = VPageDraftV2.convert(aVPageDraft);

        if (vPageDraft != null && vPageDraft.getPage().getPlatForm() == PlatForm.WeiXinMini.getCode()
                && vPageDraft.getPage().getPageType() != null
                && vPageDraft.getPage().getPageType() == 1) {
            List<IPageItem> delExItemList = new ArrayList<>();
            if (vPageDraft.getExItemList() != null) {
                for (IPageItem item : vPageDraft.getExItemList()) {
                    if (PAGE_ASSE_LIST.stream().anyMatch(pa -> pa.getCode() == item.getPageAsse())) {
                        delExItemList.add(item);
                    }
                }
                if (!delExItemList.isEmpty()) {
                    vPageDraft.getExItemList().removeAll(delExItemList);
                }
            }
        }

        copy(vPageDraft, settingName, platForm, appId);

        pageDraftService.saveDraft(vPageDraft, true);

        return vPageDraft;
    }

    private void copy(VPageDraftV2 vPage, String settingName, PlatForm platForm, String appId) {
        IndexPage page = vPage.getPage();
        page.setId(0L);
        page.setPlatForm(platForm.getCode());
        page.setPageItemList(new ArrayList<>());
        page.setPageSettingName(settingName);
        page.setPublishState(0);
        page.setIsActive(false);
        page.setAppId(appId);

        if (page.getBottomMenu() != null) {
            page.getBottomMenu().setId(0L);
            page.getBottomMenu().setPageAsseID(0L);
        }

        List<IPageItem> exItemList = vPage.getExItemList();
        if (exItemList == null) {
            return;
        }

        for (IPageItem exItem : exItemList) {
            if (exItem.getPageAsse() == PageAsse.Custom.getCode()) {
                continue;
            }

            exItem.setPageAsseID(0L);

            if (exItem instanceof BasePageItem) {
                BasePageItem item = (BasePageItem) exItem;
                item.setId(0L);
                item.setPlatForm(platForm.getCode());
            }
        }
    }

    public VPageDraftV2 saveDraftV2(String pageData, String strPageItemList, String resListData,
                                    String rowResListData, String bottomResListData, String userInfoResListData,
                                    List<String> htmlList, boolean isPublish, boolean isNew,
                                    long pageId, long buoySysid,
                                    Long mallID, Long userID, String userName, String appId,
                                    PageJsonSettings settings) {
        VPageDraftV2 vPageDraft = pagePrepareHelper.preparePageDraft(pageData, strPageItemList, resListData,
                rowResListData, bottomResListData, userInfoResListData, isPublish, isNew, false,
                pageId, buoySysid, mallID, userID, userName, appId);

        pageDraftService.saveDraft(vPageDraft, false);

        try {
            publishBuilder.saveDraftPlusPageJsonV2(vPageDraft, settings, userID, userName, appId);

            // TODO: 删除草稿的PageJson缓存
        } catch (Exception e) {
            // ignore
        }

        if (isPublish) {
            vPageDraft.setActive(vPageDraft.getPage().getMallID(), vPageDraft.getPage().getId(),
                    vPageDraft.getPage().getPlatForm(), vPageDraft.getPage().getPageType(),
                    null, appId);
        }

        return vPageDraft;
    }

    public Map<Integer, Long> newVersionCopyAndSaveDraft(Long mallID, Long pageDraftID, String settingName,
                                                          List<PlatForm> platForms, List<String> guidList,
                                                          Long userID, String userName, String appId,
                                                          PageJsonSettings settings) {
        VPageV2 aVPageDraft = pagePrepareHelper.copyPreparePageDraftV2(mallID, pageDraftID, null, guidList, userID, userName);

        VPageDraftV2 convert = VPageDraftV2.convert(aVPageDraft);
        Map<Integer, Long> copyIdDict = new HashMap<>();

        for (PlatForm platForm : platForms) {
            copy(convert, settingName, platForm, appId);

            pageDraftService.saveDraft(convert, true);

            publishBuilder.saveDraftPlusPageJsonV2(convert, settings, userID, userName, appId);

            copyIdDict.put(platForm.getCode(), convert.getPage().getId());
        }
        return copyIdDict;
    }
}