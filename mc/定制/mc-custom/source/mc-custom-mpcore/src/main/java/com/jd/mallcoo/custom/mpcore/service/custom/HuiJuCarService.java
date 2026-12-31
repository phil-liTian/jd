package com.jd.mallcoo.custom.mpcore.service.custom;


import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.*;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.car.*;
import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.GetMonthCarAuthListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.MonthCarAuthResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.car.HJMonthCarAgreementAuthRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class HuiJuCarService extends ServiceBase {

    @Autowired
    private HJCarConfigRepository carConfigRepository;
    @Autowired
    private HJMonthCardOrderRepository orderRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private HJMonthCarAgreementAuthRepository authRepository;

    public GetCarConfigResponse getCarConfig(BaseMallIDRequest request){

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = carConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetCarConfigResponse.class);
        }
        return null;
    }

    public Boolean updateCarConfig(UpdateCarConfigRequest request){

        //实体构建
        HJMonthCardConfig entity = ModelConverterUtil.toVo(request, HJMonthCardConfig.class);
        entity = entity.CreateEntity(true);
        entity.setMallid(request.getMallID());

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = carConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            entity.setId(baseConfig.getId());
        }
        defaualVal(entity);

        //修改或新增
        HJMonthCardConfig globalConfigSaveOrUpdate = carConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    @Desensitized(sourceType = 3)
    public Pager<GetCarOrderResponse> getOrderList(GetOrderListRequest request){
        Pager<GetCarOrderResponse> pageInfo = orderRepository.qryOrderListPage(request);
        return pageInfo;
    }


    public List<OperateLogDto> getOrderLogs(IdRequest request) {
        var orderByID = orderRepository.queryById(request.getId());
        if (orderByID == null) {
            throw new BizException(0, "订单不存在");
        }
        Criteria logWhere = Criteria.where(DBConsts.MAll_ID).is(orderByID.getMallid()).and("SourceTable").is(HJMonthCardOrder.class.getName()).and("SourceNo").is(orderByID.getOrderNo());
        var logList = operateLogRepository.query(new Query(logWhere), q->q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));
        return ModelConverterUtil.toVos(logList, OperateLogDto.class);
    }

    /**
     * 查询月租车购买协议授权列表
     */
    @Desensitized(sourceType = 3)
    public Pager<MonthCarAuthResponse> getMonthCarAuthList(GetMonthCarAuthListRequest request) {
        return authRepository.qryAuthListPage(request);
    }

}
