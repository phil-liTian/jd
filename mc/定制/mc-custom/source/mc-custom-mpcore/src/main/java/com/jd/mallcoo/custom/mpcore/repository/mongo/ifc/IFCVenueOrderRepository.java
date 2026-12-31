package com.jd.mallcoo.custom.mpcore.repository.mongo.ifc;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.ifc.GetVenueOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class IFCVenueOrderRepository extends BaseIDRepository<IFCVenueOrder> {

    public Pager<VenueOrderModelResponse> qryVenueOrderListPage(GetVenueOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getStatus() != null) {
            criteria.and("Status").is(req.getStatus());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getVenueNo())) {
            criteria.and("VenueNo").is(req.getVenueNo());
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, VenueOrderModelResponse.class);
    }



    public boolean updateStatus(long id, Integer status, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(status != null){
            update.set("Status", status);
        }
        if (log != null) {
            update.push("Logs", log);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, IFCVenueOrder.class);
        return updateResult.getModifiedCount() > 0;
    }



}
