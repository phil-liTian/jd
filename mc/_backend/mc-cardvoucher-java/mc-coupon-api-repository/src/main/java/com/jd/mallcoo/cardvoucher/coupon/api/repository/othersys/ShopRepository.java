package com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys;

import com.jd.mallcoo.mall.enums.Status;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.Shop;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.Collection;
import java.util.List;

import static org.springframework.data.mongodb.core.query.Criteria.where;

/**
 * 商户信息仓储
 * 对应 C#: ShopRepositoryReaderAsync (Mc.Coupon.API.Repository)
 */
//@Repository
public class ShopRepository extends MallBaseRepository<Shop, Long> {

    /**
     * 根据商户ID集合获取其对应的包含业态的商户基本信息
     *
     * @param shopIDs 商户ID集合
     * @return 商户列表
     */
    public List<Shop> getListCommercialType(Collection<Long> shopIDs) {
        Query query = Query.query(where("_id").in(shopIDs).and("Status").is(Status.Normal.getCode()));
        
        query.fields()
                .include("_id")
                .include("Name")
                .include("Logo")
                .include("CommercialTypeID")
                .include("CommercialTypeName");
        
        return getList(query);
    }

    /**
     * 更新是否存在团购
     *
     * @param mallID      商场ID
     * @param idList      商户ID集合
     * @param hasGroupon  是否有团购
     */
    public void updateHasGroupon(long mallID, List<Long> idList, boolean hasGroupon) {
        Query query;
        if (hasGroupon) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID).and("_id").nin(idList));
        }
        
        org.springframework.data.mongodb.core.query.Update update = 
                org.springframework.data.mongodb.core.query.Update.update("HasGroupon", hasGroupon);
        updateMany(query, update);
    }

    /**
     * 更新是否存在活动
     *
     * @param mallID       商场ID
     * @param idList       商户ID集合
     * @param hasActivity  是否有活动
     */
    public void updateHasActivity(long mallID, List<Long> idList, boolean hasActivity) {
        Query query;
        if (hasActivity) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID).and("_id").nin(idList));
        }
        
        org.springframework.data.mongodb.core.query.Update update = 
                org.springframework.data.mongodb.core.query.Update.update("HasActivity", hasActivity);
        updateMany(query, update);
    }

    /**
     * 更新是否存在优惠
     *
     * @param mallID        商场ID
     * @param idList        商户ID集合
     * @param hasPromotion  是否存在优惠
     */
    public void updateHasPromotion(long mallID, List<Long> idList, boolean hasPromotion) {
        Query query;
        if (hasPromotion) {
            query = Query.query(where("_id").in(idList));
        } else {
            query = Query.query(where("MallID").is(mallID).and("_id").nin(idList));
        }
        
        org.springframework.data.mongodb.core.query.Update update = 
                org.springframework.data.mongodb.core.query.Update.update("HasPromotion", hasPromotion);
        updateMany(query, update);
    }

    /**
     * 获取商户基本信息
     *
     * @param id 商户ID
     * @return 商户信息
     */
    public Shop getByID(long id) {
        Query query = Query.query(where("_id").is(id));
        query.fields().include("_id").include("Name");
        return get(query);
    }

    /**
     * 获取指定商户基础信息集合【核销商户信息专用】
     *
     * @param mallID   商场ID
     * @param shopIds  商户ID
     * @return 商户列表
     */
    public List<Shop> getListForVerify(long mallID, Collection<Long> shopIds) {
        Query query = Query.query(where("MallID").is(mallID)
                .and("Status").is(Status.Normal.getCode())
                .and("_id").in(shopIds));
        
        query.fields()
                .include("_id")
                .include("Name")
                .include("Logo");
        
        return getList(query);
    }
}
