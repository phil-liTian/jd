package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.mall.entity.Shop;
import com.jd.mallcoo.mall.enums.Status;
//import com.jd.mallcoo.spmall.pojo.Shop;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

import static org.springframework.data.mongodb.core.query.Criteria.where;

/**
 * 商户信息仓储
 * 对应 C#: ShopRepositoryReaderAsync (Mc.CardVoucher.MP.Repository.Shared)
 */
@Repository
public class ShopRepository extends MallBaseRepository<Shop, Long> {

    /**
     * 根据ID集合获取正常状态的ID集合（用于剔除异常状态的商户）
     *
     * @param shopIDList 商户ID列表
     * @return 商户列表
     */
    public List<Shop> getBaseListByIDsNormal(List<Long> shopIDList) {
        Query query = Query.query(where("_id").in(shopIDList)
                .and("Status").is(Status.Normal.getCode()));
        query.fields().include("_id");
        return getList(query);
    }

    /**
     * 通过商户ID集合获取其对应的商户名称
     *
     * @param shopIDList 商户ID集合
     * @return 商户列表
     */
    public List<Shop> getListByIDs(List<Long> shopIDList) {
        Query query = Query.query(where("_id").in(shopIDList));
        query.fields()
                .include("_id")
                .include("MallID")
                .include("Name")
                .include("Logo")
                .include("Status");
        return getList(query);
    }

    /**
     * 通过商场ID查询商场下所有的商户信息
     *
     * @param mallID 商场ID
     * @return 商户列表
     */
    public List<Shop> getListByMallID(long mallID) {
        Query query = Query.query(where("MallID").is(mallID)
                .and("Status").is(Status.Normal.getCode()));
        query.limit(5000);
        return getList(query);
    }

    /**
     * 获取商户名称
     *
     * @param shopID 商户ID
     * @return 商户名称
     */
    public String getByName(long shopID) {
        Query query = Query.query(where("_id").is(shopID));
        query.fields().include("Name");

        Shop shop = get(query);
        return shop == null ? null : shop.getName();
    }

    /**
     * 通过IDList获取商户
     *
     * @param idList ID列表
     * @param mid    商场ID
     * @return 商户ID列表
     */
    public List<Long> getByIDList(List<Long> idList, long mid) {
        Query query = Query.query(where("_id").in(idList)
                .and("MallID").is(mid)
                .and("Status").is(Status.Normal.getCode()));

        List<Shop> list = getList(query);
        if (list != null && !list.isEmpty()) {
            return list.stream()
                    .map(Shop::getId)
                    .toList();
        }
        return new java.util.ArrayList<>();
    }

    /**
     * 更新是否存在优惠
     *
     * @param mallID       商场ID
     * @param idList       商户ID集合
     * @param hasPromotion 是否存在优惠
     */
    public void updateHasPromotion(long mallID, List<Long> idList, boolean hasPromotion) {
        Query query;
        if (hasPromotion) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID)
                    .and("_id").nin(idList));
        }

        org.springframework.data.mongodb.core.query.Update update =
                org.springframework.data.mongodb.core.query.Update
                        .update("HasPromotion", hasPromotion);
        updateMany(query, update);
    }

    /**
     * 更新是否存在团购
     *
     * @param mallID     商场ID
     * @param idList     商户ID集合
     * @param hasGroupon 是否有团购
     */
    public void updateHasGroupon(long mallID, List<Long> idList, boolean hasGroupon) {
        Query query;
        if (hasGroupon) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID)
                    .and("_id").nin(idList));
        }

        org.springframework.data.mongodb.core.query.Update update =
                org.springframework.data.mongodb.core.query.Update
                        .update("HasGroupon", hasGroupon);
        updateMany(query, update);
    }

    /**
     * 更新是否存在活动
     *
     * @param mallID      商场ID
     * @param idList      商户ID集合
     * @param hasActivity 是否有活动
     */
    public void updateHasActivity(long mallID, List<Long> idList, boolean hasActivity) {
        Query query;
        if (hasActivity) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID)
                    .and("_id").nin(idList));
        }

        org.springframework.data.mongodb.core.query.Update update =
                org.springframework.data.mongodb.core.query.Update
                        .update("HasActivity", hasActivity);
        updateMany(query, update);
    }

    /**
     * 通过商户编号查询商户信息
     *
     * @param mallID   商场ID
     * @param shopCode 商户编号
     * @return 商户信息
     */
    public Shop getByShopCode(long mallID, String shopCode) {
        Query query = Query.query(where("MallID").is(mallID)
                .and("ShopCode").is(shopCode));
        return get(query);
    }

    /**
     * 查询商户信息
     *
     * @param shopID 商户ID
     * @return 商户信息
     */
    public Shop getByShopID(long shopID) {
        Query query = Query.query(where("_id").is(shopID));
        return get(query);
    }

    /**
     * 商户名自动补全
     *
     * @param mallID   商场ID
     * @param name     商户名
     * @param pageSize 返回结果条数
     * @return 商户列表
     */
    public List<Shop> autoComplete(long mallID, String name, int pageSize) {
        Query query = Query.query(where("MallID").is(mallID));

        if (name != null && !name.trim().isEmpty()) {
            // 转义特殊字符并创建正则表达式
            String escapedName = escapeSpecialChars(name);
            Pattern pattern = Pattern.compile(escapedName, Pattern.CASE_INSENSITIVE);
            query.addCriteria(where("Name").regex(pattern));
        }

        query.fields().include("_id").include("Name");
        query.limit(pageSize);

        return getList(query);
    }

    /**
     * 转义正则表达式特殊字符
     *
     * @param input 输入字符串
     * @return 转义后的字符串
     */
    private String escapeSpecialChars(String input) {
        if (input == null) {
            return "";
        }
        // 转义正则表达式特殊字符
        return input.replaceAll("([\\\\.\\[\\{\\(\\)\\*\\+\\?\\^\\$\\|])", "\\\\$1");
    }

    public List<Shop> getListByMallIDsAndStatus(List<Long> mallIDs) {
        Query query = Query.query(where("MallID").in(mallIDs)
                .and("Status").is(Status.Normal.getCode()));
        return getList(query);
    }
}
