package com.jd.mallcoo.custom.core.repository.mongo.bandao;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.bandao.BanDaoCouponConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.util.List;

/**
 * 半岛酒店券配置Repository
 */
@Repository
public class BanDaoCouponConfigRepository extends BaseRepository<BanDaoCouponConfig> {


    /**
     * 根据itemId或couponName查询券配置列表
     */
    public List<BanDaoCouponConfig> queryCouponsByItemIdOrName(Long mallId, String itemId, String couponName) {
        Criteria criteria = Criteria.where("MallID").is(mallId).and("IsDel").is(false).and("Status").is(1);

        if (StringUtils.hasText(itemId)) {
            // 只有itemId
            if(itemId.contains("member")){
                criteria.and("CategoryId").is("member");
            }else{
                criteria.and("ItemId").is(itemId);
            }
        } else if (StringUtils.hasText(couponName)) {
            // 只有couponName，支持模糊查询
            criteria.and("CouponName").regex(couponName, "i");
        }

        return query(criteria);
    }
}