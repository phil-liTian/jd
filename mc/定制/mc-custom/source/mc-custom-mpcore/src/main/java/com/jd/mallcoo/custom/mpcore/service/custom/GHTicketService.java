package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.gh.GetOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.gh.GetOrderListRes;
import com.jd.mallcoo.custom.mp.contract.response.gh.GetReturnOrderListRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.gh.GHTicketOrderConsumeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.gh.GHTicketOrderRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.gh.GHTicketReturnOrderRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Period;


@Service
public class GHTicketService extends ServiceBase {

    //region
    @Autowired
    private GHTicketOrderRepository ticketOrderRepository;

    @Autowired
    private GHTicketReturnOrderRepository ticketReturnOrderRepository;

    @Autowired
    private GHTicketOrderConsumeRepository ticketOrderConsumeRepository;

    /**
     *获取列表
     * @param request
     * @return
     */
    public Pager<GetOrderListRes> getOrderList(GetOrderListRequest request){

        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询三个月的记录");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1 || period.getMonths() >= 3){
            throw new BizException(0, "仅支持查询时间跨度为三个月内的记录");
        }

        Pager<GetOrderListRes> pageInfo = ticketOrderRepository.qryOrderPage(request);

        return pageInfo;

    }

    /**
     *获取列表
     * @param request
     * @return
     */
    public Pager<GetReturnOrderListRes> getReturnOrderList(GetOrderListRequest request){

        Pager<GetReturnOrderListRes> pageInfo = ticketReturnOrderRepository.qryReturnOrderPage(request);

        return pageInfo;

    }
    //endregion

}
