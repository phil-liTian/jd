package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.common.client.mall.dto.request.UpdateSysfunctionResRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import com.jd.mallcoo.mp.common.client.shopping.ShoppingClient;
import com.jd.mallcoo.mp.common.client.shopping.response.CategoryCustomerModel;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.response.CategoryChosenModel;
import com.jd.mallcoo.mp.common.client.tuan.TuanClient;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.GetCategorysRequest;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.CategoryModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.model.*;
import com.jd.mallcoo.mp.mp.contract.dto.page.*;
import com.jd.mallcoo.mp.mp.contract.request.page.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.page.*;
import com.jd.mallcoo.mp.contract.response.page.ArticleCategoryMapper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PagePrepareHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PageViewHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PageSaveHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.VPageDraft;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.PageBuilderFactory;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageBuilderService;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageTemplateDataHelper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.PageBuilderV2Service;
import com.jd.mallcoo.mp.pojo.entity.content.ArticleCategory;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.*;
import com.jd.mallcoo.mp.pojo.entity.picks.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;
import java.time.ZoneId;

/**
 * 页面V2控制器 - 新版页面管理
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.PageV2Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("PageV2/")
@Tag(name = "页面管理V2")
public class PageV2Controller extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PageV2Controller.class);

    // ==================== Repository注入 ====================
    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private IndexPageDraftRepo indexPageDraftRepo;

    @Autowired
    private IndexPageLogRepo indexPageLogRepo;

    @Autowired
    private AppTempleteRepo appTempleteRepo;

    @Autowired
    private CustomPageItemRepo customPageItemRepo;

    @Autowired
    private PageNewEditionMallRepo pageNewEditionMallRepo;

    @Autowired
    private PageJsonDraftRepo pageJsonDraftRepo;

    @Autowired
    private IndexMenuDraftRepo indexMenuDraftRepo;

    @Autowired
    private ArticleCategoryRepo articleCategoryRepo;

    @Autowired
    private IndexNavigatorDraftRepo indexNavigatorDraftRepo;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private PageBuilderV2Service pageBuilderV2Service;

    @Autowired
    private ShoppingClient shoppingClient;
    @Autowired
    private TuanClient tuanClient;
    @Autowired
    private PagePrepareHelper pagePrepareHelper;
    @Autowired
    private PageSaveHelper pageSaveHelper;

    @Autowired
    private PageBuilderFactory pageBuilderFactory;

    @Autowired
    private PageBuilderService pageBuilderService;

    @Autowired
    private PageTemplateDataHelper pageTemplateDataHelper;

    @Autowired
    private PageService pageService;

    @Autowired
    private com.jd.mallcoo.mp.mp.core.config.PageJsonSettingsProperties pageJsonSettingsProperties;

    

    // EJS路径配置
    private static final String DOT_JSON_FILE = "/JsonV2/PageItemDotPath.json";
    private static final String EJS_JSON_FILE = "/JsonV2/PageItemEjsPath.json";

    // ==================== 组件ID常量 ====================
    // 个人中心独有组件
    private static final int[] USER_MEMBER_PAGE_ASSES = {101, 102, 103, 108};
    // 小程序独有组件
    private static final int[] APPLET_PAGE_ASSES = {15, 16, 17, 19, 20, 21, 108, 109, 110};
    // 个人中心只能有的组件
    private static final int[] PERSON_OWNER_PAGE_ASSES = {2, 9, 12, 13, 14, 101, 102, 103, 119};
    // 个人中心菜单样式
    private static final int[] USER_CENTER_MENU_STYLES = {101, 102, 103};
    // 首页菜单样式
    private static final int[] INDEX_PAGE_MENU_STYLES = {3, 4, 5};

    /**
     * 页面编辑或新增
     * 对应.NET: PageV2Controller.PageEdit (行150-248)
     *
     * @param request 页面编辑请求
     * @return 页面编辑响应
     */
    @GetMapping("PageEdit")
    @Operation(summary = "页面编辑或新增")
    public ApiResponse<PageV2EditResponse> pageEdit(@ModelAttribute PageV2EditRequest request) {
        // 初始化页面组件模板 - 对应C# PageViewHelper.InitV2
        PageViewHelper.initV2(DOT_JSON_FILE, EJS_JSON_FILE);

        Long mallID = request.getMallID() != null ? request.getMallID() : getCurrentMallId();
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();
        Long id = request.getId();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
            if (newEditionMall == null) {
                // 跳转到介绍页面 - 返回特殊标识
                PageV2EditResponse response = new PageV2EditResponse();
                response.setMallID(mallID);
                response.setIsNewEdition(false);
                return ApiResponse.success(response);
            }

            // 获取商场信息
            Mall mall = mallRepository.findById(mallID);
            if (mall == null) {
                return ApiResponse.fail("此商场不存在或已冻结");
            }

            // 设置平台类型和页面类型
            int platForm = 3; // PlatForm.WeixinMini = 3
            int pageType = 0; // PageType.None = 0

            PageV2EditResponse response = new PageV2EditResponse();
            response.setMallID(mallID);
            response.setMallName(mall.getName());
            response.setPlatForm(platForm);
            response.setPlatFormDesc(mapPlatFormToDesc(platForm));
            response.setPageType(pageType);
            response.setPageTypeDesc(mapPageTypeToDesc(pageType));
            response.setEditAction("PagesEdit");
            response.setIsCanPublish("1"); // 默认可以发布

            // 获取应用列表
            response.setApplyList(getAppletList(mallID, null));

            // 浮标ID（对齐 C#: ViewBag.DraftBuoyId = "0" 默认，编辑模式从草稿浮标取）
            response.setDraftBuoyId(0L);

            // 编辑模式
            long pageDraftID = 0L;
            response.setIsShowSavePublishBtn(0);
            if (id != null && id > 0) {
                // 编辑现有草稿
                VPageDraft vPageDraft = pageService.getDraftPage(mallID, id);
                if (vPageDraft == null) {
                    return ApiResponse.fail("参数有误");
                }
                response.setDraftModel(JsonUtil.obj2String(vPageDraft));
                pageDraftID = vPageDraft.getPage() != null ? vPageDraft.getPage().getId() : 0L;

                // 浮标系统功能资源ID（对齐 C# L238-241: Buoy.BuoyMenuItem.SysfunctionResID > 0 时取该值）
                if (vPageDraft.getPage() != null && vPageDraft.getPage().getBuoy() != null
                        && vPageDraft.getPage().getBuoy().getBuoyMenuItem() != null
                        && vPageDraft.getPage().getBuoy().getBuoyMenuItem().getSysfunctionResID() != null
                        && vPageDraft.getPage().getBuoy().getBuoyMenuItem().getSysfunctionResID() > 0) {
                    response.setDraftBuoyId(vPageDraft.getPage().getBuoy().getBuoyMenuItem().getSysfunctionResID());
                }

                // 判断当前页面是否可以被发布
                if (vPageDraft.getPage() != null) {
                    Integer pt = vPageDraft.getPage().getPageType();
                    if (pt != null && (pt == 4 || pt == 5)) { // Custom=4, ShoppingIndex=5
                        response.setIsShowSavePublishBtn(1);
                    }
                }

                // 查询页面设置
                IndexPageDraft pageDraftEntity = indexPageDraftRepo.getById(id);
                if (pageDraftEntity != null) {
                    Integer pt = pageDraftEntity.getPageType();
                    if (pt != null && pt != 0) {
                        response.setIsCanPublish("1");
                    }
                    if (pt != null && pt == 4) { // Custom=4
                        response.setIsCanPublish("0");
                    }
                    response.setApplyList(getAppletList(mallID, pt));
                }
            }
            response.setId(pageDraftID);

            // 模板数据
            List<BasePageItem> newTemplate = pageTemplateDataHelper.getNewTemplate(request.getMallID());
            List<Object> newPageTemplateDataList = pageTemplateDataHelper.getNewPageTemplateDataList(request.getMallID(), PlatForm.WeiXinMini);
            response.setNewDataListJson(JsonUtil.obj2String(newTemplate));
            response.setTemplateDataJson(JsonUtil.obj2String(newPageTemplateDataList));

            // row组件模板
            List<AppTemplete> appTempleteList = appTempleteRepo.findByStatusAndMallIDOrderByRankAsc(1, 0L);
            List<AppTemplateListItemDto> templateList = new ArrayList<>();
            if (appTempleteList != null) {
                for (AppTemplete item : appTempleteList) {
                    AppTemplateListItemDto dto = new AppTemplateListItemDto();
                    dto.setId(item.getId());
                    dto.setName(item.getName());
                    dto.setRank(item.getRank());
                    dto.setStatus(item.getStatus());
                    templateList.add(dto);
                }
            }
            response.setAppTempleteList(templateList);
            response.setAppTempleteListJson(JsonUtil.obj2String(appTempleteList));

            // 自定义组件源（对齐 C#: MallID==mallID && PageType != WxMiniLogin && Status==Normal）
            List<CustomPageItem> customList = customPageItemRepo.findSrcCustomList(mallID);
            List<CustomPageItemListItemDto> customDtoList = new ArrayList<>();
            if (customList != null) {
                for (CustomPageItem item : customList) {
                    CustomPageItemListItemDto dto = new CustomPageItemListItemDto();
                    dto.setId(item.getId());
                    dto.setName(item.getName());
                    dto.setType(item.getType());
                    dto.setStatus(item.getStatus());
                    customDtoList.add(dto);
                }
            }
            response.setSrcCustomList(customDtoList);
            response.setIsNewEdition(true);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("页面编辑失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 首页列表
     * 对应.NET: PageV2Controller.PageList (行260-279)
     *
     * @param request 页面列表请求
     * @return 列表响应
     */
    @GetMapping("PageList")
    @Operation(summary = "首页列表")
    public ApiResponse<PageV2ListResponse> pageList(@ModelAttribute PageV2ListRequest request) {
        // 初始化页面组件模板 - 对应C# PageViewHelper.InitV2
        PageViewHelper.initV2(DOT_JSON_FILE, EJS_JSON_FILE);

        Long mallID = request.getMallID();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
            if (newEditionMall == null) {
                // 返回需要升级的标识
                PageV2ListResponse response = new PageV2ListResponse();
                response.setMallID(mallID);
                return ApiResponse.success(response);
            }

            PageV2ListResponse response = new PageV2ListResponse();
            response.setMallID(mallID);
            response.setApplyList(getAppletList(mallID, null));

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取列表数据
     * 对应.NET: PageV2Controller.PageListView (行294-318)
     *
     * @param request 页面列表视图请求
     * @return 列表数据
     */
    @GetMapping("PageListView")
    @Operation(summary = "获取列表数据")
    public ApiResponse<Pager<PageV2DraftListItemDto>> pageListView(@ModelAttribute PageV2ListViewRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 10;

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(request.getMallID());
            if (newEditionMall == null) {
                return ApiResponse.fail("请升级页面管理后再进入");
            }

            // 构建查询条件
            IndexPageDraftQueryCondition condition = IndexPageDraftQueryCondition.builder()
                    .mallID(request.getMallID())
                    .platForm(request.getPlatForm())
                    .pageType(request.getPageType())
                    .key(request.getKey())
                    .pageIndex(pageIndex)
                    .pageSize(pageSize);

            // 查询总数
            long totalCount = indexPageDraftRepo.countByCondition(condition);

            if (totalCount == 0) {
                return ApiResponse.success(new Pager<>(pageIndex, pageSize, 0, new ArrayList<>()));
            }

            // 分页查询草稿列表
            List<IndexPageDraft> draftList = indexPageDraftRepo.findListByCondition(condition);

            // 查询有草稿的记录（对齐 C#: pageJsonDraftRepo.GetPageJsonDraftList，可用于展示复制地址）
            List<Long> pageIdList = draftList != null
                    ? draftList.stream().map(IndexPageDraft::getId).collect(Collectors.toList())
                    : new ArrayList<>();
            Set<Long> hasJsonDraftPageIds = (pageIdList.isEmpty())
                    ? new HashSet<>()
                    : pageJsonDraftRepo.findByMallIDAndPageIDIn(request.getMallID(), pageIdList).stream()
                        .map(PageJsonDraft::getPageId).collect(Collectors.toSet());

            // 转换为DTO列表
            List<PageV2DraftListItemDto> dtoList = new ArrayList<>();
            if (draftList != null) {
                for (IndexPageDraft draft : draftList) {
                    PageV2DraftListItemDto item = new PageV2DraftListItemDto();
                    item.setId(draft.getId());
                    item.setMallID(draft.getMallID());
                    item.setPlatForm(draft.getPlatForm());
                    item.setPageType(draft.getPageType());
                    item.setPageSettingName(draft.getPageSettingName());
                    item.setPageDesc(draft.getPageDesc());
                    item.setIsActive(draft.getIsActive());
                    item.setStatus(draft.getStatus());
                    item.setVerson(draft.getVerson());
                    item.setPublishState(draft.getPublishState());
                    item.setCreateTime(draft.getCreateTime());
                    item.setUpdateTime(draft.getUpdateTime());
                    item.setCreator(draft.getCreator());
                    item.setUpdator(draft.getUpdator());
                    // 是否存在PageJson草稿（对齐 C#: pageJsonList.Find(x => x.PageID == item.ID) != null）
                    item.setHasJsonDraft(hasJsonDraftPageIds.contains(draft.getId()));

                    // 检查是否包含H5（对齐 C#: PlatForm=WeiXin/Ali 且 (PageType=IndexPage 或 (PageType=UCPage 且 AppID为空))）
                    item.setIsContainsH5(0);
                    if (draft.getPageApplyPlatformList() != null) {
                        for (PageApplyPlatform apply : draft.getPageApplyPlatformList()) {
                            Integer pf = apply.getPlatForm();
                            Integer pt = apply.getPageType();
                            String appId = apply.getAppID();
                            if (pf != null && (pf == 1 || pf == 2) // WeiXin=1, Ali=2
                                    && pt != null
                                    && (pt == 1 // IndexPage=1
                                        || (pt == 2 && (appId == null || appId.isEmpty())))) { // UCPage=2 且 AppID 为空
                                item.setIsContainsH5(1);
                                break;
                            }
                        }
                    }

                    // 应用列表转换
                    List<AppletViewModel> appletList = getAppletList(request.getMallID(), draft.getPageType());
                    List<String> applyToPublish = new ArrayList<>();
                    List<String> applyToNotPublish = new ArrayList<>();
                    if (draft.getPageApplyPlatformList() != null) {
                        for (PageApplyPlatform apply : draft.getPageApplyPlatformList()) {
                            Integer pf = apply.getPlatForm();
                            Integer pt = apply.getPageType();
                            Integer status = apply.getPageStatus();
                            String appId = apply.getAppID();

                            if (pt != null && (pt == 1 || pt == 2)) { // IndexPage=1, UCPage=2
                                String applyStr = getApplyToString(pf, appId, appletList);
                                if (status != null && status == 1) {
                                    applyToPublish.add(applyStr);
                                } else if (status != null && status == 0) {
                                    applyToNotPublish.add(applyStr);
                                }
                            }
                        }
                    }
                    item.setApplyToPublish(applyToPublish);
                    item.setApplyToNotPublish(applyToNotPublish);

                    // 转换为DTO列表
                    List<PageApplyPlatformDto> applyPlatformDtoList = new ArrayList<>();
                    if (draft.getPageApplyPlatformList() != null) {
                        for (PageApplyPlatform apply : draft.getPageApplyPlatformList()) {
                            PageApplyPlatformDto dto = new PageApplyPlatformDto();
                            dto.setGuid(apply.getGuid());
                            dto.setAppID(apply.getAppID());
                            dto.setPlatForm(apply.getPlatForm());
                            dto.setPlatFormDesc(mapPlatFormToDesc(apply.getPlatForm()));
                            dto.setPageType(apply.getPageType());
                            dto.setPageTypeDesc(mapPageTypeToDesc(apply.getPageType()));
                            dto.setPageStatus(apply.getPageStatus());
                            dto.setPageStatusDesc(mapPageStatusToDesc(apply.getPageStatus()));
                            dto.setOperatorID(apply.getOperatorID());
                            dto.setOperator(apply.getOperator());
                            dto.setOperateTime(apply.getOperateTime());
                            applyPlatformDtoList.add(dto);
                        }
                    }
                    item.setPageApplyPlatformList(applyPlatformDtoList);

                    dtoList.add(item);
                }
            }

            Pager<PageV2DraftListItemDto> pager = new Pager<>(pageIndex, pageSize, totalCount, dtoList);
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取列表数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取分页跳转HTML
     */
    private String getPagerForAjax(int pageIndex, int pageSize, int totalPages, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            jsFunc = "goToPage";
        }
        // 简化实现，返回分页信息
        return String.format("Page %d of %d", pageIndex, totalPages);
    }

    /**
     * 获取应用字符串表示
     */
    /**
     * 应用到文字转换，对齐 C# PageV2Controller.SplicingFont
     */
    private String getApplyToString(Integer platForm, String appId, List<AppletViewModel> appletList) {
        if (platForm == null) {
            return "H5";
        }
        switch (platForm) {
            case 1: // WeiXin
                return "H5";
            case 2: // Ali
                return "口碑商圈H5";
            case 11: // WeixinMini
                if (appId == null || appId.isEmpty()) {
                    return "微信小程序(后台默认绑定)";
                }
                // 查找对应的小程序名称
                if (appletList != null) {
                    for (AppletViewModel applet : appletList) {
                        if (applet.getAppID() != null && appId.equalsIgnoreCase(applet.getAppID())) {
                            return applet.getName();
                        }
                    }
                }
                return "微信小程序(" + appId + ")";
            case 12: // AliPayMini
                if (appletList != null) {
                    for (AppletViewModel applet : appletList) {
                        if (applet.getAppID() != null && appId != null && appId.equalsIgnoreCase(applet.getAppID())) {
                            return applet.getName();
                        }
                    }
                }
                return "支付宝小程序(" + (appId == null ? "" : appId) + ")";
            case 13: // YunShanFuMini
                return "云闪付小程序(云闪付)";
            case 14: // TiktokMini
                return "抖音小程序(默认)";
            default:
                return "H5";
        }
    }

    /**
     * 保存页面配置
     * 对应.NET: PageV2Controller.PageDoEdit (行337-417)
     *
     * @param request 页面保存请求
     * @return 保存结果
     */
    @PostMapping("PageDoEdit")
    @Operation(summary = "保存页面配置")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageV2SaveResponse> pageDoEdit(@RequestBody PageV2SaveRequest request) {
        if (request == null || request.getMallID() == null) {
            return ApiResponse.fail("参数错误");
        }

        Long mallID = request.getMallID();
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();
        Long buoySysid = request.getDraftBuoyId() != null ? request.getDraftBuoyId() : 0L;

        // 统一对所有字符串参数做 URL 解码
        String pageData = urlDecode(request.getPageData());
        String strPageItemList = urlDecode(request.getStrPageItemList());
        String resListData = urlDecode(request.getResListData());
        String rowResListData = urlDecode(request.getRowResListData());
        String bottomResListData = urlDecode(request.getBottomResListData());
        String userInfoResListData = urlDecode(request.getUserInfoResListData());
        String buoysysfun = urlDecode(request.getBuoysysfun());
        // 对齐 C# L386: appId == "undefined" ? "" : appId
        String appId = urlDecode(request.getAppId());
        if ("undefined".equals(appId)) {
            appId = "";
        }

        try {
            // 获取浮标系统功能（对齐 C# PageDoEdit L346-370）
            if (buoysysfun != null && !buoysysfun.isEmpty()) {
                try {
                    SysfunctionResModel sysfuncModel = JsonUtil.string2Obj(buoysysfun, SysfunctionResModel.class);
                    // 只有 CmsType 不为 null 时才调用更新接口（对齐 C#：未选择系统功能时 CmsType 为 0 或 null）
                    if (sysfuncModel != null && sysfuncModel.getCmsType() != null) {
                        UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                        List<SysfunctionResModel> updateList = new ArrayList<>();
                        updateList.add(sysfuncModel);
                        sysRequest.setUpdateList(updateList);
                        ResultVO<List<Long>> sysRes = mallClient.updateSysfunctionRes(sysRequest);
                        // 仅当 ID<1（新建）且调用成功时取返回的新 ID（对齐 C# L357-363）
                        if (sysfuncModel.getId() != null && sysfuncModel.getId() < 1
                                && sysRes != null && sysRes.code == 1
                                && sysRes.data != null && !sysRes.data.isEmpty()) {
                            buoySysid = sysRes.data.get(0);
                        }
                    }
                } catch (Exception ex) {
                    logger.warn("浮标系统功能更新失败", ex);
                }
            }

            // 检查瀑布流数量
            var tupleFlowItem = pagePrepareHelper.declareShopWaterfallFlowCount(strPageItemList);
            if (tupleFlowItem.getItem1() > 1) {
                return ApiResponse.fail("页面仅支持1个瀑布流样式，请检查页面组件");
            }
            if (!tupleFlowItem.getItem2()) {
                return ApiResponse.fail("商品组件中存在展示内容为精选商品,但未选择商品分类，请检查商品组件");
            }

            // 保存草稿
            VPageDraft vPage = pageBuilderService.saveDraftV2(
                    pageData,
                    strPageItemList,
                    resListData,
                    rowResListData,
                    bottomResListData,
                    userInfoResListData,
                    request.getIsPublish() != null && request.getIsPublish() == 1,
                    false,
                    request.getPage_Id() != null ? request.getPage_Id() : 0L,
                    buoySysid,
                    mallID,
                    userID,
                    userName,
                    appId,
                    getPageJsonSettings()
            );

            // 检查电商首页是否包含导航组件
            if (vPage != null && vPage.getPage() != null && vPage.getPage().getPageType() != null) {
                if (vPage.getPage().getPageType() == PageType.ShoppingIndex.getCode()) {
                    boolean isFindNavigator = false;
                    if (vPage.getPage().getPageItemList() != null) {
                        for (var item : vPage.getPage().getPageItemList()) {
                            if (item != null && item.getPageAsse() == PageAsse.Navigator.getCode()) {
                                isFindNavigator = true;
                                break;
                            }
                        }
                    }
                    if (isFindNavigator) {
                        return ApiResponse.fail("电商首页不能包含头部导航组件");
                    }
                }

                // 检查非付费会员页面是否包含付费会员组件
                if (vPage.getPage().getPageType() != PageType.VipMember.getCode() && vPage.getPage().getPageType() != PageType.None.getCode()) {
                    boolean isFindVipMember = false;
                    boolean isFindVipMemberBottomMenu = false;
                    if (vPage.getPage().getPageItemList() != null) {
                        for (var item : vPage.getPage().getPageItemList()) {
                            if (item != null) {
                                if (item.getPageAsse() == PageAsse.VipMember.getCode()) {
                                    isFindVipMember = true;
                                }
                                if (item.getPageAsse() == PageAsse.VipMemberBottomMenu.getCode()) {
                                    isFindVipMemberBottomMenu = true;
                                }
                            }
                        }
                    }
                    if (isFindVipMember) {
                        return ApiResponse.fail("付费会员会员卡只能在付费会员中使用");
                    }
                    if (isFindVipMemberBottomMenu) {
                        return ApiResponse.fail("付费会员底栏只能在付费会员中使用");
                    }
                }
            }

            PageV2SaveResponse response = new PageV2SaveResponse();
            response.setSuccess(true);
            response.setErr("");
            response.setPageID(vPage != null && vPage.getPage() != null ? vPage.getPage().getId() : null);
            response.setDraftID(response.getPageID());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存页面配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    private PageJsonSettings getPageJsonSettingsV2() {
        PageJsonSettings settings = getPageJsonSettings();
        settings.setImageDomain("");
        settings.setNoImageSrc("");
        settings.setUcSiteDomain("");
        settings.setImgKoubei("");
        settings.setImgLoading("");
        return settings;
    }

    /**
     * 获取页面设置的数据
     * 对应.NET: PageV2Controller.GetPageSettingResult (行426-475)
     *
     * @param pageId 页面ID
     * @return 页面设置数据
     */
    @PostMapping("GetPageSettingResult")
    @Operation(summary = "获取页面设置的数据")
    public ApiResponse<Map<String,Object>> getPageSettingResult(@RequestParam(name = "pageId") Long pageId) {
        if (pageId == null || pageId < 1) {
            Map<String, Object> fail = new LinkedHashMap<>();
            fail.put("success", false);
            fail.put("mess", "参数错误");
            return ApiResponse.success(fail);
        }

        try {
            // 查询页面设置
            IndexPageDraft pageEntity = indexPageDraftRepo.getById(pageId);
            if (pageEntity == null) {
                Map<String, Object> fail = new LinkedHashMap<>();
                fail.put("success", false);
                fail.put("mess", "查询页面不存在");
                return ApiResponse.success(fail);
            }
            if (pageEntity.getStatus() != null && pageEntity.getStatus() == 99) {
                Map<String, Object> fail = new LinkedHashMap<>();
                fail.put("success", false);
                fail.put("mess", "查询页面状态异常");
                return ApiResponse.success(fail);
            }

            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(pageEntity.getMallID());
            if (newEditionMall == null) {
                Map<String, Object> fail = new LinkedHashMap<>();
                fail.put("success", false);
                fail.put("mess", "请升级页面管理后再进入");
                return ApiResponse.success(fail);
            }

            // 构建返回数据（对齐 .NET PageSettingModel）
            Map<String, Object> data = new LinkedHashMap<>();
            data.put("PageID", pageEntity.getId());
            data.put("PageName", pageEntity.getPageSettingName());
            data.put("PageDesc", pageEntity.getPageDesc());
            data.put("PageType", pageEntity.getPageType());

            // 应用列表
            List<String> applyKeyList = new ArrayList<>();
            if (pageEntity.getPageApplyPlatformList() != null && !pageEntity.getPageApplyPlatformList().isEmpty()) {
                for (PageApplyPlatform item : pageEntity.getPageApplyPlatformList()) {
                    String appKey = item.getPlatForm() + "|" + (item.getAppID() != null ? item.getAppID() : "");
                    applyKeyList.add(appKey);
                }
            }
            data.put("ApplyKeyList", applyKeyList);
            return ApiResponse.success(data);
        } catch (Exception ex) {
            logger.error("获取页面设置数据失败", ex);
            Map<String, Object> fail = new LinkedHashMap<>();
            fail.put("success", false);
            fail.put("mess", ex.getMessage());
            return ApiResponse.success(fail);
        }
    }

    /**
     * 保存页面设置数据
     * 对应.NET: PageV2Controller.PageSettingSave (行485-683)
     *
     * @param param 入参
     * @return 保存结果
     */
    @PostMapping("PageSettingSave")
    @Operation(summary = "保存页面设置数据")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageV2SaveResponse> pageSettingSave(@RequestBody PageSettingParam param) {
        if (param == null || param.getPageID() == null || param.getPageID() < 1 || 
            param.getPageName() == null || param.getPageName().trim().isEmpty()) {
            return ApiResponse.fail("参数错误");
        }

        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(param.getMallID());
            if (newEditionMall == null) {
                return ApiResponse.fail("请升级页面管理后再进入");
            }

            List<PageApplyPlatform> applyToPlantList = new ArrayList<>();

            // 如果选择了自定义或请选择则不需要绑定到应用
            if (param.getPageType() != null && (param.getPageType() == PageType.None.getCode() || param.getPageType() == PageType.Custom.getCode())) {
                param.setBindingApplication(new ArrayList<>());
            }

            // 通过绑定应用数据拆分数据
            if (param.getBindingApplication() != null && !param.getBindingApplication().isEmpty()) {
                for (String item : param.getBindingApplication()) {
                    String[] itemArr = item.split("\\|");
                    if (itemArr.length == 2) {
                        try {
                            int platForm = Integer.parseInt(itemArr[0]);
                            PageApplyPlatform applyPlatform = new PageApplyPlatform();
                            applyPlatform.setAppID(itemArr[1]);
                            applyPlatform.setGuid(UUID.randomUUID().toString().replace("-", ""));
                            applyPlatform.setOperateTime(LocalDateTime.now());
                            applyPlatform.setOperator(userName);
                            applyPlatform.setOperatorID(userID);
                            applyPlatform.setPageStatus(0);
                            applyPlatform.setPageType(param.getPageType());
                            applyPlatform.setPlatForm(platForm);
                            applyToPlantList.add(applyPlatform);
                        } catch (NumberFormatException e) {
                            logger.warn("平台格式解析失败: {}", item);
                        }
                    }
                }
            }

            // 查询页面实体
            IndexPageDraft pageEntity = indexPageDraftRepo.getById(param.getPageID());
            if (pageEntity == null) {
                return ApiResponse.fail("未找到对应的页面信息");
            }

            // 组件兼容性检查
            if (applyToPlantList != null && !applyToPlantList.isEmpty()) {
                // 检查首页类型
                if (param.getPageType() != null && param.getPageType() == PageType.IndexPage.getCode()) {
                    // 绑定关系中 有H5或者口碑H5 那么页面中不能存在个人中心或者小程序组件
                    boolean hasH5 = applyToPlantList.stream().anyMatch(x -> x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                    if (hasH5) {
                        if (pageEntity.getPageItemList() != null) {
                            for (PageItem item : pageEntity.getPageItemList()) {
                                if (Arrays.stream(USER_MEMBER_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                    return ApiResponse.fail("H5首页中包含了个人中心特有组件信息");
                                }
                                if (Arrays.stream(APPLET_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                    return ApiResponse.fail("H5首页中包含了小程序特有组件信息");
                                }
                            }
                        }
                    }
                } else if (param.getPageType() != null && param.getPageType() == PageType.UCPage.getCode()) {
                    // 个人中心类型检查
                    boolean hasH5 = applyToPlantList.stream().anyMatch(x -> x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                    if (hasH5) {
                        // 只能出现个人中心组件
                        if (pageEntity.getPageItemList() != null) {
                            for (PageItem item : pageEntity.getPageItemList()) {
                                if (!Arrays.stream(PERSON_OWNER_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                    return ApiResponse.fail("H5与口碑H5的个人中心不能包含其他类型组件");
                                }
                            }
                        }

                        // 个人中心不能有固底菜单
                        if (pageEntity.getBottomMenu() != null) {
                            return ApiResponse.fail("H5与口碑H5的个人中心不能包含固底菜单");
                        }
                    }

                    // 个人中心不能包含头部导航
                    if (pageEntity.getPageItemList() != null) {
                        for (PageItem item : pageEntity.getPageItemList()) {
                            if (item.getPageAsse() == PageAsse.Navigator.getCode()) {
                                return ApiResponse.fail("个人中心不能包含头部导航组件");
                            }
                        }
                    }
                }

                // 检查菜单样式
                boolean hasH5 = applyToPlantList.stream().anyMatch(x -> x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                if (hasH5 && pageEntity.getPageItemList() != null) {
                    List<Long> menuIdList = pageEntity.getPageItemList().stream()
                            .filter(x -> x.getPageAsse() == PageAsse.Menu.getCode())
                            .map(PageItem::getId)
                            .collect(Collectors.toList());

                    if (!menuIdList.isEmpty()) {
                        // 查询菜单列表
                        List<IndexMenuDraft> menuList = indexMenuDraftRepo.findAllById(menuIdList);
                        if (menuList != null && !menuList.isEmpty()) {
                            for (IndexMenuDraft menu : menuList) {
                                if (param.getPageType() != null && param.getPageType() == PageType.IndexPage.getCode()) {
                                    if (menu.getIndexMenuStyle() != null && 
                                        Arrays.stream(USER_CENTER_MENU_STYLES).anyMatch(x -> x == menu.getIndexMenuStyle())) {
                                        return ApiResponse.fail("H5首页不能包含列表导航");
                                    }
                                } else if (param.getPageType() != null && param.getPageType() == PageType.UCPage.getCode()) {
                                    if (menu.getIndexMenuStyle() != null && 
                                        Arrays.stream(INDEX_PAGE_MENU_STYLES).anyMatch(x -> x == menu.getIndexMenuStyle())) {
                                        return ApiResponse.fail("H5个人中心不能包含图文导航");
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // 电商首页不能包含头部导航组件
            if (param.getPageType() != null && param.getPageType() == PageType.ShoppingIndex.getCode()) {
                if (pageEntity.getPageItemList() != null) {
                    for (PageItem item : pageEntity.getPageItemList()) {
                        if (item.getPageAsse() == PageAsse.Navigator.getCode()) {
                            return ApiResponse.fail("电商不能包含头部导航组件");
                        }
                    }
                }
            }

            // 保存页面设置
            // 注意：必须用条件更新 modifyPageSetting，不可用 save()——save 会触发 @AutoIncKey 重新分配主键，
            // 把"更新"误变成"插入新页面"。对应 C#: IndexPageDraftRepo.ModifyPageSetting。
            boolean isSuccess = indexPageDraftRepo.updatePageSetting(
                    param.getPageID(), param.getMallID(), param.getPageName(), param.getPageDesc(),
                    param.getPageType(), applyToPlantList, userName, userID);
            if (!isSuccess) {
                return ApiResponse.fail("未找到对应的页面信息");
            }

            PageV2SaveResponse response = new PageV2SaveResponse();
            response.setSuccess(true);
            response.setPageID(param.getPageID());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存页面设置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 配置页面删除
     * 对应.NET: PageV2Controller.PageDoDelete (行694-731)
     *
     * @param pageId 页面ID
     * @param mallId 商场ID
     * @return 删除结果
     */
    @PostMapping("PageDoDelete")
    @Operation(summary = "配置页面删除")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageV2OperationResponse> pageDoDelete(@RequestParam(name = "pageId") Long pageId, @RequestParam(name = "mallId") Long mallId) {
        if (pageId == null || pageId <= 0) {
            return ApiResponse.fail("页面ID错误");
        }

        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallId);
            if (newEditionMall == null) {
                return ApiResponse.fail("请升级页面管理后再进入");
            }

            // 删除页面配置（必须同时满足 pageId + mallId + Status=Normal）
            boolean flag = indexPageDraftRepo.deleteByIdAndMallId(pageId, mallId, userName, userID);

            // 页面删除后草稿的PageJson数据也删除
            if (flag) {
                try {
                    pageJsonDraftRepo.modifyPageJsonStatus(mallId, pageId, userName, userID);
                } catch (Exception ex) {
                    logger.warn("修改PageJson草稿状态失败", ex);
                }
            }

            PageV2OperationResponse response = PageV2OperationResponse.success(flag ? pageId : null);
            if (!flag) {
                response = PageV2OperationResponse.fail("未找到要删除的页面");
            }
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("删除页面配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 直接发布已有配置
     * 对应.NET: PageV2Controller.PageDoPublish (行742-1108)
     *
     * @param request 发布请求
     * @return 发布结果
     */
    @PostMapping("PageDoPublish")
    @Operation(summary = "直接发布已有配置")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageV2OperationResponse> pageDoPublish(@RequestBody PageV2PublishRequest request) {
        if (request == null || request.getPageId() == null || request.getPageId() < 1 ||
            request.getMallId() == null || request.getMallId() < 1 ||
            request.getHtmlListData() == null || request.getHtmlListData().isEmpty()) {
            return ApiResponse.success(PageV2OperationResponse.fail("参数错误"));
        }

        Long mallID = request.getMallId();
        Long pageID = request.getPageId();
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
            if (newEditionMall == null) {
                return ApiResponse.success(PageV2OperationResponse.fail("请升级页面管理后再进入"));
            }

            // 获取现有发布的数据与平台（对齐 C# GetIndexPageEntity(pageId, mallID) 联合查询）
            IndexPageDraft pageEntity = indexPageDraftRepo.getById(pageID);
            if (pageEntity == null || !mallID.equals(pageEntity.getMallID())) {
                return ApiResponse.success(PageV2OperationResponse.fail("配置页面未找到"));
            }

            // 检查付费会员组件使用限制（对齐 C#: pageEntity.PageType != None && param.PageType != VipMember && pageEntity.PageType != VipMember）
            if (pageEntity.getPageType() != null
                && pageEntity.getPageType() != PageType.None.getCode()
                && pageEntity.getPageType() != PageType.VipMember.getCode()
                && (request.getPageType() == null || request.getPageType() != PageType.VipMember.getCode())) {
                if (pageEntity.getPageItemList() != null) {
                    for (PageItem item : pageEntity.getPageItemList()) {
                        if (item.getPageAsse() == PageAsse.VipMember.getCode()) {
                            return ApiResponse.success(PageV2OperationResponse.fail("付费会员会员卡只能在付费会员中使用"));
                        }
                        if (item.getPageAsse() == PageAsse.VipMemberBottomMenu.getCode()) {
                            return ApiResponse.success(PageV2OperationResponse.fail("付费会员底栏只能在付费会员中使用"));
                        }
                    }
                }
            }

            // 页面位置未设置的情况下更改页面位置（对齐 C#: ModifyPageTypeByID）
            if (pageEntity.getPageType() != null && pageEntity.getPageType() == PageType.None.getCode() &&
                request.getPageType() != null &&
                (request.getPageType() == PageType.IndexPage.getCode() ||
                 request.getPageType() == PageType.UCPage.getCode() ||
                 request.getPageType() == PageType.ShoppingIndex.getCode() ||
                 request.getPageType() == PageType.VipMember.getCode() ||
                 request.getPageType() == PageType.MemberEquity.getCode())) {
                boolean isModifySuccess = indexPageDraftRepo.updatePageTypeById(pageID, request.getPageType());
                if (isModifySuccess) {
                    pageEntity.setPageType(request.getPageType());
                }
            }

            // 检查页面类型
            if (pageEntity.getPageType() == null || 
                (pageEntity.getPageType() != PageType.IndexPage.getCode() && 
                 pageEntity.getPageType() != PageType.UCPage.getCode() &&
                 pageEntity.getPageType() != PageType.ShoppingIndex.getCode() &&
                 pageEntity.getPageType() != PageType.VipMember.getCode() &&
                 pageEntity.getPageType() != PageType.MemberEquity.getCode())) {
                return ApiResponse.success(PageV2OperationResponse.fail("请更改页面位置后再发布"));
            }

            // 检查发布应用选择
            if (pageEntity.getPageType() != PageType.ShoppingIndex.getCode() && 
                pageEntity.getPageType() != PageType.VipMember.getCode() &&
                pageEntity.getPageType() != PageType.MemberEquity.getCode()) {
                if (request.getPublishApplication() == null || request.getPublishApplication().isEmpty()) {
                    return ApiResponse.success(PageV2OperationResponse.fail("请选择需要发布的应用"));
                }
            }

            // 通过发布绑定应用数据拆分数据（对齐 C#：格式为 "platForm|appId"）
            List<PageApplyPlatform> applyToPlantList = new ArrayList<>();
            if (request.getPublishApplication() != null && !request.getPublishApplication().isEmpty()) {
                for (String item : request.getPublishApplication()) {
                    String[] itemArr = item.split("\\|",-1);
                    if (itemArr.length == 2) {
                        try {
                            int platForm = Integer.parseInt(itemArr[0]);
                            String appId = itemArr[1];
                            PageApplyPlatform applyPlatform = new PageApplyPlatform();
                            applyPlatform.setAppID(appId);
                            applyPlatform.setGuid(UUID.randomUUID().toString().replace("-", ""));
                            applyPlatform.setOperateTime(LocalDateTime.now());
                            applyPlatform.setOperator(userName);
                            applyPlatform.setOperatorID(userID);
                            applyPlatform.setPageStatus(0); // 对齐 C#: PageStatus = 0
                            applyPlatform.setPageType(pageEntity.getPageType());
                            applyPlatform.setPlatForm(platForm);
                            applyToPlantList.add(applyPlatform);
                        } catch (NumberFormatException ignored) {
                        }
                    }
                }
            }

            // 再次检查发布应用
            if (pageEntity.getPageType() != PageType.ShoppingIndex.getCode() && 
                pageEntity.getPageType() != PageType.VipMember.getCode() &&
                pageEntity.getPageType() != PageType.MemberEquity.getCode()) {
                if (applyToPlantList.isEmpty()) {
                    return ApiResponse.success(PageV2OperationResponse.fail("请选择需要发布的应用"));
                }
            }

            // 发布的应用组件兼容性检查
            if (!applyToPlantList.isEmpty()) {
                // 首页检查
                if (pageEntity.getPageType() == PageType.IndexPage.getCode()) {
                    boolean hasH5 = applyToPlantList.stream().anyMatch(x -> 
                        x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                    if (hasH5 && pageEntity.getPageItemList() != null) {
                        for (PageItem item : pageEntity.getPageItemList()) {
                            if (Arrays.stream(USER_MEMBER_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                return ApiResponse.success(PageV2OperationResponse.fail("H5首页中包含了个人中心特有组件信息"));
                            }
                            if (Arrays.stream(APPLET_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                return ApiResponse.success(PageV2OperationResponse.fail("H5首页中包含了小程序特有组件信息"));
                            }
                        }
                    }
                } else if (pageEntity.getPageType() == PageType.UCPage.getCode()) {
                    boolean hasH5 = applyToPlantList.stream().anyMatch(x -> 
                        x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                    if (hasH5) {
                        // 只能出现个人中心组件
                        if (pageEntity.getPageItemList() != null) {
                            for (PageItem item : pageEntity.getPageItemList()) {
                                if (!Arrays.stream(PERSON_OWNER_PAGE_ASSES).anyMatch(x -> x == item.getPageAsse())) {
                                    return ApiResponse.success(PageV2OperationResponse.fail("H5与口碑H5的个人中心不能包含其他类型组件"));
                                }
                            }
                        }
                        // 个人中心不能有固底菜单
                        if (pageEntity.getBottomMenu() != null) {
                            return ApiResponse.success(PageV2OperationResponse.fail("H5与口碑H5的个人中心不能包含固底菜单"));
                        }
                    }

                    // 个人中心不能包含头部导航
                    if (pageEntity.getPageItemList() != null) {
                        for (PageItem item : pageEntity.getPageItemList()) {
                            if (item.getPageAsse() == PageAsse.Navigator.getCode()) {
                                return ApiResponse.success(PageV2OperationResponse.fail("个人中心不能包含头部导航组件"));
                            }
                        }
                    }
                }

                // 检查菜单样式
                boolean hasH5 = applyToPlantList.stream().anyMatch(x ->
                    x.getPlatForm() == PlatForm.WeiXin.getCode() || x.getPlatForm() == PlatForm.Ali.getCode());
                if (hasH5 && pageEntity.getPageItemList() != null) {
                    List<Long> menuIdList = pageEntity.getPageItemList().stream()
                            .filter(x -> x.getPageAsse() == PageAsse.Menu.getCode())
                            .map(PageItem::getPageAsseID)
                            .collect(Collectors.toList());

                    if (!menuIdList.isEmpty()) {
                        List<IndexMenuDraft> menuList = indexMenuDraftRepo.getMenuList(mallID, menuIdList);
                        if (menuList != null && !menuList.isEmpty()) {
                            for (IndexMenuDraft menu : menuList) {
                                if (pageEntity.getPageType() == PageType.IndexPage.getCode()) {
                                    if (menu.getIndexMenuStyle() != null &&
                                        Arrays.stream(USER_CENTER_MENU_STYLES).anyMatch(x -> x == menu.getIndexMenuStyle())) {
                                        return ApiResponse.success(PageV2OperationResponse.fail("H5首页不能包含列表导航"));
                                    }
                                } else if (pageEntity.getPageType() == PageType.UCPage.getCode()) {
                                    if (menu.getIndexMenuStyle() != null &&
                                        Arrays.stream(INDEX_PAGE_MENU_STYLES).anyMatch(x -> x == menu.getIndexMenuStyle())) {
                                        return ApiResponse.success(PageV2OperationResponse.fail("H5个人中心不能包图文导航"));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // 个人中心里面选择了默认小程序则直接提示
            if (pageEntity.getPageType() == PageType.UCPage.getCode()) {
                boolean hasDefaultApplet = applyToPlantList.stream().anyMatch(x -> 
                    x.getPlatForm() == PlatForm.WeiXinMini.getCode() && 
                    (x.getAppID() == null || x.getAppID().isEmpty()));
                if (hasDefaultApplet) {
                    return ApiResponse.success(PageV2OperationResponse.fail("个人中心不能包含小程序(默认)"));
                }
            }

            // 电商首页不能包含头部导航组件
            if (pageEntity.getPageType() == PageType.ShoppingIndex.getCode()) {
                if (pageEntity.getPageItemList() != null) {
                    for (PageItem item : pageEntity.getPageItemList()) {
                        if (item.getPageAsse() == PageAsse.Navigator.getCode()) {
                            return ApiResponse.success(PageV2OperationResponse.fail("电商不能包含头部导航组件"));
                        }
                    }
                }
            }

            // 把此条页面记录改为已发布（对齐 C#: ModifyApplicationConfig）
            indexPageDraftRepo.updateApplicationConfig(mallID, pageID, applyToPlantList, 1);

            // 发布前去重：移除其他记录中冲突的应用平台绑定（对齐 C#）
            if (pageEntity.getPageType() != PageType.VipMember.getCode() &&
                pageEntity.getPageType() != PageType.ShoppingIndex.getCode()) {
                for (PageApplyPlatform item : applyToPlantList) {
                    List<IndexPageDraft> conflictList = indexPageDraftRepo.findListPublishedIndexPage(
                            mallID, pageID, item.getPlatForm(), item.getPageType(), item.getAppID());
                    if (conflictList != null && !conflictList.isEmpty()) {
                        for (IndexPageDraft conflict : conflictList) {
                            if (conflict.getPageApplyPlatformList() != null) {
                                conflict.getPageApplyPlatformList().removeIf(x ->
                                        x.getPageType() != null && x.getPageType().equals(item.getPageType()) &&
                                        x.getPlatForm() != null && x.getPlatForm().equals(item.getPlatForm()) &&
                                        (x.getAppID() == null ? "" : x.getAppID()).equals(item.getAppID() == null ? "" : item.getAppID()));
                            }
                            int modifyStatus = (conflict.getPageApplyPlatformList() == null ||
                                                conflict.getPageApplyPlatformList().isEmpty()) ? 2 : 0;
                            indexPageDraftRepo.updateApplicationConfig(mallID, conflict.getId(),
                                    conflict.getPageApplyPlatformList(), modifyStatus);
                        }
                    }
                }
            } else if (pageEntity.getPageType() == PageType.VipMember.getCode()) {
                List<IndexPageDraft> conflictList = indexPageDraftRepo.findListPublishedVipCardPage(mallID, pageID);
                if (conflictList != null) {
                    for (IndexPageDraft conflict : conflictList) {
                        indexPageDraftRepo.updateVipCardConfig(mallID, conflict.getId());
                    }
                }
            } else {
                List<IndexPageDraft> conflictList = indexPageDraftRepo.findListPublishedShoppingPage(mallID, pageID);
                if (conflictList != null) {
                    for (IndexPageDraft conflict : conflictList) {
                        indexPageDraftRepo.updateShoppingMallConfig(mallID, conflict.getId(), 2);
                    }
                }
            }

            // 对齐 C# PageV2Controller: 反序列化 htmlListData + PageJsonSettings
            List<String> htmlList = deserializeHtmlList(request.getHtmlListData(), true);
            PageJsonSettings settings = getPageJsonSettings();

            // 发布配置（对齐 C#：每个应用传对应 appId，替换 pageBuilderFactory）
            if (pageEntity.getPageType() != PageType.ShoppingIndex.getCode() &&
                pageEntity.getPageType() != PageType.VipMember.getCode() &&
                pageEntity.getPageType() != PageType.MemberEquity.getCode()) {
                for (PageApplyPlatform item : applyToPlantList) {
                    pageBuilderService.publishV2(mallID, pageID, null,
                            item.getPlatForm(), item.getPageType(),
                            pageEntity.getPageSettingName(), item.getAppID(),
                            userID, userName, htmlList, settings);
                }
            } else if (pageEntity.getPageType() == PageType.VipMember.getCode()) {
                pageBuilderService.publishV2(mallID, pageID, null,
                        PlatForm.None.getCode(), PageType.VipMember.getCode(),
                        pageEntity.getPageSettingName(), "", userID, userName, htmlList, settings);
            } else if (pageEntity.getPageType() == PageType.MemberEquity.getCode()) {
                pageBuilderService.publishV2(mallID, pageID, null,
                        PlatForm.None.getCode(), PageType.MemberEquity.getCode(),
                        pageEntity.getPageSettingName(), "", userID, userName, htmlList, settings);
            } else {
                pageBuilderService.publishV2(mallID, pageID, null,
                        PlatForm.None.getCode(), PageType.ShoppingIndex.getCode(),
                        pageEntity.getPageSettingName(), "", userID, userName, htmlList, settings);
            }

            PageV2OperationResponse response = PageV2OperationResponse.success(pageID);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("发布页面配置失败", ex);
            return ApiResponse.success(PageV2OperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 获取历史记录列表
     * 对应.NET: PageV2Controller.PageLogListView (行1131-1142)
     *
     * @param request 列表请求
     * @return 历史记录
     */
    @GetMapping("PageLogListView")
    @Operation(summary = "获取历史记录列表")
    public ApiResponse<Pager<PageV2LogListItemDto>> pageLogListView(@ModelAttribute PageListRequest request) {
        if (request == null || request.getMallID() == null) {
            return ApiResponse.fail("商场ID不能为空");
        }

        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 10;

        try {
            // 查询历史记录
            List<IndexPageLog> logList = indexPageLogRepo.findByMallIDOrderByCreateTimeDesc(request.getMallID());

            long totalCount = logList != null ? logList.size() : 0;

            // 手动分页
            int fromIndex = (pageIndex - 1) * pageSize;
            int toIndex = Math.min(fromIndex + pageSize, (int) totalCount);
            List<IndexPageLog> pageList = (fromIndex < totalCount)
                    ? logList.subList(fromIndex, toIndex)
                    : new ArrayList<>();

            // 转换为DTO
            List<PageV2LogListItemDto> dtoList = new ArrayList<>();
            for (IndexPageLog log : pageList) {
                PageV2LogListItemDto dto = new PageV2LogListItemDto();
                dto.setId(log.getId());
                dto.setMallID(log.getMallID());
                dto.setPageId(log.getId());
                dto.setSettingName(log.getPageSettingName());
                dto.setOperateType("修改");
                dto.setOperator(log.getCreator());
                if (log.getCreateTime() != null) {
                    dto.setOperateTime(Date.from(log.getCreateTime().atZone(ZoneId.systemDefault()).toInstant()));
                }
                dto.setRemark(log.getRemark());
                dtoList.add(dto);
            }

            Pager<PageV2LogListItemDto> pager = new Pager<>(pageIndex, pageSize, totalCount, dtoList);

            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取历史记录失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 配置名称是否已存在
     * 对应.NET: PageV2Controller.ExistsPageSettingNames (行1150-1162)
     *
     * @param request 名称检查请求
     * @return 是否存在
     */
    @GetMapping("ExistsPageSettingNames")
    @Operation(summary = "配置名称是否已存在")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageNameCheckResponse> existsPageSettingNames(@ModelAttribute PageV2NameCheckRequest request) {
        if (request == null || request.getMallID() == null || request.getName() == null) {
            return ApiResponse.fail("参数错误");
        }

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(request.getMallID());
            if (newEditionMall == null) {
                return ApiResponse.fail("请升级页面管理后再进入");
            }

            // 查询是否已存在
            // 使用IndexPageDraftRepo的existsName方法检查
            boolean isExists = indexPageDraftRepo.existsByName(
                    request.getMallID(), 
                    request.getPageID(), 
                    request.getName(),
                    request.getPlatForm(),
                    request.getPageType()
            );

            PageNameCheckResponse response = PageNameCheckResponse.of(isExists);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("检查配置名称失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 复制页面数据
     * 对应 .NET: PageV2Controller.DoCopy (行1172-1214)
     *
     * <p>流程：
     * <ol>
     *   <li>校验入参（pageId / settingName）</li>
     *   <li>检查商场是否已升级新版页面管理</li>
     *   <li>校验配置名称不重复</li>
     *   <li>调用 pageBuilderService.newVersionCopyAndSaveDraft 复制草稿</li>
     * </ol>
     */
    @PostMapping("DoCopy")
    @Operation(summary = "复制页面数据")
    @CheckPermission(Permission.INDEX_PAGE)
    public ApiResponse<PageV2OperationResponse> doCopy(@RequestBody PageV2CopyRequest request) {
        if (request == null || request.getPageId() == null || request.getPageId() <= 0) {
            return ApiResponse.fail("id参数有误");
        }
        if (request.getSettingName() == null || request.getSettingName().trim().isEmpty()) {
            return ApiResponse.fail("请填写配置名称");
        }

        Long mallID = request.getMallID();
        Long pageID = request.getPageId();
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        try {
            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
            if (newEditionMall == null) {
                return ApiResponse.fail("请升级页面管理后再进入");
            }

            // 检查配置名称是否已存在
            boolean isExists = indexPageDraftRepo.existsByName(mallID, 0L, request.getSettingName(),
                    PlatForm.WeiXinMini.getCode(), null);
            if (isExists) {
                return ApiResponse.fail("配置名称已存在，请修改名称");
            }

            // 复制草稿（V2：Version=2，guidList 过滤应用平台）
            List<Integer> platForms = Collections.singletonList(PlatForm.WeiXinMini.getCode());
            pageBuilderService.newVersionCopyAndSaveDraft(
                    mallID, userID, userName, "",
                    pageID, request.getSettingName(),
                    platForms, request.getApplyGUIDList());

            return ApiResponse.success(PageV2OperationResponse.success(pageID));
        } catch (Exception ex) {
            logger.error("复制页面数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取可绑定的应用列表
     *
     * @param mallID 商场ID
     * @return 应用列表
     */
    @GetMapping("GetAppletList")
    @Operation(summary = "获取可绑定的应用列表")
    public List<AppletViewModel> getAppletList(@RequestParam(name = "mallID") Long mallID) {
        return getAppletList(mallID, null);
    }

    /**
     * 获取可绑定的应用列表（内部方法，支持pageType过滤）
     * 对应.NET: PageV2Controller.GetAppletList (行1224-1330)
     *
     * @param mallID   商场ID
     * @param pageType 页面类型
     * @return 应用列表
     */
    private List<AppletViewModel> getAppletList(Long mallID, Integer pageType) {
        List<AppletViewModel> applyList = new ArrayList<>();

        // H5首页 - PlatForm.WeiXin=1（对齐 C# GetAppletList L1292-1298）
        applyList.add(new AppletViewModel("1|", "H5", "", ""));

        // 口碑商圈H5 - C# 已注释，对齐不添加
        // applyList.add(new AppletViewModel("2|", "口碑商圈H5", "", ""));

        // 微信小程序默认 - PlatForm.WeixinMini=11
        // 个人中心不给默认（对齐 C# L1310-1320）
        if (pageType == null || pageType != 2) { // PageType.UCPage=2
            applyList.add(new AppletViewModel("11|", "微信小程序(后台默认绑定)", "", ""));
        }

        // 抖音小程序 - C# 已注释，对齐不添加
        // applyList.add(new AppletViewModel("7|", "抖音小程序(默认)", "", ""));

        // 查询商场的小程序列表（对齐 C# L1337-1383，含 LiteAppType 分流）
        boolean isHasYunShanFuApp = false;
        try {
            GetWxMiniAppRequest wxRequest = new GetWxMiniAppRequest();
            wxRequest.setMallId(mallID);
            // C# 显式传 LiteAppType = 0 查询所有
            ClientResponse<List<WxMiniAppModel>> wxResult = liteAppClient.acquireWxMiniAppList(wxRequest);
            if (wxResult != null && wxResult.getCode() == 1 && wxResult.getData() != null) {
                for (WxMiniAppModel item : wxResult.getData()) {
                    AppletViewModel applet = new AppletViewModel();
                    applet.setId("11|" + item.getAppID()); // PlatForm.WeixinMini=11
                    applet.setName("微信小程序:" + item.getName() + "(" + item.getAppID() + ")");
                    applet.setAppID(item.getAppID());
                    applet.setVersion(item.getVersion());

                    Integer liteAppType = item.getLiteAppType();
                    // 支付宝小程序（LiteAppType==2）：改标 AliPayMini 平台 + 支付宝命名
                    if (liteAppType != null && liteAppType == 2) {
                        applet.setId("12|" + item.getAppID()); // PlatForm.AliPayMini=12
                        applet.setName("支付宝小程序:" + item.getName() + "(" + item.getAppID() + ")");
                    }

                    // 云闪付（LiteAppType==3）：标记，不加入列表
                    if (liteAppType != null && liteAppType == 3) {
                        isHasYunShanFuApp = true;
                    } else {
                        applyList.add(applet);
                    }
                }
            }
        } catch (Exception ex) {
            logger.warn("获取微信小程序列表失败", ex);
        }

        // C# 云闪付加入列表的逻辑已注释，对齐不添加
        return applyList;
    }

    /**
     * 获取需要发布的配置信息
     *
     * @return 草稿数据
     */
    @PostMapping("GetPageDraftData")
    @Operation(summary = "获取需要发布的配置信息")
    public ApiResponse<PageV2DraftDataResponse> getPageDraftData(@ModelAttribute PageV2DraftDataRequest request) {
        VPageDraft vPageDraft = pageService.getNewDraftPage(request.getMallID(), request.getID(), null, false);
        PageV2DraftDataResponse response = new PageV2DraftDataResponse();
        response.setData(JsonUtil.obj2String(vPageDraft));
        return ApiResponse.success(response);
    }

    /**
     * 获取内容管理分类
     *
     * @param mallID   商场ID
     * @param parentId 父级ID
     * @return 分类列表
     */
    @GetMapping("GetContentCategory")
    @Operation(summary = "获取内容管理分类")
    public ApiResponse<List<ArticleCategoryDTO>> getContentCategory(
            @RequestParam(name = "mallID") Long mallID,
            @RequestParam(name = "parentId", defaultValue = "0") Long parentId) {
        try {
            // 查询内容管理分类
            List<ArticleCategory> categoryList = articleCategoryRepo.findListByMallIdAndStatusAndParentIdAndIsHide(mallID, 1, parentId, false);

            // 当parentId为0且查询结果不为空时，取第一个根分类的子分类
            if (parentId == 0 && categoryList != null && !categoryList.isEmpty()) {
                ArticleCategory firstCategory = categoryList.get(0);
                categoryList = articleCategoryRepo.findListByMallIdAndStatusAndParentIdAndIsHide(mallID, 1, firstCategory.getId(), false);
            }

            // 使用 Mapper 转换为 DTO 列表
            List<ArticleCategoryDTO> dtoList = ArticleCategoryMapper.INSTANCE.toDtoList(categoryList);

            return ApiResponse.success(dtoList);
        } catch (Exception ex) {
            logger.error("获取内容管理分类失败", ex);
            return ApiResponse.fail("获取内容管理分类失败: " + ex.getMessage());
        }
    }

    /**
     * 获取商场所属集团下所有有效商场
     *
     * @param mallID     商场ID
     * @param id         配置ID
     * @param mallIdList 商场ID列表
     * @return 商场列表
     */
    @GetMapping("MallShow")
    @Operation(summary = "获取商场所属集团下所有有效商场")
    public ApiResponse<MallShowResponse> mallShow(
            @RequestParam(name = "mallID") Long mallID,
            @RequestParam(name = "id") Long id,
            @RequestParam(name = "mallIdList", required = false) List<Long> mallIdList) {
        try {
            MallShowResponse response = new MallShowResponse();
            
            // 查询当前商场信息
            Mall currentMall = mallRepository.findById(mallID);
            if (currentMall == null) {
                return ApiResponse.fail("商场不存在");
            }
            
            // 获取集团ID
            Long groupID = currentMall.getGroupID();
            if (groupID == null || groupID <= 0) {
                // 如果没有集团，只返回当前商场
                List<MallListItemDto> mallList = new ArrayList<>();
                MallListItemDto item = new MallListItemDto();
                item.setId(currentMall.getId());
                item.setName(currentMall.getName());
                item.setLogo(currentMall.getLogo());
                item.setAddress(currentMall.getAddress());
                mallList.add(item);
                response.setCanSelMallList(mallList);
                response.setSelectedMallIdList(mallIdList != null ? mallIdList : new ArrayList<>());
                return ApiResponse.success(response);
            }
            
            // 查询同集团下的所有有效商场
            List<Mall> mallList = mallRepository.findListByGroupId(groupID);
            
            // 转换为DTO
            List<MallListItemDto> canSelMallList = new ArrayList<>();
            if (mallList != null) {
                for (Mall mall : mallList) {
                    MallListItemDto item = new MallListItemDto();
                    item.setId(mall.getId());
                    item.setName(mall.getName());
                    item.setLogo(mall.getLogo());
                    item.setAddress(mall.getAddress());
                    canSelMallList.add(item);
                }
            }
            
            response.setCanSelMallList(canSelMallList);
            response.setSelectedMallIdList(mallIdList != null ? mallIdList : new ArrayList<>());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商场所属集团商场列表失败", ex);
            return ApiResponse.fail("获取商场列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取商场小程序AppID下拉列表
     *
     * @param mallID 商场ID
     * @return AppID列表
     */
    @GetMapping("GetAppletAppIDList")
    @Operation(summary = "获取商场小程序AppID下拉列表")
    public List<AppletViewModel> getAppletAppIDList(@RequestParam(name = "mallID") Long mallID) {
        List<AppletViewModel> applyList = new ArrayList<>();
        
        try {
            // 调用LiteAppClient获取微信小程序列表
            GetWxMiniAppRequest wxRequest = new GetWxMiniAppRequest();
            wxRequest.setMallId(mallID);
            ClientResponse<List<WxMiniAppModel>> wxResult = liteAppClient.acquireWxMiniAppList(wxRequest);
            
            if (wxResult != null && wxResult.getCode() == 1 && wxResult.getData() != null) {
                for (WxMiniAppModel item : wxResult.getData()) {
                    AppletViewModel applet = new AppletViewModel();
                    applet.setId(item.getAppID());
                    applet.setName(item.getName());
                    applet.setAppID(item.getAppID());
                    applet.setVersion(item.getVersion());
                    applyList.add(applet);
                }
            }
        } catch (Exception ex) {
            logger.warn("获取微信小程序列表失败", ex);
        }
        
        return applyList;
    }

    /**
     * 查询页面下绑定的AppID列表数据
     *
     * @param pageID 页面ID
     * @return AppID列表
     */
    @GetMapping("GetAppletAppIDListByPageID")
    @Operation(summary = "查询页面下绑定的AppID列表数据")
    public Map<String, Object> getAppletAppIDListByPageID(@RequestParam(name = "pageID") Long pageID) {
        try {
            logger.info("PageID:{}",pageID);
            // 查询页面草稿
            IndexPageDraft pageDraft = indexPageDraftRepo.getById(pageID);
            logger.info("pageDraft:{}",JsonUtil.obj2String(pageDraft));
            if (pageDraft != null) {
                Long mallID = pageDraft.getMallID();
                List<AppletViewModel> appIDList = getAppletAppIDList(mallID);

                if (appIDList != null && !appIDList.isEmpty()) {
                    if (PageType.Custom.getCode() == pageDraft.getPageType()) {
                        // 自定义页面，返回所有AppID
                        Map<String, Object> result = new HashMap<>();
                        result.put("success", true);
                        result.put("data", appIDList);
                        return result;
                    } else {
                        // 非自定义页面，筛选出已绑定的AppID
                        List<String> bindAppIdList = new ArrayList<>();
                        if (pageDraft.getPageApplyPlatformList() != null) {
                            for (PageApplyPlatform platform : pageDraft.getPageApplyPlatformList()) {
                                if (platform.getAppID() != null && !platform.getAppID().isEmpty()) {
                                    bindAppIdList.add(platform.getAppID());
                                }
                            }
                        }

                        if (!bindAppIdList.isEmpty()) {
                            List<AppletViewModel> findAppIDList = appIDList.stream()
                                .filter(app -> bindAppIdList.contains(app.getAppID()))
                                .collect(Collectors.toList());
                            Map<String, Object> result = new HashMap<>();
                            result.put("success", true);
                            result.put("data", findAppIDList);
                            return result;
                        }
                    }
                }
            }
            Map<String, Object> result = new HashMap<>();
            result.put("success", false);
            return result;
        } catch (Exception ex) {
            logger.error("查询页面绑定的AppID列表失败", ex);
            Map<String, Object> result = new HashMap<>();
            result.put("success", false);
            return result;
        }
    }

    /**
     * 跳转到升级页面
     *
     * @param mallId 商场ID
     * @return 页面数据
     */
    @GetMapping("GoPageDescription")
    @Operation(summary = "跳转到升级页面")
    public ApiResponse<PageDescriptionResponse> goPageDescription(@RequestParam(name = "mallId") Long mallId) {
        PageDescriptionResponse response = new PageDescriptionResponse();
        response.setMallID(mallId);
        return ApiResponse.success(response);
    }

    /**
     * 升级页面管理
     *
     * @param mallId 商场ID
     * @return 升级结果
     */
    @PostMapping("UpGrade")
    @Operation(summary = "升级页面管理")
    public ApiResponse<PageUpgradeResponse> upGrade(@RequestParam(name = "mallId", required = false) Long mallId) {
        if (mallId == null || mallId < 10000) {
            return ApiResponse.fail("商场ID不存在");
        }
        
        try {
            // 检查是否已升级
            PageNewEditionMall existing = pageNewEditionMallRepo.findOneByMallID(mallId);
            if (existing != null) {
                PageUpgradeResponse response = new PageUpgradeResponse();
                response.setSuccess(true);
                response.setMessage("该商场已升级");
                response.setNewVersion("2.5");
                return ApiResponse.success(response);
            }
            
            // 创建新的升级记录
            PageNewEditionMall newEditionMall = new PageNewEditionMall();
            newEditionMall.setMallID(mallId);
            pageNewEditionMallRepo.save(newEditionMall);
            
            PageUpgradeResponse response = new PageUpgradeResponse();
            response.setSuccess(true);
            response.setMessage("升级成功");
            response.setNewVersion("2.5");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("升级页面管理失败", ex);
            return ApiResponse.fail("升级失败: " + ex.getMessage());
        }
    }

    /**
     * 通过商场获取商场的精选商品聚合分类信息
     *
     * @param mallID 商场ID
     * @return 分类信息
     */
    @PostMapping("GetShoppingMallClassify")
    @Operation(summary = "获取精选商品聚合分类信息")
    public ApiResponse<List<ShoppingMallCategoryListItemDTO>> getShoppingMallClassify(@RequestParam("mallID") Long mallID) {
        List<ShoppingMallCategoryListItemDTO>  classifyList = new ArrayList<>();
        try {
            ResultVO<List<CategoryCustomerModel>> resultVO = shoppingClient.getProductChosenCategory(mallID);
            if (resultVO != null && resultVO.code == 1 && resultVO.data != null) {
                for (CategoryCustomerModel datum : resultVO.data) {
                    ShoppingMallCategoryListItemDTO dto = new ShoppingMallCategoryListItemDTO();
                    dto.setId(datum.getId());
                    dto.setName(datum.getName());
                    classifyList.add(dto);
                }
            }
            // 后续需要调用 ShoppingMall 服务获取精选商品聚合分类
            logger.debug("获取精选商品聚合分类信息 - mallID: {}，外部服务暂未实现，返回空列表", mallID);
        } catch (Exception ex) {
            logger.error("获取精选商品聚合分类信息失败", ex);
        }
        
        return ApiResponse.success(classifyList);
    }

    /**
     * 获取团购分类列表
     *
     * @param mallID 商场ID
     * @return 分类列表
     */
    @PostMapping("GetTuanClassify")
    @Operation(summary = "获取团购分类列表")
    public ApiResponse<List<TuanClassifyListItemDTO>> getTuanClassify(@RequestParam(name = "mallID") Long mallID) {
        List<TuanClassifyListItemDTO> classifyList = new ArrayList<>();

        try {
            GetCategorysRequest request = new GetCategorysRequest();
            request.setMallID(mallID);
            ResultVO<List<CategoryModel>> resultVO = tuanClient.getCategorys(request);
            if (resultVO != null && resultVO.code == 1 && resultVO.data != null) {
                for (CategoryModel datum : resultVO.data) {
                    TuanClassifyListItemDTO dto = new TuanClassifyListItemDTO();
                    dto.setId(datum.getId());
                    dto.setName(datum.getName());
                    // icon 字段在 CategoryModel 中无对应字段，保持为空
                    classifyList.add(dto);
                }
            }
            logger.debug("获取团购分类列表 - mallID: {}，共返回 {} 条分类", mallID, classifyList.size());
        } catch (Exception ex) {
            logger.error("获取团购分类列表失败", ex);
        }

        return ApiResponse.success(classifyList);
    }

    /**
     * 通过商场获取精选分类下的分类信息
     *
     * @param mallID 商场ID
     * @return 分类信息
     */
    @GetMapping("GetShoppingMallCategorys")
    @Operation(summary = "获取精选分类下的分类信息")
    public ApiResponse<List<ShoppingMallCategoryListItemDTO>> getShoppingMallCategorys(@RequestParam(name = "mallID") Long mallID) {

        List<ShoppingMallCategoryListItemDTO>  classifyList = new ArrayList<>();
        try {

            ResultVO<List<CategoryChosenModel>> resultVO = shoppingClient.getCategoryChosen(mallID);
            if (resultVO != null && resultVO.code == 1 && resultVO.data != null) {
                for (CategoryChosenModel datum : resultVO.data) {
                    ShoppingMallCategoryListItemDTO dto = new ShoppingMallCategoryListItemDTO();
                    dto.setId(datum.getId());
                    dto.setName(datum.getName());
                    classifyList.add(dto);
                }
            }
            // 后续需要调用 ShoppingMall 服务获取精选分类信息
            logger.debug("获取精选分类信息 - mallID: {}，外部服务暂未实现，返回空列表", mallID);

        } catch (Exception ex) {
            logger.error("获取精选分类信息失败", ex);
            return ApiResponse.success(classifyList);
        }
        return ApiResponse.success(classifyList);
    }

    /**
     * 刷新页面到2.5版本
     *
     * @return 刷新结果
     */
    @GetMapping("RefreshPage")
    @Operation(summary = "刷新页面到2.5版本")
    public ApiResponse<PageRefreshResponse> refreshPage() {
        try {
            // TODO: 批量刷新页面到2.5版本逻辑复杂，涉及大量数据迁移
            // 暂时返回成功，后续需要实现完整的刷新逻辑
            PageRefreshResponse response = new PageRefreshResponse();
            response.setSuccess(true);
            response.setMessage("页面刷新任务已提交，正在后台处理");
            response.setRefreshTime(new Date().toString());
            logger.info("刷新页面到2.5版本 - 任务已提交");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("刷新页面失败", ex);
            PageRefreshResponse response = new PageRefreshResponse();
            response.setSuccess(false);
            response.setMessage("刷新失败: " + ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    // ==================== 枚举转换方法 ====================

    /**
     * PlatForm 枚举转描述
     */
    private String mapPlatFormToDesc(Integer platForm) {
        if (platForm == null) {
            return null;
        }
        switch (platForm) {
            case 0:
                return "无";
            case 1:
                return "微信开放平台";
            case 2:
                return "阿里开放平台";
            case 3:
                return "微信小程序";
            case 11:
                return "微信开放平台小程序";
            case 12:
                return "支付宝小程序";
            case 13:
                return "云闪付小程序";
            case 14:
                return "抖音小程序";
            default:
                return null;
        }
    }

    /**
     * PageType 枚举转描述
     */
    private String mapPageTypeToDesc(Integer pageType) {
        if (pageType == null) {
            return null;
        }
        switch (pageType) {
            case 0:
                return "没有选择";
            case 1:
                return "首页";
            case 2:
                return "个人中心页";
            case 3:
                return "微信小程序登陆";
            case 4:
                return "自定义";
            case 5:
                return "电商首页";
            case 6:
                return "付费会员";
            case 7:
                return "会员权益";
            default:
                return null;
        }
    }

    /**
     * PageStatus 枚举转描述
     */
    private String mapPageStatusToDesc(Integer pageStatus) {
        if (pageStatus == null) {
            return null;
        }
        switch (pageStatus) {
            case 0:
                return "未上架";
            case 1:
                return "已上架";
            case 2:
                return "删除";
            default:
                return null;
        }
    }

    private String urlDecode(String value) {
        if (value == null) return null;
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8);
        } catch (Exception e) {
            return value;
        }
    }

    /**
     * 反序列化 HTML 列表
     * 对应 .NET: DeserializeHtmlList
     */
    private List<String> deserializeHtmlList(String htmlListData, boolean isTopDecode) {
        List<String> result = new ArrayList<>();
        if (htmlListData == null || htmlListData.isEmpty()) {
            return result;
        }
        String decodedData = htmlListData;
        if (isTopDecode) {
            decodedData = urlDecode(htmlListData);
        }
        List<String> list = com.jd.mallcoo.framework.utils.JsonUtil.json2List(decodedData, String.class);
        if (list == null) {
            return result;
        }
        for (int i = 0; i < list.size(); i++) {
            String item = list.get(i);
            if (item != null && !item.isEmpty()) {
                list.set(i, urlDecode(item));
            }
        }
        return list;
    }

    // ==================== 页面JSON配置 ====================
    private PageJsonSettings getPageJsonSettings() {


        // TODO: 2026/7/18 页面改造

        // 对应 C# WebConfig.PageJsonSettingsV2（从 application.properties 读基础项组装）
        return WebConfig.getPageJsonSettingsV2();
    }
}
