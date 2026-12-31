package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJMerchantImage;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class HJMerchantImageRepository extends BaseRepository<HJMerchantImage> {

    /**
     * 根据MallID和MerchantID查询正常状态的商户图片列表
     *
     * @param mallID     商场ID
     * @param merchantID 商户ID
     * @return 商户图片列表
     */
    public List<HJMerchantImage> queryByMallIdAndMerchantId(long mallID, Long merchantID) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ShopID").is(merchantID)
                .and("Status").is(1);
        return query(criteria);
    }

    /**
     * 根据MallID和MerchantID列表批量查询正常状态的商户图片列表
     *
     * @param mallID      商场ID
     * @param merchantIDs 商户ID列表
     * @return 商户图片列表
     */
    public List<HJMerchantImage> queryByMallIdAndMerchantIds(long mallID, List<Long> merchantIDs) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ShopID").in(merchantIDs)
                .and("Status").is(1);
        return query(criteria);
    }
}