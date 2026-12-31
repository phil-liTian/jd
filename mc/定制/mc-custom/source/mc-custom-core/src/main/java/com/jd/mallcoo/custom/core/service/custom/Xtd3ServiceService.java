package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.xtd3service.Xtd3ServiceItemDetailRequest;
import com.jd.mallcoo.custom.contract.response.xtd3service.Xtd3ServiceCategoryListResponse;
import com.jd.mallcoo.custom.contract.response.xtd3service.Xtd3ServiceItemDetailResponse;
import com.jd.mallcoo.custom.contract.response.xtd3service.Xtd3ServiceItemDto;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service.Xtd3ServiceCategory;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service.Xtd3ServiceItem;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 新天地V3 服务管理 C 端服务
 *
 * 复用旧表 XTDServiceConfig，通过 Level 字段区分分类(Level=1)和服务项(Level=2)。
 * C 端查询启用的服务分类列表（带服务项） + 服务项详情
 */
@Service
public class Xtd3ServiceService extends ServiceBase {

    private static final int LEVEL_CATEGORY = 1;
    private static final int LEVEL_ITEM = 2;

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * C端查询服务分类列表（带启用的服务项）
     * 仅返回 BizStatus=1 且未删除的分类，置顶排首位，按 SortOrder 排序
     */
    public List<Xtd3ServiceCategoryListResponse> getCategoryList(BaseUserIdRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        // 查询启用的分类：置顶(IsTop=true)排首位，再按 SortOrder 升序
        Query catQuery = new Query(Criteria.where("MallID").is(mallID)
                .and("Level").is(LEVEL_CATEGORY)
                .and("BizStatus").is(1)
                .and("IsDel").ne(true));
        catQuery.with(Sort.by(
                new Sort.Order(Sort.Direction.DESC, "IsTop"),
                new Sort.Order(Sort.Direction.ASC, "SortOrder")));
        List<Xtd3ServiceCategory> categories = mongoTemplate.find(catQuery, Xtd3ServiceCategory.class);

        if (categories.isEmpty()) {
            return new ArrayList<>();
        }

        // 查询所有启用的服务项
        List<Long> catIds = categories.stream().map(Xtd3ServiceCategory::getId).collect(Collectors.toList());
        Query itemQuery = new Query(Criteria.where("MallID").is(mallID)
                .and("Level").is(LEVEL_ITEM)
                .and("ParentId").in(catIds)
                .and("BizStatus").is(1)
                .and("IsDel").ne(true));
        itemQuery.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        List<Xtd3ServiceItem> allItems = mongoTemplate.find(itemQuery, Xtd3ServiceItem.class);

        // 按分类ID分组
        Map<Long, List<Xtd3ServiceItem>> itemMap = allItems.stream()
                .collect(Collectors.groupingBy(Xtd3ServiceItem::getCategoryId));

        // 组装响应
        List<Xtd3ServiceCategoryListResponse> result = new ArrayList<>();
        for (Xtd3ServiceCategory cat : categories) {
            Xtd3ServiceCategoryListResponse resp = new Xtd3ServiceCategoryListResponse();
            resp.setId(cat.getId());
            resp.setCategoryName(cat.getCategoryName());
            resp.setImage(cat.getImage());
            resp.setIsTop(cat.getIsTop());
            resp.setTopImage(cat.getTopImage());

            List<Xtd3ServiceItem> items = itemMap.get(cat.getId());
            if (items != null) {
                List<Xtd3ServiceItemDto> itemDtos = new ArrayList<>();
                for (Xtd3ServiceItem item : items) {
                    Xtd3ServiceItemDto dto = new Xtd3ServiceItemDto();
                    dto.setId(item.getId());
                    dto.setItemName(item.getItemName());
                    dto.setThumbnailImage(item.getThumbnailImage());
                    dto.setDescription(item.getDescription());
                    itemDtos.add(dto);
                }
                resp.setItems(itemDtos);
            } else {
                resp.setItems(new ArrayList<>());
            }
            result.add(resp);
        }
        return result;
    }

    /**
     * C端查询服务项详情
     */
    public Xtd3ServiceItemDetailResponse getItemDetail(Xtd3ServiceItemDetailRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        if (request.getItemId() <= 0) {
            throw new BizException(0, "服务项ID不能为空");
        }

        Xtd3ServiceItem item = mongoTemplate.findOne(
                new Query(Criteria.where("_id").is(request.getItemId())
                        .and("MallID").is(mallID)
                        .and("Level").is(LEVEL_ITEM)
                        .and("BizStatus").is(1)
                        .and("IsDel").ne(true)),
                Xtd3ServiceItem.class);
        if (item == null) {
            throw new BizException(0, "服务项不存在或已下架");
        }

        Xtd3ServiceItemDetailResponse resp = new Xtd3ServiceItemDetailResponse();
        resp.setId(item.getId());
        resp.setCategoryId(item.getCategoryId());
        resp.setItemName(item.getItemName());
        resp.setThumbnailImage(item.getThumbnailImage());
        resp.setDescription(item.getDescription());
        resp.setContent(item.getContent());

        // 查分类名称
        Xtd3ServiceCategory cat = mongoTemplate.findById(item.getCategoryId(), Xtd3ServiceCategory.class);
        if (cat != null) {
            resp.setCategoryName(cat.getCategoryName());
        }
        return resp;
    }
}
