package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.dto.szytjr.QueryMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.szytjr.QueryMallCardResponse;
import com.jd.mallcoo.custom.core.client.parkapi.ParkAPIClient;
import com.jd.mallcoo.custom.core.client.parkapi.dto.GetUserInfoByPlateNoRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 深圳益田假日广场
 */
@Service
public class SZYTJRService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ParkAPIClient parkAPIClient;

    public QueryMallCardResponse getMemberInfo(QueryMallCardRequest request) {

        if(StringUtils.isEmpty(request.getMobile()) && StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(0, "参数异常");
        }
        QueryMallCardResponse response = new QueryMallCardResponse();

        long userID = 0;

        if(StringUtils.isNotEmpty(request.getPlateNo())){
            // 车牌号 查用户，查会员
            //参数中文转码
            try {
                String plateNo = java.net.URLDecoder.decode(request.getPlateNo(), "UTF-8");
                //查询车牌绑定信息，根据车牌找到人
                var plateRequest = new GetUserInfoByPlateNoRequest();
                plateRequest.PlateNo = plateNo;
                plateRequest.MallID = request.getMallID();
                var plateInfo = parkAPIClient.getUserInfoByPlateNo(plateRequest);
                if(plateInfo.getCode() != 1 || plateInfo.getData() == null){
                    throw new BizException(-2, plateInfo.getMessage());
                }
                if(plateInfo.getData().UID <= 0){
                    throw new BizException(-2, "未查询到当前车牌绑定会员信息");
                }
                userID = plateInfo.getData().UID;
            }
            catch (Exception ex)
            {
                throw new BizException(-2, "未查询到车牌信息");
            }

            //查用户
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), null, userID));
            if (userData == null || userData.getCode() != 1 || userData.getData() == null) {
                throw new BizException(-2, "未查询到用户信息");
            }
            var userInfo = userData.getData();

            response.setGender(userInfo.Gender_New);
            response.setUserName(userInfo.UserName);
        }

        if(StringUtils.isNotEmpty(request.getMobile())){
            //手机号 查用户  查会员
            //查用户
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
            if (userData == null || userData.getCode() != 1 || userData.getData() == null) {
                throw new BizException(-1, "用户不存在");
            }
            var userInfo = userData.getData();
            userID = userInfo.ID;
            response.setGender(userInfo.Gender_New);
            response.setUserName(userInfo.UserName);
        }

        var userCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), userID, null, null));
        if (userCardData == null || userCardData.getCode() != 1 || userCardData.getData() == null) {
            throw new BizException(-1, "会员不存在");
        }
        var userCardInfo = userCardData.getData();
        response.setBonus(userCardInfo.getBonus());
        response.setCreateTime(userCardInfo.getCreateTime());

        //是否钻卡
        response.setHasDiamond(false);
        // if(userCardInfo.getCardLevel() == 7 || userCardInfo.getCardLevel() == 9){
        //     response.setHasDiamond(true);
        // }
        //modified by fmf@20261010:只有会员卡名称为【特殊钻卡】时，这个字段【HasDiamond": true】返回为true，其它钻卡、员工钻卡等全部返回为false
        if(userCardInfo.getCardLevel() == 9){
            response.setHasDiamond(true);
        }
        return response;
    }

}
