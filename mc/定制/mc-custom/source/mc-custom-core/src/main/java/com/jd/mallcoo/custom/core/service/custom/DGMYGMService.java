package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DESUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.dgmygm.CardData;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Base64;

@Service
public class DGMYGMService extends ServiceBase {
    @Resource
    private ThirdApi thirdApi;


    /**
     * @param request
     * @return
     */
    public Double get_member_amount(BaseUserIdRequest request) {
        try {
            var mallcard = getMallcard(request);
            String reqStr = String.format("{\"cardNo\":\"%s\"}", mallcard.getCardNo());
            var key = getExtConfig(request.getMallID(), "HD_decKey", x -> "123dasdwqedw");
            reqStr = DESUtil.encryptByDes(reqStr, key);
            reqStr = new String(Base64.getUrlEncoder().encode(reqStr.getBytes(StandardCharsets.UTF_8)));
            String finalReqStr = reqStr;
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("getCardList");
                setArgs(new ArrayList<>() {{
                    add(finalReqStr);
                }});
            }});
            if (resp.getCode() != 1) {
                throw new BizException(0, resp.getMessage());
            }
            var jsonData = DESUtil.decryptByDes(resp.getData(), key);
            var list = JsonUtil.json2ObjectList(jsonData, CardData.class);
            return list.stream().mapToDouble(CardData::getAmount).sum();

        }catch (BizException ex){
            throw ex;
        }
        catch (Exception e) {
            throw new RuntimeException(e);
        }
    }
}
