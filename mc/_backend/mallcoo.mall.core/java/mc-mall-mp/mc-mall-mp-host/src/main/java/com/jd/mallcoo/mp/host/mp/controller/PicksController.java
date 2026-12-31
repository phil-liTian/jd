package com.jd.mallcoo.mp.host.mp.controller;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.mp.common.enums.ShopType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.picks.*;
import com.jd.mallcoo.mp.host.mp.contract.response.picks.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.picks.Icon;
import com.jd.mallcoo.mp.pojo.entity.picks.PageTheme;
import com.jd.mallcoo.mp.pojo.entity.picks.PageThemeDraft;
import com.jd.mallcoo.mp.pojo.entity.picks.PageThemeLog;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.pojo.entity.restaurant.ShopQueueConfig;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 精选/优惠活动控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.PicksController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Picks/")
@Tag(name = "精选/优惠活动管理")
public class PicksController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PicksController.class);

    @Autowired
    private PromotionRepo promotionRepo;

    @Autowired
    private PageThemeDraftRepo pageThemeDraftRepo;

    @Autowired
    private PageThemeRepo pageThemeRepo;

    @Autowired
    private PageThemeLogRepo pageThemeLogRepo;

    @Autowired
    private IconRepo iconRepo;

    @Autowired
    private ShopQueueConfigRepo shopQueueConfigRepo;

    @Autowired
    private ShopRepo shopRepo;

    /**
     * 优惠活动数据列表
     *
     * @param request 请求参数
     * @return 活动列表数据
     */
    @PostMapping("ActivityListView")
    @Operation(summary = "优惠活动数据列表")
    public ApiResponse<ActivityListResponse> activityListView(@ModelAttribute ActivityListRequest request) {
        try {
            Long mallID = request.getMallID();
            int type = request.getType();
            String keyword = request.getKeyword();
            String sf = "_id";
            String sd = "desc";
            
            ActivityListResponse response = new ActivityListResponse();
            long count = 0;
            
            switch (type) {
                case 1: // Activity
                    PromotionUsedForType actType1 = PromotionUsedForType.Activity;
                    response.setUsedForType(actType1.getValue());
                    List<Promotion> activityList = promotionRepo.getList(
                        actType1, mallID, Status.Normal, null, null, null, null, null, null, null, null, null, 
                        keyword, sf, sd, request.getPageIndex(), request.getPageSize()
                    );
                    count = promotionRepo.getCount(
                        actType1, mallID, Status.Normal, null, null, null, null, null, null, null, null, null, keyword
                    );
                    response.setPromotionList(activityList);
                    break;
                    
                case 2: // Promotion
                    PromotionUsedForType actType2 = PromotionUsedForType.Promotion;
                    response.setUsedForType(actType2.getValue());
                    List<Promotion> promotionList = promotionRepo.getList(
                        actType2, mallID, Status.Normal, null, null, null, null, null, null, null, null, null,
                        keyword, sf, sd, request.getPageIndex(), request.getPageSize()
                    );
                    count = promotionRepo.getCount(
                        actType2, mallID, Status.Normal, null, null, null, null, null, null, null, null, null, keyword
                    );
                    response.setPromotionList(promotionList);
                    break;
                    
                case 3: // MallGroupon - 团购
                    // 调用团购服务（简化实现）
                    response.setViewName("TuanListView");
                    // TODO: 调用 Mc.Tuan.Service.Client
                    break;
                    
                case 4: // Shop - 商户
                    response.setViewName("ShopListView");
                    List<Shop> shopList = shopRepo.getList(
                        mallID, null, null, Status.Normal.getCode(), null, "", null, null, "", 
                        keyword, request.getPageIndex(), request.getPageSize()
                    );
                    count = shopRepo.getCount(
                        mallID, null, null, Status.Normal.getCode(), null, "", null, null, "", keyword,0,0
                    );
                    response.setShopList(shopList);
                    break;
                    
                case 5: // ResShop - 餐饮
                    response.setViewName("ShopQueueListView");
                    List<ShopQueueConfig> shopQueueList = shopQueueConfigRepo.getList(
                        mallID, keyword, Status.Normal, request.getPageIndex(), request.getPageSize()
                    );
                    count = shopQueueConfigRepo.getCount(mallID, keyword, Status.Normal);
                    
                    if (shopQueueList != null && !shopQueueList.isEmpty()) {
                        List<Long> sidList = shopQueueList.stream()
                            .map(ShopQueueConfig::getShopID)
                            .collect(Collectors.toList());
                        if (!sidList.isEmpty()) {
                            List<Shop> resShopList = shopRepo.getListByIds(sidList);
                            response.setShopList(resShopList);
                        }
                    }
                    response.setShopQueueList(shopQueueList);
                    break;
                    
                case 6: // Movie - 电影
                    response.setViewName("ShopMovieListView");
                    List<Shop> movieShopList = shopRepo.getList(
                        mallID, ShopType.Cinema.getValue(), null, Status.Normal.getCode(),
                        null, "", null, null, "", keyword, request.getPageIndex(), request.getPageSize()
                    );
                    count = shopRepo.getCount(
                        mallID, ShopType.Cinema.getValue(), null, Status.Normal.getCode(),
                        null, "", null, null, "", keyword,0,0
                    );
                    response.setShopList(movieShopList);
                    break;
            }
            
            response.setTotal(count);
            response.setPager(getJumperForAjax(request.getPageIndex(), request.getPageSize(), (int)count, request.getJsFunc() + "({0})"));
            response.setSortFiled(sf);
            response.setSortDirection(sd);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取优惠活动列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 页面配色编辑
     *
     * @return 页面配色数据
     */
    @GetMapping("PageThemeEdit")
    @CheckPermission(Permission.PAGE_THEME)
    @Operation(summary = "页面配色编辑")
    public ApiResponse<PageThemeEditResponse> pageThemeEdit() {
        try {
            Long mallID = getCurrentMallId();
            
            PageThemeEditResponse response = new PageThemeEditResponse();
            
            // 判断是否为运营用户或内部用户
            boolean isOperatingUser = isOperatingUser();
            response.setIsOperatingUser(isOperatingUser);
            
            // 获取草稿
            Query draftQuery = new Query(Criteria.where("MallID").is(mallID));
            PageThemeDraft draft = pageThemeDraftRepo.getMongoTemplate().findOne(draftQuery, PageThemeDraft.class);
            response.setDraft(draft);
            
            // 当前生效配色
            Query themeQuery = new Query(Criteria.where("MallID").is(mallID));
            PageTheme activeTheme = pageThemeRepo.getMongoTemplate().findOne(themeQuery, PageTheme.class);
            if (activeTheme == null) {
                activeTheme = new PageTheme();
                activeTheme.setMallID(mallID);
                activeTheme.setThemeCode("1");
            }
            response.setActiveTheme(activeTheme);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面配色编辑数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 使用默认配色
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("PageThemeDoEditDefault")
    @CheckPermission(Permission.PAGE_THEME_EDIT)
    @Operation(summary = "使用默认配色")
    public ApiResponse<Boolean> pageThemeDoEditDefault(@RequestBody PageThemeDoEditDefaultRequest request) {
        try {
            Long mallID = request.getMallID();
            if (mallID == null || mallID <= 0) {
                return ApiResponse.fail("无效的商场ID");
            }
            
            PageThemeDraft model = new PageThemeDraft();
            model.setThemeCode("1"); // 默认皮肤1
            model.setMallID(mallID);
            model.setCreateTime(LocalDateTime.now());
            model.setCreatorID(getCurrentUserId());
            model.setCreator(getCurrentUserName());
            model.setUpdateTime(model.getCreateTime());
            model.setUpdatorID(getCurrentUserId());
            model.setUpdator(getCurrentUserName());
            
            pageThemeDraftRepo.insert(model);
            
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("使用默认配色失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 修改配色
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("PageThemeDoEdit")
    @CheckPermission(Permission.PAGE_THEME_EDIT)
    @Operation(summary = "修改配色")
    public ApiResponse<Boolean> pageThemeDoEdit(@RequestBody PageThemeDoEditRequest request) {
        try {
            String postData = request.getPostData();
            int isPublish = request.getIsPublish();
            String remark = request.getRemark();
            
            PageThemeDraft model = JsonUtil.string2Obj(postData, PageThemeDraft.class);
            
            if (model.getMallID() == null || model.getMallID() <= 0) {
                return ApiResponse.fail("参数有误，无效的mallID！");
            }
            if (model.getThemeCode() == null || model.getThemeCode().trim().isEmpty()) {
                return ApiResponse.fail("操作失败，未选择皮肤！");
            }
            if (isPublish != 0 && isPublish != 1) {
                return ApiResponse.fail("参数有误！");
            }
            
            LocalDateTime now = LocalDateTime.now();
            
            // 保存到草稿
            if (model.getId() != null && model.getId() > 0) {
                // 编辑
                PageThemeDraft originModel = pageThemeDraftRepo.findById(model.getId());
                if (originModel == null) {
                    return ApiResponse.fail("操作失败，找不到配色！");
                }
                
                model.setMallID(originModel.getMallID());
                model.setStatus(originModel.getStatus());
                model.setCreateTime(originModel.getCreateTime());
                model.setCreatorID(originModel.getCreatorID());
                model.setCreator(originModel.getCreator());
                model.setPublishState(isPublish);
                model.setUpdateTime(now);
                model.setUpdatorID(getCurrentUserId());
                model.setUpdator(getCurrentUserName());
                
                pageThemeDraftRepo.save(model);
            } else {
                // 新增
                model.setPublishState(isPublish);
                model.setCreateTime(now);
                model.setCreatorID(getCurrentUserId());
                model.setCreator(getCurrentUserName());
                model.setUpdateTime(model.getCreateTime());
                model.setUpdatorID(getCurrentUserId());
                model.setUpdator(getCurrentUserName());
                
                pageThemeDraftRepo.insert(model);
            }
            
            // 发布
            if (model.getPublishState() != null && model.getPublishState() == 1) {
                publishPageTheme(model, remark);
            }
            
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("修改配色失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 发布配色
     */
    private void publishPageTheme(PageThemeDraft model, String remark) {
        LocalDateTime now = LocalDateTime.now();
        Long mallID = model.getMallID();
        
        // 保存到发布
        Query query = new Query(Criteria.where("MallID").is(mallID));
        PageTheme pubModel = pageThemeRepo.getMongoTemplate().findOne(query, PageTheme.class);
        
        if (pubModel == null) {
            // 新增
            pubModel = new PageTheme();
            pubModel.setMallID(mallID);
            pubModel.setPublishState(1);
            pubModel.setThemeCode(model.getThemeCode());
            pubModel.setCreateTime(now);
            pubModel.setCreatorID(getCurrentUserId());
            pubModel.setCreator(getCurrentUserName());
            pubModel.setUpdateTime(now);
            pubModel.setUpdatorID(getCurrentUserId());
            pubModel.setUpdator(getCurrentUserName());
            
            pageThemeRepo.insert(pubModel);
        } else {
            // 修改
            pubModel.setPublishState(1);
            pubModel.setThemeCode(model.getThemeCode());
            pubModel.setUpdateTime(now);
            pubModel.setUpdatorID(getCurrentUserId());
            pubModel.setUpdator(getCurrentUserName());
            
            pageThemeRepo.save(pubModel);
        }
        
        // 添加页面配色修改历史
        addPageThemeLog(pubModel, remark);
        
        // TODO: 更新缓存
        // PageThemeCache.Instance.Set(cacheET);
    }

    /**
     * 增加页面配色修改历史
     */
    private void addPageThemeLog(PageTheme model, String remark) {
        PageThemeLog pageThemeLog = new PageThemeLog();
        pageThemeLog.setMallID(model.getMallID());
        pageThemeLog.setThemeCode(model.getThemeCode());
        pageThemeLog.setRemark(remark);
        pageThemeLog.setPublishState(model.getPublishState());
        pageThemeLog.setCreateTime(model.getCreateTime());
        pageThemeLog.setCreatorID(model.getCreatorID());
        pageThemeLog.setCreator(model.getCreator());
        pageThemeLog.setUpdateTime(model.getUpdateTime());
        pageThemeLog.setUpdatorID(model.getUpdatorID());
        pageThemeLog.setUpdator(model.getUpdator());
        
        pageThemeLogRepo.insert(pageThemeLog);
    }

    /**
     * 发布配色
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("PageThemePublish")
    @CheckPermission(Permission.PAGE_THEME_EDIT)
    @Operation(summary = "发布配色")
    public ApiResponse<Boolean> pageThemePublish(@RequestBody PageThemePublishRequest request) {
        try {
            Long id = request.getID();
            String remark = request.getRemark();
            
            if (id == null || id <= 0) {
                return ApiResponse.fail("无效的ID");
            }
            
            PageTheme originModel = pageThemeRepo.findById(id);
            if (originModel == null) {
                return ApiResponse.fail("找不到配色");
            }
            
            PageTheme model = new PageTheme();
            model.setId(originModel.getId());
            model.setMallID(originModel.getMallID());
            model.setStatus(originModel.getStatus());
            model.setCreateTime(originModel.getCreateTime());
            model.setCreatorID(originModel.getCreatorID());
            model.setCreator(originModel.getCreator());
            model.setThemeCode(originModel.getThemeCode());
            model.setThemeCssURL(originModel.getThemeCssURL());
            model.setPublishState(1);
            model.setUpdateTime(LocalDateTime.now());
            model.setUpdatorID(getCurrentUserId());
            model.setUpdator(getCurrentUserName());
            
            pageThemeRepo.save(model);
            
            // 添加页面配色修改历史
            addPageThemeLog(model, remark);
            
            return ApiResponse.success(true);
        } catch (Exception ex) {
            logger.error("发布配色失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 页面配色历史列表
     *
     * @return 历史列表页面
     */
    @GetMapping("PageThemeLogList")
    @CheckPermission(Permission.PAGE_THEME)
    @Operation(summary = "页面配色历史列表")
    public ApiResponse<PageThemeLogListResponse> pageThemeLogList() {
        try {
            PageThemeLogListResponse response = new PageThemeLogListResponse();
            response.setMallId(getCurrentMallId());
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面配色历史列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 页面配色历史列表视图
     *
     * @param request 请求参数
     * @return 历史列表数据
     */
    @GetMapping("PageThemeLogListView")
    @CheckPermission(Permission.PAGE_THEME)
    @Operation(summary = "页面配色历史列表视图")
    public ApiResponse<PageThemeLogListResponse> pageThemeLogListView(@ModelAttribute PageThemeLogListViewRequest request) {
        try {
            Long mallID = request.getMallID();
            int pageIndex = request.getPageIndex();
            int pageSize = request.getPageSize();
            String jsFunc = request.getJsFunc();
            
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            
            Query query = new Query(
                Criteria.where("MallID").is(mallID)
                    .and("PublishState").is(1)
            );
            query.with(org.springframework.data.domain.Sort.by(
                org.springframework.data.domain.Sort.Direction.DESC, "UpdateTime"
            ));
            query.limit(limit).skip(skip);
            
            List<PageThemeLog> list = pageThemeLogRepo.getMongoTemplate().find(query, PageThemeLog.class);
            long count = pageThemeLogRepo.getMongoTemplate().count(
                new Query(Criteria.where("MallID").is(mallID).and("PublishState").is(1)), 
                PageThemeLog.class
            );
            
            PageThemeLogListResponse response = new PageThemeLogListResponse();
            response.setList(ModelConverter.convertList(list, PageThemeLogListResponse.PageThemeLogDto.class));
            response.setTotal(count);
            response.setPager(getJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})"));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取页面配色历史列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 图标列表
     *
     * @return 图标列表页面
     */
    @GetMapping("IconList")
    @Operation(summary = "图标列表")
    public ApiResponse<IconListResponse> iconList() {
        try {
            IconListResponse response = new IconListResponse();
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取图标列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 图标列表视图
     *
     * @param request 请求参数
     * @return 图标列表数据
     */
    @GetMapping("IconListView")
    @Operation(summary = "图标列表视图")
    public ApiResponse<IconListViewResponse> iconListView(@ModelAttribute IconListViewRequest request) {
        try {
            Long mallID = request.getMallID();
            
            Query query = new Query(
                Criteria.where("MallID").is(mallID)
                    .and("Status").is(Status.Normal.getCode())
            );
            
            List<Icon> iconList = iconRepo.getMongoTemplate().find(query, Icon.class);
            
            IconListViewResponse response = new IconListViewResponse();
            response.setList(ModelConverter.convertList(iconList, IconListViewResponse.IconDto.class));
            response.setTotal((long)iconList.size());
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取图标列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 图标上传
     *
     * @return 图标上传页面
     */
    @GetMapping("IconUpload")
    @Operation(summary = "图标上传")
    public ApiResponse<Boolean> iconUpload() {
        return ApiResponse.success(true);
    }

    // ============ 私有方法 ============

    /**
     * 判断是否为运营用户
     */
    private boolean isOperatingUser() {
        try {
            var identity = getCurrentUser();
            if (identity != null) {
                // 简化判断：如果有用户信息，认为是运营用户
                return true;
            }
        } catch (Exception e) {
            logger.error("判断运营用户失败", e);
        }
        return false;
    }

    /**
     * 生成分页跳转链接
     */
    private String getJumperForAjax(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        int pageCount = (int) Math.ceil((double) totalCount / pageSize);
        if (pageCount <= 0) pageCount = 1;

        StringBuilder sb = new StringBuilder();
        sb.append("<div class='pagination'>");

        // 上一页
        if (pageIndex > 1) {
            sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex - 1))).append("\">上一页</a>");
        }

        // 页码
        int startPage = Math.max(1, pageIndex - 2);
        int endPage = Math.min(pageCount, pageIndex + 2);

        for (int i = startPage; i <= endPage; i++) {
            if (i == pageIndex) {
                sb.append("<span class='current'>").append(i).append("</span>");
            } else {
                sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(i))).append("\">").append(i).append("</a>");
            }
        }

        // 下一页
        if (pageIndex < pageCount) {
            sb.append("<a href=\"javascript:").append(jsFunc.replace("{0}", String.valueOf(pageIndex + 1))).append("\">下一页</a>");
        }

        sb.append("<span>共 ").append(totalCount).append(" 条</span>");
        sb.append("</div>");

        return sb.toString();
    }
}
