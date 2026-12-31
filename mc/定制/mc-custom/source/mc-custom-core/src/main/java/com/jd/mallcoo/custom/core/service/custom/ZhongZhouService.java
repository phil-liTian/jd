package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.dto.zhongzhou.CheckAndUpdateRequest;
import com.jd.mallcoo.custom.contract.dto.zhongzhou.CheckAndUpdateResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:05
 */
@Service
public class ZhongZhouService extends ServiceBase {

    @Autowired
    private ClientUser clientUser;

    public CheckAndUpdateResponse checkAndUpdateMallCard(CheckAndUpdateRequest request){
        CheckAndUpdateResponse result = new CheckAndUpdateResponse();

        //region 获取会员信息
        var cardRes = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), "", ""));
        if (cardRes.getCode() != 1) {
            throw new BizException(cardRes.getCode(), cardRes.getMessage());
        }
        if(cardRes.getData().getSyncState() != 2){
            Integer errorCode = 1000 + cardRes.getData().getSyncState();
            //开卡失败
            throw new BizException(errorCode, cardRes.getData().getSyncMsg());
        }
        //endregion
        if(cardRes.getData().getCardLevel() <= 1){
            //升级
            //region 获取商场卡级信息
            var mallCardRes = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (mallCardRes.getCode() != 1) {
                throw new BizException(mallCardRes.getCode(), mallCardRes.getMessage());
            }
            //endregion
            //region 获取目标等级 ID
            var cardConfig = mallCardRes.getData().stream().filter(item -> item.getCardLevel() == 3).findFirst().orElse(null);
            if (cardConfig == null) {
                throw new BizException(0, "该商场不存在卡等级3的卡级");
            }
            //endregion
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(request.getMallID());
            updateMallCardRequest.setuId(cardRes.getData().getUID());
            updateMallCardRequest.setDesc("定制二维码 扫码升级");
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", String.valueOf(cardConfig.getId()));
            map.put("GraderecordRemark", "定制功能：定制二维码 扫码升级");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
            }

            result.setCardPhoto(cardConfig.getPhoto());
            result.setCardTitle(cardConfig.getTitle());
            result.setUpgradeSuccess(true);
            return result;
        }else{
            //不处理
            result.setCardPhoto(cardRes.getData().getCardPhoto());
            result.setCardTitle(cardRes.getData().getCardTitle());
            result.setUpgradeSuccess(false);
            return result;
        }
    }
}
