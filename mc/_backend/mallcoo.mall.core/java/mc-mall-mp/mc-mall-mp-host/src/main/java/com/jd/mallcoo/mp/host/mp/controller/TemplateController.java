package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.template.*;
import com.jd.mallcoo.mp.mp.contract.request.template.TemplateDoEditRequest;
import com.jd.mallcoo.mp.mp.contract.request.template.TemplateEditRequest;
import com.jd.mallcoo.mp.mp.contract.request.template.TemplateListRequest;
import com.jd.mallcoo.mp.mp.contract.request.template.TemplateListViewRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.template.TemplateDto;
import com.jd.mallcoo.mp.mp.contract.response.template.TemplateMapper;
import com.jd.mallcoo.mp.mp.contract.response.template.TemplateEditResponse;
import com.jd.mallcoo.mp.mp.contract.response.template.TemplateListPageResponse;
import com.jd.mallcoo.mp.mp.contract.response.template.TemplateListViewResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.TemplateRepo;
import com.jd.mallcoo.mp.pojo.entity.other.Template;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 模板管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.TemplateController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Template/")
@Tag(name = "模板管理")
public class TemplateController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(TemplateController.class);

    @Autowired
    private TemplateRepo templateRepo;

    /**
     * 模板列表
     *
     * @param request 请求参数
     * @return 模板列表数据
     */
    @GetMapping("List")
    @Operation(summary = "模板列表")
    public ApiResponse<TemplateListPageResponse> list(@ModelAttribute TemplateListRequest request) {
        try {
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

            Query query = buildTemplateQuery(request.getTitle(), request.getStatus());
            long totalCount = templateRepo.getMongoTemplate().count(query, Template.class);

            query.with(PageRequest.of(pageIndex - 1, pageSize));
            List<Template> templates = templateRepo.getMongoTemplate().find(query, Template.class);

            List<TemplateDto> dtoList = templates.stream()
                    .map(TemplateMapper.INSTANCE::toDto)
                    .collect(Collectors.toList());

            String pager = getJumperForAjax(pageIndex, pageSize, (int) totalCount, "List({0})");

            TemplateListPageResponse response = new TemplateListPageResponse();
            response.setList(dtoList);
            response.setTotalCount(totalCount);
            response.setPager(pager);
            response.setPageIndex(pageIndex);
            response.setPageSize(pageSize);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取模板列表失败", ex);
            return ApiResponse.fail("获取模板列表失败: " + ex.getMessage());
        }
    }

    /**
     * 编辑模板
     *
     * @param request 请求参数
     * @return 编辑页面数据
     */
    @GetMapping("Edit")
    @Operation(summary = "编辑模板")
    public ApiResponse<TemplateEditResponse> edit(@ModelAttribute TemplateEditRequest request) {
        try {
            Template template = null;
            if (request.getId() != null && request.getId() > 0) {
                template = templateRepo.get(Query.query(Criteria.where("_id").is(request.getId())));
            }

            TemplateEditResponse response = new TemplateEditResponse();

            if (template != null) {
                response.setTemplate(TemplateMapper.INSTANCE.toDto(template));
                response.setIsNew(false);
            } else {
                response.setTemplate(new TemplateDto());
                response.setIsNew(true);
            }

            response.setStatusOptions(getStatusOptions());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取模板编辑数据失败", ex);
            return ApiResponse.fail("获取模板编辑数据失败: " + ex.getMessage());
        }
    }

    /**
     * 模板列表视图
     *
     * @param request 请求参数
     * @return 列表视图数据
     */
    @GetMapping("ListView")
    @Operation(summary = "模板列表视图")
    @CheckPermission(Permission.TEMPLATE_LIST)
    public ApiResponse<TemplateListViewResponse> listView(@ModelAttribute TemplateListViewRequest request) {
        try {
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

            Query query = buildTemplateQuery(request.getTitle(), null);
            long totalCount = templateRepo.getMongoTemplate().count(query, Template.class);

            query.with(PageRequest.of(pageIndex - 1, pageSize));
            List<Template> templates = templateRepo.getMongoTemplate().find(query, Template.class);

            List<TemplateDto> dtoList = templates.stream()
                    .map(TemplateMapper.INSTANCE::toDto)
                    .collect(Collectors.toList());

            String pager = getJumperForAjax(pageIndex, pageSize, (int) totalCount, 
                    request.getJsFunc() != null ? request.getJsFunc() + "({0})" : "ListView({0})");

            TemplateListViewResponse response = new TemplateListViewResponse();
            response.setList(dtoList);
            response.setPager(pager);
            response.setTotalCount(totalCount);
            response.setPageIndex(pageIndex);
            response.setPageSize(pageSize);
            response.setJsFunc(request.getJsFunc());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取模板列表视图失败", ex);
            return ApiResponse.fail("获取模板列表视图失败: " + ex.getMessage());
        }
    }

    /**
     * 保存模板
     *
     * @param request 模板数据
     * @return 操作结果
     */
    @PostMapping("TemplateDoEdit")
    @Operation(summary = "保存模板")
    @CheckPermission(Permission.TEMPLATE_EDIT)
    public ApiResponse<TemplateDoEditResponse> templateDoEdit(@RequestBody TemplateDoEditRequest request) {
        try {
            Template model = request.getModel();
            String similarTemplateID = request.getSimilarTemplateID();
            
            if (model == null) {
                return ApiResponse.fail("模板数据不能为空");
            }

            Long updateID = getCurrentUserId();
            String updateName = getCurrentUserName();
            Template templateResult = null;

            if (model.getId() != null && model.getId() > 0) {
                // 编辑
                if (!"false".equalsIgnoreCase(similarTemplateID)) {
                    // 检查模板ID是否重复
                    boolean isExists = templateRepo.exist(Query.query(Criteria.where("TemplateID").is(model.getTemplateID())));
                    if (isExists) {
                        Template existTemplate = templateRepo.get(Query.query(Criteria.where("TemplateID").is(model.getTemplateID())));
                        if (existTemplate != null && !existTemplate.getId().equals(model.getId())) {
                            return ApiResponse.fail("保存失败,模板ID重复");
                        }
                    }
                }
                
                model.setUpdatorID(updateID);
                model.setUpdator(updateName);
                model.setUpdateTime(java.time.LocalDateTime.now());
                templateRepo.save(model);
                templateResult = model;
            } else {
                // 新增
                boolean isExists = templateRepo.exist(Query.query(Criteria.where("TemplateID").is(model.getTemplateID())));
                if (isExists) {
                    return ApiResponse.fail("保存失败,模板ID重复");
                }
                
                model.setCreaterID(updateID);
                model.setCreater(updateName);
                model.setCreateTime(java.time.LocalDateTime.now());
                templateRepo.insert(model);
                templateResult = model;
            }

            TemplateDoEditResponse response = new TemplateDoEditResponse();
            response.setSuccess(true);
            response.setTemplateDict(TemplateMapper.INSTANCE.toDto(templateResult));
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存模板失败", ex);
            return ApiResponse.fail("保存失败: " + ex.getMessage());
        }
    }

    /**
     * 更新模板状态（逻辑删除，修改状态为-1）
     *
     * @param id 模板ID
     * @return 操作结果
     */
    @PostMapping("UpdateStatus")
    @Operation(summary = "更新模板状态")
    @CheckPermission(Permission.TEMPLATE_EDIT)
    public ApiResponse<UpdateStatusResponse> updateStatus(@RequestParam("id") Long id) {
        try {
            Long updateID = getCurrentUserId();
            String updateName = getCurrentUserName();
            
            Template template = templateRepo.get(Query.query(Criteria.where("_id").is(id)));
            if (template == null) {
                return ApiResponse.fail("模板不存在");
            }
            
            // 逻辑删除，修改状态为-1
            template.setStatus(-1);
            template.setUpdatorID(updateID);
            template.setUpdator(updateName);
            template.setUpdateTime(java.time.LocalDateTime.now());
            templateRepo.save(template);
            
            UpdateStatusResponse response = new UpdateStatusResponse();
            response.setSuccess(true);
            response.setTemplateId(id);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("更新模板状态失败", ex);
            return ApiResponse.fail("更新失败: " + ex.getMessage());
        }
    }

    // ==================== 私有方法 ====================

    /**
     * 构建模板查询条件
     */
    private Query buildTemplateQuery(String title, Integer status) {
        Query query = new Query();

        // ID >= 0
        query.addCriteria(Criteria.where("_id").gte(0L));

        // 标题模糊查询
        if (title != null && !title.isEmpty()) {
            query.addCriteria(Criteria.where("Title").regex(".*" + title + ".*", "i"));
        }

        // 状态
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status));
        }

        return query;
    }

    /**
     * 获取状态选项
     */
    private String getStatusOptions() {
        return "[{\"value\":1,\"text\":\"启用\",\"selected\":true},{" +
               "\"value\":2,\"text\":\"禁用\",\"selected\":false}]";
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
