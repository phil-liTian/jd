package com.jd.paas.custom.api.core.service;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.api.contract.base.BaseMallIDV1Request;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.base.BasePageV1Request;
import com.jd.paas.custom.api.contract.request.xadyc.MemberDiscountRequest;
import com.jd.paas.custom.api.contract.response.xadyc.GetFreeSpaceNumByMallIDListResponse;
import com.jd.paas.custom.api.contract.response.xadyc.MemberDiscountResponse;
import com.jd.paas.custom.api.core.client.park.ClientPark;
import com.jd.paas.custom.api.core.client.park.dto.GetFreeSpaceNumByMallIDRequest;
import com.jd.paas.custom.api.core.client.park.dto.GetFreeSpaceNumByMallIDResponse;
import com.jd.paas.custom.api.core.repository.mongo.xadyc.XADYCMemberDiscountRepository;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.exception.BizException;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.Comparator;
import java.util.stream.Collectors;

@Service
public class XiAnDaYueChengService{
    @Resource
    private ClientPark clientPark;

    @Resource
    private XADYCMemberDiscountRepository xadycMemberDiscountRepository;


    public GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse> GetFreeSpaceNumByMallID(BaseMallIdRequest request) {
        GetFreeSpaceNumByMallIDListResponse<GetFreeSpaceNumByMallIDResponse> result = new GetFreeSpaceNumByMallIDListResponse<>();
        var resp = clientPark.GetFreeSpaceNumByMallID(new GetFreeSpaceNumByMallIDRequest() {{
            setMallID(request.getMallId());
        }});
        if (resp.getCode() != 1) {
            throw new BizException(0, resp.getMessage());
        }
        result.setList(resp.getData().stream().filter(x -> x.getParkID() != 0).sorted(Comparator.comparingInt(x -> x.getParkName().charAt(0))).collect(Collectors.toList()));
        result.setSum(result.getList().stream().mapToLong(GetFreeSpaceNumByMallIDResponse::getFreeSpaceNum).sum());
        return result;
    }

    private Criteria createMallIdCriteria(BaseMallIDV1Request request) {
        return Criteria.where("MallID").is(request.getMallID());

    }
    private Criteria contain(Criteria criteria,  String val) {
        return criteria.regex(String.format(".*%s.*", val));
    }
    public Pager<MemberDiscountResponse> getMemberDiscount(BasePageV1Request<MemberDiscountRequest> request) {
        var where = createMallIdCriteria(request);
        where=where.and(DBConst.IS_DEL).ne(true);
        if (request.getQueryModel().getPointPay() != null) {
            where = where.and("IsPointPay").is(request.getQueryModel().getPointPay());
        }
        if (!StrUtil.isBlank(request.getQueryModel().getCardName())) {
            where = where.andOperator(Criteria.where(request.getQueryModel().getCardName()).ne(null), Criteria.where(request.getQueryModel().getCardName()).ne(""));
        }
        if (!StrUtil.isBlank(request.getQueryModel().getFloor())) {
            where = where.and("Floor").is(request.getQueryModel().getFloor());
        }
        if (!StrUtil.isBlank(request.getQueryModel().getSearchKey())) {
            where = where.orOperator(contain(Criteria.where("Floor"), request.getQueryModel().getSearchKey()), contain(Criteria.where("Brands"), request.getQueryModel().getSearchKey()), contain(Criteria.where("StoreLocation"), request.getQueryModel().getSearchKey()));
        }
        return xadycMemberDiscountRepository.getPage(request.getPageIndex(), request.getPageSize(), where, MemberDiscountResponse.class, null);
    }
}
