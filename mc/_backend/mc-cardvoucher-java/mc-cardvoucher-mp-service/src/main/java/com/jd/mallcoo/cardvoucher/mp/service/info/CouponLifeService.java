package com.jd.mallcoo.cardvoucher.mp.service.info;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetListByIDOrVCodeRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetListByIDOrVCodeResponse;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.GetLifeListByCouponModel;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.param.GetListByIDOrVCodeParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import com.jd.mallcoo.cardvoucher.mp.repository.record.CouponLifeCycleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/**
 * 券生命周期服务
 * 对应 C#: CouponLifeService (Mc.CardVoucher.MP.Service.Info)
 */
@Service
public class CouponLifeService {

//    @Autowired
//    private CouponLifeCycleRepository couponLifeCycleRepository;
//
//    @Autowired
//    private CouponClient couponClient;

//    /**
//     * @param request 接口入参
//     * @return 生命周期列表响应
//     */
//     public MPResponse<List<GetLifeListByCouponModel>> getLifeListByCoupon(GetListByIDOrVCodeParam request) {
//         MPResponse<List<GetLifeListByCouponModel>> response = new MPResponse<>();
//         GetListByIDOrVCodeRequest param = new GetListByIDOrVCodeRequest();
//         param.setMallID(request.getMallID());
//         param.setCVIID(request.getCviiD());
//         param.setVCode(request.getVCode());
//
//         CouponResult<GetListByIDOrVCodeResponse> res = couponClient.getListByIDOrVCode(param);
//
//         if (res == null || res.getCode()!=Code.Success.getCode() || res.getData()==null || res.getData().getGetListByIDOrVCodeList()==null) {
//             response.setCode(Code.Failure.getCode());
//             response.setMessage("获取券生命周期数据失败");
//             return response;
//         }
//
//         // 结果集处理
//         response.setCode(res.getCode());
//         response.setMessage(res.getMessage());
//         response.setData(new ArrayList<>());
//
//         for (var lift : res.getData().getGetListByIDOrVCodeList()) {
//             GetLifeListByCouponModel model = new GetLifeListByCouponModel();
//             CouponChangeChannelV2  changeChannelV2 = CommonEnum.getEnum(lift.getChangeChannel(), CouponChangeChannelV2.class);
//             model.setChangeChannelDesc(changeChannelV2.getDesc());
//             model.setChangePeople(lift.getChangePeople());
//             model.setChangeTime(lift.getChangeTime());
//             CouponChangeType changeType = CommonEnum.getEnum(lift.getChangeType(), CouponChangeType.class);
//             model.setChangeTypeDesc(changeType.getDesc());
//             model.setOperatMallID(lift.getOperatMallID());
//             model.setOperatMallName(lift.getOperatMallName());
//
//             // 操作人类型描述
//             if (lift.getOperationType() == OperationMethod.Mall.getCode()) {
//                 model.setChangePeopleTypeDesc("商场");
//             } else if (lift.getOperationType() == OperationMethod.Shop.getCode()) {
//                 model.setChangePeopleTypeDesc(lift.getShopName());
//             }
//
//
//
//             response.getData().add(model);
//         }
//
//         response.getData().sort(Comparator.comparing(GetLifeListByCouponModel::getChangeTime));
//
//         return response;
//     }
}
