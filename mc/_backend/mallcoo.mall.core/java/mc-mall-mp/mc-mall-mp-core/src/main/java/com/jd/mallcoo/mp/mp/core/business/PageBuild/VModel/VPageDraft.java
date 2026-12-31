package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.IndexPageDraftRepo;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;

@Slf4j
@Component
@Scope("prototype")
public class VPageDraft extends VPage {

    private static Map<PageAsse, Object> itemRepoDictStatic;

    @Autowired
    private IndexPageDraftRepo indexPageDraftRepo;

    static {
        itemRepoDictStatic = new HashMap<>();
        itemRepoDictStatic.put(PageAsse.Row, null);
        itemRepoDictStatic.put(PageAsse.Navigator, null);
        itemRepoDictStatic.put(PageAsse.FocusPhotos, null);
        itemRepoDictStatic.put(PageAsse.Menu, null);
        itemRepoDictStatic.put(PageAsse.Article, null);
        itemRepoDictStatic.put(PageAsse.Custom, null);
        itemRepoDictStatic.put(PageAsse.Activity, null);
        itemRepoDictStatic.put(PageAsse.Discount, null);
        itemRepoDictStatic.put(PageAsse.Integral, null);
        itemRepoDictStatic.put(PageAsse.LongGraph, null);
        itemRepoDictStatic.put(PageAsse.Member, null);
        itemRepoDictStatic.put(PageAsse.DyLongGraph, null);
        itemRepoDictStatic.put(PageAsse.GoodsFlow, null);
    }

    public VPageDraft() {
    }

    public VPageDraft(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, String userName, LocalDateTime updateTime) {
        super(page, pageItemList, mallID, userID, userName, updateTime);
    }

    public VPageDraft(IndexPage page, List<IPageItem> pageItemList, long mallID, long userID, String userName) {
        super(page, pageItemList, mallID, userID, userName);
    }

    public void initRes(String resListData, String rowResListData, String bottomResListData, String userInfoResListData) {
        // TODO: 使用JSON解析
        // setSysResList(JsonUtil.parseList(resListData, SysfunctionRes.class));
        // setRowResList(JsonUtil.parseList(rowResListData, SysfunctionRes.class));
        // setBottomResList(JsonUtil.parseList(bottomResListData, SysfunctionRes.class));
        // setUserInfoResList(JsonUtil.parseList(userInfoResListData, SysfunctionRes.class));
    }

    @Override
    public boolean getIsPubModel() {
        return false;
    }

    @Override
    protected void initRepo() {
        this.itemRepoDict = itemRepoDictStatic;
    }

    public void setActive(long mallID, long ID, Integer platForm, Integer pageType, String pageSettingName, String appId) {
        indexPageDraftRepo.updateActive(mallID, ID, platForm, pageType, appId);

        page.setPublishState(1);
        page.setIsActive(true);
        if (pageSettingName != null && !pageSettingName.isEmpty()) {
            page.setPageSettingName(pageSettingName);
        }
        saveContainer();
    }

    public void setActive(long mallID, long ID, Integer platForm, Integer pageType, String pageSettingName) {
        setActive(mallID, ID, platForm, pageType, pageSettingName, "");
    }
}
