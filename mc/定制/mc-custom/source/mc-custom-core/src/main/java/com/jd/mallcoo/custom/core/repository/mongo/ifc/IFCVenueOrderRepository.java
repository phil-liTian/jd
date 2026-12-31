package com.jd.mallcoo.custom.core.repository.mongo.ifc;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.ifc.GetVenueOrderRequest;
import com.jd.mallcoo.custom.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueOrder;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class IFCVenueOrderRepository extends BaseIDRepository<IFCVenueOrder> {

    public List<IFCVenueOrder> qryVenueOrderList(long mallID, String venueNo) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("Status").lt(2).and("VenueNo").is(venueNo);
        var now= LocalDateTime.now();
        var startTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var endTime= startTime.plusDays(1);
        Criteria cri = Criteria.where("AppointmentDate").gte(startTime).lt(endTime); //当天预约的订单
        criteria.andOperator(cri);
        return query(criteria);
    }


    public Pager<VenueOrderModelResponse> qryVenueOrderPage(GetVenueOrderRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("UserID").is(request.getUserId());
        if(request.getStatus() != null){
            criteria = criteria.and("Status").is(request.getStatus());
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
        if(request.getType() == 1){
            sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        }
        return getPage(request.getPageIndex(), request.getPageSize(), criteria, VenueOrderModelResponse.class, sortFunction, null);
    }

    /**
     * 更新状态
     *
     * @param id
     * @param
     * @param log
     * @return
     */
    public boolean deleteOrder(long id, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("IsDel", true);
        if (log != null) {
            update.push("Logs", log);
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, IFCVenueOrder.class);
        return updateResult.getModifiedCount() > 0;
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
