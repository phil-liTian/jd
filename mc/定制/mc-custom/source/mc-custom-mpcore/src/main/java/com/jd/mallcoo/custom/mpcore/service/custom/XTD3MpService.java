package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3.*;
import com.jd.mallcoo.custom.mp.contract.response.xtd3.*;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3CardLevelBg;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3Rights;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCardLevel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCategory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 新天地V3 会员权益管理后台服务
 */
@Service
public class XTD3MpService extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private MongoTemplate mongoTemplate;

    // ============ 权益分类 ============

    /**
     * 分类列表（分页/筛选）
     */
    public Xtd3CategoryListResponse queryCategoryList(Xtd3QueryCategoryListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);
        if (request.getName() != null && !request.getName().isEmpty()) {
            criteria.and("Name").is(request.getName());
        }
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        Query query = new Query(criteria).with(Sort.by(Sort.Direction.ASC, "Sort"));
        List<Xtd3RightsCategory> list = mongoTemplate.find(query, Xtd3RightsCategory.class);

        Xtd3CategoryListResponse response = new Xtd3CategoryListResponse();
        response.setList(list.stream().map(c -> {
            Xtd3CategoryListResponse.CategoryItem item = new Xtd3CategoryListResponse.CategoryItem();
            item.setId(c.getId());
            item.setName(c.getName());
            item.setIcon(c.getIcon());
            item.setIcons(toCategoryIconsResponse(c.getIcons()));
            item.setSort(c.getSort());
            item.setStatus(c.getStatus());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 新增/编辑分类
     */
    public Boolean saveCategory(Xtd3SaveCategoryRequest request) {
        if (request.getName() == null || request.getName().trim().isEmpty()) {
            throw new BizException(0, "分类名称不能为空");
        }
        if (request.getId() != null && request.getId() > 0) {
            Query query = new Query(Criteria.where("_id").is(request.getId()));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("Icon", request.getIcon())
                    .set("Icons", toCategoryIconsPojo(request.getIcons()))
                    .set("Sort", request.getSort() != null ? request.getSort() : 0)
                    .set("Status", request.getStatus() != null ? request.getStatus() : 1)
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        } else {
            Xtd3RightsCategory category = new Xtd3RightsCategory();
            category.setName(request.getName());
            category.setIcon(request.getIcon());
            category.setIcons(toCategoryIconsPojo(request.getIcons()));
            category.setSort(request.getSort() != null ? request.getSort() : 0);
            category.setStatus(request.getStatus() != null ? request.getStatus() : 1);
            defaualVal(category, request);
            mongoTemplate.insert(category);
        }
        return true;
    }

    /**
     * 分类启用/停用
     */
    public Boolean changeCategoryStatus(Xtd3ChangeStatusRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update()
                .set("Status", request.getStatus())
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        return true;
    }

    /**
     * 分类删除（软删除）
     */
    public Boolean deleteCategory(Xtd3DeleteRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3RightsCategory.class);
        return true;
    }

    // ============ 权益主表 ============

    /**
     * 权益分页查询
     */
    public Xtd3RightsPageResponse queryRightsPage(Xtd3QueryRightsPageRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);
        if (request.getName() != null && !request.getName().isEmpty()) {
            criteria.and("Name").is(request.getName());
        }
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        if (request.getDisplayType() != null) {
            criteria.and("DisplayType").is(request.getDisplayType());
        }
        if (request.getCategoryID() != null && request.getCategoryID() > 0) {
            criteria.and("CategoryID").is(request.getCategoryID());
        }
        // 按是否精选筛选：true只查精选，false只查非精选（含未设置）
        if (request.getIsFeatured() != null) {
            if (request.getIsFeatured()) {
                criteria.and("IsFeatured").is(true);
            } else {
                criteria.and("IsFeatured").ne(true);
            }
        }

        // 按卡级筛选：先查关联表得到 RightsID 集合，再 in 过滤
        if (request.getCardLevelID() != null && !request.getCardLevelID().isEmpty()) {
            Query clQuery = new Query(Criteria.where("CardLevelID").is(request.getCardLevelID())
                    .and("IsDel").ne(true));
            List<Xtd3RightsCardLevel> clList = mongoTemplate.find(clQuery, Xtd3RightsCardLevel.class);
            List<Long> rightsIds = clList.stream().map(Xtd3RightsCardLevel::getRightsID)
                    .filter(Objects::nonNull).distinct().collect(Collectors.toList());
            if (rightsIds.isEmpty()) {
                Xtd3RightsPageResponse empty = new Xtd3RightsPageResponse();
                empty.setList(new ArrayList<>());
                empty.setTotal(0);
                empty.setPageIndex(pageIndex);
                empty.setPageSize(pageSize);
                return empty;
            }
            criteria.and("_id").in(rightsIds);
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, Xtd3Rights.class);
        query.with(Sort.by(Sort.Direction.DESC, "Weight")
                .and(Sort.by(Sort.Direction.ASC, "_id")))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<Xtd3Rights> list = mongoTemplate.find(query, Xtd3Rights.class);

        // 分类名称映射
        List<Long> categoryIds = list.stream().map(Xtd3Rights::getCategoryID)
                .filter(Objects::nonNull).distinct().collect(Collectors.toList());
        Map<Long, String> categoryNameMap = new HashMap<>();
        if (!categoryIds.isEmpty()) {
            List<Xtd3RightsCategory> cats = mongoTemplate.find(
                    new Query(Criteria.where("_id").in(categoryIds)), Xtd3RightsCategory.class);
            cats.forEach(c -> categoryNameMap.put(c.getId(), c.getName()));
        }

        // 卡级列表映射（按权益 ID 批量查关联）
        List<Long> rightsIds = list.stream().map(Xtd3Rights::getId).collect(Collectors.toList());
        Map<Long, List<String>> cardLevelMap = new HashMap<>();
        if (!rightsIds.isEmpty()) {
            List<Xtd3RightsCardLevel> clAll = mongoTemplate.find(
                    new Query(Criteria.where("RightsID").in(rightsIds).and("IsDel").ne(true)),
                    Xtd3RightsCardLevel.class);
            for (Xtd3RightsCardLevel cl : clAll) {
                cardLevelMap.computeIfAbsent(cl.getRightsID(), k -> new ArrayList<>())
                        .add(cl.getCardLevelID());
            }
        }

        Xtd3RightsPageResponse response = new Xtd3RightsPageResponse();
        response.setList(list.stream().map(r -> {
            Xtd3RightsPageResponse.RightsItem item = new Xtd3RightsPageResponse.RightsItem();
            item.setId(r.getId());
            item.setName(r.getName());
            item.setStatus(r.getStatus());
            item.setDisplayType(r.getDisplayType());
            item.setStartTime(r.getStartTime() != null ? r.getStartTime().format(DTF) : null);
            item.setEndTime(r.getEndTime() != null ? r.getEndTime().format(DTF) : null);
            item.setWeight(r.getWeight());
            item.setType(r.getType());
            item.setRedirectUrl(r.getRedirectUrl());
            item.setCategoryID(r.getCategoryID());
            item.setCategoryName(categoryNameMap.get(r.getCategoryID()));
            item.setMemberPromotionNames(joinItemNames(r.getMemberPromotions(), r.getGiftItems()));
            item.setCardLevels(cardLevelMap.getOrDefault(r.getId(), new ArrayList<>()));
            item.setIsFeatured(Boolean.TRUE.equals(r.getIsFeatured()));
            return item;
        }).collect(Collectors.toList()));
        response.setTotal((int) total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }

    /**
     * 新增/编辑权益（含卡级-图片关联列表；月月领券带会员优惠）
     */
    public Boolean saveRights(Xtd3SaveRightsRequest request) {
        if (request.getName() == null || request.getName().trim().isEmpty()) {
            throw new BizException(0, "权益名称不能为空");
        }
        if (request.getType() == null) {
            throw new BizException(0, "类型不能为空");
        }
        // 月月领券(2)：必须选优惠且每个优惠需配图
        if (request.getType() == 2) {
            if (request.getMemberPromotions() == null || request.getMemberPromotions().isEmpty()) {
                throw new BizException(0, "月月领券类型必须选择会员优惠");
            }
            for (Xtd3SaveRightsRequest.MemberPromotionItem p : request.getMemberPromotions()) {
                if (p.getImages() == null || p.getImages().stream().noneMatch(i -> i.getImage() != null && !i.getImage().isEmpty())) {
                    throw new BizException(0, "每个优惠都需配置图片");
                }
            }
        }
        // 积分换礼(3)：必须选礼品且每个礼品需配图
        if (request.getType() == 3) {
            if (request.getGiftItems() == null || request.getGiftItems().isEmpty()) {
                throw new BizException(0, "积分换礼类型必须选择礼品");
            }
            for (Xtd3SaveRightsRequest.GiftItem g : request.getGiftItems()) {
                if (g.getImages() == null || g.getImages().stream().noneMatch(i -> i.getImage() != null && !i.getImage().isEmpty())) {
                    throw new BizException(0, "每个礼品都需配置图片");
                }
            }
        }
        if (request.getType() == 1) {
            // 海报：卡级-图片关联至少一条
            if (request.getCardLevels() == null || request.getCardLevels().isEmpty()) {
                throw new BizException(0, "至少配置一个卡级-图片关联");
            }
        }

        Long rightsId;
        if (request.getId() != null && request.getId() > 0) {
            rightsId = request.getId();
            Query query = new Query(Criteria.where("_id").is(rightsId));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("Status", request.getStatus() != null ? request.getStatus() : 1)
                    .set("DisplayType", request.getDisplayType())
                    .set("StartTime", request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getStartTime())
                    .set("EndTime", request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getEndTime())
                    .set("Weight", request.getWeight() != null ? request.getWeight() : 0)
                    .set("Type", request.getType())
                    .set("RedirectUrl", request.getType() == 1 ? request.getRedirectUrl() : null)
                    .set("CategoryID", request.getCategoryID())
                    .set("MemberPromotions", request.getType() == 2 ? toPromotions(request.getMemberPromotions()) : null)
                    .set("GiftItems", request.getType() == 3 ? toGiftItems(request.getGiftItems()) : null)
                    .set("Backgrounds", (request.getType() == 2 || request.getType() == 3) ? toBackgrounds(request.getBackgrounds()) : null)
                    .set("AdImage", request.getType() == 3 ? request.getAdImage() : null)
                    .set("AdImageRedirectUrl", request.getType() == 3 ? request.getAdImageRedirectUrl() : null)
                    .set("IsFeatured", Boolean.TRUE.equals(request.getIsFeatured()))
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, Xtd3Rights.class);
        } else {
            Xtd3Rights rights = new Xtd3Rights();
            rights.setName(request.getName());
            rights.setStatus(request.getStatus() != null ? request.getStatus() : 1);
            rights.setDisplayType(request.getDisplayType());
            rights.setStartTime(request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getStartTime());
            rights.setEndTime(request.getDisplayType() != null && request.getDisplayType() == 1 ? null : request.getEndTime());
            rights.setWeight(request.getWeight() != null ? request.getWeight() : 0);
            rights.setType(request.getType());
            rights.setRedirectUrl(request.getType() == 1 ? request.getRedirectUrl() : null);
            rights.setCategoryID(request.getCategoryID());
            rights.setMemberPromotions(request.getType() == 2 ? toPromotions(request.getMemberPromotions()) : null);
            rights.setGiftItems(request.getType() == 3 ? toGiftItems(request.getGiftItems()) : null);
            rights.setBackgrounds((request.getType() == 2 || request.getType() == 3) ? toBackgrounds(request.getBackgrounds()) : null);
            rights.setAdImage(request.getType() == 3 ? request.getAdImage() : null);
            rights.setAdImageRedirectUrl(request.getType() == 3 ? request.getAdImageRedirectUrl() : null);
            rights.setIsFeatured(Boolean.TRUE.equals(request.getIsFeatured()));
            defaualVal(rights, request);
            mongoTemplate.insert(rights);
            rightsId = rights.getId();
        }

        // 卡级-图片关联全量重写：先软删旧关联，再插入新关联
        Query oldQuery = new Query(Criteria.where("RightsID").is(rightsId).and("IsDel").ne(true));
        mongoTemplate.updateMulti(oldQuery, new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3RightsCardLevel.class);
        // 海报：图片挂在卡级关联上；月月领券/积分换礼：图片挂在优惠/礼品内嵌上，
        // 关联仅登记该权益命中的卡级并集（Image 留空），供 C 端按卡级过滤命中。
        List<Xtd3RightsCardLevel> toInsert = new ArrayList<>();
        if (request.getType() == 2) {
            // 从月月领券优惠的卡级图片中取卡级集合
            Set<String> cardLevelIds = new LinkedHashSet<>();
            for (Xtd3SaveRightsRequest.MemberPromotionItem p : request.getMemberPromotions()) {
                if (p.getImages() == null) continue;
                for (Xtd3SaveRightsRequest.CardLevelImageItem img : p.getImages()) {
                    if (img.getCardLevelID() != null && !img.getCardLevelID().isEmpty()
                            && img.getImage() != null && !img.getImage().isEmpty()) {
                        cardLevelIds.add(img.getCardLevelID());
                    }
                }
            }
            // 背景图覆盖的卡级也并入
            if (request.getBackgrounds() != null) {
                for (Xtd3SaveRightsRequest.CardLevelItem bg : request.getBackgrounds()) {
                    if (bg.getCardLevelID() != null && !bg.getCardLevelID().isEmpty()
                            && bg.getImage() != null && !bg.getImage().isEmpty()) {
                        cardLevelIds.add(bg.getCardLevelID());
                    }
                }
            }
            for (String cardLevelID : cardLevelIds) {
                Xtd3RightsCardLevel cl = new Xtd3RightsCardLevel();
                cl.setRightsID(rightsId);
                cl.setCardLevelID(cardLevelID);
                cl.setImage(null);
                defaualVal(cl, request);
                toInsert.add(cl);
            }
        } else if (request.getType() == 3) {
            // 从积分换礼礼品的卡级图片中取卡级集合
            Set<String> cardLevelIds = new LinkedHashSet<>();
            for (Xtd3SaveRightsRequest.GiftItem g : request.getGiftItems()) {
                if (g.getImages() == null) continue;
                for (Xtd3SaveRightsRequest.CardLevelImageItem img : g.getImages()) {
                    if (img.getCardLevelID() != null && !img.getCardLevelID().isEmpty()
                            && img.getImage() != null && !img.getImage().isEmpty()) {
                        cardLevelIds.add(img.getCardLevelID());
                    }
                }
            }
            // 背景图覆盖的卡级也并入
            if (request.getBackgrounds() != null) {
                for (Xtd3SaveRightsRequest.CardLevelItem bg : request.getBackgrounds()) {
                    if (bg.getCardLevelID() != null && !bg.getCardLevelID().isEmpty()
                            && bg.getImage() != null && !bg.getImage().isEmpty()) {
                        cardLevelIds.add(bg.getCardLevelID());
                    }
                }
            }
            for (String cardLevelID : cardLevelIds) {
                Xtd3RightsCardLevel cl = new Xtd3RightsCardLevel();
                cl.setRightsID(rightsId);
                cl.setCardLevelID(cardLevelID);
                cl.setImage(null);
                defaualVal(cl, request);
                toInsert.add(cl);
            }
        } else {
            for (Xtd3SaveRightsRequest.CardLevelItem item : request.getCardLevels()) {
                Xtd3RightsCardLevel cl = new Xtd3RightsCardLevel();
                cl.setRightsID(rightsId);
                cl.setCardLevelID(item.getCardLevelID());
                cl.setImage(item.getImage());
                defaualVal(cl, request);
                toInsert.add(cl);
            }
        }
        for (Xtd3RightsCardLevel cl : toInsert) {
            mongoTemplate.insert(cl);
        }
        return true;
    }

    /**
     * 权益精选切换
     */
    public Boolean changeRightsFeatured(Xtd3ChangeFeaturedRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        if (request.getIsFeatured() == null) {
            throw new BizException(0, "是否精选不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update()
                .set("IsFeatured", request.getIsFeatured())
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3Rights.class);
        return true;
    }

    /**
     * 权益启用/停用
     */
    public Boolean changeRightsStatus(Xtd3ChangeStatusRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update()
                .set("Status", request.getStatus())
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, Xtd3Rights.class);
        return true;
    }

    /**
     * 权益详情（编辑回显，含已配卡级图片）
     */
    public Xtd3RightsDetailResponse getRights(Xtd3GetRightsRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "ID不能为空");
        }
        Xtd3Rights rights = mongoTemplate.findOne(
                new Query(Criteria.where("_id").is(request.getId()).and("IsDel").ne(true)),
                Xtd3Rights.class);
        if (rights == null) {
            throw new BizException(0, "权益不存在");
        }
        Xtd3RightsDetailResponse response = new Xtd3RightsDetailResponse();
        response.setId(rights.getId());
        response.setName(rights.getName());
        response.setStatus(rights.getStatus());
        response.setDisplayType(rights.getDisplayType());
        response.setStartTime(rights.getStartTime());
        response.setEndTime(rights.getEndTime());
        response.setWeight(rights.getWeight());
        response.setType(rights.getType());
        response.setRedirectUrl(rights.getRedirectUrl());
        response.setCategoryID(rights.getCategoryID());
        if (rights.getMemberPromotions() != null) {
            response.setMemberPromotions(rights.getMemberPromotions().stream().map(p -> {
                Xtd3RightsDetailResponse.MemberPromotionItem mp = new Xtd3RightsDetailResponse.MemberPromotionItem();
                mp.setPromotionID(p.getPromotionID());
                mp.setPromotionName(p.getPromotionName());
                if (p.getImages() != null) {
                    mp.setImages(p.getImages().stream().map(img -> {
                        Xtd3RightsDetailResponse.CardLevelImageItem ci = new Xtd3RightsDetailResponse.CardLevelImageItem();
                        ci.setCardLevelID(img.getCardLevelID());
                        ci.setImage(img.getImage());
                        return ci;
                    }).collect(Collectors.toList()));
                }
                return mp;
            }).collect(Collectors.toList()));
        }
        if (rights.getGiftItems() != null) {
            response.setGiftItems(rights.getGiftItems().stream().map(g -> {
                Xtd3RightsDetailResponse.GiftItem gi = new Xtd3RightsDetailResponse.GiftItem();
                gi.setGiftID(g.getGiftID());
                gi.setGiftName(g.getGiftName());
                if (g.getImages() != null) {
                    gi.setImages(g.getImages().stream().map(img -> {
                        Xtd3RightsDetailResponse.CardLevelImageItem ci = new Xtd3RightsDetailResponse.CardLevelImageItem();
                        ci.setCardLevelID(img.getCardLevelID());
                        ci.setImage(img.getImage());
                        return ci;
                    }).collect(Collectors.toList()));
                }
                return gi;
            }).collect(Collectors.toList()));
        }

        List<Xtd3RightsCardLevel> clList = mongoTemplate.find(
                new Query(Criteria.where("RightsID").is(rights.getId()).and("IsDel").ne(true)),
                Xtd3RightsCardLevel.class);
        response.setCardLevels(clList.stream().map(cl -> {
            Xtd3RightsDetailResponse.CardLevelImage ci = new Xtd3RightsDetailResponse.CardLevelImage();
            ci.setCardLevelID(cl.getCardLevelID());
            ci.setImage(cl.getImage());
            return ci;
        }).collect(Collectors.toList()));
        // 回显按卡级背景图（Type=2/3）与广告图（Type=3）
        if (rights.getBackgrounds() != null) {
            response.setBackgrounds(rights.getBackgrounds().stream().map(bg -> {
                Xtd3RightsDetailResponse.CardLevelImage ci = new Xtd3RightsDetailResponse.CardLevelImage();
                ci.setCardLevelID(bg.getCardLevelID());
                ci.setImage(bg.getImage());
                return ci;
            }).collect(Collectors.toList()));
        }
        response.setAdImage(rights.getAdImage());
        response.setAdImageRedirectUrl(rights.getAdImageRedirectUrl());
        response.setIsFeatured(Boolean.TRUE.equals(rights.getIsFeatured()));
        return response;
    }

    // ============ 卡级背景图全局配置 ============

    /**
     * 全局配置回显（卡级→背景图列表，补齐系统所有卡级）
     */
    public Xtd3CardLevelBgResponse getCardLevelBg(BaseMallIDRequest request) {
        // 取系统所有卡级
        List<MemberCardConfigModel> cardConfigs = getCardLevelConfigList(request.getMallID());
        // 取已配置的背景图
        List<Xtd3CardLevelBg> existList = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(request.getMallID()).and("IsDel").ne(true)),
                Xtd3CardLevelBg.class);
        Map<String, String> bgMap = new HashMap<>();
        for (Xtd3CardLevelBg bg : existList) {
            bgMap.put(bg.getCardLevelID(), bg.getBackgroundImage());
        }

        Xtd3CardLevelBgResponse response = new Xtd3CardLevelBgResponse();
        response.setList(cardConfigs.stream().map(c -> {
            Xtd3CardLevelBgResponse.CardLevelBgItem item = new Xtd3CardLevelBgResponse.CardLevelBgItem();
            item.setCardLevelID(String.valueOf(c.getId()));
            item.setCardLevelName(c.getTitle());
            item.setBackgroundImage(bgMap.get(String.valueOf(c.getId())));
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 保存卡级背景图配置（按卡级编码 upsert）
     */
    public Boolean saveCardLevelBg(Xtd3SaveCardLevelBgRequest request) {
        if (request.getList() == null || request.getList().isEmpty()) {
            throw new BizException(0, "配置列表不能为空");
        }
        for (Xtd3SaveCardLevelBgRequest.CardLevelBgItem item : request.getList()) {
            if (item.getCardLevelID() == null || item.getCardLevelID().isEmpty()) {
                continue;
            }
            Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                    .and("CardLevelID").is(item.getCardLevelID())
                    .and("IsDel").ne(true));
            Xtd3CardLevelBg exist = mongoTemplate.findOne(query, Xtd3CardLevelBg.class);
            if (exist != null) {
                mongoTemplate.updateFirst(
                        new Query(Criteria.where("_id").is(exist.getId())),
                        new Update().set("BackgroundImage", item.getBackgroundImage())
                                .set("UpdateTime", LocalDateTime.now()),
                        Xtd3CardLevelBg.class);
            } else {
                Xtd3CardLevelBg bg = new Xtd3CardLevelBg();
                bg.setCardLevelID(item.getCardLevelID());
                bg.setBackgroundImage(item.getBackgroundImage());
                defaualVal(bg, request);
                mongoTemplate.insert(bg);
            }
        }
        return true;
    }

    /**
     * 请求优惠列表 → POJO 优惠列表（过滤空 ID）
     */
    private List<Xtd3Rights.MemberPromotion> toPromotions(List<Xtd3SaveRightsRequest.MemberPromotionItem> items) {
        if (items == null || items.isEmpty()) {
            return null;
        }
        return items.stream()
                .filter(i -> i.getPromotionID() != null && !i.getPromotionID().isEmpty())
                .map(i -> {
                    Xtd3Rights.MemberPromotion p = new Xtd3Rights.MemberPromotion();
                    p.setPromotionID(i.getPromotionID());
                    p.setPromotionName(i.getPromotionName());
                    if (i.getImages() != null) {
                        p.setImages(i.getImages().stream()
                                .filter(img -> img.getCardLevelID() != null && !img.getCardLevelID().isEmpty()
                                        && img.getImage() != null && !img.getImage().isEmpty())
                                .map(img -> {
                                    Xtd3Rights.CardLevelImage ci = new Xtd3Rights.CardLevelImage();
                                    ci.setCardLevelID(img.getCardLevelID());
                                    ci.setImage(img.getImage());
                                    return ci;
                                }).collect(Collectors.toList()));
                    }
                    return p;
                }).collect(Collectors.toList());
    }

    /**
     * 请求礼品列表 → POJO 礼品列表（过滤空 ID）
     */
    private List<Xtd3Rights.GiftItem> toGiftItems(List<Xtd3SaveRightsRequest.GiftItem> items) {
        if (items == null || items.isEmpty()) {
            return null;
        }
        return items.stream()
                .filter(i -> i.getGiftID() != null && !i.getGiftID().isEmpty())
                .map(i -> {
                    Xtd3Rights.GiftItem g = new Xtd3Rights.GiftItem();
                    g.setGiftID(i.getGiftID());
                    g.setGiftName(i.getGiftName());
                    if (i.getImages() != null) {
                        g.setImages(i.getImages().stream()
                                .filter(img -> img.getCardLevelID() != null && !img.getCardLevelID().isEmpty()
                                        && img.getImage() != null && !img.getImage().isEmpty())
                                .map(img -> {
                                    Xtd3Rights.CardLevelImage ci = new Xtd3Rights.CardLevelImage();
                                    ci.setCardLevelID(img.getCardLevelID());
                                    ci.setImage(img.getImage());
                                    return ci;
                                }).collect(Collectors.toList()));
                    }
                    return g;
                }).collect(Collectors.toList());
    }

    /**
     * 请求背景图列表 → POJO 背景图列表（过滤空卡级/空图）
     */
    private List<Xtd3Rights.CardLevelBackground> toBackgrounds(List<Xtd3SaveRightsRequest.CardLevelItem> items) {
        if (items == null || items.isEmpty()) {
            return null;
        }
        return items.stream()
                .filter(i -> i.getCardLevelID() != null && !i.getCardLevelID().isEmpty()
                        && i.getImage() != null && !i.getImage().isEmpty())
                .map(i -> {
                    Xtd3Rights.CardLevelBackground bg = new Xtd3Rights.CardLevelBackground();
                    bg.setCardLevelID(i.getCardLevelID());
                    bg.setImage(i.getImage());
                    return bg;
                }).collect(Collectors.toList());
    }

    /**
     * 优惠/礼品名称逗号拼接（列表展示用；Type=2 用优惠名，Type=3 用礼品名）
     */
    private String joinItemNames(List<Xtd3Rights.MemberPromotion> promotions, List<Xtd3Rights.GiftItem> giftItems) {
        if (giftItems != null && !giftItems.isEmpty()) {
            return giftItems.stream()
                    .map(Xtd3Rights.GiftItem::getGiftName)
                    .filter(Objects::nonNull)
                    .collect(Collectors.joining("、"));
        }
        if (promotions == null || promotions.isEmpty()) {
            return null;
        }
        return promotions.stream()
                .map(Xtd3Rights.MemberPromotion::getPromotionName)
                .filter(Objects::nonNull)
                .collect(Collectors.joining("、"));
    }

    /**
     * 请求分类 icon 按卡级列表 → POJO（过滤空卡级/空图）
     */
    private List<Xtd3RightsCategory.CardLevelImage> toCategoryIconsPojo(List<Xtd3SaveCategoryRequest.CardLevelImageItem> items) {
        if (items == null || items.isEmpty()) {
            return null;
        }
        List<Xtd3RightsCategory.CardLevelImage> result = items.stream()
                .filter(i -> i.getCardLevelID() != null && !i.getCardLevelID().isEmpty()
                        && i.getImage() != null && !i.getImage().isEmpty())
                .map(i -> {
                    Xtd3RightsCategory.CardLevelImage img = new Xtd3RightsCategory.CardLevelImage();
                    img.setCardLevelID(i.getCardLevelID());
                    img.setImage(i.getImage());
                    return img;
                }).collect(Collectors.toList());
        return result.isEmpty() ? null : result;
    }

    /**
     * POJO 分类 icon 按卡级列表 → 响应
     */
    private List<Xtd3CategoryListResponse.CardLevelImageItem> toCategoryIconsResponse(List<Xtd3RightsCategory.CardLevelImage> icons) {
        if (icons == null || icons.isEmpty()) {
            return null;
        }
        return icons.stream().map(img -> {
            Xtd3CategoryListResponse.CardLevelImageItem item = new Xtd3CategoryListResponse.CardLevelImageItem();
            item.setCardLevelID(img.getCardLevelID());
            item.setImage(img.getImage());
            return item;
        }).collect(Collectors.toList());
    }

    /**
     * 获取商场卡级字典列表（来自会员体系）
     */
    private List<MemberCardConfigModel> getCardLevelConfigList(Long mallID) {
        var res = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(mallID));
        if (res.getCode() != 1 || res.getData() == null) {
            throw new BizException(res.getCode(), "获取卡级字典失败：" + res.getMessage());
        }
        return res.getData();
    }
}
