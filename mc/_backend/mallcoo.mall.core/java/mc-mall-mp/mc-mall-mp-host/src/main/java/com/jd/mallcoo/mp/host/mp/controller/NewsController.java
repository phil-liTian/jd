package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.NewsType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.mp.contract.request.news.NewsListRequest;
import com.jd.mallcoo.mp.mp.contract.request.news.UpdateNewsStatusRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.NewsDto;
import com.jd.mallcoo.mp.mp.contract.response.news.IndexListPageResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.ListPageResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.NewFunctionListResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.NewsEditResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.NewsIndexResponse;
import com.jd.mallcoo.mp.mp.contract.response.news.NewsListResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.index.News;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 公告与通知 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.NewsController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("News/")
@Tag(name = "公告与通知")
public class NewsController extends BaseController {

    @Autowired
    private NewsRepo newsRepo;

    /**
     * 运营平台、商场平台首页 新功能和公告的Tip
     *
     * @return 公告数据
     */
    @GetMapping("IndexTip")
    @Operation(summary = "首页公告Tip")
    public ApiResponse<NewsIndexResponse> indexTip() {
        try {
            // 新功能列表 - categoryID=1
            List<News> newFunctionList = newsRepo.getNoticeList("", NewsType.NewFunction.getCode(), false,
                    Status.Normal, 1, 3, true);
            // 公告列表 - categoryID=2
            List<News> announcementList = newsRepo.getNoticeList("", NewsType.Announcement.getCode(), false, Status.Normal, 1, 3, true);

            NewsIndexResponse response = new NewsIndexResponse();
            response.setNewFunctionList(convertToNewsDtoList(newFunctionList));
            response.setAnnouncementList(convertToNewsDtoList(announcementList));

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 公告列表页面
     *
     * @return 页面响应
     */
    @GetMapping("IndexList")
    @Operation(summary = "公告列表页面")
    public ApiResponse<IndexListPageResponse> indexList() {
        try {
            IndexListPageResponse response = new IndexListPageResponse();
            response.setViewName("IndexList");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 新MP后台首页公告
     *
     * @param mallId    商场ID
     * @param jsFunc    JS回调函数
     * @param pageIndex 页码
     * @param pageSize  页大小
     * @return 公告列表数据
     */
    @GetMapping("IndexListView")
    @Operation(summary = "新MP后台首页公告")
    public ApiResponse<NewsListResponse> indexListView(
            @RequestParam(value = "mallId", required = false) Long mallId,
            @RequestParam(value = "jsFunc", required = false, defaultValue = "") String jsFunc,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        try {
            // 获取公告列表（通知类型，不限制分类）
            List<News> noticeList = newsRepo.getNoticeList("", null, false, Status.Normal, pageIndex, pageSize, true);
            // 获取总数
            long count = getNoticeCount("", null, false, Status.Normal.getCode(), true);

            // 构建分页信息
            String pager = getJumperForAjax(pageIndex, pageSize, (int) count, jsFunc + "({0})");

            NewsListResponse response = new NewsListResponse();
            response.setList(convertToNewsDtoList(noticeList));
            response.setPager(pager);
            response.setMallID(mallId);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取公告总数
     */
    private long getNoticeCount(String title, Integer categoryID, boolean isPubDate, Integer status, boolean mpIndex) {
        Query query = buildNoticeQuery(title, categoryID, isPubDate, status, mpIndex);
        return newsRepo.getMongoTemplate().count(query, News.class);
    }

    /**
     * 构建公告查询条件
     */
    private Query buildNoticeQuery(String title, Integer categoryID, boolean isPubDate, Integer status, boolean mpIndex) {
        Query query = new Query();

        // ID >= 0
        query.addCriteria(Criteria.where("_id").gte(0L));

        // 发布时间条件
        if (!isPubDate) {
            query.addCriteria(Criteria.where("PubDateStart").lt(LocalDateTime.now()));
        }

        // 标题模糊查询
        if (title != null && !title.isEmpty()) {
            Pattern pattern = Pattern.compile(".*" + title + ".*", Pattern.CASE_INSENSITIVE);
            query.addCriteria(Criteria.where("Title").regex(pattern));
        }

        // 类别ID
        if (categoryID != null) {
            query.addCriteria(Criteria.where("CategoryID").is(categoryID));
        }

        // 状态
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status));
        }

        // MP首页只查询 1|运营平台 4|云CRM 的公告
        if (mpIndex) {
            Criteria platformCriteria = new Criteria().orOperator(
                    Criteria.where("PlatformID").is(1),
                    Criteria.where("PlatformID").is(4),
                    Criteria.where("PlatformID").isNull()
            );
            query.addCriteria(platformCriteria);
        }

        return query;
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

    /**
     * 新功能列表
     *
     * @param categoryID 分类ID
     * @return 页面响应
     */
    @GetMapping("NewFunctionList")
    @CheckPermission(Permission.NEWS_LIST)
    @Operation(summary = "新功能列表")
    public ApiResponse<NewFunctionListResponse> newFunctionList(
            @RequestParam(value = "categoryID", defaultValue = "1") Integer categoryID) {
        try {
            NewFunctionListResponse response = new NewFunctionListResponse();
            response.setViewName("List");
            response.setCategoryID(categoryID);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 列表页面
     *
     * @return 页面响应
     */
    @GetMapping("List")
    @CheckPermission(Permission.NEWS_LIST)
    @Operation(summary = "公告列表")
    public ApiResponse<ListPageResponse> list() {
        try {
            ListPageResponse response = new ListPageResponse();
            response.setViewName("List");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取公告列表数据
     *
     * @param request 请求参数
     * @return 列表数据
     */
    @GetMapping("ListView")
    @CheckPermission(Permission.NEWS_LIST)
    @Operation(summary = "获取公告列表数据")
    public ApiResponse<NewsListResponse> listView(@ModelAttribute NewsListRequest request) {
        try {
            // 获取列表（按发布时间排序）
            List<News> list = newsRepo.getNoticeList(request.getTitle(), request.getCategoryID(), true, null, request.getPageIndex(), request.getPageSize(), false);
            long count = getNoticeCount(request.getTitle(), request.getCategoryID(), true, null, false);

            // 构建分页
            String pager = getJumperForAjax(request.getPageIndex(), request.getPageSize(), (int) count, request.getJsFunc() + "({0})");

            NewsListResponse response = new NewsListResponse();
            response.setList(convertToNewsDtoList(list));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 根据id修改状态（删除）
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("UpdateNewsStatus")
    @CheckPermission(Permission.NEWS_EDIT)
    @Operation(summary = "修改公告状态")
    public ApiResponse<Boolean> updateNewsStatus(@ModelAttribute UpdateNewsStatusRequest request) {
        try {
            // 更新状态
            Query query = new Query(Criteria.where("_id").is(request.getId()));
            Update update = new Update();
            update.set("Status", request.getStatus());
            update.set("UpdateTime", LocalDateTime.now());
            update.set("UpdateUserID", getCurrentUserId());
            update.set("UpdateUser", getCurrentUserName());

            newsRepo.getMongoTemplate().updateFirst(query, update, News.class);

            return ApiResponse.success(true);
        } catch (Exception ex) {
            return ApiResponse.fail("错误，操作失败！" + ex.getMessage());
        }
    }

    /**
     * 新增、编辑页面
     *
     * @param id 公告ID
     * @return 视图数据
     */
    @GetMapping("Edit")
    @CheckPermission(Permission.NEWS_EDIT)
    @Operation(summary = "编辑公告")
    public ApiResponse<NewsEditResponse> edit(@RequestParam(value = "id", required = false) Long id) {
        try {
            News news = new News();
            if (id != null && id > 0) {
                news = newsRepo.get(Query.query(Criteria.where("_id").is(id)));
            }

            // 获取新闻类型选项
            String newType = getBasicDictOptions("NewsType", news.getCategoryID() != null ? news.getCategoryID().toString() : "");
            // 获取发布平台选项
            String publishPlatform = getBasicDictOptions("PublishPlatform", news.getPlatformID() != null ? news.getPlatformID().toString() : "");

            NewsEditResponse response = new NewsEditResponse();
            response.setNews(convertToNewsDto(news));
            response.setNewType(newType);
            response.setPublishPlatform(publishPlatform);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取基础字典选项（模拟）
     */
    private String getBasicDictOptions(String dictType, String selectVal) {
        // 简化实现，实际应该从基础数据服务获取
        if ("NewsType".equals(dictType)) {
            return "[{\"value\":1,\"text\":\"新功能\",\"selected\":" + ("1".equals(selectVal) ? "true" : "false") + "}," +
                   "{\"value\":2,\"text\":\"公告\",\"selected\":" + ("2".equals(selectVal) ? "true" : "false") + "}]";
        } else if ("PublishPlatform".equals(dictType)) {
            return "[{\"value\":1,\"text\":\"运营平台\",\"selected\":" + ("1".equals(selectVal) ? "true" : "false") + "}," +
                   "{\"value\":2,\"text\":\"商场平台\",\"selected\":" + ("2".equals(selectVal) ? "true" : "false") + "}," +
                   "{\"value\":4,\"text\":\"云CRM\",\"selected\":" + ("4".equals(selectVal) ? "true" : "false") + "}]";
        }
        return "[]";
    }

    /**
     * 保存公告
     *
     * @param data     公告数据(JSON)
     * @param category 分类
     * @param platform 平台
     * @param pContent 内容
     * @return 操作结果
     */
    @PostMapping("PostNews")
    @CheckPermission(Permission.NEWS_EDIT)
    @Operation(summary = "保存公告")
    public ApiResponse<Boolean> postNews(
            @RequestParam("data") String data,
            @RequestParam("Category") String category,
            @RequestParam("Platform") String platform,
            @RequestParam("pContent") String pContent) {
        try {
            // 解析JSON数据
            com.fasterxml.jackson.databind.ObjectMapper mapper = new com.fasterxml.jackson.databind.ObjectMapper();
            mapper.registerModule(new com.fasterxml.jackson.datatype.jsr310.JavaTimeModule());
            News model = mapper.readValue(data, News.class);

            // 设置内容
            if (pContent != null && !pContent.trim().isEmpty()) {
                model.setContent(pContent);
            }
            model.setCategory(category);
            model.setPlatform(platform);


            if (model.getId() == null || model.getId() == 0) {
                // 新增
                model.setStatus(Status.Normal.getCode());
                model.setCreateTime(LocalDateTime.now());

                model.setCreatorID(getCurrentUserId());
                model.setCreator(getCurrentUserName());

                newsRepo.insert(model);
            } else {
                // 修改
                News originModel = newsRepo.get(Query.query(Criteria.where("_id").is(model.getId())));
                if (originModel != null) {
                    // 保留原值
                    model.setStatus(originModel.getStatus());
                    model.setCreateTime(originModel.getCreateTime());
                    model.setCreatorID(originModel.getCreatorID());
                    model.setCreator(originModel.getCreator());

                    // 更新字段
                    model.setUpdateTime(LocalDateTime.now());
                    model.setUpdateUserID(getCurrentUserId());
                    model.setUpdateUser(getCurrentUserName());

                    
                    // 保存更新
                    Query query = new Query(Criteria.where("_id").is(model.getId()));
                    Update update = new Update();
                    update.set("Title", model.getTitle());
                    update.set("Content", model.getContent());
                    update.set("CategoryID", model.getCategoryID());
                    update.set("Category", model.getCategory());
                    update.set("PlatformID", model.getPlatformID());
                    update.set("Platform", model.getPlatform());
                    update.set("MallID", model.getMallID());
                    update.set("PubDateStart", model.getPubDateStart());
                    update.set("UpdateTime", model.getUpdateTime());
                    update.set("UpdateUserID", model.getUpdateUserID());
                    update.set("UpdateUser", model.getUpdateUser());

                    newsRepo.getMongoTemplate().updateFirst(query, update, News.class);
                }
            }

            return ApiResponse.success(true);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 详情页面
     *
     * @param id 公告ID
     * @return 详情数据
     */
    @GetMapping("Detail")
    @Operation(summary = "公告详情")
    public ApiResponse<NewsDto> detail(@RequestParam("id") Long id) {
        try {
            News news = newsRepo.get(Query.query(Criteria.where("_id").is(id)));
            return ApiResponse.success(convertToNewsDto(news));
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 删除公告
     *
     * @param id 公告ID
     * @return 操作结果
     */
    @PostMapping("Delete")
    @CheckPermission(Permission.NEWS_EDIT)
    @Operation(summary = "删除公告")
    public ApiResponse<Boolean> delete(@RequestParam("id") Long id) {
        try {

            Query query = new Query(Criteria.where("_id").is(id));
            Update update = new Update();
            update.set("Status", Status.Freezed.getCode());
            update.set("UpdateTime", LocalDateTime.now());
            update.set("UpdateUserID", getCurrentUserId());
            update.set("UpdateUser", getCurrentUserName());

            newsRepo.getMongoTemplate().updateFirst(query, update, News.class);
            return ApiResponse.success(true);
        } catch (Exception ex) {
            return ApiResponse.fail("删除失败: " + ex.getMessage());
        }
    }

    /**
     * 上传图片（预留方法）
     *
     * @return 上传结果
     */
    @PostMapping("UploadImage")
    @Operation(summary = "上传图片")
    public ApiResponse<String> uploadImage() {
        try {
            // 图片上传逻辑待实现
            return ApiResponse.success("");
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 将News实体列表转换为NewsDto列表
     */
    private List<NewsDto> convertToNewsDtoList(List<News> newsList) {
        if (newsList == null) {
            return null;
        }
        return newsList.stream()
                .map(this::convertToNewsDto)
                .collect(Collectors.toList());
    }

    /**
     * 将News实体转换为NewsDto
     */
    private NewsDto convertToNewsDto(News news) {
        if (news == null) {
            return null;
        }
        NewsDto dto = new NewsDto();
        dto.setId(news.getId());
        dto.setTitle(news.getTitle());
        dto.setContent(news.getContent());
        dto.setMallID(news.getMallID());
        dto.setStatus(news.getStatus());
        dto.setCreateTime(news.getCreateTime());
        dto.setUpdateTime(news.getUpdateTime());
        dto.setCategoryID(news.getCategoryID());
        dto.setCategory(news.getCategory());
        dto.setPlatformID(news.getPlatformID());
        dto.setPlatform(news.getPlatform());
        dto.setCreatorID(news.getCreatorID());
        dto.setCreator(news.getCreator());
        dto.setUpdateUserID(news.getUpdateUserID());
        dto.setUpdateUser(news.getUpdateUser());
        dto.setPubDateStart(news.getPubDateStart());
        return dto;
    }
}
