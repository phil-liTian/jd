package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 二维码位置 Repository
 * 对应 .NET: PQRLocationRepo
 */
@Repository
public class PQRLocationRepo extends SPMallBaseRepository<PQRLocation, Long> {

    private static final String MALL_ID = "MallID";
    private static final String SCENE_ID = "SceneID";
    private static final String LOCATION = "Location";
    private static final String TRANSFER_URL = "TransferUrl";
    private static final String UPDATE_TIME = "UpdateTime";

    /**
     * 根据商场ID和投放点ID获取投放点
     */
    public PQRLocation getByMallIdAndId(Long mallId, Long locationId) {
        Criteria criteria = Criteria.where("_id").is(locationId).and(MALL_ID).is(mallId);
        return get(Query.query(criteria));
    }

    /**
     * 根据商场ID和场景ID列表获取投放点列表
     */
    public List<PQRLocation> getList(Long mallId, List<String> sceneIds) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId).and(SCENE_ID).in(sceneIds);
        return getList(Query.query(criteria));
    }

    /**
     * 根据商场ID和场景ID获取投放点列表
     */
    public List<PQRLocation> getList(Long mallId, String sceneId) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId).and(SCENE_ID).is(sceneId);
        return getList(Query.query(criteria));
    }

    /**
     * 分页获取投放点列表
     */
    public List<PQRLocation> getList(Long mallId, String sceneId, String location, Integer pageIndex, Integer pageSize) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId).and(SCENE_ID).is(sceneId);
        if (location != null && !location.isEmpty()) {
            criteria.and(LOCATION).regex(location, "i");
        }
        Query query = Query.query(criteria);
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getList(query);
    }

    /**
     * 获取投放点总数
     */
    public long getCount(Long mallId, String sceneId, String location) {
        Criteria criteria = Criteria.where(MALL_ID).is(mallId).and(SCENE_ID).is(sceneId);
        if (location != null && !location.isEmpty()) {
            criteria.and(LOCATION).regex(location, "i");
        }
        return count(Query.query(criteria));
    }

    /**
     * 根据ShopID、商场ID、场景ID查询投放点（Shop类型专用）
     */
    public PQRLocation getByShopIdAndSceneId(Long shopId, Long mallId, String sceneId) {
        Criteria criteria = Criteria.where("ShopID").is(shopId)
                .and(MALL_ID).is(mallId)
                .and(SCENE_ID).is(sceneId);
        return get(Query.query(criteria));
    }

    /**
     * 更新投放点
     */
    public void updatePQRLocation(PQRLocation location) {
        save(location);
    }

    /**
     * 更新投放点
     */
    public void update(PQRLocation location) {
        getMongoTemplate().findAndReplace(
                Query.query(Criteria.where("_id").is(location.getId())),
                location);
    }

    /**
     * 更新投放点的TransferUrl
     */
    public void updateTransferUrl(PQRLocation location) {
        Query query = Query.query(Criteria.where("_id").is(location.getId()));
        Update update = new Update()
                .set(TRANSFER_URL, location.getTransferUrl())
                .set(UPDATE_TIME, LocalDateTime.now());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }
}
