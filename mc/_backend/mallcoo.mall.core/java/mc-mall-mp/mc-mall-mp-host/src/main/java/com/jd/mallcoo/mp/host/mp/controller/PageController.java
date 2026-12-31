package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.common.PlatForm;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.utils.Pager;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.dto.page.*;
import com.jd.mallcoo.mp.mp.contract.request.page.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.page.*;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageTemplateDataHelper;
import com.jd.mallcoo.mp.pojo.entity.picks.*;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.PageBuilder;

import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPage;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel.VPageDraft;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel.PageJsonSettings;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AppTemplete;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.CustomPageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.Attribute;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotos;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.FocusPhotosDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowDraft;
import com.jd.mallcoo.mp.pojo.entity.content.ArticleCategory;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageJsonDraft;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.PageApplyPlatform;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.*;
import java.util.Arrays;
import java.util.Collections;

/**
 * 页面控制器 - 老版页面管理
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.PageController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Page/")
@Tag(name = "页面管理")
public class PageController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PageController.class);

    // JSON路径配置
    private static final String DOT_JSON_FILE = "/Json/PageItemDotPath.json";
    private static final String EJS_JSON_FILE = "/Json/PageItemEjsPath.json";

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
    private PageMallRepo pageMallRepo;

    @Autowired
    private PageNewEditionMallRepo pageNewEditionMallRepo;

    @Autowired
    private PageTemplateDataHelper pageTemplateDataHelper;

    @Autowired
    private LiteAppClient liteAppClient;
    @Autowired
    private RowRepo rowRepo;

    @Autowired
    private RowDraftRepo rowDraftRepo;

    @Autowired
    private FocusPhotoRepo focusPhotoRepo;

    @Autowired
    private FocusPhotoDraftRepo focusPhotoDraftRepo;

    @Autowired
    private IndexPageRepo indexPageRepo;

    @Autowired
    private ArticleCategoryRepo articleCategoryRepo;

    @Autowired
    private PageJsonDraftRepo pageJsonDraftRepo;

    @Autowired
    private com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageService pageService;

    @Autowired
    private com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.PageBuilderService pageBuilderService;

    // ==================== 页面JSON配置 ====================
    private PageJsonSettings getPageJsonSettings() {
        PageJsonSettings settings = new PageJsonSettings();
        settings.setImageDomain("");
        settings.setNoImageSrc("");
        settings.setUcSiteDomain("");
        settings.setImgKoubei("");
        settings.setImgLoading("");
        return settings;
    }

    /**
     * V2 版 PageJsonSettings（V2 保存/发布服务要求 V2 命名空间下的类型）。
     * 与 PageV2Controller.getPageJsonSettings() 对齐，统一走 WebConfig.getPageJsonSettingsV2()
     * 从 application.properties 读取真实站点域名/图片域等，而非空串。
     */
    private com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings getPageJsonSettingsV2() {
        return com.jd.mallcoo.mp.mp.core.config.WebConfig.getPageJsonSettingsV2();
    }

    /**
     * 反序列化HTML列表
     * 对应.NET: DeserializeHtmlList
     */
    private List<String> deserializeHtmlList(String htmlListData, boolean isTopDecode) {
        if (htmlListData == null || htmlListData.isEmpty()) {
            return new ArrayList<>();
        }

        String decodedData = htmlListData;
        if (isTopDecode) {
            try {
                decodedData = URLDecoder.decode(htmlListData, "UTF-8");
            } catch (UnsupportedEncodingException e) {
                logger.error("URL解码失败", e);
            }
        }

        List<String> list = com.jd.mallcoo.framework.utils.JsonUtil.json2List(decodedData, String.class);
        if (list == null) {
            return new ArrayList<>();
        }

        for (int i = 0; i < list.size(); i++) {
            String item = list.get(i);
            if (item != null && !item.isEmpty()) {
                try {
                    list.set(i, URLDecoder.decode(item, "UTF-8"));
                } catch (UnsupportedEncodingException e) {
                    logger.error("URL解码失败", e);
                }
            }
        }
        return list;
    }

    private List<String> deserializeHtmlList(String htmlListData) {
        return deserializeHtmlList(htmlListData, false);
    }

    /**
     * 验证页面编辑参数
     */
    private void validPageEdit(Mall mall, Integer platForm, Integer pageType) {
        String err = "";
        if (mall == null) {
            err = "此商场不存在或已冻结";
        }
        if (platForm == null || platForm == 0) {
            err = "参数有误！(platForm)";
        }
        if (pageType == null || pageType == 0) {
            err = "参数有误！(pageType)";
        }

        if (!err.isEmpty()) {
            throw new RuntimeException(err);
        }
    }

    /**
     * 获取编辑Action名称
     */
    private String getEditAction(Integer platForm, Integer pageType) {
        String editAction = "";
        if (pageType != null && pageType == PageType.IndexPage.getCode()) {
            if (platForm != null && platForm == PlatForm.WeiXin.getCode()) {
                editAction = "IndexPageEdit";
            } else if (platForm != null && platForm == PlatForm.Ali.getCode()) {
                editAction = "AliIndexPageEdit";
            } else if (platForm != null && platForm == PlatForm.WeiXinMini.getCode()) {
                editAction = "WeixinMiniIndexPageEdit";
            }
        } else if (pageType != null && pageType == PageType.UCPage.getCode()) {
            editAction = "UserCenterSettingEdit";
        } else if (pageType != null && pageType == PageType.WxMiniLogin.getCode()) {
            editAction = "WxMiniLoginIndexPageEdit";
        }

        return editAction;
    }

    /**
     * 页面编辑
     *
     * @param request 页面编辑请求
     * @return 页面编辑响应
     */
    @GetMapping("PageEdit")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "页面编辑")
    public ApiResponse<PageEditResponse> pageEdit(@ModelAttribute PageEditRequest request) {
        Long mallID = request.getMallId();
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        Integer platForm = request.getPlatForm();
        Integer pageType = request.getPageType();
        Long id = request.getId();

        try {
            // 检查是否新版本页面（排除微信小程序登录页）
            if (!(platForm != null && platForm == PlatForm.WeiXinMini.getCode()
                    && pageType != null && pageType == PageType.WxMiniLogin.getCode())) {
                PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
                if (newEditionMall != null) {
                    PageEditResponse response = new PageEditResponse();
                    response.setMallID(mallID);
                    response.setIsNewEdition(true);
                    return ApiResponse.success(response);
                }
            }

            // 获取商场信息
            Mall mall = mallRepository.findById(mallID);
            validPageEdit(mall, platForm, pageType);

            PageEditResponse response = new PageEditResponse();
            response.setMallID(mallID);
            response.setMallName(mall != null ? mall.getName() : "");
            response.setPlatForm(platForm);
            response.setPageType(pageType);
            response.setEditAction(getEditAction(platForm, pageType));

            PageBuilder pageBuilder = new PageBuilder(mallID, userID, userName, getPageJsonSettings());

            // 线上数据 - 如果没有指定ID或ID为0，则准备新页面（对齐 C# ViewBag.OnlineModel）
            // 迁移至 V2 PageService.getPublishedPage：输出 PascalCase（@JsonProperty）对齐前端 pageedit.js
            if (id == null || id == 0) {
                response.setOnlineModel(JsonUtil.obj2String(
                        pageService.getPublishedPage(mallID, platForm, pageType)));
            }

            // 判断是否已设置AppID
            boolean isAppIdSetting = false;
            // WeixinMini 需设置 AppID；UCPage + Wei_XIN 也需设置
            if ((platForm != null && platForm == PlatForm.WeiXinMini.getCode())
                    || (pageType != null && pageType == PageType.UCPage.getCode()
                        && platForm != null && platForm == PlatForm.WeiXin.getCode())) {
                PageMall pageMall = pageMallRepo.findOneByMallID(mallID);
                if (pageMall != null) {
                    isAppIdSetting = true;
                }
            }
            response.setIsAppIdSetting(isAppIdSetting);

            // 草稿数据列表
            List<IndexPageDraft> draftList = indexPageDraftRepo.findListByMallIdAndPlatFormAndPageType(
                    mallID, platForm, pageType);
            List<DraftItemDto> draftItemDtoList = draftList.stream()
                    .map(draft -> {
                        DraftItemDto dto = new DraftItemDto();
                        dto.setId(draft.getId());
                        dto.setMallID(draft.getMallID());
                        dto.setPlatForm(draft.getPlatForm());
                        dto.setPageType(draft.getPageType());
                        dto.setSettingName(draft.getPageSettingName());
                        dto.setIsActive(draft.getIsActive());
                        dto.setStatus(draft.getStatus());
                        dto.setCreateTime(draft.getCreateTime());
                        dto.setUpdateTime(draft.getUpdateTime());
                        dto.setCreator(draft.getCreator());
                        dto.setUpdator(draft.getUpdator());
                        return dto;
                    })
                    .collect(Collectors.toList());
            response.setDraftList(draftItemDtoList);

            // 当前编辑的草稿数据（对齐 C# ViewBag.DraftModel）
            // 迁移至 V2 PageService.getDraftPage：输出 PascalCase（@JsonProperty）对齐前端 pageedit.js
            Long pageDraftID = 0L;
            if (id != null && id > 0) {
                com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.VPageDraft vPageDraft =
                        pageService.getDraftPage(mallID, id);
                if (vPageDraft == null) {
                    return ApiResponse.fail("参数有误");
                }
                response.setDraftModel(JsonUtil.obj2String(vPageDraft));
                pageDraftID = vPageDraft.getPage() != null ? vPageDraft.getPage().getId() : 0L;
            }
            response.setDraftID(pageDraftID);

            // 模板数据（对齐 C# GetNewTmplDatas(mallID, platForm, pageType)：模板项需带 PlatForm/PageType）
            List<?> newTemplate = pageTemplateDataHelper.getNewTemplate(mallID,
                    CommonEnum.getEnum(platForm, PlatForm.class),
                    CommonEnum.getEnum(pageType, PageType.class));
            response.setNewDataListJson(JsonUtil.obj2String(newTemplate));
            List<?> newPageTemplateDataList = pageTemplateDataHelper.getNewPageTemplateDataList(
                    mallID, CommonEnum.getEnum(platForm, PlatForm.class));
            response.setTemplateDataJson(JsonUtil.obj2String(newPageTemplateDataList));

            // 个人中心站点域名 / 是否可发布 / 草稿数量（对齐 mock）
            response.setUcSiteDomain(getPageJsonSettings().getUcSiteDomain());
            response.setIsCanPublish(true);
            response.setDraftCount(draftItemDtoList != null ? draftItemDtoList.size() : 0);

            // 应用模板列表（完整 AppTemplete 结构，含 RowConfig；rowedit.js selTmpl/getAppTempleteByID 读取）
            List<AppTemplete> appTempleteList = appTempleteRepo.findByStatusAndMallIDOrderByRankAsc(1, 0L);
            List<AppTemplateItemDto> appTemplateItemDtoList = appTempleteList.stream()
                    .map(template -> {
                        AppTemplateItemDto dto = new AppTemplateItemDto();
                        dto.setId(template.getId());
                        dto.setMallID(template.getMallID());
                        dto.setMallIDList(template.getMallIDList());
                        dto.setTemplateID(template.getTemplateID());
                        dto.setName(template.getName());
                        dto.setPhoto(template.getPhoto());
                        dto.setTmplClass(template.getTmplClass());
                        dto.setHtmlCode(template.getHtmlCode());
                        dto.setRowConfig(template.getRowConfig());
                        dto.setTypeList(template.getTypeList());
                        dto.setRowListType(template.getRowListType());
                        dto.setRank(template.getRank());
                        dto.setStatus(template.getStatus());
                        dto.setDesc(template.getDesc());
                        dto.setCreateTime(template.getCreateTime());
                        dto.setCreatorID(template.getCreatorID());
                        dto.setCreator(template.getCreator());
                        dto.setUpdateTime(template.getUpdateTime());
                        dto.setUpdatorID(template.getUpdatorID());
                        dto.setUpdator(template.getUpdator());
                        return dto;
                    })
                    .collect(Collectors.toList());
            response.setAppTempleteList(appTemplateItemDtoList);

            // 自定义组件源（对齐 C#: UsedForType==0 || UsedForType==pageType）
            List<CustomPageItem> srcCustomList = customPageItemRepo.findSrcCustomListByPageType(
                    mallID, pageType, 1);
            List<CustomPageItemDto> customPageItemDtoList = srcCustomList.stream()
                    .map(item -> {
                        CustomPageItemDto dto = new CustomPageItemDto();
                        dto.setId(item.getId());
                        dto.setName(item.getName());
                        dto.setUsedForType(item.getUsedForType());
                        dto.setStatus(item.getStatus());
                        dto.setHtml(item.getHtml());
                        dto.setJs(item.getJs());
                        dto.setCss(item.getCss());
                        return dto;
                    })
                    .collect(Collectors.toList());
            response.setCustomPageItems(customPageItemDtoList);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("页面编辑失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 保存页面配置
     *
     * @param request 页面保存请求
     * @return 保存结果
     */
    @PostMapping("PageDoEdit")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "保存页面配置")
    public LegacyResponse<Long> pageDoEdit(@ModelAttribute PageSaveRequest request) {
        try {
            // 仅验证不保存
            if (request.getIsValidate() != null && request.getIsValidate() == 1) {
                return LegacyResponse.success(0L);
            }

            // 前端 pageedit.js 以表单字段 mallID 传参；未带时回退到当前登录商场
            Long mallID = request.getMallID();
            if (mallID == null || mallID <= 0) {
                mallID = getCurrentMallId();
            }
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();
            String appId = request.getAppId();

            // 处理appId参数
            if ("undefined".equals(appId)) {
                appId = "";
            }

            boolean isPublish = request.getIsPublish() != null && request.getIsPublish() == 1;
            // 两个分支都返回 VPage（VPageDraft extends VPage），统一取 Page.Id 作为 data，对齐旧版 data = vPage.Page.ID
            com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel.VPage vPage;

            if (isPublish) {
                // 保存并发布（V1 逻辑，替代损坏的 V1 PageBuilder）
                // 对应 .NET PageController.PageDoEdit(isPublish=1) → PageBuilder.SaveAndPublish：
                // SaveDraft(isPublish=true) → PreparePage → VPage.Save → AddPageLog → PublishBuilder.Publish
                List<String> htmlList = deserializeHtmlList(request.getHtmlListData());
                String remark = request.getRemark();
                if (remark != null && !remark.trim().isEmpty()) {
                    remark = remark.replace("\r\n", "<br>").replace("\n", "<br>");
                }
                vPage = pageBuilderService.saveAndPublish(
                        request.getPageData(),
                        request.getStrPageItemList(),
                        request.getResListData(),
                        request.getRowResListData(),
                        request.getBottomResListData(),
                        request.getUserInfoResListData(),
                        htmlList,
                        remark,
                        mallID,
                        userID,
                        userName,
                        appId,
                        getPageJsonSettingsV2()
                );
            } else {
                // 仅保存草稿（V1 逻辑）
                // 对应 .NET PageController.PageDoEdit(isPublish=0) → PageBuilder.SaveDraft
                vPage = pageBuilderService.saveDraft(
                        request.getPageData(),
                        request.getStrPageItemList(),
                        request.getResListData(),
                        request.getRowResListData(),
                        request.getBottomResListData(),
                        request.getUserInfoResListData(),
                        false,
                        mallID,
                        userID,
                        userName,
                        appId
                );
            }

            // data = 草稿/发布页 ID，前端 pageedit.js doEdit() 用 res.data 作为 myReload 的 id
            Long draftID = vPage != null && vPage.getPage() != null ? vPage.getPage().getId() : 0L;
            return LegacyResponse.success(draftID);
        } catch (Exception ex) {
            logger.error("保存页面配置失败", ex);
            return LegacyResponse.fail(ex.getMessage());
        }
    }

    /**
     * 直接发布已有配置
     * @return 发布结果
     */
    @PostMapping("PageDoPublish")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "直接发布已有配置")
    public LegacyResponse<Long> pageDoPublish(@ModelAttribute PagePublishRequest request) {
        try {
            Long mallID = request.getMallID();
            Long id = request.getId();

            // 参数校验
            if (id == null || id <= 0) {
                return LegacyResponse.fail("id参数有误");
            }

            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            // 同步发布到其他平台的校验
            if (request.getSyncPlatForms() != null && !request.getSyncPlatForms().isEmpty()) {
                IndexPageDraft localModel = indexPageDraftRepo.getByIdAndStatusNot(id, 99);
                if (localModel == null) {
                    return LegacyResponse.fail("此配置不存在");
                }
                if (!mallID.equals(localModel.getMallID())) {
                    return LegacyResponse.fail("mallID与id参数不一致");
                }

                // 移除本地平台
                request.getSyncPlatForms().remove(localModel.getPlatForm());
                if (request.getSyncPlatForms().isEmpty()) {
                    return LegacyResponse.fail("syncPlatForms参数有误");
                }
            }

            if (request.getSyncPlatForms() == null || request.getSyncPlatForms().isEmpty()) {
                request.setSyncName(null);
            }

            // 读取草稿实体，获取 platForm/pageType（对齐 V1 PageBuilder 从草稿读取的逻辑）
            IndexPageDraft draftEntity = indexPageDraftRepo.getByIdAndStatusNot(id, 99);
            if (draftEntity == null) {
                return LegacyResponse.fail("此配置不存在");
            }
            if (!mallID.equals(draftEntity.getMallID())) {
                return LegacyResponse.fail("mallID与id参数不一致");
            }
            Integer platForm = draftEntity.getPlatForm();
            Integer pageType = draftEntity.getPageType();

            List<String> htmlList = deserializeHtmlList(request.getHtmlListData(), true);

            // 发布当前配置（对齐 PageV2Controller.pageDoPublish 使用 pageBuilderService.publishV2）
            pageBuilderService.publishV2(mallID, id, null, platForm, pageType,
                    request.getSyncName(), request.getAppId(), userID, userName,
                    htmlList, getPageJsonSettingsV2());

            // 同步发布到其他平台
            if (request.getSyncPlatForms() != null && !request.getSyncPlatForms().isEmpty()
                    && request.getSyncName() != null && !request.getSyncName().isEmpty()) {
                // 去重
                List<Integer> distinctPlatForms = new ArrayList<>(new HashSet<>(request.getSyncPlatForms()));

                for (Integer syncPlatForm : distinctPlatForms) {
                    // 复制草稿到目标平台并发布
                    pageBuilderService.copyAndPublishV2(mallID, id, request.getSyncName(),
                            syncPlatForm, pageType, request.getAppId(), userID, userName,
                            htmlList, getPageJsonSettingsV2());
                }
            }

            // data = 发布ID，前端 pageedit.js doPublish() success 后 myReload(1) 回列表
            return LegacyResponse.success(id);
        } catch (Exception ex) {
            logger.error("直接发布已有配置失败", ex);
            return LegacyResponse.fail(ex.toString());
        }
    }

    /**
     * 删除页面配置
     *
     * @param id 配置ID
     * @return 删除结果
     */
    @PostMapping("PageDoDelete")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "删除页面配置")
    public LegacyResponse<Void> pageDoDelete(@RequestParam("id") Long id) {

        if (id == null || id <= 0) {
            return LegacyResponse.fail("id参数有误");
        }

        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();

        try {
            // 先判断是否存在（未删除），不存在报错
            IndexPageDraft draft = indexPageDraftRepo.getByIdAndStatusNot(id, Status.Deleted.getCode());
            if (draft == null) {
                return LegacyResponse.fail("配置不存在");
            }
            // 然后删除（软删除）
            indexPageDraftRepo.deleteById(id, userName, userID);
            return LegacyResponse.success();
        } catch (Exception ex) {
            logger.error("删除页面配置失败", ex);
            return LegacyResponse.fail(ex.getMessage());
        }
    }

    /**
     * 复制草稿配置
     *
     * @param request 页面复制请求
     * @return 复制结果
     */
    @PostMapping("DoCopy")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "复制草稿配置")
    public LegacyResponse<Void> doCopy(@ModelAttribute PageCopyRequest request) {
        try {
            Long mallID = request.getMallID();
            Long id = request.getId();

            // 检查是否新版本页面
            PageNewEditionMall newEditionMall = pageNewEditionMallRepo.findOneByMallID(mallID);
            if (newEditionMall != null) {
                return LegacyResponse.fail("页面管理已升级请在升级页处理");
            }

            // 验证当前登录商场
            Long sMallID = getCurrentMallId();
            if (!mallID.equals(sMallID)) {
                return LegacyResponse.fail("mallID参数有误");
            }

            if (id == null || id <= 0) {
                return LegacyResponse.fail("id参数有误");
            }

            if (request.getSettingName() == null || request.getSettingName().trim().isEmpty()) {
                return LegacyResponse.fail("请填写配置名称");
            }

            if (request.getPlatForms() == null || request.getPlatForms().isEmpty()) {
                return LegacyResponse.fail("请选择要复制到的平台");
            }

            // 去重
            List<Integer> tPlatForms = new ArrayList<>(new HashSet<>(request.getPlatForms()));

            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            PageBuilder pageBuilder = new PageBuilder(mallID, userID, userName, getPageJsonSettings(), request.getAppId());

            // 转换为PlatForm枚举列表
            List<com.jd.mallcoo.mp.common.enums.common.PlatForm> platFormList = new ArrayList<>();
            for (Integer pf : tPlatForms) {
                platFormList.add(CommonEnum.getEnum(pf, PlatForm.class));
            }

            pageBuilder.copyAndSaveDraft(mallID, id, request.getSettingName(), platFormList);
            return LegacyResponse.success();
        } catch (Exception ex) {
            logger.error("复制草稿配置失败", ex);
            return LegacyResponse.fail(ex.getMessage());
        }
    }

    /**
     * 页面草稿列表视图
     *
     * @param request 页面列表查询请求
     * @return 列表数据
     */
    @PostMapping("PageListView")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "页面草稿列表视图")
    public ApiResponse<Pager<PageDraftListItemDto>> pageListView(@ModelAttribute PageListRequest request) {
        try {
            Long mallID = request.getMallID();
            Integer platForm = request.getPlatForm();
            Integer pageType = request.getPageType();

            // 设置分页参数
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 10;

            // 查询草稿列表
            List<IndexPageDraft> draftList = indexPageDraftRepo
                .findListByMallIdAndPlatFormAndPageType(
                    mallID, platForm, pageType);

            // 计算总数
            long totalCount = draftList != null ? draftList.size() : 0;

            // 手动分页
            int fromIndex = (pageIndex - 1) * pageSize;
            int toIndex = Math.min(fromIndex + pageSize, (int) totalCount);
            List<IndexPageDraft> pageList = (fromIndex < totalCount)
                ? draftList.subList(fromIndex, toIndex)
                : new ArrayList<>();

            // 查询是否存在 PageJson 草稿（用于展示复制地址）
            List<Long> pageIdList = pageList != null
                    ? pageList.stream().map(IndexPageDraft::getId).collect(Collectors.toList())
                    : new ArrayList<>();
            Set<Long> hasJsonDraftPageIds = (pageIdList.isEmpty())
                    ? new HashSet<>()
                    : pageJsonDraftRepo.findByMallIDAndPageIDIn(mallID, pageIdList).stream()
                        .map(PageJsonDraft::getPageId).collect(Collectors.toSet());

            // 转换为DTO列表
            List<PageDraftListItemDto> list = new ArrayList<>();
            if (pageList != null) {
                for (IndexPageDraft draft : pageList) {
                    PageDraftListItemDto item = new PageDraftListItemDto();
                    item.setId(draft.getId());
                    item.setMallID(draft.getMallID());
                    item.setAppId(draft.getAppId());
                    item.setPlatForm(draft.getPlatForm());
                    item.setPlatFormDesc(mapPlatFormToDesc(draft.getPlatForm()));
                    item.setPageType(draft.getPageType());
                    item.setPageTypeDesc(mapPageTypeToDesc(draft.getPageType()));
                    item.setPageSettingName(draft.getPageSettingName());
                    item.setPageDesc(draft.getPageDesc());
                    item.setIsActive(draft.getIsActive());
                    item.setStatus(draft.getStatus());
                    item.setStatusDesc(mapStatusToDesc(draft.getStatus()));
                    item.setVerson(draft.getVerson());
                    item.setPublishState(draft.getPublishState());
                    item.setPublishStateDesc(mapPublishStateToDesc(draft.getPublishState()));
                    item.setCreateTime(draft.getCreateTime());
                    item.setUpdateTime(draft.getUpdateTime());
                    item.setCreator(draft.getCreator());
                    item.setUpdator(draft.getUpdator());
                    // 是否存在 PageJson 草稿
                    item.setHasJsonDraft(hasJsonDraftPageIds.contains(draft.getId()));

                    // 检查是否包含H5（PlatForm=WeiXin/Ali 且 (PageType=IndexPage 或 (PageType=UCPage 且 AppID为空))）
                    item.setIsContainsH5(0);
                    if (draft.getPageApplyPlatformList() != null) {
                        for (PageApplyPlatform apply : draft.getPageApplyPlatformList()) {
                            Integer pf = apply.getPlatForm();
                            Integer pt = apply.getPageType();
                            String appId = apply.getAppID();
                            if (pf != null && (pf == 1 || pf == 2)
                                    && pt != null
                                    && (pt == 1 || (pt == 2 && (appId == null || appId.isEmpty())))) {
                                item.setIsContainsH5(1);
                                break;
                            }
                        }
                    }

                    // 应用列表转换
                    List<PageApplyPlatformDto> applyPlatformDtoList = new ArrayList<>();
                    List<String> applyToPublish = new ArrayList<>();
                    List<String> applyToNotPublish = new ArrayList<>();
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

                            // 已发布/未发布应用字符串
                            Integer pt = apply.getPageType();
                            Integer status = apply.getPageStatus();
                            if (pt != null && (pt == 1 || pt == 2)) {
                                String applyStr = getApplyToString(apply.getPlatForm(), apply.getAppID(), null);
                                if (status != null && status == 1) {
                                    applyToPublish.add(applyStr);
                                } else if (status != null && status == 0) {
                                    applyToNotPublish.add(applyStr);
                                }
                            }
                        }
                    }
                    item.setPageApplyPlatformList(applyPlatformDtoList);
                    item.setApplyToPublish(applyToPublish);
                    item.setApplyToNotPublish(applyToNotPublish);

                    list.add(item);
                }
            }

            // 构建分页响应（Pager 字段为 PageIndex/PageSize/TotalCount/Data，对齐 mock）
            Pager<PageDraftListItemDto> pager = new Pager<>(pageIndex, pageSize, totalCount, list);
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("查询页面草稿列表失败", ex);
            return ApiResponse.fail("查询失败：" + ex.getMessage());
        }
    }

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
     * Status 枚举转描述
     */
    private String mapStatusToDesc(Integer status) {
        if (status == null) {
            return null;
        }
        switch (status) {
            case 0:
                return "正常";
            case 99:
                return "删除";
            default:
                return null;
        }
    }

    /**
     * PublishState 枚举转描述
     */
    private String mapPublishStateToDesc(Integer publishState) {
        if (publishState == null) {
            return null;
        }
        switch (publishState) {
            case 0:
                return "未发布";
            case 1:
                return "已发布";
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

    /**
     * 应用到文字转换，对齐 C# PageController
     */
    private String getApplyToString(Integer platForm, String appId, List<?> appletList) {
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
                return "微信小程序(" + appId + ")";
            case 12: // AliPayMini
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
     * 配置历史列表视图
     *
     * @param request 页面列表查询请求
     * @return 历史列表
     */
    @PostMapping("PageLogListView")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "配置历史列表视图")
    public ApiResponse<Pager<PageLogListItemDto>> pageLogListView(@ModelAttribute PageListRequest request) {
        try {
            // 构建查询条件
            IndexPageLogQueryCondition condition = IndexPageLogQueryCondition.builder()
                    .mallID(request.getMallID())
                    .platForm(request.getPlatForm())
                    .pageType(request.getPageType())
                    .sortField(request.getSf())
                    .sortDirection(request.getSd())
                    .pageIndex(request.getPageIndex())
                    .pageSize(request.getPageSize());

            // 设置分页参数
            int pageIndex = condition.getPageIndex() != null ? condition.getPageIndex() : 1;
            int pageSize = condition.getPageSize() != null ? condition.getPageSize() : 10;

            // 查询历史记录列表
            long totalCount = indexPageLogRepo.countByCondition(condition);

            if (totalCount == 0) {
                return ApiResponse.success(new Pager<>(pageIndex, pageSize, 0, new ArrayList<>()));
            }

            List<IndexPageLog> logList = indexPageLogRepo.findListByCondition(condition);

            List<PageLogListItemDto> list = new ArrayList<>();
            if (logList != null) {
                for (IndexPageLog log : logList) {
                    PageLogListItemDto item = new PageLogListItemDto();
                    item.setPageSettingName(log.getPageSettingName());
                    item.setUpdateTime(log.getUpdateTime());
                    item.setCreator(log.getCreator());
                    item.setUpdator(log.getUpdator());
                    item.setRemark(log.getRemark());
                    list.add(item);
                }
            }

            Pager<PageLogListItemDto> pager = new Pager<>(pageIndex, pageSize, totalCount, list);
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("查询页面历史记录失败", ex);
            return ApiResponse.fail("查询失败：" + ex.getMessage());
        }
    }

    /**
     * 个人中心配置历史列表视图
     * 对应C#: UcPageLogList - 调用PageLogListView
     */
    @PostMapping("UcPageLogListView")
    @CheckPermission(Permission.USER_CENTER_SETTING)
    @Operation(summary = "个人中心配置历史列表视图")
    public ApiResponse<Pager<PageLogListItemDto>> ucPageLogListView(
            @ModelAttribute PageListRequest request) {
        // 个人中心固定使用 WeiXin 平台和 UCPage 类型
        request.setPlatForm(1);  // PlatForm.WeiXin
        request.setPageType(2);  // PageType.UCPage
        return pageLogListView(request);
    }

    /**
     * 是否已存在配置名称
     *
     * @param mallID   商场ID
     * @param id       配置ID
     * @param name     配置名称
     * @param platForm 平台
     * @param pageType 页面类型
     * @return 是否存在
     */
    @PostMapping("ExistsPageSettingName")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "是否已存在配置名称")
    public LegacyResponse<PageNameCheckResponse> existsPageSettingName(
            @RequestParam(name = "MallID") Long mallID,
            @RequestParam(name = "ID") Long id,
            @RequestParam(name = "name") String name,
            @RequestParam(name = "platForm") Integer platForm,
            @RequestParam(name = "pageType") Integer pageType) {
        try {
            boolean isExists = indexPageDraftRepo.existsByName(mallID, id, name, platForm, pageType);
            // 前端 pageedit.js 读取 res.data.exists（对象字段），故 data 必须是 {exists:bool}
            return LegacyResponse.success(PageNameCheckResponse.of(isExists));
        } catch (Exception ex) {
            logger.error("检查配置名是否存在失败", ex);
            return LegacyResponse.fail("检查失败：" + ex.getMessage());
        }
    }

    /**
     * 是否已存在配置名称（批量）
     *
     * @param mallID    商场ID
     * @param id        配置ID
     * @param name      配置名称
     * @param platForms 平台列表
     * @param pageType  页面类型
     * @return 是否存在
     */
    @PostMapping("ExistsPageSettingNames")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "是否已存在配置名称（批量）")
    public LegacyResponse<Boolean> existsPageSettingNames(
            @RequestParam(name = "MallID") Long mallID,
            @RequestParam(name = "ID") Long id,
            @RequestParam(name = "name") String name,
            @RequestParam(name = "platForms") List<Integer> platForms,
            @RequestParam(name = "pageType") Integer pageType) {
        try {
            // 前端 pageedit.js existsByNames() 读取 res.data 作为布尔值（flag = res.data）
            boolean isExists = indexPageDraftRepo.existsByName(mallID, id, name, platForms, pageType);
            return LegacyResponse.success(isExists);
        } catch (Exception ex) {
            logger.error("检查配置名是否存在失败", ex);
            return LegacyResponse.fail("检查失败：" + ex.getMessage());
        }
    }

    /**
     * 获取页面默认配置数据
     *
     * @param request 获取默认数据请求
     * @return 默认配置
     */
    @PostMapping("GetPageDataDefault")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "获取页面默认配置数据")
    public ApiResponse<PageDefaultDataResponse> getPageDataDefault(@ModelAttribute GetPageDataDefaultRequest request) {
        try {
            Long mallID = request.getMallID();
            Integer platForm = request.getPlatForm();
            Integer pageType = request.getPageType();

            // 获取默认配置数据
            Object defaultData = pageTemplateDataHelper.getPageDataDefault(mallID,
                   CommonEnum.getEnum(platForm, PlatForm.class),
                    CommonEnum.getEnum(pageType, PageType.class));

            PageDefaultDataResponse response = new PageDefaultDataResponse();
            if (defaultData != null) {
                response.setPageData(JsonUtil.obj2String(defaultData));
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面默认配置失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取页面草稿数据
     *
     * @param request 获取草稿数据请求
     * @return 草稿数据
     */
    @GetMapping("GetPageDraftData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "获取页面草稿数据")
    public ApiResponse<PageDraftDataResponse> getPageDraftData(@ModelAttribute GetPageDraftDataRequest request) {
        try {
            Long id = request.getId();
            Integer platForm = request.getPlatForm();
            Long mallID = getCurrentMallId();
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();

            // 使用 PageBuilder 准备草稿数据
            PageBuilder pageBuilder = new PageBuilder(mallID, userID, userName, getPageJsonSettings());
            VPage vPageDraft = pageBuilder.preparePageDraft(mallID,id,false);

            PageDraftDataResponse response = new PageDraftDataResponse();
            if (vPageDraft != null && vPageDraft.getPage() != null) {
                response.setDraftId(vPageDraft.getPage().getId());
                response.setDraftData(JsonUtil.obj2String(vPageDraft));
                response.setSettingName(vPageDraft.getPage().getPageSettingName());
                response.setPageType(vPageDraft.getPage().getPageType());
                response.setUpdateTime(vPageDraft.getPage().getUpdateTime());
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面草稿数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    // ========== 首页配置 ==========

    @GetMapping("IndexPageEdit")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "首页配置编辑")
    public ApiResponse<PageEditResponse> indexPageEdit(@RequestParam(required = false) Long id) {
        PageEditRequest request = new PageEditRequest();
        request.setId(id);
        request.setPlatForm(PlatForm.WeiXin.getCode());
        request.setPageType(PageType.IndexPage.getCode());
        return pageEdit(request);
    }

    @GetMapping("AliIndexPageEdit")
    @CheckPermission(Permission.ALI_INDEX_PAGE)
    @Operation(summary = "阿里首页配置编辑")
    public ApiResponse<PageEditResponse> aliIndexPageEdit(@RequestParam(required = false) Long id) {
        PageEditRequest request = new PageEditRequest();
        request.setId(id);
        request.setPlatForm(PlatForm.Ali.getCode());
        request.setPageType(PageType.IndexPage.getCode());
        return pageEdit(request);
    }

    @GetMapping("WeixinMiniIndexPageEdit")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "微信小程序首页配置编辑")
    public ApiResponse<PageEditResponse> weixinMiniIndexPageEdit(@RequestParam(required = false) Long id) {
        PageEditRequest request = new PageEditRequest();
        request.setId(id);
        request.setPlatForm(PlatForm.WeiXinMini.getCode());
        request.setPageType(PageType.IndexPage.getCode());
        return pageEdit(request);
    }

    @GetMapping("WxMiniLoginIndexPageEdit")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "微信小程序登录页配置编辑")
    public ApiResponse<PageEditResponse> wxMiniLoginIndexPageEdit(@RequestParam(required = false,name = "id") Long id, @RequestParam("mallID") Long mallId) {
        PageEditRequest request = new PageEditRequest();
        request.setId(id);
        request.setMallId(mallId);
        request.setPlatForm(PlatForm.WeiXinMini.getCode());
        request.setPageType(PageType.WxMiniLogin.getCode());
        return pageEdit(request);
    }

    // ========== 个人中心 ==========

    @GetMapping("UserCenterSettingEdit")
    @CheckPermission(Permission.USER_CENTER_SETTING)
    @Operation(summary = "个人中心配置编辑")
    public ApiResponse<PageEditResponse> userCenterSettingEdit(
            @RequestParam(required = false) Long id,
            @RequestParam(defaultValue = "1") Integer platForm) {
        PageEditRequest request = new PageEditRequest();
        request.setId(id);
        request.setPlatForm(platForm);
        request.setPageType(PageType.UCPage.getCode());
        return pageEdit(request);
    }

    // ========== Cache检查接口 ==========

    @GetMapping("GetPageCache")
    @Operation(summary = "获取页面缓存")
    public ApiResponse<PageCacheResponse> getPageCache(
            @RequestParam Long mallID,
            @RequestParam(defaultValue = "1") Integer platForm,
            @RequestParam(defaultValue = "1") Integer pageType,
            @RequestParam(defaultValue = "") String appId) {
        try {
            PageCacheResponse response = new PageCacheResponse();
            // 构建页面并使用PageBuilder获取缓存数据
            PageBuilder pageBuilder = new PageBuilder(mallID, 0L, "", getPageJsonSettings());
            VPage vPage = pageBuilder.preparePage(mallID, CommonEnum.getEnum(platForm, PlatForm.class), CommonEnum.getEnum(pageType, PageType.class));
            if (vPage != null && vPage.getPage() != null) {
                response.setCacheValid(true);
                response.setCacheData(JsonUtil.obj2String(vPage));
                response.setCacheTimestamp(System.currentTimeMillis());
                response.setCacheVersion("1.0");
            } else {
                response.setCacheValid(false);
            }
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    @GetMapping("GetUcPageCache")
    @Operation(summary = "获取个人中心页面缓存")
    public ApiResponse<PageCacheResponse> getUcPageCache(@RequestParam Long mallID) {
        return getPageCache(mallID, 1, 2, "");
    }

    @GetMapping("GetPageJsonCache")
    @Operation(summary = "获取页面JSON缓存")
    public ApiResponse<PageCacheResponse> getPageJsonCache(
            @RequestParam Long mallID,
            @RequestParam(defaultValue = "1") Integer platForm,
            @RequestParam(defaultValue = "1") Integer pageType) {
        try {
            PageCacheResponse response = new PageCacheResponse();
            // 使用PageBuilder获取页面JSON数据
            PageBuilder pageBuilder = new PageBuilder(mallID, 0L, "", getPageJsonSettings());
            VPage vPage = pageBuilder.preparePage(mallID,  CommonEnum.getEnum(platForm, PlatForm.class), CommonEnum.getEnum(pageType, PageType.class));
            if (vPage != null && vPage.getPage() != null) {
                response.setCacheValid(true);
                response.setCacheData(JsonUtil.obj2String(vPage.getPage()));
                response.setCacheTimestamp(System.currentTimeMillis());
                response.setCacheVersion("json-1.0");
            } else {
                response.setCacheValid(false);
            }
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    // ========== 初始化接口 ==========

    @PostMapping("InitPageJson")
    @Operation(summary = "初始化页面JSON")
    public ApiResponse<InitPageJsonResponse> initPageJson(@RequestParam(required = false) Long mallID) {
        InitPageJsonResponse response = new InitPageJsonResponse();
        List<String> logList = new ArrayList<>();

        logList.add("-----BEGIN-----");
        try {
            if (mallID != null) {
                // 初始化指定商场的页面JSON数据
                Long userID = getCurrentUserId();
                String userName = getCurrentUserName();
                PageBuilder pageBuilder = new PageBuilder(mallID, userID, userName, getPageJsonSettings());

                // 为常见平台类型初始化页面
                int[] platforms = {1, 2, 3}; // WeiXin, AliPay, WeixinMini
                int[] pageTypes = {1, 2};    // IndexPage, UCPage

                for (int platForm : platforms) {
                    for (int pageType : pageTypes) {
                        try {
                            VPage vPage = pageBuilder.preparePage(mallID,  CommonEnum.getEnum(platForm, PlatForm.class), CommonEnum.getEnum(pageType, PageType.class));
                            if (vPage != null) {
                                logList.add(String.format("初始化商场[%d]平台[%d]页面类型[%d]成功", mallID, platForm, pageType));
                            }
                        } catch (Exception e) {
                            logList.add(String.format("初始化商场[%d]平台[%d]页面类型[%d]失败: %s", mallID, platForm, pageType, e.getMessage()));
                        }
                    }
                }
            } else {
                logList.add("未指定mallID，跳过初始化");
            }
        } catch (Exception ex) {
            logList.add("初始化异常: " + ex.getMessage());
        }
        logList.add("-----END-----");

        response.setLogList(logList);
        return ApiResponse.success(response);
    }

    // ========== 内容管理 ==========

    @GetMapping("GetContentCategory")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "获取内容管理分类")
    public List<ContentCategoryListItemDto> getContentCategory(
            @RequestParam(defaultValue = "0",name = "parentId") Long parentId,@RequestParam("mallID") Long mallId) {
        try {

            // 直接查询数据库获取分类列表
            List<ArticleCategory> data = articleCategoryRepo.findListByMallIdAndStatusAndParentIdAndIsHide(mallId, 1, parentId, false);

            // 当 parentId == 0 且有数据时，获取第一个分类的子分类
            if (parentId == 0 && data != null && !data.isEmpty()) {
                ArticleCategory firstCategory = data.get(0);
                data = articleCategoryRepo.findListByMallIdAndStatusAndParentIdAndIsHide(mallId, 1, firstCategory.getId(), false);
            }

            List<ContentCategoryListItemDto> categories = new ArrayList<>();

            if (data != null) {
                for (ArticleCategory item : data) {
                    ContentCategoryListItemDto dto = new ContentCategoryListItemDto();
                    dto.setId(item.getId());
                    dto.setName(item.getTitle());
                    dto.setParentId(item.getParentID());
                    dto.setSort(item.getSortNum());
                    categories.add(dto);
                }
            }

            return categories;
        } catch (Exception ex) {
            logger.error("获取内容分类失败", ex);
            // 返回空列表，保持兼容性
            return new ArrayList<>();
        }
    }

    // ========== PageMall管理 ==========

    @PostMapping("PageMallAdd")
    @Operation(summary = "添加PageMall")
    public ApiResponse<String> pageMallAdd(@RequestParam Long mallId) {
        try {
            // 检查是否已存在
            PageMall existing = pageMallRepo.findOneByMallID(mallId);
            if (existing != null) {
                return ApiResponse.success("PageMall已存在，无需重复添加");
            }

            // 创建新的PageMall记录
            PageMall pageMall = new PageMall();
            pageMall.setMallID(mallId);
            pageMallRepo.save(pageMall);

            return ApiResponse.success("添加成功");
        } catch (Exception ex) {
            logger.error("添加PageMall失败", ex);
            return ApiResponse.fail("添加失败: " + ex.getMessage());
        }
    }

    @PostMapping("PageMallDelete")
    @Operation(summary = "删除PageMall")
    public ApiResponse<String> pageMallDelete(@RequestParam Long mallId) {
        try {
            PageMall pageMall = pageMallRepo.findOneByMallID(mallId);
            if (pageMall != null) {
                pageMallRepo.deleteOne(pageMall.getId());
                return ApiResponse.success("删除成功");
            } else {
                return ApiResponse.success("PageMall不存在");
            }
        } catch (Exception ex) {
            logger.error("删除PageMall失败", ex);
            return ApiResponse.fail("删除失败: " + ex.getMessage());
        }
    }

    // ========== 数据刷新接口 ==========

    @PostMapping("InitPageRowOldData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "刷新Row老数据")
    public ApiResponse<InitDataResponse> initPageRowOldData(
            @RequestParam(defaultValue = "1") int type,
            @RequestParam(required = false) Long mallId,
            @RequestParam(defaultValue = "true") boolean isMiss) {
        // 内部用户权限检查
        if (!isInnerUser()) {
            return null;
        }

        List<Long> mallIds = getMallIds(type, mallId);
        String errMsg = "";
        boolean isSuccess = true;
        List<String> logsList = new ArrayList<>();
        logsList.add("-----Begin-----");
        logsList.add(String.format("-----Type:%d-----", type));

        try {
            if (type == 1) {
                List<Row> rows = rowRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("TemplateID").nin(rowTemplatIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), Row.class);
                if (isMiss) {
                    java.time.LocalDateTime cutoffDate = java.time.LocalDateTime.of(2019, 10, 18, 9, 0, 0);
                    rows = rows.stream()
                        .filter(o -> o.getUpdateTime() != null && o.getUpdateTime().isBefore(cutoffDate))
                        .collect(java.util.stream.Collectors.toList());
                }
                List<String> list = initRow(rows);
                logsList.addAll(list);
            } else {
                List<RowDraft> rows = rowDraftRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("TemplateID").nin(rowTemplatIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), RowDraft.class);
                if (isMiss) {
                    java.time.LocalDateTime cutoffDate = java.time.LocalDateTime.of(2019, 10, 18, 9, 0, 0);
                    rows = rows.stream()
                        .filter(o -> o.getUpdateTime() != null && o.getUpdateTime().isBefore(cutoffDate))
                        .collect(java.util.stream.Collectors.toList());
                }
                List<String> list = initRow(rows);
                logsList.addAll(list);
            }
        } catch (Exception ex) {
            isSuccess = false;
            errMsg = ex.getMessage();
        }
        logsList.add("-------End------");

        InitDataResponse response = new InitDataResponse();
        response.setIsSuccess(isSuccess);
        response.setErrMsg(errMsg);
        response.setData(logsList);
        return ApiResponse.success(response);
    }

    @PostMapping("InitRowNewData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "修改滚屏组件数据")
    public ApiResponse<InitDataResponse> initRowNewData(
            @RequestParam(defaultValue = "1") int type,
            @RequestParam(defaultValue = "0") int status,
            @RequestParam(required = false) Long mallId) {
        // 内部用户权限检查
        if (!isInnerUser()) {
            return null;
        }

        List<Long> mallIds = getMallIds(type, mallId);
        String errMsg = "";
        boolean isSuccess = true;
        List<String> logsList = new ArrayList<>();
        logsList.add("-----Begin-----");
        logsList.add(String.format("-----Type:%d-----", type));

        try {
            if (type == 1) {
                List<Row> rows = rowRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("TemplateID").in(rowTemplatIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), Row.class);
                List<String> list = initRow(rows, status);
                logsList.addAll(list);
            } else {
                List<RowDraft> rows = rowDraftRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("TemplateID").in(rowTemplatIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), RowDraft.class);
                List<String> list = initRow(rows, status);
                logsList.addAll(list);
            }
        } catch (Exception ex) {
            isSuccess = false;
            errMsg = ex.getMessage();
        }
        logsList.add("-------End------");

        InitDataResponse response = new InitDataResponse();
        response.setIsSuccess(isSuccess);
        response.setErrMsg(errMsg);
        response.setData(logsList);
        return ApiResponse.success(response);
    }

    @PostMapping("InitPageFPhotoOldData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "刷新滚屏模块数据")
    public ApiResponse<InitDataResponse> initPageFPhotoOldData(
            @RequestParam(defaultValue = "1") int type,
            @RequestParam(required = false) Long mallId) {
        // 内部用户权限检查
        if (!isInnerUser()) {
            return null;
        }

        List<Long> mallIds = getMallIds(type, mallId);
        String errMsg = "";
        boolean isSuccess = true;
        List<String> logsList = new ArrayList<>();
        logsList.add("-----Begin-----");
        logsList.add(String.format("-----Type:%d-----", type));

        try {
            if (type == 1) {
                List<FocusPhotos> rows = focusPhotoRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), FocusPhotos.class);
                List<String> list = initFPhoto(rows);
                logsList.addAll(list);
            } else {
                List<FocusPhotosDraft> rows = focusPhotoDraftRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), FocusPhotosDraft.class);
                List<String> list = initFPhoto(rows);
                logsList.addAll(list);
            }
        } catch (Exception ex) {
            isSuccess = false;
            errMsg = ex.getMessage();
        }
        logsList.add("-------End------");

        InitDataResponse response = new InitDataResponse();
        response.setIsSuccess(isSuccess);
        response.setErrMsg(errMsg);
        response.setData(logsList);
        return ApiResponse.success(response);
    }

    @PostMapping("InitSpecRowData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "修改图文滚动模板组件数据")
    public ApiResponse<InitDataResponse> initSpecRowData(
            @RequestParam(defaultValue = "1") int type,
            @RequestParam(required = false) Long mallId) {
        // 内部用户权限检查
        if (!isInnerUser()) {
            return null;
        }

        List<Long> mallIds = getMallIds(type, mallId);
        String errMsg = "";
        boolean isSuccess = true;
        List<String> logsList = new ArrayList<>();
        logsList.add("-----Begin-----");
        logsList.add(String.format("-----Type:%d-----", type));

        try {
            if (type == 1) {
                List<Row> rows = rowRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("TemplateID").is(118L)
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), Row.class);
                List<String> list = initSpecRow(rows);
                logsList.addAll(list);
            } else {
                List<RowDraft> rows = rowDraftRepo.getMongoTemplate().find(
                    org.springframework.data.mongodb.core.query.Query.query(
                        org.springframework.data.mongodb.core.query.Criteria.where("MallID").in(mallIds)
                            .and("PlatForm").is(3) // PlatForm.WeixinMini = 3
                            .and("TemplateID").is(118L)
                            .and("Status").ne(99) // Status.Deleted = 99
                    ), RowDraft.class);
                List<String> list = initSpecRow(rows);
                logsList.addAll(list);
            }
        } catch (Exception ex) {
            isSuccess = false;
            errMsg = ex.getMessage();
        }
        logsList.add("-------End------");

        InitDataResponse response = new InitDataResponse();
        response.setIsSuccess(isSuccess);
        response.setErrMsg(errMsg);
        response.setData(logsList);
        return ApiResponse.success(response);
    }

    @PostMapping("InitPageJsonOldData")
    @CheckPermission(Permission.INDEX_PAGE)
    @Operation(summary = "刷新页面总配置表")
    public ApiResponse<InitDataResponse> initPageJsonOldData(@RequestParam(required = false) Long mallId) {
        // 内部用户权限检查
        if (!isInnerUser()) {
            return null;
        }

        String errMsg = "";
        boolean isSuccess = true;
        List<String> logsList = new ArrayList<>();

        try {
            List<Long> mallIds = getMallIds(3, mallId);

            logsList.add("-----Begin-----");
            for (Long item : mallIds) {
                initPageJsonOne(item, 3, 1); // PlatForm.WeixinMini = 3, PageType.IndexPage = 1
                logsList.add(String.format("-------MallID:%d-------", item));
            }
        } catch (Exception ex) {
            isSuccess = false;
            errMsg = ex.getMessage();
        }
        logsList.add("-------End------");

        InitDataResponse response = new InitDataResponse();
        response.setIsSuccess(isSuccess);
        response.setErrMsg(errMsg);
        response.setData(logsList);
        return ApiResponse.success(response);
    }

    // ========== 商场展示 ==========

    @GetMapping("MallShow")
    @Operation(summary = "获取商场所属集团下所有有效商场")
    public ApiResponse<MallShowResponse> mallShow(
            @RequestParam Long mallID,
            @RequestParam Long id) {
        MallShowResponse response = new MallShowResponse();
        List<MallListItemDto> canSelMallList = new ArrayList<>();
        List<Long> selectedMallIdList = new ArrayList<>();

        try {
            // 获取当前商场信息
            Mall currentMall = mallRepository.findById(mallID);
            if (currentMall != null) {
                Long groupID = currentMall.getGroupID();

                // 查询同集团下的所有有效商场
                // 这里简化实现，实际应该根据GroupID查询
                MallListItemDto currentMallDto = new MallListItemDto();
                currentMallDto.setId(currentMall.getId());
                currentMallDto.setName(currentMall.getName());
                currentMallDto.setLogo(currentMall.getLogo());
                currentMallDto.setAddress(currentMall.getAddress());
                canSelMallList.add(currentMallDto);

                // 如果传入了id，添加到已选列表
                if (id != null && id > 0) {
                    selectedMallIdList.add(id);
                }
            }
        } catch (Exception ex) {
            logger.error("查询商场数据失败", ex);
        }

        response.setCanSelMallList(canSelMallList);
        response.setSelectedMallIdList(selectedMallIdList);

        return ApiResponse.success(response);
    }

    // ========== 新版页面管理 ==========

    @GetMapping("GoPageDescription")
    @Operation(summary = "跳转到页面描述")
    public ApiResponse<PageDescriptionResponse> goPageDescription(@RequestParam Long mallId) {
        PageDescriptionResponse response = new PageDescriptionResponse();
        response.setMallID(mallId);
        return ApiResponse.success(response);
    }

    // ========== 小程序配置 ==========

    @PostMapping("GetAppletConfig/")
    @Operation(summary = "获取微信小程序配置")
    public AppletConfigResponse getAppletConfig(@RequestParam("mallID") Long mallID) {
        AppletConfigResponse response = new AppletConfigResponse();
        List<AppletTempForm> configList = new ArrayList<>();

        try {
            // 调用轻应用服务获取小程序列表
            GetWxMiniAppRequest request = new GetWxMiniAppRequest();
            request.setMallId(mallID);

            ClientResponse<List<WxMiniAppModel>> weAppResult = liteAppClient.acquireWxMiniAppList(request);

            if (weAppResult != null && weAppResult.getCode() == 1 && weAppResult.getData() != null && !weAppResult.getData().isEmpty()) {
                for (WxMiniAppModel item : weAppResult.getData()) {
                    boolean isAdd = true;
                    if (!configList.isEmpty()) {
                        AppletTempForm appletEn = configList.stream()
                            .filter(x -> x.getAppletAppId().equals(item.getAppID()))
                            .findFirst()
                            .orElse(null);
                        if (appletEn != null) {
                            isAdd = false;
                        }
                    }
                    if (isAdd) {
                        AppletTempForm tempForm = new AppletTempForm();
                        tempForm.setIsOpenQuickLogin(false);
                        tempForm.setAppletAppId(item.getAppID());
                        tempForm.setAppletAppName(item.getName());
                        configList.add(tempForm);
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("查询小程序配置失败", ex);
        }

        // 信封 {data:[...]}，不包 ApiResponse，前端 rowedit.js 读 res.data.forEach
        response.setData(configList);
        return response;
    }


    // ========== 数据刷新私有方法 ==========

    private final List<Long> rowTemplatIds = Arrays.asList(119L, 120L, 121L, 126L);
    private final List<Long> noBetween = Arrays.asList(122L, 123L, 107L, 108L, 127L, 128L, 114L, 118L, 126L);
    private final List<Long> noSilde = Arrays.asList(122L, 123L, 108L, 118L);
    private final List<Long> noBorder = Arrays.asList(122L, 123L);
    private final List<Long> noBorderR = Arrays.asList(122L, 123L);

    private Attribute createAttribute(String name, String value) {
        Attribute attr = new Attribute();
        attr.setName(name);
        attr.setValue(value);
        return attr;
    }

    private List<Long> getMallIds(int type, Long mallId) {
        if (mallId != null) return Collections.singletonList(mallId);
        return new ArrayList<>();
    }

    private <T extends Row> List<String> initRow(List<T> rows, int status) {
        List<String> logs = new ArrayList<>();
        for (T item : rows) {
            if (setAttributes(item.getAttributes(), status)) {
                logs.add(String.format("----MallID:%d;ID:%d", item.getMallID(), item.getId()));
            }
        }
        return logs;
    }

    private <T extends Row> List<String> initRow(List<T> rows) {
        List<String> logs = new ArrayList<>();
        for (T item : rows) {
            if (setAttributes(item.getAttributes(), item.getTemplateID())) {
                logs.add(String.format("----MallID:%d;ID:%d", item.getMallID(), item.getId()));
            }
        }
        return logs;
    }

    private <T extends FocusPhotos> List<String> initFPhoto(List<T> rows) {
        List<String> logs = new ArrayList<>();
        for (T item : rows) {
            if (item.getAttributes() == null) {
                item.setAttributes(new ArrayList<>());
            }
            if (setAttributes(item.getAttributes())) {
                logs.add(String.format("----MallID:%d;ID:%d", item.getMallID(), item.getId()));
            }
        }
        return logs;
    }

    private <T extends Row> List<String> initSpecRow(List<T> rows) {
        List<String> logs = new ArrayList<>();
        for (T item : rows) {
            if (setSpecAttributes(item.getAttributes())) {
                logs.add(String.format("----MallID:%d;ID:%d", item.getMallID(), item.getId()));
            }
        }
        return logs;
    }

    private void initPageJsonOne(Long mallId, int platForm, int pageType) {
        Long userID = getCurrentUserId();
        String userName = getCurrentUserName();
        PageBuilder pb = new PageBuilder(mallId, userID, userName, getPageJsonSettings());
        pb.preparePage(mallId, CommonEnum.getEnum(platForm, PlatForm.class),CommonEnum.getEnum(pageType, PageType.class));
    }

    private boolean setAttributes(List<Attribute> attributes) {
        if (attributes == null) {
            attributes = new ArrayList<>();
        }
        boolean isRadius = attributes.stream().anyMatch(o -> "sub-border-radius".equals(o.getName()));
        boolean isBorder = attributes.stream().anyMatch(o -> "sub-border".equals(o.getName()));
        boolean isTwoSilde = attributes.stream().anyMatch(o -> "padding-left".equals(o.getName()));
        boolean isBetween = attributes.stream().anyMatch(o -> "margin-between".equals(o.getName()));

        if (!isRadius) {
            attributes.add(createAttribute("sub-border-radius", "12px"));
        }
        if (!isTwoSilde) {
            attributes.add(createAttribute("padding-left", "16px"));
            attributes.add(createAttribute("padding-right", "16px"));
        }
        if (!isBorder) {
            attributes.add(createAttribute("sub-border", "1px solid #f2f2f2"));
        }
        if (!isBetween) {
            attributes.add(createAttribute("margin-between", "10px"));
        }
        return !isBetween || !isBorder || !isTwoSilde || !isRadius;
    }

    private boolean setAttributes(List<Attribute> attributes, long templateId) {
        if (attributes == null) {
            attributes = new ArrayList<>();
        }
        boolean isRadius = attributes.stream().anyMatch(o -> "sub-border-radius".equals(o.getName()));
        boolean isBorder = attributes.stream().anyMatch(o -> "sub-border".equals(o.getName()));
        boolean isTwoSilde = attributes.stream().anyMatch(o -> "padding-left".equals(o.getName()));
        boolean isBetween = attributes.stream().anyMatch(o -> "margin-between".equals(o.getName()));

        if (!isRadius) {
            if (noBorderR.contains(templateId)) {
                attributes.add(createAttribute("sub-border-radius", "0px"));
            } else {
                attributes.add(createAttribute("sub-border-radius", "12px"));
            }
        }

        if (!isTwoSilde) {
            if (!rowTemplatIds.contains(templateId)) {
                if (noSilde.contains(templateId)) {
                    attributes.add(createAttribute("padding-left", "11px"));
                    attributes.add(createAttribute("padding-right", "11px"));
                } else {
                    attributes.add(createAttribute("padding-left", "16px"));
                    attributes.add(createAttribute("padding-right", "16px"));
                }
            }
        }

        if (!isBorder) {
            if (noBorder.contains(templateId)) {
                attributes.add(createAttribute("sub-border", "0px solid #f2f2f2"));
            } else {
                attributes.add(createAttribute("sub-border", "1px solid #f2f2f2"));
            }
        }

        if (!isBetween) {
            if (noBetween.contains(templateId)) {
                attributes.add(createAttribute("margin-between", "0px"));
            } else {
                attributes.add(createAttribute("margin-between", "10px"));
            }
        }

        return !isBetween || !isBorder || !isTwoSilde || !isRadius;
    }

    private boolean setAttributes(List<Attribute> attributes, int status) {
        boolean isTwoSilde = true;
        if (attributes != null && !attributes.isEmpty()) {
            for (Attribute item : attributes) {
                if ("padding-left".equals(item.getName()) || "padding-right".equals(item.getName())) {
                    item.setValue(status == 0 ? "0px" : "16px");
                    isTwoSilde = false;
                }
            }
        }
        return !isTwoSilde;
    }

    private boolean setSpecAttributes(List<Attribute> attributes) {
        boolean isUpdate = false;
        Attribute infoL = attributes.stream()
            .filter(o -> "padding-left".equals(o.getName()))
            .findFirst()
            .orElse(null);
        if (infoL == null) {
            attributes.add(createAttribute("padding-left", "11px"));
            attributes.add(createAttribute("padding-right", "11px"));
            isUpdate = true;
        } else {
            Attribute infoR = attributes.stream()
                .filter(o -> "padding-right".equals(o.getName()))
                .findFirst()
                .orElse(null);
            if ("0px".equals(infoL.getValue())) {
                infoL.setValue("11px");
                if (infoR != null) {
                    infoR.setValue("11px");
                }
                isUpdate = true;
            }
        }
        return isUpdate;
    }

    /**
     * 获取平台类型枚举列表
     */
    @GetMapping("PlatFormList")
    @Operation(summary = "平台类型枚举")
    public ApiResponse<List<Map<String, Object>>> getPlatFormList() {
        List<Map<String, Object>> typeList = Arrays.stream(PlatForm.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }

    /**
     * 获取页面类型枚举列表
     */
    @GetMapping("PageTypeList")
    @Operation(summary = "页面类型枚举")
    public ApiResponse<List<Map<String, Object>>> getPageTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(PageType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }
}
