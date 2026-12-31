package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.zhaoshang.EntranceGuardConfigDto;
import com.jd.mallcoo.custom.contract.dto.zhaoshang.OpenEntranceGuardRecordDto;
import com.jd.mallcoo.custom.contract.request.zhaoshang.EntranceGuardConfigRequest;
import com.jd.mallcoo.custom.contract.request.zhaoshang.OpenEntranceGuardRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.zhaoshang.AgreementAutoRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.zhaoshang.DoorConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.zhaoshang.OpenDoorRecordRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.AgreementAutoRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.OpenDoorRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
@Service
public class ZhaoShangService extends ServiceBase {

    @Autowired
    private AgreementAutoRecordRepository agreementAutoRecordRepository;


    @Autowired
    private OpenDoorRecordRepository openDoorRecordRepository;


    @Autowired
    private DoorConfigRepository doorConfigRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private RedisUtils redisTemplate;
    /**
     * 获取门禁配置
     */
    public BizResult<EntranceGuardConfigDto> getDoorConfig(EntranceGuardConfigRequest request){
         var config= doorConfigRepository.getConfig(request.getMallID(),request.getConfigId());
         var result=ModelConverterUtil.toVo(config,EntranceGuardConfigDto.class);
         result.setHasAgreementAuto( agreementAutoRecordRepository.exists(request.getMallID(),LoginUtil.getUserId(),request.getConfigId()));
         return  new BizResult<>(result);
    }

    /**
     * 获取开门记录
     * @param request
     * @return
     */
    public BizResult<List<OpenEntranceGuardRecordDto>>  getOpenDoorRecordList(BasePageRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("UserId").is(LoginUtil.getUserId()).and(DBConsts.IS_DEL).is(false);
        if(request.getLastId()<=0){
            criteria = criteria.and(DBConsts.ID)
                    .gt(0);
        }else{
            criteria = criteria.and(DBConsts.ID)
                    .lt(request.getLastId());
        }

        Query query=new Query(criteria);
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var records= openDoorRecordRepository.query(query);
        return  new BizResult<>(ModelConverterUtil.toVos(records,OpenEntranceGuardRecordDto.class));
    }

    /**
     * 开门
     * @param request
     * @return
     */
    public BizResult<List<OpenEntranceGuardRecordDto>>  openDoor(OpenEntranceGuardRequest request) {
        var hasDeal = redisTemplate.
                getLock("ZhaoShangOpenDoor:" + request.getMallID() + "_" + LoginUtil.getUserId(), LoginUtil.getUserId(), 1000 * 60 * 1L);
        if (!hasDeal) {
            return new BizResult(0, "操作频繁，请稍后再试");
        }
        try {
            var config = doorConfigRepository.getConfig(request.getMallID(), request.getConfigId());
            if (config == null) {
                return new BizResult<>(0, "配置不存在");
            }
            var mallCardRes = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            //region 判断是否授权,没授权授权
            if(!agreementAutoRecordRepository.exists(request.getMallID(),LoginUtil.getUserId(),request.getConfigId()))
            {
                AgreementAutoRecord record = new AgreementAutoRecord();
                record.setConfigId(config.getId());
                record.setMallid(request.getMallID());
                record.setChannelId(config.getChannelId());
                record.setChannelName(config.getChannelName());
                record.setMobile(mallCardRes.getMobile());
                record.setCardNo(mallCardRes.getCardNo());
                record.setCreateTime(LocalDateTime.now());
                record.setUpdateTime(LocalDateTime.now());
                record.setUserId(LoginUtil.getUserId());
                record.setAgreementContent(config.getAgreementContent());
                agreementAutoRecordRepository.saveEntity(record);
            }
            //endregion
            if(config.getOpenLimitByDay()!=null&&config.getOpenLimitByDay()>0&&config.getOpenLimitByDay()<= openDoorRecordRepository.getCountByDay(request.getMallID(),LoginUtil.getUserId(),request.getConfigId())){
                return new BizResult<>(0,"当日开门次数已达上限");
            }
            //region 初始化
            OpenDoorRecord record = new OpenDoorRecord();
            record.setConfigId(config.getId());
            record.setMallid(request.getMallID());
            record.setUserId(LoginUtil.getUserId());
            record.setChannelId(config.getChannelId());
            record.setChannelName(config.getChannelName());
            if (config.isNeedBonus()) {
                record.setBonus(config.getBonus());
            }
            record.setMobile(mallCardRes.getMobile());
            record.setCardNo(mallCardRes.getCardNo());
            record.setCreateTime(LocalDateTime.now());
            record.setUpdateTime(LocalDateTime.now());
            record.setDel(true);
            record.setLogs(new ArrayList<>());
            openDoorRecordRepository.save(record);
            if (record.getId() <= 0) {
                return new BizResult<>(0, "系统异常");
            }
            //endregion
            if (config.isNeedBonus() && config.getBonus() >= 0) {
                //region 扣减积分
                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(-record.getBonus());
                bonusPost.setBonusAction(2000);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setMallID(record.getMallid());
                bonusPost.setReason("定制功能-乐园门禁");
                bonusPost.setUserID(record.getUserId());
                bonusPost.setRefID("DZ_OpenEntranceGuard_" + record.getMallid() + "_" + record.getUserId() + "_" + record.getId());
                try {
                    var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                    openDoorRecordRepository.addLog(record.getId(), new ConciseOperateLog(0, "", LocalDateTime.now(), "扣减积分:" + JsonUtil.obj2String(bonusResult)), null);
                    if (bonusResult.getCode() != 1) {
                        return new BizResult<>(bonusResult.getCode(), bonusResult.getMessage());
                    }
                } catch (Exception ex) {
                    openDoorRecordRepository.addLog(record.getId(), new ConciseOperateLog(0, "", LocalDateTime.now(), "扣减积分异常:" + ex.getMessage()), null);
                    return new BizResult<>(0, "扣减积分异常");
                }
                //endregion
            }
            //region 开门
            var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setMallID(record.getMallid());
                    setMethod("OpenDoor_ZS");
                    setArgs(Arrays.asList(record.getChannelId()));
                }
            });
            openDoorRecordRepository.addLog(record.getId(), new ConciseOperateLog(0, "",
                    LocalDateTime.now(), "远程开门:" + JsonUtil.obj2String(thirdRes)), thirdRes.getCode()==1?false:null);
            if (thirdRes.getCode() != 1) {
                if (config.isNeedBonus() && config.getBonus() >= 0) {
                    //回滚积分
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(record.getMallid());
                    modifyVipBonusRevokeRequest.setUserID(record.getUserId());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(record.getBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID("DZ_OpenEntranceGuard_" + record.getMallid() + "_" + record.getUserId() + "_" + record.getId() + "_Revoke");
                    modifyVipBonusRevokeRequest.setRefID("DZ_OpenEntranceGuard_" + record.getMallid() + "_" + record.getUserId() + "_" + record.getId());
                    var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    openDoorRecordRepository.addLog(record.getId(), new ConciseOperateLog(0, "", LocalDateTime.now(), "回滚积分:" + JsonUtil.obj2String(revokeResult)), null);
                }
            }
            //endregion
            return new BizResult<>(thirdRes.getCode(), thirdRes.getMessage());
        }catch (Exception ex) {
            throw ex;
        } finally {
            redisTemplate.remove("ZhaoShangOpenDoor:" + request.getMallID() + "_" + LoginUtil.getUserId());
        }
    }

}
