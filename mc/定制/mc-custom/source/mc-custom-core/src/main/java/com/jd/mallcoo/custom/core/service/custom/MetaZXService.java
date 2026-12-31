package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLoginRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.metazx.MetaZXOldMemberRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.metazx.MetaZXOldMember;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-11-07
 */
@Service
public class MetaZXService extends ServiceBase {

    @Autowired
    private MetaZXOldMemberRepository metaZXOldMemberRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private AsyncService asyncService;
    /**
     * 开绑卡事件
     *
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        return  executeData(request.getMallId(),request.getUserId(),request.getMobile());
    }

    /**
     * 登录事件
     * @param request
     * @return
     */
    public BizResult MQUserLogin(MQUserLoginRequest request) {
       return  executeData(request.getMallId(),request.getUserId(),request.getMobile());
    }

    /**
     * 执行数据
     * @param mallId
     * @param userId
     * @param mobile
     * @return
     */
    public BizResult executeData(long mallId,long userId,String mobile){
        if (StringUtils.isEmpty(mobile)) {
            return new BizResult(0, "手机号不存在");
        }
        //region 获取openid
        var wxUserInfo = clientUser.getUserSNSInfo(new GetUserSNSInfoRequest(mallId, userId, 3));
        if (wxUserInfo.getCode() != 1 || wxUserInfo.getData() == null) {
            return BizResultUtil.fail(wxUserInfo.getMessage());
        }
        //endregion
        //region  获取旧系统会员
        var member = metaZXOldMemberRepository.getMember(mallId, wxUserInfo.getData().WxMiniOpenID);
        if (member == null) {
            return new BizResult(1, "未获取到旧系统会员");
        }
        if(member.isHasBind()){
            return new BizResult(1, "旧系统会员已绑定");
        }
        //endregion
        //region
        member =metaZXOldMemberRepository.bindUpdateMember(member.getId(),mobile, userId);
        if(member==null){
            return new BizResult(0,"绑定会员失败");
        }
        //endregion
        MetaZXOldMember finalMember = member;
        asyncService.asyncDo(()->{
            //region 增减积分
            if(finalMember.getIntegral()!=0){
                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(finalMember.getIntegral());
                bonusPost.setBonusAction(2000);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setCreatorID(LoginUtil.getUserId());
                bonusPost.setMallID(finalMember.getMallid());
                bonusPost.setReason("历史会员更新");
                bonusPost.setUserID(finalMember.getUserId());
                bonusPost.setCost(0);
                bonusPost.setPwd("");
                bonusPost.setRefID("DZ_"+"OldMember_"+finalMember.getMallid() + "_" + finalMember.getOldUserId() + "_" + finalMember.getId()+"_" +finalMember.getUserId());
                try
                {
                    var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                    if (bonusResult.getCode() != 1) {
                        throw  new BizException(0,"调整积分失失败："+bonusResult.getMessage());
                    }
                    metaZXOldMemberRepository.addLog(finalMember.getId(),new OperateLog(0, "", LocalDateTime.now(), "调整积分成功"));
                } catch (Exception ex) {
                    metaZXOldMemberRepository.addLog(finalMember.getId(),new OperateLog(0, "", LocalDateTime.now(), ex.getMessage()));
                }
            }
            //endregion
            //region 调整卡等级
            try {

                var mallcardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(finalMember.getMallid()));
                if (mallcardSetting.getCode() != 1) {
                    throw new BizException(mallcardSetting.getCode(), mallcardSetting.getMessage());
                }
                var cardRes = clientuser.getMallCard(new GetMallCardRequest(finalMember.getMallid(), finalMember.getUserId()));
                if (cardRes.getCode() != 1) {
                    throw new BizException(cardRes.getCode(), cardRes.getMessage());
                }
                var oldCardLevel = mallcardSetting.getData().stream().filter(x -> x.getId() == finalMember.getOldCardTypeID()).findAny();
                if (oldCardLevel.isEmpty()) {
                    throw new BizException(0, "目标卡等级错误");
                }
                var currentCardLevel = mallcardSetting.getData().stream().filter(x -> x.getId() == cardRes.getData().getCardTypeID()).findAny();
                if (currentCardLevel.isEmpty()) {
                    throw new BizException(0, "当前卡等级错误");
                }
                metaZXOldMemberRepository.bindCardLevel(finalMember.getId(),finalMember.getUserId(),currentCardLevel.get().getId(),currentCardLevel.get().getTitle(),currentCardLevel.get().getCardLevel(),oldCardLevel.get().getCardLevel());
                if (oldCardLevel.get().getCardLevel() <= currentCardLevel.get().getCardLevel()) {
                    throw new BizException(0, "会员卡等级高于旧系统卡等级,旧系统卡等级Level:"+oldCardLevel.get().getCardLevel()+"当前卡等级Level:"+currentCardLevel.get().getCardLevel());
                }
                //region 获取卡等级
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(finalMember.getMallid());
                updateMallCardRequest.setuId(finalMember.getUserId());
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", String.valueOf(finalMember.getOldCardTypeID()));
                map.put("GraderecordRemark", "历史会员更新");
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {
                    throw new BizException(0, "调整卡等级失败：" + updateCardRes.getMessage());
                }
                metaZXOldMemberRepository.addLog(finalMember.getId(),new OperateLog(0, "", LocalDateTime.now(), "调整卡等级成功"));
            }catch (Exception ex){
                metaZXOldMemberRepository.addLog(finalMember.getId(),new OperateLog(0, "", LocalDateTime.now(), ex.getMessage()));
            }
            //endregion
        });
        return new BizResult();
    }
}
