package com.jd.mallcoo.mp.host.mp.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.*;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.MediaUploadResultModel;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.WxArticlePublishModel;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.utils.PagerUtil;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.request.weixin.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.weixin.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinMpConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinShareAppRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinArticleTemplateRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinMaterialRepo;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinArticle;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinArticleTemplate;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinMaterial;
import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 微信管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.WeixinController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Weixin/")
@Tag(name = "微信管理")
public class WeixinController extends BaseController {

    @Autowired
    private WeixinShareAppRepo weixinShareAppRepository;

    @Autowired
    private WeixinMpConfigRepo weixinMpConfigRepository;

    @Autowired
    private WeixinArticleTemplateRepo weixinArticleTemplateRepository;

    @Autowired
    private WeixinMaterialRepo weixinMaterialRepository;

    @Autowired
    private OPServiceClient opServiceClient;

    private final ObjectMapper objectMapper = new ObjectMapper()
            .configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);

    // ========== URL验证和系统功能URL处理 ==========

    /**
     * 是否有效url
     */
    private boolean isURL(String url) {
        if (url == null || url.trim().isEmpty()) {
            return false;
        }
        String checkUrl = "((http|ftp|https)://)(([a-zA-Z0-9\\._-]+\\.[a-zA-Z]{2,6})|([0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}))(:[0-9]{1,4})*(/[a-zA-Z0-9\\&%_\\./-~-]*)?";
        Pattern pattern = Pattern.compile(checkUrl);
        return pattern.matcher(url).matches();
    }

    /**
     * 根据系统功能获得url
     */
    private String getSysFuncURL(Long mallID, ActivityType activityType) {
        String url = "";
        switch (activityType) {
            case Mine:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/center";
                break;
            case Map:
                // url = Util.Common.SiteDomain_Lapp_Standard + "shop/map_p0?" + parasStandard + "&_activityName=" + Uri.EscapeDataString(ActivityType.Park.GetDesc() + "" + TargetPageType.Detail.GetDesc());
                break;
            case BonusSearch:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Point/List";
                break;
            case MemberBenefits:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Right/Privilege";
                break;
            case CheckIn:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Checkin/Detail";
                break;
            case Notice:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/Notice/List";
                break;
            case Park:
                url = WebConfig.getSiteDomainPark() + mallID;
                break;
            case Wait:
                url = WebConfig.getSiteDomainSPLapp() + mallID + "/other/comingsoon";
                break;
            case SelfIntegral:
                url = WebConfig.getSiteDomainUserCenter() + mallID + "/SelfIntegral";
                break;
            default:
                break;
        }
        return url;

    }

    /**
     * 根据页面类型获取url
     */
    private String urlCompileSP(ActivityType type, TargetPageType viewType, Long mallID, 
                                 Long refID, String url, Long categoryID, Long subCategoryID) {
        String link = "javascript:void(0);";
        Long cateID = categoryID != null ? categoryID : -1L;
        Long subCateID = subCategoryID != null ? subCategoryID : -1L;

        String activityIndexUrl = WebConfig.getSiteDomainSPLapp() + "{0}/promotion/index?t=1&orderF=5&IsNew=true";
        String activityListUrl = WebConfig.getSiteDomainSPLapp() + "{0}/promotion/list?t=1&cateID={1}&subCateID={2}&orderF=5&IsNew=true";
        String activityDetailUrl = WebConfig.getSiteDomainSPLapp() + "{0}/activity/detail?id={1}";
        String promotionIndexUrl = WebConfig.getSiteDomainSPLapp() + "{0}/promotion/index?t=2&orderF=5&IsNew=true";
        String promotionListUrl = WebConfig.getSiteDomainSPLapp() + "{0}/promotion/list?t=2&cateID={1}&subCateID={2}&orderF=5&IsNew=true";
        String promotionDetailUrl = WebConfig.getSiteDomainSPLapp() + "{0}/promotion/detail?id={1}";
        String shopListUrl = WebConfig.getSiteDomainSPLapp() + "{0}/shop/list";
        String shopDetailUrl = WebConfig.getSiteDomainSPLapp() + "{0}/shop/detail?id={1}&_st_type={1}";
        String resShopListUrl = WebConfig.getSiteDomainSPLapp() + "{0}/food/list";
        String tuanIndexUrl = WebConfig.getSiteDomainSPLappTuan() + "{0}/tuan/index";
        String tuanListUrl = WebConfig.getSiteDomainSPLappTuan() + "{0}/tuan/index?cid={1}";
        String tuanDetailUrl = WebConfig.getSiteDomainSPLappTuan() + "{0}/tuan/detail?tid={1}";
        String movieListUrl = WebConfig.getSiteDomainSPLappMovie() + "{0}";
        String movieDetailUrl = WebConfig.getSiteDomainSPLappMovie() + "{0}/Movie/MovieShopDetail?shopID={1}";

        if (viewType == TargetPageType.List) {
            switch (type) {
                case Activity:
                    if (cateID == -1) {
                        link = activityIndexUrl.replace("{0}", String.valueOf(mallID));
                    } else {
                        link = activityListUrl.replace("{0}", String.valueOf(mallID))
                                .replace("{1}", String.valueOf(cateID))
                                .replace("{2}", String.valueOf(subCateID));
                    }
                    break;
                case Promotion:
                    if (cateID == -1) {
                        link = promotionIndexUrl.replace("{0}", String.valueOf(mallID));
                    } else {
                        link = promotionListUrl.replace("{0}", String.valueOf(mallID))
                                .replace("{1}", String.valueOf(cateID))
                                .replace("{2}", String.valueOf(subCateID));
                    }
                    break;
                case Shop:
                    link = shopListUrl.replace("{0}", String.valueOf(mallID));
                    break;
                case ResShop:
                    link = resShopListUrl.replace("{0}", String.valueOf(mallID));
                    break;
                case MallGroupon:
                    if (cateID == -1) {
                        link = tuanIndexUrl.replace("{0}", String.valueOf(mallID));
                    } else {
                        link = tuanListUrl.replace("{0}", String.valueOf(mallID))
                                .replace("{1}", String.valueOf(cateID));
                    }
                    break;
                case Movie:
                    link = movieListUrl.replace("{0}", String.valueOf(mallID));
                    break;
                default:
                    break;
            }
        } else if (viewType == TargetPageType.Detail) {
            switch (type) {
                case Activity:
                    link = activityDetailUrl.replace("{0}", String.valueOf(mallID))
                            .replace("{1}", String.valueOf(refID));
                    break;
                case Promotion:
                    link = promotionDetailUrl.replace("{0}", String.valueOf(mallID))
                            .replace("{1}", String.valueOf(refID));
                    break;
                case Shop:
                    link = shopDetailUrl.replace("{0}", String.valueOf(mallID))
                            .replace("{1}", String.valueOf(refID));
                    break;
                case ResShop:
                    link = shopDetailUrl.replace("{0}", String.valueOf(mallID));
                    break;
                case MallGroupon:
                    link = tuanDetailUrl.replace("{0}", String.valueOf(mallID))
                            .replace("{1}", String.valueOf(refID));
                    break;
                case Movie:
                    link = movieDetailUrl.replace("{0}", String.valueOf(mallID))
                            .replace("{1}", String.valueOf(refID));
                    break;
                default:
                    break;
            }
        } else if (viewType == TargetPageType.WebView || viewType == TargetPageType.Link) {
            link = url;
        }
        return link;
    }

    // ========== 图文素材管理 ==========

    /**
     * 素材列表
     */
    @GetMapping("ArticleTemplateList")
    @Operation(summary = "图文素材列表")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_LIST)
    public ApiResponse<ArticleTemplateListResponse> articleTemplateList(@ModelAttribute ArticleTemplateListRequest request) {
        try {
            long count = weixinArticleTemplateRepository.countByMallID(request.getMallID());
            List<WeixinArticleTemplate> list = weixinArticleTemplateRepository.findByMallID(request.getMallID(), request.getPn(), request.getPageSize());
            
            ArticleTemplateListResponse response = new ArticleTemplateListResponse();
            response.setList(convertToWeixinArticleTemplateDtos(list));
            response.setCount(count);
            response.setPager(PagerUtil.getJumper("","",request.getPn(), request.getPageSize(), (int) count, "pagination"));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("获取图文素材列表失败: " + ex.getMessage());
        }
    }

    /**
     * 图文素材模态框
     */
    @GetMapping("ArticleTemplateModal")
    @Operation(summary = "图文素材模态框")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_LIST)
    public ApiResponse<ArticleTemplateListResponse> articleTemplateModal(@ModelAttribute ArticleTemplateListRequest request) {
        try {
            long count = weixinArticleTemplateRepository.countByMallID(request.getMallID());
            List<WeixinArticleTemplate> list = weixinArticleTemplateRepository.findByMallID(request.getMallID(), request.getPn(), request.getPageSize());
            
            ArticleTemplateListResponse response = new ArticleTemplateListResponse();
            response.setList(convertToWeixinArticleTemplateDtos(list));
            response.setCount(count);
            response.setPager(PagerUtil.getJumper("","",request.getPn(), request.getPageSize(), (int) count, "pagination"));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("获取图文素材列表失败: " + ex.getMessage());
        }
    }

    /**
     * 编辑图文素材
     */
    @GetMapping("ArticleTemplateEdit")
    @Operation(summary = "编辑图文素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<ArticleTemplateEditResponse> articleTemplateEdit(@ModelAttribute ArticleTemplateEditRequest request) {
        try {
            WeixinArticleTemplate model = null;
            if (request.getId() != null && request.getId() > 0) {
                model = weixinArticleTemplateRepository.findById(request.getId());
            }
            if (model == null) {
                model = new WeixinArticleTemplate();
                model.setMallID(request.getMallID());
            }
            
            ArticleTemplateEditResponse response = new ArticleTemplateEditResponse();
            response.setModel(convertToWeixinArticleTemplateDto(model));
            response.setIsFromMenuEdit(request.getIsFromMenuEdit() != null ? request.getIsFromMenuEdit() : false);
            response.setIsBack(request.getIsBack());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("编辑图文素材失败: " + ex.getMessage());
        }
    }

    /**
     * 保存图文素材
     */
    @PostMapping("DoArticleTemplateSave")
    @Operation(summary = "保存图文素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<ArticleTemplateOperationResponse> doArticleTemplateSave(@RequestBody DoArticleTemplateSaveRequest request) {
        try {
            List<WeixinArticle> articles = makeWeixinArticlesByArticleString(request.getMallID(), request.getArticleList());
            validateDoArticleTemplateSave(request.getMallID(), request.getId(), articles);
            validateWeixinAuthorizerStatus(request.getMallID());

            WeixinArticleTemplate model = new WeixinArticleTemplate();
            model.setMallID(request.getMallID());
            model.setCreatorID(getCurrentUserId());
            model.setCreator(getCurrentUserName());
            model.setUpdatorID(getCurrentUserId());
            model.setUpdator(getCurrentUserName());
            model.setArticleList(articles);
            model.setCreateTime(LocalDateTime.now());
            model.setUpdateTime(LocalDateTime.now());

            // 上传图文素材到微信公众号
            WxArticlePublishModel wxArticlePublishModel = uploadArticleTemplateToWeixin(model);

            // 设置发布结果信息
            setArticlePublishResultInfo(model, wxArticlePublishModel);

            // 保存到db
            weixinArticleTemplateRepository.save(model);

            return ApiResponse.success(ArticleTemplateOperationResponse.ok(convertToWeixinArticleTemplateDto(model)));
        } catch (Exception ex) {
            return ApiResponse.success(ArticleTemplateOperationResponse.fail(ex.getMessage()));
        }
    }

    private List<WeixinArticle> makeWeixinArticlesByArticleString(Long mallID, String articleString) throws Exception {
        List<WeixinArticle> weixinArticles = JsonUtil.string2Obj(articleString, 
                new TypeReference<List<WeixinArticle>>() {});

        // url及title处理
        for (WeixinArticle t : weixinArticles) {
            if (t.getTargetPageType() == TargetPageType.Link.getCode()) {
                ActivityType activityType = ActivityType.fromCode(t.getType());
                t.setUrl(getSysFuncURL(mallID, activityType));
            }

            if (t.getTitle() != null) {
                t.setTitle(t.getTitle().replace("\n", "").replace("\r", ""));
            }
        }

        return weixinArticles;
    }

    private void validateDoArticleTemplateSave(Long mallID, Long id, List<WeixinArticle> list) {
        if (mallID == null) {
            throw new IllegalArgumentException("缺少mallID参数");
        }

        if (id != null && id > 0) {
            throw new IllegalArgumentException("不支持修改操作");
        }

        if (list == null || list.isEmpty()) {
            throw new IllegalArgumentException("保存失败，至少需要添加一条图文消息");
        }

        for (WeixinArticle article : list) {
            if (article.getTargetPageType() == TargetPageType.WebView.getCode() && !isURL(article.getUrl())) {
                throw new IllegalArgumentException("无效url，标题：" + article.getTitle());
            }
        }
    }

    private void validateWeixinAuthorizerStatus(Long mallID) throws Exception {
        Long masterMallID = weixinShareAppRepository.getMasterMallID(mallID);
        Integer authorizerStatus = weixinMpConfigRepository.getAuthorizerStatus(masterMallID,0L);
        if (authorizerStatus == null || authorizerStatus == 0) {
            throw new Exception("未配置微信公众账号");
        }
    }

    private WxArticlePublishModel uploadArticleTemplateToWeixin(WeixinArticleTemplate model) throws Exception {
        List<UploadNewsRequest.Article> articles = makeWeixinArticlesByEntity(model);
        UploadNewsRequest request = new UploadNewsRequest();
        request.setArticleList(articles);
        request.setTimeOut(20000);

        ResultVO<WxArticlePublishModel> wxArticlePublishResponse = opServiceClient.createDraftAndPublishArticle(request);

        // 失败则直接返回
        if (wxArticlePublishResponse.code != 1) {
            throw new Exception(wxArticlePublishResponse.msg);
        }

        return wxArticlePublishResponse.data;
    }

    private List<UploadNewsRequest.Article> makeWeixinArticlesByEntity(WeixinArticleTemplate model) throws Exception {
        boolean hasEmptyThumb = model.getArticleList().stream()
                .anyMatch(t -> t.getThumb() == null || t.getThumb().trim().isEmpty());
        if (hasEmptyThumb) {
            throw new Exception("请上传图片");
        }

        List<UploadNewsRequest.Article> wxArticles = new ArrayList<>();
        for (WeixinArticle t : model.getArticleList()) {
            String src = ImageUtility.getPhotoByUrl(t.getThumb());
            ActivityType activityType = ActivityType.fromCode(t.getType());
            TargetPageType targetPageType = TargetPageType.fromCode(t.getTargetPageType());
            String url = urlCompileSP(activityType, targetPageType, model.getMallID(), 
                    t.getRefID(), t.getUrl(), t.getCategoryID(), t.getSubCategoryID());

            UploadNewsRequest.Article article = new UploadNewsRequest.Article();
            article.setTitle(t.getTitle());
            article.setUrl(url);
            article.setPicUrl(src);
            article.setDescription(t.getAbstracts());
            wxArticles.add(article);
        }

        return wxArticles;
    }

    private void setArticlePublishResultInfo(WeixinArticleTemplate model, WxArticlePublishModel wxArticlePublishModel) {
        if (wxArticlePublishModel == null) {
            return;
        }

        model.setDraftMediaID(wxArticlePublishModel.getDraftMediaID());
        model.setPublishID(wxArticlePublishModel.getPublishID());
        model.setPublishStatus(wxArticlePublishModel.getPublishStatus());
        model.setPublishResultTime(LocalDateTime.now());
        model.setWxMediaID(wxArticlePublishModel.getMediaID());
    }

    /**
     * 删除图文素材
     */
    @PostMapping("DoArticleTemplateDel")
    @Operation(summary = "删除图文素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<ArticleTemplateOperationResponse> doArticleTemplateDel(@RequestBody DoArticleTemplateDelRequest request) {
        try {
            WeixinArticleTemplate entity = weixinArticleTemplateRepository.findById(request.getId());
            if (entity == null) {
                return ApiResponse.success(ArticleTemplateOperationResponse.fail("数据不存在！"));
            }
            if (entity.getPublishStatus() != null && entity.getPublishStatus() == 1) {
                return ApiResponse.success(ArticleTemplateOperationResponse.fail("发布中无法删除！"));
            }

            weixinArticleTemplateRepository.deleteOne(entity.getId());

            if (entity.getWxMediaID() != null && !entity.getWxMediaID().isEmpty()) {
                // 删除微信上的图文
                DeleteArticleRequest req = new DeleteArticleRequest();
                req.setMallID(entity.getMallID());
                req.setMediaId(entity.getWxMediaID());
                opServiceClient.deleteArticle(req);
            }
            
            return ApiResponse.success(ArticleTemplateOperationResponse.ok());
        } catch (Exception ex) {
            return ApiResponse.success(ArticleTemplateOperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 获取一条多图文素材
     */
    @PostMapping("DoArticleTemplateGet")
    @Operation(summary = "获取图文素材")
    public ApiResponse<ArticleTemplateOperationResponse> doArticleTemplateGet(@RequestBody DoArticleTemplateGetRequest request) {
        try {
            WeixinArticleTemplate model = weixinArticleTemplateRepository.findById(request.getId());
            if (model != null && model.getArticleList() != null) {
                for (WeixinArticle item : model.getArticleList()) {
//                    String src = ImageUtility.getPhotoByUrl(item.getThumb(), 300, 1, ImageUtility.PhotoResizeTypeEnum.WidthBase);
                    String src = item.getThumb();
                    item.setThumb(src == null || src.isEmpty() ? WebConfig.getDefaultSrcFullAddr() : src);
                }
            }
            return ApiResponse.success(ArticleTemplateOperationResponse.ok(convertToWeixinArticleTemplateDto(model)));
        } catch (Exception ex) {
            return ApiResponse.success(ArticleTemplateOperationResponse.fail(ex.getMessage()));
        }
    }

    // ========== 微信素材管理 ==========

    /**
     * 所有微信素材，整合了图文图片等种类素材
     */
    @GetMapping("MaterialAllList")
    @Operation(summary = "素材总列表")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_LIST)
    public ApiResponse<MaterialAllListResponse> materialAllList() {
        MaterialAllListResponse response = new MaterialAllListResponse();
        response.setSuccess(true);
        return ApiResponse.success(response);
    }

    /**
     * 微信素材模态框
     */
    @GetMapping("WeixinMaterialModal")
    @Operation(summary = "微信素材模态框")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_LIST)
    public ApiResponse<WeixinMaterialListResponse> weixinMaterialModal(@ModelAttribute WeixinMaterialModalRequest request) {
        try {
            long count = weixinMaterialRepository.countByMallIDAndTypeAndTitleContainingAndStatus(
                    request.getMallID(), request.getType(), request.getKeyword(), Status.Normal);
            List<WeixinMaterial> list = weixinMaterialRepository.findByMallIDAndTypeAndKeyword(request.getMallID(),
                    request.getType(), request.getKeyword(), request.getPageIndex(), request.getPageSize());

            WeixinMaterialListResponse response = new WeixinMaterialListResponse();
            response.setList(convertToWeixinMaterialDtos(list));
            response.setCount(count);
            response.setKeyword(request.getKeyword());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("获取微信素材列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取微信素材
     */
    @PostMapping("WeixinMaterialGet")
    @Operation(summary = "获取微信素材")
    public ApiResponse<WeixinMaterialOperationResponse> weixinMaterialGet(@RequestBody WeixinMaterialGetRequest request) {
        try {
            WeixinMaterial model = weixinMaterialRepository.findByMallIDAndId(request.getMallID(), request.getId());
            if (model != null) {
                model.setSourceUrl(ImageUtility.getPhotoByUrl(model.getSourceUrl(), 300, 1, ImageUtility.PhotoResizeTypeEnum.WidthBase));
                return ApiResponse.success(WeixinMaterialOperationResponse.ok(convertToWeixinMaterialDto(model)));
            }
            return ApiResponse.success(WeixinMaterialOperationResponse.ok(null));
        } catch (Exception ex) {
            return ApiResponse.success(WeixinMaterialOperationResponse.fail(ex.getMessage()));
        }
    }

    /**
     * 微信素材列表
     */
    @GetMapping("WeixinMaterialList")
    @Operation(summary = "微信素材列表")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_LIST)
    public ApiResponse<WeixinMaterialListResponse> weixinMaterialList(@ModelAttribute WeixinMaterialListRequest request) {
        try {
            long count = weixinMaterialRepository.countByMallIDAndTypeAndStatus(request.getMallID(), request.getType(), Status.Normal);
            List<WeixinMaterial> list = weixinMaterialRepository.findByMallIDAndType(request.getMallID(), request.getType(), request.getPn(), request.getPageSize());
            
            WeixinMaterialListResponse response = new WeixinMaterialListResponse();
            response.setList(convertToWeixinMaterialDtos(list));
            response.setCount(count);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("获取微信素材列表失败: " + ex.getMessage());
        }
    }

    /**
     * 编辑微信素材
     */
    @GetMapping("WeixinMaterialEdit")
    @Operation(summary = "编辑微信素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<WeixinMaterialEditResponse> weixinMaterialEdit(@ModelAttribute WeixinMaterialEditRequest request) {
        try {
            WeixinMaterial model = null;
            if (request.getId() != null && request.getId() > 0) {
                model = weixinMaterialRepository.findByIdAndTypeAndStatus(request.getId(), request.getType(), Status.Normal).orElse(null);
            }
            if (model == null) {
                model = new WeixinMaterial();
                model.setMallID(request.getMallID());
                model.setType(request.getType());
            }
            
            WeixinMaterialEditResponse response = new WeixinMaterialEditResponse();
            response.setModel(convertToWeixinMaterialDto(model));
            response.setIsFromMenuEdit(request.getIsFromMenuEdit() != null ? request.getIsFromMenuEdit() : false);
            response.setIsBack(request.getIsBack());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail("编辑微信素材失败: " + ex.getMessage());
        }
    }

    /**
     * 保存微信素材
     */
    @PostMapping("WeixinMaterialDoEdit")
    @Operation(summary = "保存微信素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<WeixinMaterialOperationResponse> weixinMaterialDoEdit(@RequestBody WeixinMaterialDoEditRequest request) {
        String[] types = new String[] {"image"};
        
        try {
            // check
            if (!Arrays.asList(types).contains(request.getType())) {
                throw new Exception("type参数有误：" + request.getType());
            }
            if (request.getTitle() == null || request.getTitle().trim().isEmpty()) {
                throw new Exception("标题不能为空");
            }
            if (request.getSourceUrl() == null || request.getSourceUrl().trim().isEmpty()) {
                throw new Exception("请上传素材");
            }

            WeixinMaterial originModel = null;
            String mediaIDDel = "";
            if (request.getId() > 0) {
                originModel = weixinMaterialRepository.findByMallIDAndId(request.getMallID(), request.getId());
                if (originModel == null) {
                    throw new Exception("找不到素材:" + request.getId());
                }
                mediaIDDel = originModel.getMediaId();
            }

            // 上传到微信
            String fullSourceUrl = ImageUtility.getPhotoByUrl(request.getSourceUrl());
            ResultVO<MediaUploadResultModel> wxRes = uploadMaterialToWeixin(request.getMallID(), fullSourceUrl, mediaIDDel);
            if (wxRes.code != 1) {
                throw new Exception("上传到微信失败:" + wxRes.msg);
            }

            // 保存
            LocalDateTime now = LocalDateTime.now();
            WeixinMaterial model = new WeixinMaterial();
            model.setMallID(request.getMallID());
            model.setType(request.getType());
            model.setId(request.getId());
            model.setTitle(request.getTitle());
            model.setSourceUrl(request.getSourceUrl());
            
            if (request.getId() > 0) {
                originModel.setTitle(request.getTitle());
                originModel.setSourceUrl(request.getSourceUrl());
                originModel.setMediaId(wxRes.data.getMediaId());
                originModel.setUrl(wxRes.data.getUrl());
                originModel.setUpdateTime(now);
                originModel.setUpdator(getCurrentUserName());
                originModel.setUpdatorID(getCurrentUserId());
                
                weixinMaterialRepository.save(originModel);
                return ApiResponse.success(WeixinMaterialOperationResponse.ok(convertToWeixinMaterialDto(originModel)));
            } else {
                model.setMediaId(wxRes.data.getMediaId());
                model.setUrl(wxRes.data.getUrl());
                model.setCreateTime(now);
                model.setCreator(getCurrentUserName());
                model.setCreatorID(getCurrentUserId());
                model.setUpdateTime(now);
                model.setUpdator(getCurrentUserName());
                model.setUpdatorID(getCurrentUserId());
                model.setStatus(Status.Normal.getCode());
                
                weixinMaterialRepository.save(model);
                return ApiResponse.success(WeixinMaterialOperationResponse.ok(convertToWeixinMaterialDto(model)));
            }
        } catch (Exception ex) {
            return ApiResponse.success(WeixinMaterialOperationResponse.fail(ex.getMessage()));
        }
    }

    private ResultVO<MediaUploadResultModel> uploadMaterialToWeixin(Long mallID, String sourceUrl, String mediaIDRemoved) throws Exception {
        // 删除旧素材
        if (mediaIDRemoved != null && !mediaIDRemoved.isEmpty()) {
            DeleteForeverMediaRequest delRequest = new DeleteForeverMediaRequest();
            delRequest.setMallID(mallID);
            delRequest.setMediaId(mediaIDRemoved);
            opServiceClient.deleteForeverMedia(delRequest);
        }

        // 上传新素材
        UploadForeverMediaRequest request = new UploadForeverMediaRequest();
        request.setMallID(mallID);
        request.setFileUrl(sourceUrl);
        
        return opServiceClient.uploadForeverMedia(request);
    }

    /**
     * 删除微信素材
     */
    @PostMapping("WeixinMaterialDoDel")
    @Operation(summary = "删除微信素材")
    @CheckPermission(Permission.WEIXIN_TEMPLATE_EDIT)
    public ApiResponse<WeixinMaterialOperationResponse> weixinMaterialDoDel(@RequestBody WeixinMaterialDoDelRequest request) {
        try {
            WeixinMaterial entity = weixinMaterialRepository.findByMallIDAndId(request.getMallID(), request.getId());
            if (entity != null) {
                weixinMaterialRepository.deleteOne(entity.getId());

                // 删除微信图文
                DeleteForeverMediaRequest delRequest = new DeleteForeverMediaRequest();
                delRequest.setMallID(entity.getMallID());
                delRequest.setMediaId(entity.getMediaId());
                opServiceClient.deleteForeverMedia(delRequest);
                return ApiResponse.success(WeixinMaterialOperationResponse.ok());
            } else {
                return ApiResponse.success(WeixinMaterialOperationResponse.fail("数据不存在！"));
            }
        } catch (Exception ex) {
            return ApiResponse.success(WeixinMaterialOperationResponse.fail(ex.getMessage()));
        }
    }

    // ========== 微信分享 ==========

    /**
     * 微信分享
     */
    @GetMapping("WeiXinShare")
    @Operation(summary = "微信分享")
    public ApiResponse<WeiXinShareResponse> weiXinShare(@ModelAttribute WeiXinShareRequest request) {
        try {
            WeixinRelay weixin = new WeixinRelay();
            if (request.getWeixinRelay() != null && !request.getWeixinRelay().isEmpty()) {
                weixin = JsonUtil.string2Obj(request.getWeixinRelay(), WeixinRelay.class);
            }
            
            WeiXinShareResponse response = new WeiXinShareResponse();
            response.setWeixinRelay(ModelConverter.convertObject(weixin,WeixinRelayDto.class));
            response.setSuccess(true);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            WeiXinShareResponse response = new WeiXinShareResponse();
            response.setSuccess(false);
            response.setErr(ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    // ========== 转换方法 ==========

    private List<WeixinArticleTemplateDto> convertToWeixinArticleTemplateDtos(List<WeixinArticleTemplate> list) {
        if (list == null) return new ArrayList<>();
        return list.stream().map(this::convertToWeixinArticleTemplateDto).collect(Collectors.toList());
    }

    private WeixinArticleTemplateDto convertToWeixinArticleTemplateDto(WeixinArticleTemplate model) {
        if (model == null) return null;
        WeixinArticleTemplateDto dto = new WeixinArticleTemplateDto();
        dto.setId(model.getId());
        dto.setArticleList(convertToWeixinArticleDtos(model.getArticleList()));
        dto.setIsMT(model.getIsMT());
        dto.setWxMediaID(model.getWxMediaID());
        dto.setDraftMediaID(model.getDraftMediaID());
        dto.setPublishID(model.getPublishID());
        dto.setPublishStatus(model.getPublishStatus());
        dto.setPublishResultTime(model.getPublishResultTime());
        dto.setCreateTime(model.getCreateTime());
        dto.setCreatorID(model.getCreatorID());
        dto.setCreator(model.getCreator());
        dto.setUpdateTime(model.getUpdateTime());
        dto.setUpdatorID(model.getUpdatorID());
        dto.setUpdator(model.getUpdator());
        dto.setStatus(model.getStatus());
        return dto;
    }

    private List<WeixinArticleDto> convertToWeixinArticleDtos(List<WeixinArticle> list) {
        if (list == null) return new ArrayList<>();
        return list.stream().map(this::convertToWeixinArticleDto).collect(Collectors.toList());
    }

    private WeixinArticleDto convertToWeixinArticleDto(WeixinArticle article) {
        if (article == null) return null;
        WeixinArticleDto dto = new WeixinArticleDto();
        dto.setRefID(article.getRefID());
        dto.setTargetPageType(article.getTargetPageType());
        dto.setType(article.getType());
        dto.setCategoryID(article.getCategoryID());
        dto.setSubCategoryID(article.getSubCategoryID());
        dto.setThumb(article.getThumb());
        dto.setMallID(article.getMallID());
        dto.setContent(article.getContent());
        dto.setMpArticleID(article.getMpArticleID());
        dto.setMpArticleUrl(article.getMpArticleUrl());
        dto.setAbstracts(article.getAbstracts());
        dto.setTitle(article.getTitle());
        dto.setDescription(article.getDescription());
        dto.setPicUrl(article.getPicUrl());
        dto.setUrl(article.getUrl());
        dto.setCreateTime(article.getCreateTime());
        dto.setCreatorID(article.getCreatorID());
        dto.setCreator(article.getCreator());
        dto.setUpdateTime(article.getUpdateTime());
        dto.setUpdatorID(article.getUpdatorID());
        dto.setUpdator(article.getUpdator());
        return dto;
    }

    private List<WeixinMaterialDto> convertToWeixinMaterialDtos(List<WeixinMaterial> list) {
        if (list == null) return new ArrayList<>();
        return list.stream().map(this::convertToWeixinMaterialDto).collect(Collectors.toList());
    }

    private WeixinMaterialDto convertToWeixinMaterialDto(WeixinMaterial model) {
        if (model == null) return null;
        WeixinMaterialDto dto = new WeixinMaterialDto();
        dto.setId(model.getId());
        dto.setTitle(model.getTitle());
        dto.setSourceUrl(model.getSourceUrl());
        dto.setType(model.getType());
        dto.setMediaId(model.getMediaId());
        dto.setUrl(model.getUrl());
        dto.setCreateTime(model.getCreateTime());
        dto.setCreatorID(model.getCreatorID());
        dto.setCreator(model.getCreator());
        dto.setUpdateTime(model.getUpdateTime());
        dto.setUpdatorID(model.getUpdatorID());
        dto.setUpdator(model.getUpdator());
        dto.setStatus(model.getStatus());
        return dto;
    }
}
