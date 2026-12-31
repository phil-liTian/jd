package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.AESUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetPlateNoByUIDRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

/**
 * @author liuxiaoqing45
 * @date 2024-09-19
 */
@Service
public class JNHQGService extends ServiceBase {

    @Autowired
    private ClientPark clientPark;

    /**
     * 加密返回最新绑定的车牌号
     * @param request
     * @return
     */
    public BizResult<String> getPlateNo(BaseMallIDRequest request) {
        GetPlateNoByUIDRequest getPlateNoByUIDRequest = new GetPlateNoByUIDRequest();
        getPlateNoByUIDRequest.setUserId(LoginUtil.getUserId());
        getPlateNoByUIDRequest.setMallId(request.getMallID());
        var plateNoByUIDRes = clientPark.GetPlateNoByUID(getPlateNoByUIDRequest);
        if (plateNoByUIDRes.getCode() != 1) {
            return new BizResult<>(plateNoByUIDRes.getCode(), plateNoByUIDRes.getMessage());
        }
        if (CollectionUtils.isEmpty(plateNoByUIDRes.getData())) {
            return new BizResult<>(0, "未绑定车牌");
        }
        var plateNo = plateNoByUIDRes.getData().get(0).getPlateNo();
        var result = AESUtil.encryptV2ToHex(plateNo, "JNHQG10059Abiee0");
        return new BizResult<>(result);
    }
}
