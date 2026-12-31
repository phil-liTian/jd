package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceCategoryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceItemQueryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceItemRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceSortRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceCategoryResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceItemDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceItemPageResponse;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service.Xtd3ServiceCategory;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service.Xtd3ServiceItem;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 新天地V3 服务管理 — 管理后台服务
 *
 * 复用旧表 XTDServiceConfig，通过 Level 字段区分分类(Level=1)和服务项(Level=2)。
 * 分类：列表、新建/编辑、删除、启用/禁用、置顶、排序
 * 服务项：分页列表、新建/编辑、删除、启用/禁用、排序
 */
@Service
public class Xtd3ServiceMpService extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /** 旧表集合名 */
    private static final String COLLECTION = "XTDServiceConfig";
    /** 分类层级 */
    private static final int LEVEL_CATEGORY = 1;
    /** 服务项层级 */
    private static final int LEVEL_ITEM = 2;

    @Autowired
    private MongoTemplate mongoTemplate;

    // ========== 服务分类 ==========

    /**
     * 查询服务分类列表
     */
    public Xtd3ServiceCategoryResponse getCategoryList(IdRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(LEVEL_CATEGORY)
                .and("IsDel").ne(true));
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        List<Xtd3ServiceCategory> list = mongoTemplate.find(query, Xtd3ServiceCategory.class);

        List<Xtd3ServiceCategoryResponse.CategoryItem> items = new ArrayList<>();
        for (Xtd3ServiceCategory cat : list) {
            items.add(convertCategory(cat));
        }
        Xtd3ServiceCategoryResponse resp = new Xtd3ServiceCategoryResponse();
        resp.setList(items);
        return resp;
    }

    /**
     * 新建/编辑服务分类
     */
    public Boolean saveCategory(Xtd3ServiceCategoryRequest request) {
        if (request.getCategoryName() == null || request.getCategoryName().trim().isEmpty()) {
            throw new BizException(0, "分类名称不能为空");
        }
        if (request.getCategoryName().length() > 10) {
            throw new BizException(0, "分类名称限10字");
        }

        if (request.getId() != null && request.getId() > 0) {
            // 编辑
            Xtd3ServiceCategory cat = mongoTemplate.findById(request.getId(), Xtd3ServiceCategory.class);
            if (cat == null) {
                throw new BizException(0, "分类不存在");
            }
            Update update = new Update();
            update.set("ServiceName", request.getCategoryName().trim());
            update.set("Image", request.getImage());
            update.set("TopImage", request.getTopImage());
            update.set("IsTop", request.getIsTop());
            update.set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(new Query(Criteria.where("_id").is(request.getId())),
                    update, Xtd3ServiceCategory.class);

            // 置顶时取消其他分类的置顶
            if (Boolean.TRUE.equals(request.getIsTop())) {
                cancelOtherTop(request.getMallID(), request.getId());
            }
        } else {
            // 新建
            Xtd3ServiceCategory cat = new Xtd3ServiceCategory();
            cat.setMallid(request.getMallID());
            cat.setLevel(LEVEL_CATEGORY);
            cat.setCategoryName(request.getCategoryName().trim());
            cat.setImage(request.getImage());
            cat.setTopImage(request.getTopImage());
            cat.setIsTop(request.getIsTop());
            cat.setSortOrder(getNextSortOrder(request.getMallID(), LEVEL_CATEGORY));
            cat.setCreateTime(LocalDateTime.now());
            cat.setUpdateTime(LocalDateTime.now());
            mongoTemplate.insert(cat);

            // 置顶时取消其他分类的置顶
            if (Boolean.TRUE.equals(request.getIsTop())) {
                cancelOtherTop(request.getMallID(), cat.getId());
            }
        }
        return true;
    }

    /**
     * 删除服务分类（校验是否有服务项）
     */
    public Boolean deleteCategory(IdRequest request) {
        long count = mongoTemplate.count(
                new Query(Criteria.where("MallID").is(request.getMallID())
                        .and("Level").is(LEVEL_ITEM)
                        .and("ParentId").is(request.getId())
                        .and("IsDel").ne(true)),
                Xtd3ServiceItem.class);
        if (count > 0) {
            throw new BizException(0, "该分类下有服务项，无法删除");
        }
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3ServiceCategory.class);
        return true;
    }

    /**
     * 切换分类启用/禁用
     */
    public Boolean changeCategoryStatus(Xtd3ServiceStatusRequest request) {
        Xtd3ServiceCategory cat = mongoTemplate.findById(request.getId(), Xtd3ServiceCategory.class);
        if (cat == null) {
            throw new BizException(0, "分类不存在");
        }
        int newStatus = cat.getBizStatus() == 1 ? 2 : 1;
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("BizStatus", newStatus).set("UpdateTime", LocalDateTime.now()),
                Xtd3ServiceCategory.class);
        return true;
    }

    /**
     * 切换分类置顶
     */
    public Boolean changeCategoryTop(Xtd3ServiceStatusRequest request) {
        Xtd3ServiceCategory cat = mongoTemplate.findById(request.getId(), Xtd3ServiceCategory.class);
        if (cat == null) {
            throw new BizException(0, "分类不存在");
        }
        boolean newTop = !Boolean.TRUE.equals(cat.getIsTop());
        Update update = new Update();
        update.set("IsTop", newTop);
        update.set("UpdateTime", LocalDateTime.now());
        if (newTop) {
            update.set("TopImage", cat.getTopImage());
        }
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                update, Xtd3ServiceCategory.class);

        // 置顶时取消其他分类的置顶
        if (newTop) {
            cancelOtherTop(request.getMallID(), request.getId());
        }
        return true;
    }

    /**
     * 拖拽排序分类
     */
    public Boolean sortCategory(Xtd3ServiceSortRequest request) {
        if (request.getIds() == null || request.getIds().isEmpty()) {
            return true;
        }
        for (int i = 0; i < request.getIds().size(); i++) {
            mongoTemplate.updateFirst(
                    new Query(Criteria.where("_id").is(request.getIds().get(i))),
                    new Update().set("SortOrder", (long) i).set("UpdateTime", LocalDateTime.now()),
                    Xtd3ServiceCategory.class);
        }
        return true;
    }

    // ========== 服务项 ==========

    /**
     * 分页查询服务项列表
     */
    public Xtd3ServiceItemPageResponse getItemList(Xtd3ServiceItemQueryRequest request) {
        int pageIndex = request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() > 0 ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(LEVEL_ITEM)
                .and("IsDel").ne(true);
        if (request.getCategoryId() != null && request.getCategoryId() > 0) {
            criteria.and("ParentId").is(request.getCategoryId());
        }
        if (request.getKeyword() != null && !request.getKeyword().trim().isEmpty()) {
            criteria.and("ServiceName").regex(request.getKeyword().trim(), "i");
        }
        if (request.getBizStatus() != null && request.getBizStatus() > 0) {
            criteria.and("BizStatus").is(request.getBizStatus());
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, Xtd3ServiceItem.class);
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<Xtd3ServiceItem> list = mongoTemplate.find(query, Xtd3ServiceItem.class);

        // 批量查分类名称
        List<Long> catIds = list.stream().map(Xtd3ServiceItem::getCategoryId).distinct().collect(Collectors.toList());
        Map<Long, String> catNameMap = new java.util.HashMap<>();
        if (!catIds.isEmpty()) {
            List<Xtd3ServiceCategory> cats = mongoTemplate.find(
                    new Query(Criteria.where("_id").in(catIds)), Xtd3ServiceCategory.class);
            for (Xtd3ServiceCategory c : cats) {
                catNameMap.put(c.getId(), c.getCategoryName());
            }
        }

        List<Xtd3ServiceItemPageResponse.ItemDto> items = new ArrayList<>();
        for (Xtd3ServiceItem item : list) {
            items.add(convertItem(item, catNameMap.getOrDefault(item.getCategoryId(), "")));
        }

        Xtd3ServiceItemPageResponse resp = new Xtd3ServiceItemPageResponse();
        resp.setList(items);
        resp.setTotal((int) total);
        resp.setPageIndex(pageIndex);
        resp.setPageSize(pageSize);
        return resp;
    }

    /**
     * 新建/编辑服务项
     */
    public Boolean saveItem(Xtd3ServiceItemRequest request) {
        if (request.getItemName() == null || request.getItemName().trim().isEmpty()) {
            throw new BizException(0, "服务名称不能为空");
        }
        if (request.getItemName().length() > 10) {
            throw new BizException(0, "服务名称限10字");
        }
        if (request.getCategoryId() == null || request.getCategoryId() <= 0) {
            throw new BizException(0, "请选择所属分类");
        }
        // 校验分类存在
        Xtd3ServiceCategory cat = mongoTemplate.findById(request.getCategoryId(), Xtd3ServiceCategory.class);
        if (cat == null || (cat.getIsDel() != null && cat.getIsDel())) {
            throw new BizException(0, "所属分类不存在");
        }

        if (request.getId() != null && request.getId() > 0) {
            // 编辑
            Xtd3ServiceItem item = mongoTemplate.findById(request.getId(), Xtd3ServiceItem.class);
            if (item == null) {
                throw new BizException(0, "服务项不存在");
            }
            Update update = new Update();
            update.set("ParentId", request.getCategoryId());
            update.set("ServiceName", request.getItemName().trim());
            update.set("ThumbnailImage", request.getThumbnailImage());
            update.set("Description", request.getDescription());
            update.set("Content", request.getContent());
            update.set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(new Query(Criteria.where("_id").is(request.getId())),
                    update, Xtd3ServiceItem.class);
        } else {
            // 新建
            Xtd3ServiceItem item = new Xtd3ServiceItem();
            item.setMallid(request.getMallID());
            item.setLevel(LEVEL_ITEM);
            item.setCategoryId(request.getCategoryId());
            item.setItemName(request.getItemName().trim());
            item.setThumbnailImage(request.getThumbnailImage());
            item.setDescription(request.getDescription());
            item.setContent(request.getContent());
            item.setSortOrder(getNextSortOrder(request.getMallID(), LEVEL_ITEM));
            item.setCreateTime(LocalDateTime.now());
            item.setUpdateTime(LocalDateTime.now());
            mongoTemplate.insert(item);
        }
        return true;
    }

    /**
     * 查询服务项详情（含富文本内容）
     */
    public Xtd3ServiceItemDetailResponse getItemDetail(IdRequest request) {
        Xtd3ServiceItem item = mongoTemplate.findById(request.getId(), Xtd3ServiceItem.class);
        if (item == null || (item.getIsDel() != null && item.getIsDel())) {
            throw new BizException(0, "服务项不存在");
        }
        Xtd3ServiceItemDetailResponse resp = new Xtd3ServiceItemDetailResponse();
        resp.setId(item.getId());
        resp.setCategoryId(item.getCategoryId());
        resp.setItemName(item.getItemName());
        resp.setThumbnailImage(item.getThumbnailImage());
        resp.setDescription(item.getDescription());
        resp.setContent(item.getContent());
        return resp;
    }

    /**
     * 删除服务项
     */
    public Boolean deleteItem(IdRequest request) {
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3ServiceItem.class);
        return true;
    }

    /**
     * 切换服务项启用/禁用
     */
    public Boolean changeItemStatus(Xtd3ServiceStatusRequest request) {
        Xtd3ServiceItem item = mongoTemplate.findById(request.getId(), Xtd3ServiceItem.class);
        if (item == null) {
            throw new BizException(0, "服务项不存在");
        }
        int newStatus = item.getBizStatus() == 1 ? 2 : 1;
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("BizStatus", newStatus).set("UpdateTime", LocalDateTime.now()),
                Xtd3ServiceItem.class);
        return true;
    }

    /**
     * 拖拽排序服务项
     */
    public Boolean sortItem(Xtd3ServiceSortRequest request) {
        if (request.getIds() == null || request.getIds().isEmpty()) {
            return true;
        }
        for (int i = 0; i < request.getIds().size(); i++) {
            mongoTemplate.updateFirst(
                    new Query(Criteria.where("_id").is(request.getIds().get(i))),
                    new Update().set("SortOrder", (long) i).set("UpdateTime", LocalDateTime.now()),
                    Xtd3ServiceItem.class);
        }
        return true;
    }

    // ========== 私有方法 ==========

    private void cancelOtherTop(Long mallID, long currentId) {
        mongoTemplate.updateMulti(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("Level").is(LEVEL_CATEGORY)
                        .and("_id").ne(currentId)
                        .and("IsDel").ne(true)),
                new Update().set("IsTop", false),
                Xtd3ServiceCategory.class);
    }

    private long getNextSortOrder(Long mallID, int level) {
        long count = mongoTemplate.count(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("Level").is(level)
                        .and("IsDel").ne(true)),
                COLLECTION);
        return count;
    }

    private Xtd3ServiceCategoryResponse.CategoryItem convertCategory(Xtd3ServiceCategory cat) {
        Xtd3ServiceCategoryResponse.CategoryItem item = new Xtd3ServiceCategoryResponse.CategoryItem();
        item.setId(cat.getId());
        item.setCategoryName(cat.getCategoryName());
        item.setImage(cat.getImage());
        item.setIsTop(cat.getIsTop());
        item.setTopImage(cat.getTopImage());
        item.setSortOrder(cat.getSortOrder());
        item.setBizStatus(cat.getBizStatus());
        item.setCreateTime(cat.getCreateTime() != null ? cat.getCreateTime().format(DTF) : null);
        item.setUpdateTime(cat.getUpdateTime() != null ? cat.getUpdateTime().format(DTF) : null);
        return item;
    }

    private Xtd3ServiceItemPageResponse.ItemDto convertItem(Xtd3ServiceItem item, String categoryName) {
        Xtd3ServiceItemPageResponse.ItemDto dto = new Xtd3ServiceItemPageResponse.ItemDto();
        dto.setId(item.getId());
        dto.setCategoryId(item.getCategoryId());
        dto.setCategoryName(categoryName);
        dto.setItemName(item.getItemName());
        dto.setThumbnailImage(item.getThumbnailImage());
        dto.setDescription(item.getDescription());
        dto.setSortOrder(item.getSortOrder());
        dto.setBizStatus(item.getBizStatus());
        dto.setCreateTime(item.getCreateTime() != null ? item.getCreateTime().format(DTF) : null);
        dto.setUpdateTime(item.getUpdateTime() != null ? item.getUpdateTime().format(DTF) : null);
        return dto;
    }
}
