package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.TelPhone;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.bson.Document;
import org.springframework.data.domain.*;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 项目版商户 Repository
 * 对应数据库: Mallcoo
 */
@Repository
public class ShopRepository extends MallSPBaseRepository<Shop, Long> {

    public List<Shop> findByMallIdAndStatus(Long mallId, Integer status) {
        Query query = Query.query(Criteria.where("MallID").is(mallId).and("Status").is(status));
        return getList(query);
    }

    public List<Shop> findByMallIdAndStatusNot(Long mallId, Status status) {
        Query query = Query.query(Criteria.where("MallID").is(mallId).and("Status").ne(status.getCode()));
        return getList(query);
    }

    public List<Shop> findByMallIdAndNameLike(Long mallId, String name) {
        Query query = Query.query(Criteria.where("MallID").is(mallId)
                .and("Name").regex(name, "i")
                .and("Status").ne(-1));
        return getList(query);
    }

    public List<Shop> findByMallId(Long mallId) {
        Query query = Query.query(Criteria.where("MallID").is(mallId));
        return getList(query);
    }

    public Shop findByMallIdAndId(Long mallId, Long shopId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("_id").is(shopId));
        return get(query);
    }

    public Shop findByMallIdAndSearchNumAndStatusNot(Long mallId, String searchNum, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        if(!StringUtils.isEmpty(searchNum))
            query.addCriteria(Criteria.where("SearchNum").is(searchNum));
        query.addCriteria(Criteria.where("Status").ne(status.getCode()));
        return get(query);
    }

    public List<Shop> findByTelphoneListEmptyAndTelphoneNotEmpty() {
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where("TelphoneList").exists(false),
                Criteria.where("TelphoneList").size(0)));
        query.addCriteria(Criteria.where("Telphone").ne(null).ne(""));
        return getList(query);
    }

    public void updateTelphoneList(Long shopId, List<TelPhone> telphoneList, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(shopId));
        Update update = new Update()
                .set("TelphoneList", telphoneList)
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public void updateWithAudit(Long shopId, Shop shop, Document oldShop) {
        Query query = new Query(Criteria.where("_id").is(shopId));
        Update update = new Update()
                .set("Name", shop.getName())
                .set("SecondaryName", shop.getSecondaryName())
                .set("PinYin", shop.getPinYin())
                .set("ShopCode", shop.getShopCode())
                .set("MainID", shop.getMainID())
                .set("SearchNum", shop.getSearchNum())
                .set("Address", shop.getAddress())
                .set("Desc", shop.getDesc())
                .set("CommercialTypeID", shop.getCommercialTypeID())
                .set("CommercialTypeName", shop.getCommercialTypeName())
                .set("SubCommercialTypeID", shop.getSubCommercialTypeID())
                .set("SubCommercialTypeName", shop.getSubCommercialTypeName())
                .set("ShopType", shop.getShopType())
                .set("ShopMode", shop.getShopMode())
                .set("ShopLeaseType", shop.getShopLeaseType())
                .set("OpStatus", shop.getOpStatus())
                .set("Logo", shop.getLogo())
                .set("Photo", shop.getPhoto())
                .set("TelphoneList", shop.getTelphoneList())
                .set("PraiseSum", shop.getPraiseSum())
                .set("PromotionEndTime", shop.getPromotionEndTime())
                .set("PromotionInfo", shop.getPromotionInfo())
                .set("PerCost", shop.getPerCost())
                .set("Rank", shop.getRank())
                .set("TagList", shop.getTagList())
                .set("Corner", shop.getCorner())
                .set("ConerColor", shop.getConerColor())
                .set("BlockID", shop.getBlockID())
                .set("BlockName", shop.getBlockName())
                .set("Area", shop.getArea())
                .set("UpdatorID", shop.getUpdatorID())
                .set("Updator", shop.getUpdator())
                .set("BusinessHours", shop.getBusinessHours())
                .set("Status", shop.getStatus())
                .set("ShelfOff", shop.getShelfOff())
                .set("UpdateTime", LocalDateTime.now());
        if (shop.getShopFloorList() != null) {
            update.set("ShopFloorList", shop.getShopFloorList());
        }
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public void updateShop(Long shopId, Shop shop, Long updatorId, String updator, String desc, boolean isMallMap) {
        Query query = new Query(Criteria.where("_id").is(shopId));
        Update update = new Update()
                .set("Name", shop.getName())
                .set("SecondaryName", shop.getSecondaryName())
                .set("PinYin", shop.getPinYin())
                .set("ShopCode", shop.getShopCode())
                .set("MainID", shop.getMainID())
                .set("SearchNum", shop.getSearchNum())
                .set("Address", shop.getAddress())
                .set("Desc", desc)
                .set("CommercialTypeID", shop.getCommercialTypeID())
                .set("CommercialTypeName", shop.getCommercialTypeName())
                .set("SubCommercialTypeID", shop.getSubCommercialTypeID())
                .set("SubCommercialTypeName", shop.getSubCommercialTypeName())
                .set("ShopType", shop.getShopType())
                .set("ShopMode", shop.getShopMode())
                .set("ShopLeaseType", shop.getShopLeaseType())
                .set("OpStatus", shop.getOpStatus())
                .set("Logo", shop.getLogo())
                .set("Photo", shop.getPhoto())
                .set("TelphoneList", shop.getTelphoneList())
                .set("PraiseSum", shop.getPraiseSum())
                .set("PromotionEndTime", shop.getPromotionEndTime())
                .set("PromotionInfo", shop.getPromotionInfo())
                .set("PerCost", shop.getPerCost())
                .set("Rank", shop.getRank())
                .set("TagList", shop.getTagList())
                .set("Corner", shop.getCorner())
                .set("ConerColor", shop.getConerColor())
                .set("BlockID", shop.getBlockID())
                .set("BlockName", shop.getBlockName())
                .set("Area", shop.getArea())
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("BusinessHours", shop.getBusinessHours())
                .set("UpdateTime", LocalDateTime.now());
        if (!isMallMap && shop.getShopFloorList() != null) {
            update.set("ShopFloorList", shop.getShopFloorList());
        }
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public Page<Shop> findByConditions(Long mallId, Integer shopType, Integer commercialTypeID, Integer status,
                                        Integer floorID, String doorNo, Integer infoID, Integer blockID,
                                        String shopCode, String keyword, String sortField, String sortDirection,
                                        Integer shelfOffStatus, Integer opStatus, int pageIndex, int pageSize) {
        Query query = buildQuery(mallId, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword, shelfOffStatus, opStatus);
        Sort sort = buildSort(sortField, sortDirection);
        query.with(sort);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        List<Shop> list = getList(query);
        long total = count(query);
        return new PageImpl<>(list, PageRequest.of(pageIndex - 1, pageSize), total);
    }

    private Query buildQuery(Long mallId, Integer shopType, Integer commercialTypeID, Integer status,
                             Integer floorID, String doorNo, Integer infoID, Integer blockID,
                             String shopCode, String keyword, Integer shelfOffStatus, Integer opStatus) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();
        if (mallId != null) criteriaList.add(Criteria.where("MallID").is(mallId));
        if (shopType != null) criteriaList.add(Criteria.where("ShopType").is(shopType));
        if (commercialTypeID != null) criteriaList.add(Criteria.where("CommercialTypeID").is(commercialTypeID));
        if (status != null) criteriaList.add(Criteria.where("Status").is(status));
        else criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        if (floorID != null) criteriaList.add(Criteria.where("ShopFloorList").elemMatch(Criteria.where("FloorID").is(floorID)));
        if (doorNo != null && !doorNo.isEmpty()) criteriaList.add(Criteria.where("ShopFloorList").elemMatch(Criteria.where("DoorNo").is(doorNo)));
        if (blockID != null) criteriaList.add(Criteria.where("BlockID").is(blockID));
        if (shopCode != null && !shopCode.isEmpty()) criteriaList.add(Criteria.where("ShopCode").is(shopCode));
        if (keyword != null && !keyword.isEmpty()) {
            Pattern pattern = Pattern.compile(keyword, Pattern.CASE_INSENSITIVE);
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SecondaryName").regex(pattern)));
        }
        if (shelfOffStatus != null && shelfOffStatus > 0) {
            if (shelfOffStatus == 1) criteriaList.add(new Criteria().orOperator(Criteria.where("ShelfOff").is(false), Criteria.where("ShelfOff").exists(false)));
            else if (shelfOffStatus == 2) criteriaList.add(Criteria.where("ShelfOff").is(true));
        }
        if (opStatus != null && opStatus > 0) criteriaList.add(Criteria.where("OpStatus").is(opStatus));
        if (!criteriaList.isEmpty()) query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        return query;
    }

    private Sort buildSort(String sortField, String sortDirection) {
        String field = "_id";
        if ("Rank".equals(sortField)) field = "Rank";
        else if ("PraiseSum".equals(sortField)) field = "PraiseSum";
        else if ("CommentCount".equals(sortField)) field = "CommentCount";
        else if ("UpdateTime".equals(sortField)) field = "UpdateTime";
        Sort.Direction direction = "asc".equalsIgnoreCase(sortDirection) ? Sort.Direction.ASC : Sort.Direction.DESC;
        return Sort.by(direction, field).and(Sort.by(Sort.Direction.DESC, "_id"));
    }

    public void modifyCommercialTypeName(Long id, String name) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("CommercialTypeName",name)
                .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    /**
     * 构建查询条件
     * 对应 C# 版本的 GetFilter 方法
     */
    public Criteria buildFilterCriteria(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                                        Integer floorID, String doorNo, Integer infoID, Integer blockID,
                                        String shopCode, String keyword, Integer shelfOffStatus, Integer opStatus) {
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallID != null) {
            criteriaList.add(Criteria.where("MallID").is(mallID));
        }
        if (shopType != null) {
            criteriaList.add(Criteria.where("ShopType").is(shopType));
        }
        if (commercialTypeID != null) {
            criteriaList.add(Criteria.where("CommercialTypeID").is(commercialTypeID));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("Status").is(status));
        } else {
            criteriaList.add(Criteria.where("Status").ne(Status.Deleted.getCode()));
        }
        if (floorID != null) {
            criteriaList.add(Criteria.where("ShopFloorList").elemMatch(Criteria.where("FloorID").is(floorID)));
        }
        if (StringUtils.hasText(doorNo)) {
            criteriaList.add(Criteria.where("ShopFloorList").elemMatch(Criteria.where("DoorNo").is(doorNo)));
        }
        if (infoID != null) {
            //<option value="0">完整</option>
            //<option value="1">缺落位</option>
            //<option value="2">缺logo</option>
            //<option value="3">缺头图</option>
            //<option value="4">缺电话</option>
            //<option value="5">缺简介</option>
            //<option value="6">缺必填项</option>
            if (infoID == 0) {
                criteriaList.add(new Criteria().andOperator(
                    new Criteria().andOperator(
                        Criteria.where("ShopFloorList").exists(true),
                        Criteria.where("ShopFloorList").not().size(0)
                    ),
                    Criteria.where("Logo").ne(null).ne(""),
                    Criteria.where("Photo").ne(null).ne(""),
                    new Criteria().andOperator(
                        Criteria.where("TelphoneList").exists(true),
                        Criteria.where("TelphoneList").not().size(0)
                    ),
                    Criteria.where("Desc").ne(null).ne("")
                ));
            } else if (infoID == 1) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("ShopFloorList").exists(false),
                    Criteria.where("ShopFloorList").size(0)
                ));
            } else if (infoID == 2) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Logo").is(null),
                    Criteria.where("Logo").is("")
                ));
            } else if (infoID == 3) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Photo").is(null),
                    Criteria.where("Photo").is("")
                ));
            } else if (infoID == 4) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("TelphoneList").exists(false),
                    Criteria.where("TelphoneList").size(0)
                ));
            } else if (infoID == 5) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Desc").is(null),
                    Criteria.where("Desc").is("")
                ));
            } else if (infoID == 6) {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Name").is(null),
                    Criteria.where("Name").is(""),
                    Criteria.where("PinYin").is(null),
                    Criteria.where("PinYin").is(""),
                    Criteria.where("CommercialTypeID").is(0),
                    Criteria.where("SubCommercialTypeID").is(0)
                ));
            }
        }
        if (blockID != null) {
            criteriaList.add(Criteria.where("BlockID").is(blockID));
        }
        if (StringUtils.hasText(shopCode)) {
            criteriaList.add(Criteria.where("ShopCode").is(shopCode));
        }
        if (StringUtils.hasText(keyword)) {
            // 尝试解析为数字 ID
            Long id = null;
            try {
                id = Long.parseLong(keyword);
            } catch (NumberFormatException e) {
                // 不是数字，忽略
            }
            
            Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);
            if (id != null) {
                final Long finalId = id;
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("_id").is(finalId),
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SecondaryName").regex(pattern)
                ));
            } else {
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SecondaryName").regex(pattern)
                ));
            }
        }
        if (shelfOffStatus != null && shelfOffStatus > 0) {
            if (shelfOffStatus == 1) {
                // 未下架：ShelfOff 为 null 或为 false
                criteriaList.add(new Criteria().orOperator(
                    Criteria.where("ShelfOff").is(false),
                    Criteria.where("ShelfOff").exists(false)
                ));
            } else if (shelfOffStatus == 2) {
                // 已下架
                criteriaList.add(Criteria.where("ShelfOff").is(true));
            }
        }
        if (opStatus != null && opStatus > 0) {
            criteriaList.add(Criteria.where("OpStatus").is(opStatus));
        }

        if (criteriaList.isEmpty()) {
            return new Criteria();
        }
        return new Criteria().andOperator(criteriaList.toArray(new Criteria[0]));
    }

    /**
     * 根据条件查询商户列表（带分页和排序）
     * 对应 C# 版本的 GetList 方法
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, String sf, String sd,
                              int pageIndex, int pageSize, Integer shelfOffStatus, Integer opStatus) {
        Criteria criteria = buildFilterCriteria(mallID, shopType, commercialTypeID, status, floorID, doorNo, 
                                                infoID, blockID, shopCode, keyword, shelfOffStatus, opStatus);
        Query query = new Query(criteria);
        
        // 构建排序
        Sort sort = buildSort(sf, sd);
        query.with(sort);
        
        // 分页
        if (pageSize > 0) {
            query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        }
        
        return getList(query);
    }

    /**
     * 根据条件查询商户列表（简化版，使用默认分页参数）
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, Integer shelfOffStatus, Integer opStatus, Pageable pageable) {
        return getList(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID,
                       shopCode, keyword, "_id", "desc", 1, 0, shelfOffStatus, opStatus);
    }

    public Shop findByMallIdAndSearchNumAndIdNotAndStatusNot(Long mallID, String searchNum, Long id, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        if(!StringUtils.isEmpty(searchNum))
            query.addCriteria(Criteria.where("SearchNum").is(searchNum));
        query.addCriteria(Criteria.where("Status").ne(status.getCode()));
        query.addCriteria(Criteria.where("_id").ne(id));
        return get(query);
    }

    public Shop getShop(long mallId, String shopNo) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("ShopCode").is(shopNo);
        return get(Query.query(criteria));
    }
}
