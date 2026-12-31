package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.AESUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerRequest;
import com.jd.mallcoo.custom.contract.dto.huaxi.IsOwnerResponse;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.huaxi.HuaXiOwnerRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-05-30
 * 华熙集团
 */
@Service
public class HuaXiService extends ServiceBase {

    @Autowired
    private HuaXiOwnerRepository huaXiOwnerRepository;

    /**
     * 开绑卡事件(推送给神木，失败无需处理)
     *
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        if (StringUtils.isEmpty(request.getMobile())) {
            return new BizResult(0, "手机号不存在");
        }
        var owner = huaXiOwnerRepository.getOwnerByMobile(request.getMallId(), request.getMobile());
        if (owner == null) {
            return new BizResult(1, "不是业主");
        }
        var cardConfig = getExtConfig(owner.getMallid(), "HuaXi_Owner_CardTypeId");
        if (StringUtils.isEmpty(cardConfig)) {
            huaXiOwnerRepository.addLog(owner.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "未查询到可调整的卡"));
        } else {
            var cardConfigList = cardConfig.split("\\|");
            var cardTypeId = cardConfigList[0];
            var cardTypeTitle = cardConfigList[1];
            var keepHighLevel = 0;
            if (cardConfigList.length >= 3) {
                keepHighLevel = Integer.parseInt(cardConfigList[2]);
            }
            owner = updateCardType(owner, Integer.parseInt(cardTypeId), cardTypeTitle, keepHighLevel);
        }
        return new BizResult();
    }

    /**
     * 变更卡等级
     *
     * @return
     */
    public HuaXiOwner updateCardType(HuaXiOwner owner, Integer cardTypeId, String cardTypeTitle, Integer keepHighLevel) {
        //region 判断会员是否存在
        UserBaseResponse<GetMallCardResponse> cardRes = null;
        if (owner.getUserId() == null || owner.getUserId() <= 0) {
            cardRes = clientuser.getMallCard(new GetMallCardRequest(owner.getMallid(), 0, "", owner.getMobile()));
            if (cardRes.getCode() == 1) {
                owner = huaXiOwnerRepository.updateCardBefore(owner.getId(), cardRes.getData().getUID(), cardRes.getData().getCardNo(),
                        cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息成功"));
            }
        }
        //endregion
        if (owner.getUserId() != null && owner.getUserId() > 0 && cardTypeId != null && owner.getStatus() == 1) {

            if (keepHighLevel == 1) {
                var mallcardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(owner.getMallid()));
                if (mallcardSetting.getCode() != 1) {
                    throw new BizException(mallcardSetting.getCode(), mallcardSetting.getMessage());
                }
                if (cardRes == null) {
                    cardRes = clientuser.getMallCard(new GetMallCardRequest(owner.getMallid(), 0, "", owner.getMobile()));
                    if (cardRes.getCode() != 1) {
                        throw new BizException(cardRes.getCode(), cardRes.getMessage());
                    }
                }
                var tagCardLevel = mallcardSetting.getData().stream().filter(x -> x.getId() == cardTypeId).findAny();
                if (tagCardLevel.isEmpty()) {
                    throw new BizException(0, "目标卡等级错误");
                }
                if (tagCardLevel.get().getCardLevel() <= cardRes.getData().getCardLevel()) {
                    owner = huaXiOwnerRepository.updateCard(owner.getId(), cardTypeId,
                            cardTypeTitle, new OperateLog(0, "系统功能", LocalDateTime.now(), "会员等级高于业主卡等级"));
                    return owner;
                }
            }

            //region 获取卡等级
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(owner.getMallid());
            updateMallCardRequest.setuId(owner.getUserId());
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", String.valueOf(cardTypeId));
            map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                //return new BizResult(updateCardRes.getCode(), updateCardRes.getMessage());
                owner = huaXiOwnerRepository.addLog(owner.getId(), new OperateLog(0,
                        "系统功能", LocalDateTime.now(), "调整卡等级失败：" + updateCardRes.getMessage()));
            } else {
                owner = huaXiOwnerRepository.updateCard(owner.getId(), cardTypeId,
                        cardTypeTitle, new OperateLog(0, "系统功能", LocalDateTime.now(), "调整卡级成功"));
            }
        }
        //endregion
        return owner;
    }

    /**
     * 判断是否为业主
     *
     * @param request
     * @return
     */
    public IsOwnerResponse isOwner(IsOwnerRequest request) {
        var mallcard = getCurrUserCard(request);
        var ownerCount = huaXiOwnerRepository.count(createMallIdCriteria(request).and("Mobile").is(mallcard.getMobile()).and("Status").is(1));
        var OwnerAESKEY_IV = getExtConfig(request.getMallID(), "OwnerAESKEY_IV");
        var OwnerAESKEY_IVs = OwnerAESKEY_IV.split("\\|");
        if (!StrUtil.isEmpty(request.getEncryMobile()) && ownerCount > 0) {
            try {
                var mobile = AESUtil.decrypt(request.getEncryMobile(), OwnerAESKEY_IVs[0], OwnerAESKEY_IVs[1]);
                if (!mobile.equals(mallcard.getMobile())) {
                    throw new BizException(0, "手机号码不匹配");
                }

            } catch (RuntimeException ex) {
                throw new BizException(0, "手机号格式错误");
            }
        }
        if (ownerCount > 0) {
            var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
                setUserId(request.getUserId());
                setMallid(request.getMallID());
            }});
            if (userTags.getValidateData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(OwnerAESKEY_IVs[2])))) {
                var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
                    setMallID(request.getMallID());
                    setMobile(mallcard.getMobile());
                    setMemberTagIDList(new ArrayList<>() {{
                        add(Long.valueOf(OwnerAESKEY_IVs[2]));
                    }});
                    setRemark("业主认证");
                }});
                addTag.success();
            }
        }
        return new IsOwnerResponse() {{
            setMobile(mallcard.getMobile());
            setOwner(ownerCount > 0);
        }};
    }
}
