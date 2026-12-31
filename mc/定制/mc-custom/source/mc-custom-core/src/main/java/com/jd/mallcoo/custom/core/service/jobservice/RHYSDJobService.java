package com.jd.mallcoo.custom.core.service.jobservice;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.renheng.ECommerceSales;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostReturnSaleToMQTaskModel;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostSaleToMQTaskModel;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * 仁恒伊势丹任务接口
 */
@Service
public class RHYSDJobService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;

    public Boolean onlineRetailersBy(PostSaleToMQTaskModel request) {
        var extendData = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("posPortal.trade.Data", request.MallID));
        if (extendData.getCode() == 1) {
            String[] extConfig = extendData.getData().getConfigValue().split("\\|");
            ECommerceSales req = new ECommerceSales() {{
                setSaleNo(request.OrderID + "");
                setSaleDate((request.PayTime + "").replace("T", " "));
                setTransType("0");
                setIsDeductPlus("0");
                setPosNo(extConfig[0]);
                setShouldTotal(request.OrderAmount + "");
                setDiscountTotal(request.Promotion + "");
                setActualAmount(request.TotalPrice + "");
                setPayTotal(request.TotalPrice + "");
                setSalCount(request.ProductDTOList.size()+"");
            }};
          var user=  getCurrUser(new BaseUserIdRequest(){{
                setMallID(request.MallID);
                setUserId(request.UserID);

            }});
            req.setMobile(user.getMobile());
            for (PostSaleToMQTaskModel.ProductDTO productDTO : request.ProductDTOList) {
                req.addGoods(new ECommerceSales.good() {{
                    setIndex("1");
                    setPluCode(extConfig[1]);
                    setPluId(extConfig[1]);
                    setPluName(extConfig[2]);
                    setBarCode(extConfig[1]);
                    setSpec("");
                    setUnit("");
                    setPrice(productDTO.SubTotalPrice2 + "");
                    setRealPrice(productDTO.SubTotalPrice2 + "");
                    setTransCount("1");
                    setDiscountTotal("0");
                    setActualAmount(productDTO.SubTotalPrice2 + "");
                    setClerkId("0");
                    setClerkCode("0");
                    setShouldTotal(productDTO.SubTotalPrice2+"");
                }});
            }
            req.addPays(new ECommerceSales.pay() {{
                setIndex("1");
                setPayType(request.PayType + "");
                setPayCode(request.PayType + "");
                setPayName(request.PayType + "");
                setPayNo(request.OrderID + "");
                setPayTotal(request.TotalPrice + "");
            }});
            thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("posPortal.trade");
                setMallID(request.MallID);
                setArgs(new ArrayList<>() {{
                    add(req.getSaleNo());
                    add(req.getSaleDate());
                    add(req.getTransType());
                    add(req.getIsDeductPlus());
                    add(req.getPosNo());
                    add(req.getShouldTotal());
                    add(req.getDiscountTotal());
                    add(req.getActualAmount());
                    add(req.getPayTotal());
                    add(req.getSalCount());
                    add(req.getGoodsList());
                    add(req.getPayList());
                    add(req.getMobile());
                }});
            }});
            return true;
        }
        return false;
    }

    public Boolean onlineRetailersRet(PostReturnSaleToMQTaskModel request) {
        var extendData = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("posPortal.trade.Data", request.MallID));
        if (extendData.getCode() == 1) {
            String[] extConfig = extendData.getData().getConfigValue().split("\\|");
            ECommerceSales req = new ECommerceSales() {{
                setSaleNo(request.ReturnOrderID + "");
                setSaleDate((request.ReturnedTime + "").replace("T", " "));
                setTransType("0");
                setIsDeductPlus("0");
                setPosNo(extConfig[0]);
                setShouldTotal(-request.BackPrice + "");
                setDiscountTotal("0");
                setActualAmount(-request.BackPrice + "");
                setPayTotal(-request.BackPrice + "");
                setSalCount("1");
            }};
            var user=  getCurrUser(new BaseUserIdRequest(){{
                setMallID(request.MallID);
                setUserId(request.UserID);

            }});
            req.setMobile(user.getMobile());
            req.addGoods(new ECommerceSales.good() {{
                setIndex("1");
                setPluCode(extConfig[1]);
                setPluId(extConfig[1]);
                setPluName(extConfig[2]);
                setBarCode(extConfig[1]);
                setSpec("");
                setUnit("");
                setPrice(-request.BackPrice + "");
                setRealPrice(-request.BackPrice + "");
                setTransCount("1");
                setDiscountTotal("0");
                setActualAmount(-request.BackPrice + "");
                setClerkId("0");
                setClerkCode("0");
                setShouldTotal(-request.BackPrice + "");
            }});
            req.addPays(new ECommerceSales.pay() {{
                setIndex("1");
                setPayType("0");
                setPayCode("0");
                setPayName("0");
                setPayNo(request.ReturnOrderID + "");
                setPayTotal(-request.BackPrice + "");
            }});
            thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("posPortal.trade");
                setMallID(request.MallID);
                setArgs(new ArrayList<>() {{
                    add(req.getSaleNo());
                    add(req.getSaleDate());
                    add(req.getTransType());
                    add(req.getIsDeductPlus());
                    add(req.getPosNo());
                    add(req.getShouldTotal());
                    add(req.getDiscountTotal());
                    add(req.getActualAmount());
                    add(req.getPayTotal());
                    add(req.getSalCount());
                    add(req.getGoodsList());
                    add(req.getPayList());
                    add(req.getMobile());
                }});
            }});
            return true;
        }
        return false;
    }
}
