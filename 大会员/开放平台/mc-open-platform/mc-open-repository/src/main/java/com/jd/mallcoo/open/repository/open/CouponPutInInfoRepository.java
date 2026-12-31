package com.jd.mallcoo.open.repository.open;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.contract.mpapi.GetAppCouponPageRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdatePutInInfoApp;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.CouponPutInInfo;
import com.jd.mallcoo.open.repository.base.OpenBaseMongoRepository;
import java.time.LocalDateTime;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

/**
 * @author zhangzhiheng19
 */
@Repository
public class CouponPutInInfoRepository extends OpenBaseMongoRepository<CouponPutInInfo, Long> {

    private static final String ID = "_id";

    private static final String AppID = "AppID";

    private static final String Status = "Status";

    private static final String PICMID = "PICMID";

    public Pager<CouponPutInInfo> pageList(GetAppCouponPageRequest request) {
        Criteria criteria = Criteria.where(AppID).is(request.getAppId()).and(Status).is(1);
        if (!CollectionUtils.isEmpty(request.getPicmIdList())){
            criteria.and(PICMID).in(request.getPicmIdList());
        }
        Query query = new Query(criteria);
        return getPageList(query, request.getPageIndex(), request.getPageSize(),
        Sort.by(Sort.Direction.DESC, ID));
    }

    @Autowired
    @Qualifier("openMongoTemplatePrimary")
    private MongoTemplate openMongoTemplatePrimary;

    private static final String CVRID = "CVRID";

    private static final String StoreCount = "StoreCount";

    private static final String EPMaxGet = "EPMaxGet";

    private static final String IsEPMaxGetInfinite = "IsEPMaxGetInfinite";

    private static final String EDMaxGet = "EDMaxGet";

    private static final String IsEDMaxGetInfinite = "IsEDMaxGetInfinite";

    private static final String Updating = "Updating";

    public long countByAppId(String appId) {
        Query query = new Query(Criteria.where(AppID).is(appId).and(Status).is(1));
        return count(query);
    }

    public CouponPutInInfo getByAppIdAndCvrId(String appId, Long cvrId) {
        Query query = new Query(Criteria.where(AppID).is(appId)
        .and(CVRID).is(cvrId)
        .and(Status).in(0, 1));
        return openMongoTemplatePrimary.findOne(query, CouponPutInInfo.class);
    }

    public boolean existsByAppIdAndCvrId(String appId, Long cvrId) {
        Query query = new Query(Criteria.where(AppID).is(appId)
        .and(CVRID).is(cvrId)
        .and(Status).in(0, 1));
        return openMongoTemplatePrimary.exists(query, CouponPutInInfo.class);
    }

    public void deleteById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = Update.update(Status, StatusEnum.Deleted.getCode())
        .set("UpdatorID", AuthContextUtil.getCurrentUser().getId())
        .set("Updator", AuthContextUtil.getCurrentUser().getName())
        .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public void updatePicmid(Long id, Long picmid, UpdatePutInInfoApp request) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = Update.update(PICMID, picmid)
        .inc(StoreCount, request.getOperationCount())
        .set(EPMaxGet, request.getEpMaxGet())
        .set(IsEPMaxGetInfinite, request.getIsEPMaxGetInfinite())
        .set(EDMaxGet, request.getEdMaxGet())
        .set(IsEDMaxGetInfinite, request.getIsEDMaxGetInfinite())
        .set(Status, StatusEnum.Normal.getCode())
        .set("UpdatorID", AuthContextUtil.getCurrentUser().getId())
        .set("Updator", AuthContextUtil.getCurrentUser().getName())
        .set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public void updateUpdating(Long id, Integer updating) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = Update.update(Updating, updating);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

}
