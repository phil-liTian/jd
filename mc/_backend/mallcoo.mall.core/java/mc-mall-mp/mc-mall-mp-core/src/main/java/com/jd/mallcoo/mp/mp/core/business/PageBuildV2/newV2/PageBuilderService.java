package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.UserInfoButtonType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.*;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageSideBar;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4LocModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4MallModel;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.NaviStyle4Model;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPage;
import com.jd.mallcoo.mp.pojo.entity.picks.IndexPageDraft;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.fasterxml.jackson.datatype.jsr310.JavaTimeModule;
import com.fasterxml.jackson.datatype.jsr310.deser.LocalDateTimeDeserializer;
import com.fasterxml.jackson.core.type.TypeReference;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

/**
 * 页面构建入口 Service（newV2）
 *
 * <p>对应旧版 {@code PageSaveHelper} 中的 V2 方法，不再依赖 VModel 层。
 * 编排 {@link PageService}、{@link PagePublishBuilderService}、{@link PageJsonService}
 * 完成保存草稿、复制草稿、发布等完整流程。
 *
 * <p>自包含 {@code deserializePageItemList}、{@code validData}、
 * {@code setPageAsseID}、{@code fixPage} 四个内部私有方法，
 * 不依赖外部 {@code PagePrepareHelper}。
 */
@Slf4j
@Service
public class PageBuilderService {

    private final PageService pageService;
    private final PagePublishBuilderService pagePublishBuilderService;
    private final PageJsonService pageJsonService;
    private final PublishBuilder publishBuilder;

    @Autowired
    private MallRepository mallRepository;

    // 微信小程序首页同步到其他平台时需移除的微信专属组件
    private static final List<PageAsse> PAGE_ASSE_LIST = Arrays.asList(
            PageAsse.Member,
            PageAsse.LongGraph,
            PageAsse.DyLongGraph,
            PageAsse.Integral,
            PageAsse.Discount,
            PageAsse.Activity,
            PageAsse.GoodsFlow
    );

    private static final ObjectMapper objectMapper;
    static {
        JavaTimeModule javaTimeModule = new JavaTimeModule();
        javaTimeModule.addDeserializer(LocalDateTime.class,
                new LocalDateTimeDeserializer(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        objectMapper = new ObjectMapper()
                .configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false)
                .configure(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS, false)
                .registerModule(javaTimeModule);
    }

    @Autowired
    public PageBuilderService(PageService pageService,
                              PagePublishBuilderService pagePublishBuilderService,
                              PageJsonService pageJsonService,
                              @org.springframework.beans.factory.annotation.Qualifier("newV2PublishBuilder") PublishBuilder publishBuilder) {
        this.pageService = pageService;
        this.pagePublishBuilderService = pagePublishBuilderService;
        this.pageJsonService = pageJsonService;
        this.publishBuilder = publishBuilder;
    }

    // =========================================================================
    // 公开方法
    // =========================================================================

    /**
     * 保存草稿 V2
     * 对应 C#: PageBuilder.SaveDraftV2
     * 流程：解析JSON → deserializePageItemList → validData → setPageAsseID → fixPage
     *       → new VPageDraft → saveDraft → saveDraftPlusPageJsonV2 → [setDraftActiveV2]
     */
    public VPageDraft saveDraftV2(String pageData, String strPageItemList, String resListData,
                                   String rowResListData, String bottomResListData, String userInfoResListData,
                                   boolean isPublish, boolean isNew,
                                   long pageId, long buoySysid,
                                   Long mallID, Long userID, String userName,
                                   String appId, PageJsonSettings settings) {
        // 1. 解析 JSON → 用 Jackson 识别 @JsonProperty 大驼峰字段
        IndexPageDraft pageDraft;
        try {
            pageDraft = JsonUtil.string2Obj(pageData, IndexPageDraft.class);
        } catch (Exception e) {
            throw new RuntimeException("pageData 解析失败: " + e.getMessage(), e);
        }

        if (pageDraft.getBuoy() != null && pageDraft.getBuoy().getBuoyMenuItem() != null
                && pageDraft.getBuoy().getBuoyMenuItem().getSysfunctionResID() != null
                && pageDraft.getBuoy().getBuoyMenuItem().getSysfunctionResID() < 1) {
            pageDraft.getBuoy().getBuoyMenuItem().setSysfunctionResID(buoySysid);
        }

        pageDraft.setVerson(2);
        if (pageDraft.getId() == null || pageDraft.getId() < 1) {
            pageDraft.setPageType(PageType.None.getCode());
            pageDraft.setIsActive(false);
        }
        if (pageDraft.getId() == null || pageDraft.getId() < 1) {
            pageDraft.setId(pageId);
        }
        pageDraft.setPublishState(isPublish ? 1 : 0);
        pageDraft.setDraftID(pageDraft.getId());

        // 2. 反序列化页面组件列表
        List<IPageItem> exPageItemList = deserializePageItemList(strPageItemList, buoySysid);

        // 3. 校验基础数据
        validData(pageDraft);

        // 4. 设置 PageAsseID
        setPageAsseID(exPageItemList);

        // 5. 修正页面元数据
        fixPage(pageDraft, exPageItemList, isNew);

        // 6. 组装 VPageDraft
        VPageDraft vPageDraft = new VPageDraft(pageDraft, exPageItemList, mallID, userID, userName);

        // 6.1 初始化系统功能资源（对齐 C# VPageDraft.InitRes）
        //     将导航/行/底栏/会员信息的 resList 反序列化灌入 vPageDraft，供 updateItems 时按 PageAsse 分发到各组件 handler 落库
        vPageDraft.initRes(resListData, rowResListData, bottomResListData, userInfoResListData);

        // 7. 保存草稿
        pageService.saveDraft(vPageDraft, false);

        // 8. 写 PageJson
        try {
            pageJsonService.saveDraftPlusPageJsonV2(vPageDraft, settings, userID, userName, appId);
        } catch (Exception e) {
            log.warn("saveDraftPlusPageJsonV2 failed, pageId={}", pageId, e);
        }

        // 9. 设为激活（isPublish=true 时）
        if (isPublish && vPageDraft.getPage() != null) {
            IndexPage page = vPageDraft.getPage();
            pageService.setDraftActive(vPageDraft, mallID, page.getId(),
                    page.getPlatForm(), page.getPageType(), page.getPageSettingName(), appId);
        }

        return vPageDraft;
    }

    /**
     * 保存草稿（V1 逻辑）
     * 对应 C#: Mc.Mall.MP.Business.PageBuild.PageBuilder.SaveDraft → PreparePageDraft
     *
     * <p>供老版页面管理（/Page/PageDoEdit）使用，行为对齐 .NET V1，与 {@link #saveDraftV2} 的区别：
     * <ul>
     *   <li>不设置 Verson=2</li>
     *   <li>不做 buoy_sysid 回填</li>
     *   <li>不做 ID&lt;1 时重置 PageType=None / IsActive=false / ID=pageId</li>
     *   <li>不设置 DraftID</li>
     *   <li>不写草稿 PageJson（saveDraftPlusPageJsonV2）、不清缓存</li>
     *   <li>ValidData 校验 PlatForm / PageType（V2 仅校验 mallID）</li>
     * </ul>
     *
     * <p>组件反序列化复用 V2 的 {@link #deserializePageItemList}（V2 为 V1 超集，
     * buoySysid 传 0 即不回填浮标）；{@link #fixPage} 传 isNew=false 等价 V1 FixPage
     * （始终回写组件 PlatForm/PageType）。底层保存/激活走 V2 的 {@link PageService}，
     * 规避老版 VPage 通过 new 构造导致的 pageRepo 为 null NPE。
     *
     * @param isPublish 是否激活草稿（true 时保存后调用 setDraftActive，对齐 V1 SaveDraft）
     * @return 草稿视图模型
     */
    public VPageDraft saveDraft(String pageData, String strPageItemList, String resListData,
                                String rowResListData, String bottomResListData, String userInfoResListData,
                                boolean isPublish,
                                Long mallID, Long userID, String userName, String appId) {
        // 1. 解析 JSON → 用 Jackson 识别 @JsonProperty 大驼峰字段
        IndexPageDraft pageDraft;
        try {
            pageDraft = JsonUtil.string2Obj(pageData, IndexPageDraft.class);
        } catch (Exception e) {
            throw new RuntimeException("pageData 解析失败: " + e.getMessage(), e);
        }

        // 2. PublishState（V1 仅此一项元数据，无 Verson/ID 重置/DraftID）
        pageDraft.setPublishState(isPublish ? 1 : 0);

        // 3. 反序列化页面组件列表（复用 V2，buoySysid=0 不回填）
        List<IPageItem> exPageItemList = deserializePageItemList(strPageItemList, 0L);

        // 4. 校验（V1：mallID / PlatForm / PageType 均不可为 0）
        validDataV1(pageDraft);

        // 5. 设置 PageAsseID
        setPageAsseID(exPageItemList);

        // 6. 修正页面元数据（isNew=false 等价 V1 FixPage：始终回写组件 PlatForm/PageType）
        fixPage(pageDraft, exPageItemList, false);

        // 7. 组装 VPageDraft
        VPageDraft vPageDraft = new VPageDraft(pageDraft, exPageItemList, mallID, userID, userName);

        // 8. 初始化系统功能资源（对齐 C# VPageDraft.InitRes）
        vPageDraft.initRes(resListData, rowResListData, bottomResListData, userInfoResListData);

        // 9. 保存草稿
        pageService.saveDraft(vPageDraft, false);

        // 10. 设为激活（isPublish=true 时）—— 对齐 V1 SaveDraft 的 SetActive（settingName 传 null）
        if (isPublish && vPageDraft.getPage() != null) {
            IndexPage page = vPageDraft.getPage();
            pageService.setDraftActive(vPageDraft, mallID, page.getId(),
                    page.getPlatForm(), page.getPageType(), null, appId);
        }

        return vPageDraft;
    }

    /**
     * 保存并发布（V1 逻辑）
     * 对应 C#: Mc.Mall.MP.Business.PageBuild.PageBuilder.SaveAndPublish
     *
     * <p>流程：SaveDraft(isPublish=true) → PreparePage → VPage.Save → AddPageLog → PublishBuilder.Publish
     * 一条龙使用内存中的 vPageDraft，不回读 DB（区别于 {@link #publishV2} 的 getNewDraftPage 回读）。
     *
     * <p>供老版页面管理（/Page/PageDoEdit 的 isPublish=1 分支）使用，对齐 .NET V1 SaveAndPublish：
     * <ul>
     *   <li>先调 {@link #saveDraft}(isPublish=true) 保存草稿并激活</li>
     *   <li>preparePage：草稿→发布页，复用线上组件 ID（对应 C# ReUsePageItemID）</li>
     *   <li>pageService.save：写发布主表（对应 C# VPage.Save）</li>
     *   <li>addPageLog：写发布日志，带 remark（对应 C# AddPageLog）</li>
     *   <li>publishBuilder.publish：SaveHtml + SetPageCache + SavePageJson</li>
     * </ul>
     *
     * @param htmlList 各组件 HTML 片段
     * @param remark   发布备注（C# 中已做换行替换）
     * @return 发布页视图模型
     */
    public VPage saveAndPublish(String pageData, String strPageItemList, String resListData,
                                String rowResListData, String bottomResListData, String userInfoResListData,
                                List<String> htmlList, String remark,
                                Long mallID, Long userID, String userName, String appId,
                                PageJsonSettings settings) {
        // 1. SaveDraft(isPublish=true) — 保存草稿 + 激活（setDraftActive，settingName=null）
        VPageDraft vPageDraft = saveDraft(pageData, strPageItemList, resListData, rowResListData,
                bottomResListData, userInfoResListData, true,
                mallID, userID, userName, appId);

        // 2. PreparePage — 草稿 → 发布页（复用线上组件 ID，对应 C# ReUsePageItemID）
        VPage vPage = pagePublishBuilderService.preparePage(vPageDraft, appId);

        // 3. VPage.Save — 写发布主表（组件子表 + IndexPage 发布表）
        pageService.save(vPage, false);

        // 4. AddPageLog — 发布日志（带 remark）
        pageService.addPageLog(vPage.getPage(), remark);

        // 5. PublishBuilder.Publish — SaveHtml + SetPageCache + SavePageJson
        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);

        return vPage;
    }

    /**
     * 校验页面基础数据合法性（V1 版）。
     * 对应 C#: Mc.Mall.MP.Business.PageBuild.PageBuilder.ValidData
     * 比 V2 的 {@link #validData} 多校验 PlatForm / PageType 不可为 0。
     * Integer 包装类型需判空，避免拆箱 NPE（C# 中为 int 值类型，默认 0）。
     */
    private void validDataV1(IndexPage page) {
        if (page == null) {
            throw new RuntimeException("提交数据有误！(page null)");
        }
        if (page.getMallID() == null || page.getMallID() <= 0) {
            throw new RuntimeException("提交数据有误！(mallID)");
        }
        if (page.getPlatForm() == null || page.getPlatForm() == 0) {
            throw new RuntimeException("提交数据有误！(platform)");
        }
        if (page.getPageType() == null || page.getPageType() == 0) {
            throw new RuntimeException("提交数据有误！(pageType)");
        }
    }

    /**
     * 发布 V2
     *
     * <p>对应 .NET: PageBuilder.PublishV2
     * <ol>
     *   <li>读取草稿（getNewDraftPage，isPublish=true）</li>
     *   <li>将草稿设为激活（setDraftActiveV2）</li>
     *   <li>草稿 → 发布页（preparePage，复用组件 ID）</li>
     *   <li>写发布主表（savePublishedPage）</li>
     * </ol>
     *
     * @param mallID      商场 ID
     * @param pageID      草稿 ID
     * @param pageGuid    草稿 GUID（可为 null）
     * @param platForm    平台
     * @param pageType    页面类型
     * @param settingName 配置名称
     * @param appId       小程序 AppId
     * @param userID      操作人 ID
     * @param userName    操作人名称
     */
    public void publishV2(Long mallID, Long pageID, String pageGuid,
                          Integer platForm, Integer pageType, String settingName,
                          String appId, Long userID, String userName) {
        publishV2(mallID, pageID, pageGuid, platForm, pageType, settingName, appId, userID, userName,
                null, new PageJsonSettings());
    }

    /**
     * 发布 V2（带 htmlList + settings）
     * 对应 C#: PageBuilder.PublishV2 → PublishBuilder.Publish
     */
    public void publishV2(Long mallID, Long pageID, String pageGuid,
                          Integer platForm, Integer pageType, String settingName,
                          String appId, Long userID, String userName,
                          List<String> htmlList, PageJsonSettings settings) {
        VPageDraft vPageDraft = pageService.getNewDraftPage(mallID, pageID, pageGuid, true);
        if (vPageDraft == null || vPageDraft.getPage() == null) {
            return;
        }

        // 设置发布操作人信息（getNewDraftPage 返回的 VPageDraft 中 userId/userName 为 null）
        vPageDraft.setUserId(userID);
        vPageDraft.setUserName(userName);

        IndexPage draftPage = vPageDraft.getPage();
        pageService.setDraftActiveV2(vPageDraft, mallID, pageID, platForm, pageType, settingName, appId);

        VPage vPage = pagePublishBuilderService.preparePage(vPageDraft, appId);

        // 对应 C#: await vPage.Save() = UpdateItems + UpdateBottomMenu + SaveContainer
        // 全量写发布表（组件子表 + 主表），发布激活由 saveContainer 内部按 PublishState=1 隐含处理
        pageService.save(vPage, false);

        pageService.addDraftPageLog(draftPage, "发布");
        pageService.addPageLog(vPage.getPage(), "发布");

        // 对应 C#: PublishBuilder.Publish = SaveHtml + SetPageCache + UCPage修正 + 模板判断 + SavePageJson
        publishBuilder.publish(vPage, htmlList, settings, userID, userName, appId);

        // TODO: 清除缓存（deletePageCacheKeys）
    }

    /**
     * 新版复制草稿并保存（V2 流程，带 guidList 过滤应用平台）
     *
     * <p>对应 .NET: PageSaveHelper.NewVersionCopyAndSaveDraft
     * <ol>
     *   <li>读取源草稿，按 guidList 过滤 PageApplyPlatformList</li>
     *   <li>对每个目标平台：重置 ID、设置 settingName/platForm，isCopyDraft=true 保存草稿</li>
     *   <li>每次保存后写 PageJsonDraft</li>
     * </ol>
     *
     * @param mallID      商场 ID
     * @param userID      操作人 ID
     * @param userName    操作人名称
     * @param appId       小程序 AppId（可为空）
     * @param pageID      源草稿 ID
     * @param settingName 新草稿配置名称
     * @param platForms   目标平台列表（Integer 对应 PlatForm 枚举 code）
     * @param guidList    要保留的应用平台 GUID 列表（可为 null）
     */
    public void newVersionCopyAndSaveDraft(Long mallID, Long userID, String userName, String appId,
                                           Long pageID, String settingName,
                                           List<Integer> platForms, List<String> guidList) {
        VPageDraft vPageDraft = pageService.copyDraftPage(mallID, pageID, null, guidList);
        if (vPageDraft == null) {
            return;
        }

        // 设置创建人/更新人信息（copyDraftPage 返回的 VPageDraft 中 userId/userName 为 null）
        vPageDraft.setUserId(userID);
        vPageDraft.setUserName(userName);

        PageJsonSettings settings = new PageJsonSettings();

        for (Integer platForm : platForms) {
            prepareForCopy(vPageDraft, settingName, platForm, appId);

            pageService.saveDraft(vPageDraft, true);

            try {
                pageJsonService.saveDraftPlusPageJsonV2(vPageDraft, settings, userID, userName, appId);
            } catch (Exception e) {
                log.warn("saveDraftPlusPageJsonV2 failed after copy, pageID={}", pageID, e);
            }
        }
    }

    /**
     * 复制草稿到目标平台并发布（对齐 V1 PageBuilder.copyAndSaveDraftExt + publish）
     *
     * <p>流程：
     * <ol>
     *   <li>读取源草稿（copyDraftPage，不过滤应用平台）</li>
     *   <li>源平台为微信小程序首页时，移除微信专属组件</li>
     *   <li>重置 ID、设置目标平台/配置名（prepareForCopy）</li>
     *   <li>保存草稿副本（saveDraft, isCopyDraft=true）</li>
     *   <li>发布新草稿（publishV2）</li>
     * </ol>
     *
     * @param mallID           商场 ID
     * @param sourcePageID     源草稿 ID
     * @param settingName      新草稿配置名称
     * @param targetPlatForm   目标平台（PlatForm 枚举 code）
     * @param pageType         页面类型
     * @param appId            小程序 AppId
     * @param userID           操作人 ID
     * @param userName         操作人名称
     * @param htmlList         HTML 片段列表
     * @param settings         PageJsonSettings
     */
    public void copyAndPublishV2(Long mallID, Long sourcePageID, String settingName,
                                 Integer targetPlatForm, Integer pageType, String appId,
                                 Long userID, String userName,
                                 List<String> htmlList, PageJsonSettings settings) {
        // 1. 读取源草稿
        VPageDraft vPageDraft = pageService.copyDraftPage(mallID, sourcePageID, null, null);
        if (vPageDraft == null || vPageDraft.getPage() == null) {
            return;
        }
        vPageDraft.setUserId(userID);
        vPageDraft.setUserName(userName);

        // 2. 从微信小程序首页同步时，移除微信专属组件（对齐 V1 copyAndSaveDraftExt）
        IndexPage page = vPageDraft.getPage();
        if (page.getPlatForm() != null && page.getPlatForm() == PlatForm.WeiXinMini.getCode()
                && page.getPageType() != null && page.getPageType() == PageType.IndexPage.getCode()) {
            List<IPageItem> delExItemList = new ArrayList<>();
            for (IPageItem item : vPageDraft.getExItemList()) {
                PageAsse pageAsse = PageAsse.fromcode(item.getPageAsse());
                if (pageAsse != null && PAGE_ASSE_LIST.contains(pageAsse)) {
                    delExItemList.add(item);
                }
            }
            if (!delExItemList.isEmpty()) {
                vPageDraft.getExItemList().removeAll(delExItemList);
            }
        }

        // 3. 复制前重置数据（ID 清零、设置平台/配置名等）
        prepareForCopy(vPageDraft, settingName, targetPlatForm, appId);

        // 4. 保存草稿副本
        pageService.saveDraft(vPageDraft, true);

        // 5. 发布新的草稿副本
        Long newPageID = vPageDraft.getPage().getId();
        publishV2(mallID, newPageID, null, targetPlatForm, pageType, settingName,
                appId, userID, userName, htmlList, settings);
    }

    // =========================================================================
    // 私有：复制前重置数据
    // =========================================================================

    private void prepareForCopy(VPageDraft vPageDraft, String settingName, Integer platForm, String appId) {
        IndexPage page = vPageDraft.getPage();
        page.setId(0L);
        page.setPlatForm(platForm);
        page.setPageItemList(Collections.emptyList());
        page.setPageSettingName(settingName);
        page.setPublishState(0);
        page.setIsActive(false);
        page.setAppId(appId);

        if (page.getBottomMenu() != null) {
            page.getBottomMenu().setId(0L);
            page.getBottomMenu().setPageAsseID(0L);
        }

        List<IPageItem> exItemList = vPageDraft.getExItemList();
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
                item.setPlatForm(platForm);
            }
        }
    }

    // =========================================================================
    // 私有：PreparePageDraft 子方法（从 PagePrepareHelper 迁移，逻辑不变）
    // =========================================================================

    /**
     * 校验页面基础数据合法性。
     * 对应 C#: PageBuilder.ValidData
     */
    private void validData(IndexPage page) {
        if (page == null) {
            throw new RuntimeException("提交数据有误！(page null)");
        }
        if (page.getMallID() == null || page.getMallID() <= 0) {
            throw new RuntimeException("提交数据有误！(mallID)");
        }
    }

    /**
     * 将各组件的当前 ID 回写到 PageAsseID，用于后续复用判断。
     * 对应 C#: PageBuilder.SetPageAsseID
     */
    private void setPageAsseID(List<IPageItem> exPageItemList) {
        if (exPageItemList == null) {
            return;
        }
        for (IPageItem pageItem : exPageItemList) {
            if (!(pageItem instanceof BasePageItem)) {
                continue;
            }
            BasePageItem item = (BasePageItem) pageItem;
            item.setPageAsseID(item.getId());
        }
    }

    /**
     * 修正页面元数据（BottomMenu PageAsse、UCPage 默认按钮、组件 PlatForm/PageType）。
     * 对应 C#: PageBuilder.FixPage
     */
    private void fixPage(IndexPage page, List<IPageItem> exPageItemList, boolean isNew) {
        if (page != null && page.getBottomMenu() != null && page.getBottomMenu().getPageAsse() == 0) {
            page.getBottomMenu().setPageAsse(PageAsse.BottomMenu.getCode());
        }
        if (page != null && page.getPageType() == PageType.UCPage.getCode()
                && page.getUserInfo() != null
                && (page.getUserInfo().getButtonList() == null || page.getUserInfo().getButtonList().isEmpty())) {
            List<UserInfoButton> userInfoButtons = new ArrayList<>();
            userInfoButtons.add(new UserInfoButton(UserInfoButtonType.FavorShop.getCode(),true));
            userInfoButtons.add(new UserInfoButton(UserInfoButtonType.Message.getCode(),true));
            userInfoButtons.add(new UserInfoButton(UserInfoButtonType.CheckIn.getCode(),true));
            page.getUserInfo().setButtonList(userInfoButtons);
        }
        if (!isNew && exPageItemList != null) {
            for (IPageItem pageItem : exPageItemList) {
                if (pageItem instanceof BasePageItem) {
                    BasePageItem basePageItem = (BasePageItem) pageItem;
                    basePageItem.setPlatForm(page.getPlatForm());
                    basePageItem.setPageType(page.getPageType());
                }
            }
        }
    }

    /**
     * 将 JSON 字符串中的组件列表反序列化为 {@link IPageItem} 列表。
     * 对应 C#: PageBuilder.DeserializePageItemList
     *
     * <p>兼容前端传入的大驼峰字段（{@code PageAsse}）和小驼峰字段（{@code pageAsse}）。
     * 使用 Jackson {@code objectMapper.readValue} 代替 FastJSON {@code toJavaObject}。
     */
    private List<IPageItem> deserializePageItemList(String strPageItemList, long buoySysid) {
        List<IPageItem> pageItemList = new ArrayList<>();
        try {
            JSONArray jArray = JSON.parseArray(strPageItemList);
            for (int i = 0; i < jArray.size(); i++) {
                JSONObject jToken = jArray.getJSONObject(i);
                IPageItem pageItem = null;

                // 兼容大驼峰（前端传 PageAsse）和小驼峰（pageAsse）
                Integer pageAsseCode = jToken.getInteger("PageAsse");
                if (pageAsseCode == null) {
                    pageAsseCode = jToken.getInteger("pageAsse");
                }
                PageAsse pageAsse = PageAsse.fromcode(pageAsseCode);
                if (pageAsse == null) {
                    continue;
                }

                switch (pageAsse) {
                    case Navigator: {
                        IndexNavigatorDraft navi = parseItem(jToken, IndexNavigatorDraft.class);
                        if (navi != null && Boolean.TRUE.equals(navi.getHasSideBar())) {
                            Integer sideBar = navi.getSideBar();
                            if (sideBar != null && sideBar == PageSideBar.Style4.getCode()) {
                                List<Long> mallIDList = navi.getMallIDList();
                                if (mallIDList != null && !mallIDList.isEmpty()) {
                                    navi.setSideBarStyle4Content(getMallByIDList(mallIDList));
                                }
                            } else if (sideBar != null && sideBar == PageSideBar.Style3.getCode()) {
                                String sideBarContent = navi.getSideBarContent();
                                if (sideBarContent != null && !sideBarContent.isEmpty()) {
                                    // 对应 C#: SideBarStyle4Content = "", MallIDList = [], SideBarContent = GetMallByIDListV2(...)
                                    navi.setSideBarStyle4Content("");
                                    navi.setMallIDList(new ArrayList<>());
                                    navi.setSideBarContent(getMallByIDListV2(sideBarContent));
                                }
                            }
                        }
                        pageItem = navi;
                        break;
                    }
                    case FocusPhotos:
                        pageItem = parseItem(jToken, FocusPhotosDraft.class);
                        break;
                    case Menu:
                        pageItem = parseItem(jToken, IndexMenuDraft.class);
                        break;
                    case Row:
                    case LongGraph: {
                        RowDraft row = parseItem(jToken, RowDraft.class);
                        if (row != null && Long.valueOf(122L).equals(row.getTemplateID())) {
                            if (row.getAttributes() != null) {
                                for (Attribute attr : row.getAttributes()) {
                                    if ("padding-left".equals(attr.getName()) || "padding-right".equals(attr.getName())) {
                                        attr.setValue("0px");
                                    }
                                }
                            }
                        }
                        pageItem = row;
                        break;
                    }
                    case Article:
                        pageItem = parseItem(jToken, ArticlePageItemDraft.class);
                        break;
                    case Activity:
                    case Discount:
                    case Integral:
                    case Member:
                    case DyLongGraph:
                    case GoodsFlow: {
                        FlowPageItemDraft flow = parseItem(jToken, FlowPageItemDraft.class);
                        if (flow != null && pageAsse == PageAsse.GoodsFlow) {
                            if (flow.getProductDisplayStyle() == null || flow.getProductDisplayStyle() == 0) {
                                flow.setProductDisplayStyle(2);
                            }
                            if (flow.getProductShowType() == null || flow.getProductShowType() == 0) {
                                flow.setProductShowType(2);
                            }
                            if (flow.getProductDataSource() == null || flow.getProductDataSource() == 0) {
                                flow.setProductDataSource(2);
                            }
                        }
                        pageItem = flow;
                        break;
                    }
                    case Custom:
                        pageItem = parseItem(jToken, CustomPageItem.class);
                        break;
                    case UC_UserInfo:
                        pageItem = parseItem(jToken, UserInfoPageItemDraft.class);
                        break;
                    case UC_UserCard:
                        pageItem = parseItem(jToken, UserCardPageItemDraft.class);
                        break;
                    case UC_UserCardPlus:
                        pageItem = parseItem(jToken, UserCardPlusPageItemDraft.class);
                        break;
                    case UC_ECommerce:
                        pageItem = parseItem(jToken, ECommercePageItemDraft.class);
                        break;
                    case Tuan_Seckill:
                        pageItem = parseItem(jToken, TuanSeckillPageItemDraft.class);
                        break;
                    case Seckill:
                        pageItem = parseItem(jToken, SeckillPageItemDraft.class);
                        break;
                    case General_Seckill:
                        pageItem = parseItem(jToken, GeneralSeckillPageItemDraft.class);
                        break;
                    case Buoy: {
                        BuoyPageItemDraft buoy = parseItem(jToken, BuoyPageItemDraft.class);
                        if (buoy != null && buoy.getBuoyMenuItem() != null
                                && (buoy.getBuoyMenuItem().getSysfunctionResID() == null
                                || buoy.getBuoyMenuItem().getSysfunctionResID() < 1)) {
                            buoy.getBuoyMenuItem().setSysfunctionResID(buoySysid);
                        }
                        pageItem = buoy;
                        break;
                    }
                    case Shop_Goods:
                        pageItem = parseItem(jToken, ShopGoodsPageItemDraft.class);
                        break;
                    case AlipayMember:
                        pageItem = parseItem(jToken, AlipayMemberPageItemDraft.class);
                        break;
                    case Merchant_List:
                        pageItem = parseItem(jToken, MerchantPageItemDraft.class);
                        break;
                    case VipMember:
                        pageItem = parseItem(jToken, VipMemberPageItemDraft.class);
                        break;
                    case VipMemberBottomMenu:
                        pageItem = parseItem(jToken, VipMemberBottomMenuPageItemDraft.class);
                        break;
                    case VipMemberInterests:
                        pageItem = parseItem(jToken, VipInterestsPageItemDraft.class);
                        break;
                    case WechatAd:
                        pageItem = parseItem(jToken, WeChatAdPageItemDraft.class);
                        break;
                    case Medal:
                        pageItem = parseItem(jToken, MedalPageItemDraft.class);
                        break;
                    case Empty:
                        pageItem = parseItem(jToken, EmptyPageItemDraft.class);
                        break;
                    default:
                        continue;
                }

                if (pageItem != null) {
                    pageItemList.add(pageItem);
                }
            }
        } catch (Exception ex) {
            log.warn("deserializePageItemList 解析异常", ex);
            return new ArrayList<>();
        }
        return pageItemList;
    }

    /**
     * 用 Jackson 将 FastJSON {@link JSONObject} 反序列化为指定类型。
     * 先通过 {@code toJSONString()} 转为标准 JSON 字符串，再由 objectMapper 解析，
     * 可正确识别实体类上的 {@code @JsonProperty} 大驼峰注解。
     */
    // 对应 C#: GetMallByIDList — Style4 侧边栏，按城市分组查商场详情
    private String getMallByIDList(List<Long> mallIdList) {
        List<NaviStyle4Model> result = new ArrayList<>();
        List<Mall> mallList = mallRepository.getListByMallIDList(mallIdList);
        if (mallList != null && !mallList.isEmpty()) {
            // 按城市分组，组内按 ID 升序
            mallList.sort((a, b) -> {
                int cityCompare = (a.getCity() == null ? "" : a.getCity())
                        .compareTo(b.getCity() == null ? "" : b.getCity());
                if (cityCompare != 0) return cityCompare;
                return Long.compare(a.getId() == null ? 0 : a.getId(),
                        b.getId() == null ? 0 : b.getId());
            });
            String currentCity = null;
            NaviStyle4Model cityMall = null;
            for (Mall mallItem : mallList) {
                String city = mallItem.getCity() == null ? "" : mallItem.getCity();
                if (!city.equals(currentCity)) {
                    if (cityMall != null) result.add(cityMall);
                    cityMall = new NaviStyle4Model();
                    cityMall.setCity(city);
                    cityMall.setMall(new ArrayList<>());
                    currentCity = city;
                }
                NaviStyle4MallModel mallModel = new NaviStyle4MallModel();
                mallModel.setMallId(mallItem.getId() != null ? mallItem.getId().intValue() : 0);
                mallModel.setMallName(mallItem.getName());
                NaviStyle4LocModel loc = new NaviStyle4LocModel();
                if (mallItem.getLocation() != null) {
                    loc.setLatitude(mallItem.getLocation().getLatitude());
                    loc.setLongitude(mallItem.getLocation().getLongitude());
                }
                mallModel.setLocation(loc);
                mallModel.setMallAddress((mallItem.getCity() == null ? "" : mallItem.getCity())
                        + (mallItem.getDistrict() == null ? "" : mallItem.getDistrict())
                        + (mallItem.getAddress() == null ? "" : mallItem.getAddress()));
                cityMall.getMall().add(mallModel);
            }
            if (cityMall != null) result.add(cityMall);
        }
        return JSON.toJSONString(result);
    }

    // 对应 C#: GetMallByIDListV2 — Style3 侧边栏，补全经纬度信息
    private String getMallByIDListV2(String style3Content) {
        List<NaviStyle4Model> result = new ArrayList<>();
        try {
            List<NaviStyle4Model> sideBarContentList = objectMapper.readValue(
                    style3Content, new TypeReference<List<NaviStyle4Model>>() {});
            List<Long> mallIdList = new ArrayList<>();
            for (NaviStyle4Model item : sideBarContentList) {
                if (item.getMall() != null) {
                    for (NaviStyle4MallModel mall : item.getMall()) {
                        if (mall.getMallId() != null) {
                            mallIdList.add(mall.getMallId().longValue());
                        }
                    }
                }
            }
            List<Mall> mallList = mallRepository.getListByMallIDList(mallIdList);
            for (NaviStyle4Model item : sideBarContentList) {
                NaviStyle4Model style3Style = new NaviStyle4Model();
                style3Style.setCity(item.getCity());
                style3Style.setMall(new ArrayList<>());
                if (item.getMall() != null) {
                    for (NaviStyle4MallModel childItem : item.getMall()) {
                        Mall findMall = mallList == null ? null : mallList.stream()
                                .filter(m -> m.getId() != null && childItem.getMallId() != null
                                        && m.getId().intValue() == childItem.getMallId())
                                .findFirst().orElse(null);
                        if (findMall != null) {
                            NaviStyle4MallModel mallModel = new NaviStyle4MallModel();
                            mallModel.setMallId(childItem.getMallId());
                            mallModel.setMallName(childItem.getMallName());
                            NaviStyle4LocModel loc = new NaviStyle4LocModel();
                            if (findMall.getLocation() != null) {
                                loc.setLatitude(findMall.getLocation().getLatitude());
                                loc.setLongitude(findMall.getLocation().getLongitude());
                            }
                            mallModel.setLocation(loc);
                            mallModel.setMallAddress((findMall.getCity() == null ? "" : findMall.getCity())
                                    + (findMall.getDistrict() == null ? "" : findMall.getDistrict())
                                    + (findMall.getAddress() == null ? "" : findMall.getAddress()));
                            style3Style.getMall().add(mallModel);
                        } else {
                            style3Style.getMall().add(childItem);
                        }
                    }
                }
                result.add(style3Style);
            }
        } catch (Exception e) {
            result = new ArrayList<>();
        }
        return JSON.toJSONString(result);
    }

    private <T> T parseItem(JSONObject jToken, Class<T> clazz) {
        try {
            return objectMapper.readValue(jToken.toJSONString(), clazz);
        } catch (Exception e) {
            log.warn("parseItem 解析失败 clazz={}", clazz.getSimpleName(), e);
            return null;
        }
    }
}
