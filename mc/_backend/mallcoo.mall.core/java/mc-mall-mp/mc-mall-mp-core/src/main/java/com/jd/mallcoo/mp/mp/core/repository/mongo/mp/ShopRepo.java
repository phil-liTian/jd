package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.ShopType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.SPShopRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopRepository;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 商户 Repository (MP 管理后台)
 * 原 C#: ShopRepo
 * 继承: MallBase_OPLog_Repository_Mongo<Shop, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 */
@Repository
public class ShopRepo extends SPMallBaseRepository<Shop, Long> {

    private final ShopRepository shopRepo;
    private final SPShopRepository spShopRepo;


    @Autowired
    public ShopRepo(ShopRepository shopRepo, SPShopRepository spShopRepo) {
        this.shopRepo = shopRepo;
        this.spShopRepo = spShopRepo;
    }

    /**
     * 判断是否标准版商户 (shopID >= 500000)
     */
    private boolean isSPShop(Long shopID) {
        return shopID != null && shopID >= 500000;
    }

    /**
     * 判断是否标准版商场 (mallID >= 10000)
     */
    private boolean isSPMall(Long mallID) {
        return mallID != null && mallID >= 10000;
    }

    public void update(Shop shop) {
        Query query = Query.query(Criteria.where("_id").is(shop.getId()));
        getMongoTemplate().findAndReplace(query,shop);
    }

    /**
     * 根据ID获取商户
     */
    public Shop get(Long shopId) {
        // shopId=29159 为切库前和posbox绑定好的演示商户
        if (isSPShop(shopId) || shopId == 29159) {
            return spShopRepo.findById(shopId);
        } else {
            return shopRepo.findById(shopId);
        }
    }

    /**
     * 获取商户列表（支持搜索和分页）
     */
    public List<Shop> getSuggestList(Long mallId, String name, int pageIndex, int pageSize,
                                     String sortBy, Sort.Direction sortDirection,
                                     List<Long> exIds, List<Long> shopIDList, boolean isAllStatus) {
        List<Shop> list = new ArrayList<>();

        Query query = new Query();

        if (!isAllStatus) {
            query.addCriteria(Criteria.where("status").is(Status.Normal.getCode()));
        }

        if (mallId != null && mallId > 0) {
            query.addCriteria(Criteria.where("mallID").is(mallId));
        }

        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where("name").regex(pattern),
                    Criteria.where("pinYin").regex(pattern),
                    Criteria.where("address").regex(pattern)
            ));
        }

        if (exIds != null && !exIds.isEmpty()) {
            query.addCriteria(Criteria.where("_id").nin(exIds));
        }

        if (shopIDList != null && !shopIDList.isEmpty()) {
            query.addCriteria(Criteria.where("_id").in(shopIDList));
        }

        // 排序
        String sortField = "name";
        if ("ID".equals(sortBy)) {
            sortField = "_id";
        }
        query.with(Sort.by(sortDirection, sortField));

        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        if (mallId != null && mallId > 0) {
            if (isSPMall(mallId)) {
                list = spShopRepo.getList(query);
            } else {
                list = shopRepo.getList(query);
            }
        } else {
            list = spShopRepo.getList(query);
            if (list.size() < pageSize) {
                Query cmQuery = new Query();
                if (!isAllStatus) {
                    cmQuery.addCriteria(Criteria.where("status").is(Status.Normal.getCode()));
                }
                if (name != null && !name.isEmpty()) {
                    Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
                    cmQuery.addCriteria(new Criteria().orOperator(
                            Criteria.where("name").regex(pattern),
                            Criteria.where("pinYin").regex(pattern),
                            Criteria.where("address").regex(pattern)
                    ));
                }
                if (exIds != null && !exIds.isEmpty()) {
                    cmQuery.addCriteria(Criteria.where("_id").nin(exIds));
                }
                if (shopIDList != null && !shopIDList.isEmpty()) {
                    cmQuery.addCriteria(Criteria.where("_id").in(shopIDList));
                }
                cmQuery.with(Sort.by(sortDirection, sortField));
                cmQuery.limit(pageSize - list.size());
                cmQuery.skip((long) (pageIndex - 1) * pageSize);
                list.addAll(shopRepo.getList(cmQuery));
            }
        }

        return list;
    }

    /**
     * 获取商户数量
     */
    public long getCount(Long mallId, String name, List<Long> exIds, List<Long> shopIDList) {
        Query query = new Query();
        query.addCriteria(Criteria.where("status").is(Status.Normal.getCode()));

        if (mallId != null && mallId > 0) {
            query.addCriteria(Criteria.where("mallID").is(mallId));
        }

        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where("name").regex(pattern),
                    Criteria.where("pinYin").regex(pattern),
                    Criteria.where("address").regex(pattern)
            ));
        }

        if (exIds != null && !exIds.isEmpty()) {
            query.addCriteria(Criteria.where("_id").nin(exIds));
        }

        if (shopIDList != null && !shopIDList.isEmpty()) {
            query.addCriteria(Criteria.where("_id").in(shopIDList));
        }

        return spShopRepo.count(query);
    }

    /**
     * 根据ID列表获取商户
     */
    public List<Shop> getListByIds(Iterable<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        List<Shop> list = spShopRepo.getList(query);
        list.addAll(shopRepo.getList(query));
        return list;
    }

    /**
     * 根据ID列表和商场ID获取商户列表
     */
    public List<Shop> getListByIds(Long mallID, Iterable<Long> ids, ShopType shopType, Status status) {
        List<Shop> list = new ArrayList<>();

        if (isSPMall(mallID)) {
            Query query = new Query();
            query.addCriteria(Criteria.where("_id").in(ids));
            if (shopType != null) {
                query.addCriteria(Criteria.where("shopType").is(shopType.getCode()));
            }
            if (status != null) {
                query.addCriteria(Criteria.where("status").is(status.getCode()));
            } else {
                query.addCriteria(Criteria.where("status").ne(Status.Deleted.getCode()));
            }
            list = spShopRepo.getList(query);
        } else if (mallID > 0) {
            Query query = new Query();
            query.addCriteria(Criteria.where("_id").in(ids));
            if (shopType != null) {
                query.addCriteria(Criteria.where("shopType").is(shopType.getCode()));
            }
            if (status != null) {
                query.addCriteria(Criteria.where("status").is(status.getCode()));
            } else {
                query.addCriteria(Criteria.where("status").ne(Status.Deleted.getCode()));
            }
            list = shopRepo.getList(query);
        } else if (mallID == 0 && ids != null) {
            // 标准版商户
            List<Long> spShopList = new ArrayList<>();
            List<Long> ppShopList = new ArrayList<>();
            for (Long id : ids) {
                if (isSPShop(id)) {
                    spShopList.add(id);
                } else {
                    ppShopList.add(id);
                }
            }

            if (!spShopList.isEmpty()) {
                Query spQuery = new Query();
                spQuery.addCriteria(Criteria.where("_id").in(spShopList));
                if (shopType != null) {
                    spQuery.addCriteria(Criteria.where("shopType").is(shopType.getCode()));
                }
                if (status != null) {
                    spQuery.addCriteria(Criteria.where("status").is(status.getCode()));
                } else {
                    spQuery.addCriteria(Criteria.where("status").ne(Status.Deleted.getCode()));
                }
                list = spShopRepo.getList(spQuery);
            }

            // 项目版商户
            if (!ppShopList.isEmpty()) {
                Query ppQuery = new Query();
                ppQuery.addCriteria(Criteria.where("_id").in(ppShopList));
                if (shopType != null) {
                    ppQuery.addCriteria(Criteria.where("shopType").is(shopType.getCode()));
                }
                if (status != null) {
                    ppQuery.addCriteria(Criteria.where("status").is(status.getCode()));
                } else {
                    ppQuery.addCriteria(Criteria.where("status").ne(Status.Deleted.getCode()));
                }
                list.addAll(shopRepo.getList(ppQuery));
            }
        }

        return list;
    }

    /**
     * 根据商场ID获取商户列表
     */
    public List<Shop> getList(Long mallId, ShopType shopType, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));

        if (shopType != null) {
            query.addCriteria(Criteria.where("shopType").is(shopType.getCode()));
        }

        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status.getCode()));
        } else {
            query.addCriteria(Criteria.where("status").ne(Status.Deleted.getCode()));
        }

        if (isSPMall(mallId)) {
            return spShopRepo.getList(query);
        } else {
            return shopRepo.getList(query);
        }
    }

    /**
     * 根据商场ID和状态获取商户列表
     */
    public List<Shop> getList(Long mallId, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("status").is(status.getCode()));

        if (isSPMall(mallId)) {
            return spShopRepo.getList(query);
        } else {
            return shopRepo.getList(query);
        }
    }

    /**
     * 获取商场商户数量
     */
    public long getCount(Long mallId, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("status").is(status.getCode()));

        if (isSPMall(mallId)) {
            return spShopRepo.count(query);
        } else {
            return shopRepo.count(query);
        }
    }

    /**
     * 根据商场ID获取商户名称列表
     */
    public List<Shop> getListByFields(Long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("status").is(Status.Normal.getCode()));

        if (isSPMall(mallId)) {
            return spShopRepo.getList(query);
        } else {
            return shopRepo.getList(query);
        }
    }

    /**
     * 根据名称获取商户
     */
    public Shop getShopByName(Long mallId, String shopName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("name").is(shopName));

        if (isSPMall(mallId)) {
            return spShopRepo.get(query);
        } else {
            return shopRepo.get(query);
        }
    }

    /**
     * 根据名称获取商户
     */
    public List<Shop> getShopByLikeName(Long mallId, String shopName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("mallID").is(mallId));
        query.addCriteria(Criteria.where("name").regex(shopName));

        if (isSPMall(mallId)) {
            return spShopRepo.getList(query);
        } else {
            return shopRepo.getList(query);
        }
    }
    public List<Shop> findByMallIDAndStatus(Long mallId, int status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("Status").is(status));

        if (isSPMall(mallId)) {
            return spShopRepo.getList(query);
        } else {
            return shopRepo.getList(query);
        }
    }

    /**
     * 获取商户列表（简化版，用于PicksController）
     * 对应 .NET: ShopRepo.GetList
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, int pageIndex, int pageSize) {
        return getList(mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID,
                shopCode, keyword, "_id", "desc", pageIndex, pageSize, null, null);
    }

    /**
     * 通过ID列表获取商户
     * 对应 .NET: ShopRepo.GetListByIds
     */
    public List<Shop> getListByIds(List<Long> idList) {
        if (idList == null || idList.isEmpty()) {
            return new ArrayList<>();
        }
        Query query = new Query(Criteria.where("_id").in(idList));
        return getList(query);
    }

    /**
     * 通过商户ID获取商场ID
     */
    public Long getMallIDByShopID(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        query.fields().include("MallID");
        Shop shop = get(query);
        return shop != null ? shop.getMallID() : 0L;
    }

    /**
     * 获取商户列表
     */
    public List<Shop> getList(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                              Integer floorID, String doorNo, Integer infoID, Integer blockID,
                              String shopCode, String keyword, String sortField, String sortDirection,
                              int pageIndex, int pageSize, Integer shelfOffStatus, Integer opStatus) {
        Query query = buildQuery(mallID, shopType, commercialTypeID, status, floorID, doorNo,
                infoID, blockID, shopCode, keyword, shelfOffStatus, opStatus);

        // 排序
        Sort sort = buildSort(sortField, sortDirection);
        query.with(sort);

        // 分页
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getList(query);
    }

    /**
     * 获取商户数量
     */
    public long getCount(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                         Integer floorID, String doorNo, Integer infoID, Integer blockID,
                         String shopCode, String keyword,
                         Integer shelfOffStatus, Integer opStatus) {
        Query query = buildQuery(mallID, shopType, commercialTypeID, status, floorID, doorNo,
                infoID, blockID, shopCode, keyword, shelfOffStatus, opStatus);
        return count(query);
    }

    /**
     * 构建查询条件 - 使用 @Field 注解的数据库字段名
     */
    private Query buildQuery(Long mallID, Integer shopType, Integer commercialTypeID, Integer status,
                             Integer floorID, String doorNo, Integer infoID, Integer blockID,
                             String shopCode, String keyword, Integer shelfOffStatus, Integer opStatus) {
        Query query = new Query();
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

        // 地图楼层功能暂停：不按楼层、铺位号筛选商户
        // if (floorID != null) {
        //     criteriaList.add(Criteria.where("ShopFloorList").elemMatch(
        //             Criteria.where("FloorID").is(floorID)));
        // }

        // if (doorNo != null && !doorNo.isEmpty()) {
        //     criteriaList.add(Criteria.where("ShopFloorList").elemMatch(
        //             Criteria.where("DoorNo").is(doorNo)));
        // }

        if (infoID != null) {
            criteriaList.addAll(buildInfoCriteria(infoID));
        }

        if (blockID != null) {
            criteriaList.add(Criteria.where("BlockID").is(blockID));
        }

        if (shopCode != null && !shopCode.isEmpty()) {
            criteriaList.add(Criteria.where("ShopCode").is(shopCode));
        }

        if (keyword != null && !keyword.isEmpty()) {
            criteriaList.add(buildKeywordCriteria(keyword));
        }

        if (shelfOffStatus != null && shelfOffStatus > 0) {
            criteriaList.add(buildShelfOffCriteria(shelfOffStatus));
        }

        if (opStatus != null && opStatus > 0) {
            criteriaList.add(Criteria.where("OpStatus").is(opStatus));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 构建信息完整性查询条件
     */
    private List<Criteria> buildInfoCriteria(Integer infoID) {
        List<Criteria> criteriaList = new ArrayList<>();

        switch (infoID) {
            case 0: // 完整
                // 暂停将落位纳入完整性校验
                // criteriaList.add(Criteria.where("ShopFloorList").exists(true));
                // criteriaList.add(Criteria.where("ShopFloorList").not().size(0));
                criteriaList.add(Criteria.where("Logo").ne(null).ne(""));
                criteriaList.add(Criteria.where("Photo").ne(null).ne(""));
                criteriaList.add(Criteria.where("TelphoneList").exists(true));
                criteriaList.add(Criteria.where("TelphoneList").not().size(0));
                criteriaList.add(Criteria.where("Desc").ne(null).ne(""));
                break;
            // 暂停缺落位筛选
            // case 1: // 缺落位
            //     criteriaList.add(new Criteria().orOperator(
            //             Criteria.where("ShopFloorList").exists(false),
            //             Criteria.where("ShopFloorList").size(0)));
            //     break;
            case 2: // 缺logo
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("Logo").is(null),
                        Criteria.where("Logo").is("")));
                break;
            case 3: // 缺头图
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("Photo").is(null),
                        Criteria.where("Photo").is("")));
                break;
            case 4: // 缺电话
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("TelphoneList").exists(false),
                        Criteria.where("TelphoneList").size(0)));
                break;
            case 5: // 缺简介
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("Desc").is(null),
                        Criteria.where("Desc").is("")));
                break;
            case 6: // 缺必填项
                criteriaList.add(new Criteria().orOperator(
                        Criteria.where("Name").is(null),
                        Criteria.where("Name").is(""),
                        Criteria.where("PinYin").is(null),
                        Criteria.where("PinYin").is(""),
                        Criteria.where("CommercialTypeID").is(0),
                        Criteria.where("SubCommercialTypeID").is(0)));
                break;
        }

        return criteriaList;
    }

    /**
     * 构建关键字查询条件
     */
    private Criteria buildKeywordCriteria(String keyword) {
        Long id = null;
        try {
            id = Long.parseLong(keyword);
        } catch (NumberFormatException e) {
            // ignore
        }

        Pattern pattern = Pattern.compile(Pattern.quote(keyword), Pattern.CASE_INSENSITIVE);

        if (id != null) {
            return new Criteria().orOperator(
                    Criteria.where("_id").is(id),
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SecondaryName").regex(pattern));
        } else {
            return new Criteria().orOperator(
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SecondaryName").regex(pattern));
        }
    }

    /**
     * 构建下架状态查询条件
     */
    private Criteria buildShelfOffCriteria(Integer shelfOffStatus) {
        if (shelfOffStatus == 1) {
            // 未下架
            return new Criteria().orOperator(
                    Criteria.where("ShelfOff").is(false),
                    Criteria.where("ShelfOff").exists(false));
        } else if (shelfOffStatus == 2) {
            // 已下架
            return Criteria.where("ShelfOff").is(true);
        }
        return new Criteria();
    }

    /**
     * 构建排序
     */
    private Sort buildSort(String sortField, String sortDirection) {
        String field = "_id";
        if ("Rank".equals(sortField)) {
            field = "Rank";
        } else if ("PraiseSum".equals(sortField)) {
            field = "PraiseSum";
        } else if ("CommentCount".equals(sortField)) {
            field = "CommentCount";
        } else if ("UpdateTime".equals(sortField)) {
            field = "UpdateTime";
        }

        Sort.Direction direction = "asc".equalsIgnoreCase(sortDirection)
                ? Sort.Direction.ASC : Sort.Direction.DESC;

        return Sort.by(direction, field).and(Sort.by(Sort.Direction.DESC, "_id"));
    }

    /**
     * 根据名称获取商家列表
     */
    public List<Shop> getShopListByName(Long mallId, String name) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));

        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where("Name").regex(pattern),
                    Criteria.where("PinYin").regex(pattern),
                    Criteria.where("SearchNum").regex(pattern)));
        }

        return getList(query);
    }

    /**
     * 更新商户信息
     */
    public void updateShop(Long shopID, Shop shop, Long updatorID, String updator,
                           String desc, boolean isMallMap) {
        Query query = new Query(Criteria.where("_id").is(shopID));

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
                .set("Area", shop.getArea())
                .set("UpdatorID", updatorID)
                .set("Updator", updator)
                .set("BusinessHours", shop.getBusinessHours())
                .set("UpdateTime", LocalDateTime.now());

        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public List<Shop> findByMallIDAndShopTypeAndStatusNot(Long mallID, int shopType, int status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("ShopType").is(shopType));
        query.addCriteria(Criteria.where("Status").ne(status));
        return getList(query);
    }

    public List<Shop> findByMallIDAndStatusNot(Long mallID, int status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(Criteria.where("Status").ne(status));
        return getList(query);
    }

    /**
     * 获取商场下所有非删除商户数据
     */
    public List<Shop> getNotDelShopList(Long mallID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));
        query.addCriteria(new Criteria().orOperator(
                Criteria.where("Status").is(Status.Normal.getCode()),
                Criteria.where("Status").is(Status.Freezed.getCode())));

        query.fields()
                .include("CommercialTypeID")
                .include("SubCommercialTypeID");

        return getList(query);
    }

    /**
     * 获取商场下所有正常状态的商户列表（用于选择商户）
     * 对应 .NET: ShopRepo.GetShopListAsync
     *
     * @param mallId 商场ID
     * @return 商户列表
     */
    public List<Shop> getShopListByMallId(Long mallId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("Status").is(Status.Normal.getCode()));
        query.with(Sort.by(Sort.Direction.ASC, "Name"));
        return getList(query);
    }

    /**
     * 获取商场下所有正常状态的商户列表（异步方法别名）
     * 对应 .NET: ShopRepo.GetShopListAsync
     *
     * @param mallId 商场ID
     * @return 商户列表
     */
    public List<Shop> getShopListAsync(Long mallId) {
        return getShopListByMallId(mallId);
    }

    /**
     * 根据商户ID修改一级业态数据
     */
    public void modifyCommercialTypeName(Long shopID, String commercialTypeName) {
        Query query = new Query(Criteria.where("_id").is(shopID));
        Update update = new Update().set("CommercialTypeName", commercialTypeName);
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    /**
     * 根据业态ID更新商户中的业态数据
     */
    public void updateShopCategoryNames(Long mallID, Integer categoryCode,
                                        String categoryName, boolean isParentCategory) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallID));

        if (isParentCategory) {
            query.addCriteria(Criteria.where("CommercialTypeID").is(categoryCode));
        } else {
            query.addCriteria(Criteria.where("SubCommercialTypeID").is(categoryCode));
        }

        Update update = isParentCategory
                ? new Update().set("CommercialTypeName", categoryName)
                : new Update().set("SubCommercialTypeName", categoryName);

        getMongoTemplate().updateMulti(query, update, Shop.class);
    }

    /** 判断是否有未删除商户引用指定一级或二级业态。 */
    public boolean existsByMallIdAndCategoryCode(Long mallId, Integer code) {
        Query query = new Query(Criteria.where("MallID").is(mallId)
                .and("Status").ne(Status.Deleted.getCode())
                .orOperator(Criteria.where("CommercialTypeID").is(code),
                        Criteria.where("SubCommercialTypeID").is(code)));
        return getMongoTemplate().exists(query, Shop.class);
    }

    /** 批量更新未删除商户的业态名称和修改人。 */
    public void updateShopCategoryNames(Long mallId, Integer code, String name, boolean parent,
                                        Long updaterId, String updater) {
        Query query = new Query(Criteria.where("MallID").is(mallId)
                .and("Status").ne(Status.Deleted.getCode())
                .and(parent ? "CommercialTypeID" : "SubCommercialTypeID").is(code));
        Update update = new Update()
                .set(parent ? "CommercialTypeName" : "SubCommercialTypeName", name)
                .set("UpdateTime", LocalDateTime.now())
                .set("UpdatorID", updaterId)
                .set("Updator", updater);
        getMongoTemplate().updateMulti(query, update, Shop.class);
    }

    /**
     * 根据商场ID和商户ID获取商户
     */
    public Shop findByMallIdAndId(Long mallId, Long shopId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("_id").is(shopId));
        return get(query);
    }

    /**
     * 根据商场ID和快速查询号获取商户（排除已删除状态）
     */
    public Shop findByMallIdAndSearchNumAndStatusNot(Long mallId, String searchNum, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("MallID").is(mallId));
        query.addCriteria(Criteria.where("SearchNum").is(searchNum));
        query.addCriteria(Criteria.where("Status").ne(status.getCode()));
        return get(query);
    }

    /**
     * 根据商户ID和状态获取商户（排除指定状态）
     */
    public Shop findByIdAndStatusNot(Long shopId, Status status) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(shopId));
        query.addCriteria(Criteria.where("Status").ne(status.getCode()));
        return get(query);
    }

    /**
     * 带审计日志的更新
     */
    public void updateWithAudit(Long shopId, Shop shop, Object oldShop) {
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
                .set("UpdateTime", LocalDateTime.now());
        if (shop.getShopFloorList() != null) {
            update.set("ShopFloorList", shop.getShopFloorList());
        }
        getMongoTemplate().updateFirst(query, update, Shop.class);
    }

    public List<Long> getByIDList(List<Long> idList, Long mallID) {
        Criteria criteria = Criteria.where("_id").in(idList).and("MallID").is(mallID)
                .and("Status").is(1);
        return getList(new Query(criteria)).stream().map(e->e.getId()).collect(Collectors.toList());
    }

    public Shop findByIdAndMallIdAndStatusNot(Long shopId, Long mallID, Status status) {
        Criteria criteria = Criteria.where("_id").is(shopId).and("MallID").is(mallID).and("Status").ne(status.getCode());
        return get(Query.query(criteria));
    }
}
