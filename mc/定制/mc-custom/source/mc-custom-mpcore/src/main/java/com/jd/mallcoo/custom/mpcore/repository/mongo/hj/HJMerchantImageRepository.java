package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.HJMerchantImagePageRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.HJMerchantImageResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJMerchantImage;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 荟聚集团商户图片 MongoDB 数据访问层
 */
@Repository
public class HJMerchantImageRepository extends BaseRepository<HJMerchantImage> {

    /**
     * 分页查询商户图片记录
     *
     * @param request 分页查询请求
     * @return 分页结果
     */
    public Pager<HJMerchantImageResponse> queryMerchantImagePageList(HJMerchantImagePageRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getShopName())) {
            criteria.and("ShopName").regex(".*" + request.getShopName() + ".*");
        }
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        return getPage(request.getPageIndex(), request.getPageSize(), criteria,
                HJMerchantImageResponse.class);
    }

    /**
     * 查询指定 MallID + ShopID 下是否已存在生效（Status=1）的配置，excludeId 不为 null 时排除该记录本身
     */
    public boolean existsActiveByShopID(long mallID, long shopID, Long excludeId) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("Status").is(1);
        if (excludeId != null) {
            criteria.and("_id").ne(excludeId);
        }
        return mongoTemplate.exists(new Query(criteria), HJMerchantImage.class);
    }

    /**
     * 根据 ID 和商场ID 更新图片信息
     *
     * @param id       记录ID
     * @param mallID   商场ID
     * @param shopID   商户ID
     * @param shopName 商户名称
     * @param imageUrl 新图片地址
     * @param remark   备注
     * @return 是否更新成功
     */
    public boolean updateImage(long id, long mallID, Long shopID, String shopName, String imageUrl, String remark) {
        Criteria criteria = Criteria.where("_id").is(id).and("MallID").is(mallID);
        Query query = new Query(criteria);
        Update update = new Update();
        if (shopID != null) {
            update.set("ShopID", shopID);
        }
        if (StringUtils.isNotEmpty(shopName)) {
            update.set("ShopName", shopName);
        }
        if (StringUtils.isNotEmpty(imageUrl)) {
            update.set("ImageUrl", imageUrl);
        }
        if (StringUtils.isNotEmpty(remark)) {
            update.set("Remark", remark);
        }
        var result = mongoTemplate.updateFirst(query, update, HJMerchantImage.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 根据 ID 和商场ID 更新记录状态
     *
     * @param id     记录ID
     * @param mallID 商场ID
     * @param status 目标状态：0=冻结, -1=删除
     * @return 是否更新成功
     */
    public boolean updateStatus(long id, long mallID, int status) {
        Criteria criteria = Criteria.where("_id").is(id).and("MallID").is(mallID);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Status", status);
        if (status == -1) {
            update.set("IsDel", true);
        }
        var result = mongoTemplate.updateFirst(query, update, HJMerchantImage.class);
        return result.getModifiedCount() > 0;
    }
}