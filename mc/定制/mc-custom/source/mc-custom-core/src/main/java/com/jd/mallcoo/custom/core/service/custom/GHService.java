package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.AESUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.dto.gh.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.request.gh.*;
import com.jd.mallcoo.custom.contract.request.xtd.BindWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetMyCouponListParam;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.VerSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.gh.GHGreenConventionShopRepository;
import com.jd.mallcoo.custom.core.repository.mongo.gh.OwnerInviteRepository;
import com.jd.mallcoo.custom.core.repository.mongo.huaxi.HuaXiOwnerRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GreenConventionShop;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.OwnerInvite;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import javax.crypto.Cipher;
import java.nio.charset.StandardCharsets;
import java.security.KeyFactory;
import java.security.PrivateKey;
import java.security.PublicKey;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.function.Function;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
@Service
public class GHService extends ServiceBase {

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private SmsClinet smsClinet;

    @Autowired
    private HuaXiOwnerRepository huaXiOwnerRepository;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private  OwnerInviteRepository ownerInviteRepository;

    @Autowired
    private TrdHttpClient trdHttpClient;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private MallClient mallClient;
    /**
     * 开绑卡事件
     *
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        var ownerConfig = getExtConfig(request.getMallId(), "GH_Owner");
        if (StringUtils.isEmpty(ownerConfig)) {
           return new BizResult(0,"未开通此功能");
        }
        var ownerConfigRange = getExtConfig(request.getMallId(), "GH_Owner_Config");
        if (StringUtils.isEmpty(ownerConfigRange)) {
            return new BizResult(0,"配置不完善");
        }
        if (StringUtils.isEmpty(request.getMobile())) {
            return new BizResult(0, "手机号不存在");
        }
        //region 验证是否是业主
        var checkOwnerRes=checkOwner(request.getMallId(),request.getMobile(),request.getUserId(),ownerConfigRange,false);
        //endregion
        if(checkOwnerRes.getT1().equals(1)){
            updateCard(checkOwnerRes.getT3(),ownerConfig);
        }else{
            return new BizResult(0,checkOwnerRes.getT2());
        }
        return new BizResult();
    }

    /**
     * 等级变更事件
     * @return
     */
    public ResultVO MQGradeChange(MQGradeChangeModel request){
        var ownerConfig = getExtConfig(request.MallID, "GH_Owner");
        if (StringUtils.isEmpty(ownerConfig)) {
            return new ResultVO(1,"未开通此功能");
        }
        var ownerConfigArray = ownerConfig.split("\\|");
        //region 判断当前卡等级是不是高于业主卡
        //region 获取商场卡配置 &判断是否升降级
        List<MemberCardConfigModel> mallCardSetting=null;
        try {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.MallID));
            if (mallCardSettingRes.getCode() != 1||mallCardSettingRes.getData()==null) {
               return new ResultVO(2,mallCardSettingRes.getMessage());
            }
            mallCardSetting=mallCardSettingRes.getData();
        }catch (Exception ex){
            return  new ResultVO(2,"获取商场卡配置异常");
        }
        var tagCardLevel = mallCardSetting.stream().filter(x ->Long.valueOf(ownerConfigArray[0]).equals(x.getId())).findFirst().orElse(null);
        if (tagCardLevel==null) {
            return new ResultVO(2,"调整卡等级失败:目标卡等级错误");
        }
        var mallCardLevel = mallCardSetting.stream().filter(x ->request.CardTypeAfterID==x.getId()).findFirst().orElse(null);
        if(mallCardLevel==null){
            return new ResultVO(2,"调整卡等级失败:当前卡等级错误");
        }
        if (tagCardLevel.getCardLevel() <= mallCardLevel.getCardLevel()) {
            return new ResultVO(1,"会员等级等于或高于业主卡等级,无需调整");
        }
        //endregion
        //region 判断当前用户是否有业主标签
        var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setUserId(request.UserID);
            setMallid(request.MallID);
        }});
        if (userTags.getValidateData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(ownerConfigArray[4])))) {
            return new ResultVO(1,"用户无业主标签");
        }else{
            //region 有业主标签，手动调整 变更卡等级
            try {
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(request.MallID);
                updateMallCardRequest.setuId(request.UserID);
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", ownerConfigArray[0]);
                map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {
                    return new ResultVO(2,MessageFormat.format("调整卡等级失败:{0}",updateCardRes.getMessage()));
                }else {
                    return new ResultVO(1,"调整卡等级成功");
                }
            }catch (Exception ex){
                return new ResultVO(2,MessageFormat.format("调整卡等级异常:{0}",ex.getMessage()));
            }
            //endregion
        }
        //endregion
        //endregion
    }

    /**
     * 发送短信验证码
     * @return
     */
    public ResultVO sendSmSCode(SendSmSCodeRequest request){
        var redisKey = String.format("GHOwnerChangeMobile:%d_%d",request.getMallID(), LoginUtil.getUserId());
        if(!redisTemplate.getLock(redisKey,LoginUtil.getUserId(), 60000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        SendSMSCodeRequest smsCodeRequest=new SendSMSCodeRequest();
        smsCodeRequest.setMallId(request.getMallID());
        smsCodeRequest.setMobile(request.getMobile());
        smsCodeRequest.setBusinessType("GH-Owner-ChangeMobile");
        return smsClinet.sendSMSCode(smsCodeRequest);
    }

    /**
     * 业主认证
     * @return
     */
    public  BizResult<OwnerAuthDto> ownerAuth(OwnerAuthRequest request) {
        var ownerConfig = getExtConfig(request.getMallID(), "GH_Owner");
        if (StringUtils.isEmpty(ownerConfig)) {
            throw  new BizException(0,"未开通此功能");
        }
        var ownerConfigRange = getExtConfig(request.getMallID(), "GH_Owner_Config");
        if (StringUtils.isEmpty(ownerConfigRange)) {
            return new BizResult(0,"配置不完善");
        }
        var ownerConfigArray = ownerConfig.split("\\|");
        //region 初始化返回值
        OwnerAuthDto result=new OwnerAuthDto();
        result.setHasOwner(false);
        //endregion
        //region 获取当前用户
        var user = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        result.setMobile(user.getMobile());
        //endregion
        if (isCheckOwner(request.getMallID(),LoginUtil.getUserId(),ownerConfig)) {//判断是否是业主
            result.setHasOwner(true);
            result.setMobile(user.getMobile());
            return new BizResult<>(0,"已认证",result);
        }
        //region 判断前端是否传来了手机号
        if(!StringUtils.isEmpty(request.getMobile())&&!request.getMobile().equals(result.getMobile())){
            //region 判断验证码
            if(StringUtils.isEmpty(request.getCode())){
                 return new BizResult<>(0,"请输入验证码");
            }
            VerSMSCodeRequest verSMSCodeRequest=new VerSMSCodeRequest();
            verSMSCodeRequest.setMallId(request.getMallID());
            verSMSCodeRequest.setMobile(request.getMobile());
            verSMSCodeRequest.setBusinessType("GH-Owner-ChangeMobile");
            verSMSCodeRequest.setCode(request.getCode());
            var verSMSCodeRes =smsClinet.verSMSCode(verSMSCodeRequest);
            if(verSMSCodeRes.code!=1||verSMSCodeRes.data==null){
                return new BizResult<>(0,"网络异常，请稍后重试");
            }
            if(verSMSCodeRes.data.getBizCode()!=1){
                return new BizResult<>(0,StringUtils.isEmpty(verSMSCodeRes.data.getMsg())?"网络异常，请稍后重试":verSMSCodeRes.data.getMsg());
            }
            //endregion
            result.setMobile(request.getMobile());
        }
        if(!StringUtils.isEmpty(request.getEncryptMobile())) {
            try {
                var decryptMobile = AESUtil.decrypt(request.getEncryptMobile(), ownerConfigArray[2], ownerConfigArray[3]);
                if (!result.getMobile().equals(decryptMobile)) {
                    result.setMobile(decryptMobile);
                    return new BizResult<>(result);
                }
            } catch (Exception ex) {
                throw new BizException(0, "手机号格式错误");
            }
        }
        //endregion
        //region 验证是否是业主
        var checkOwnerRes=checkOwner(request.getMallID(),result.getMobile(),LoginUtil.getUserId(),ownerConfigRange,false);
        //endregion
        result.setHasOwner(checkOwnerRes.getT1().equals(1));
        if(result.getHasOwner()){
            asyncService.asyncDo(()->{
                updateCard(checkOwnerRes.getT3(),ownerConfig);
            });
        }
        if(checkOwnerRes.getT1().equals(3)||checkOwnerRes.getT1().equals(4)){
            return new BizResult(0,checkOwnerRes.getT2());
        }
        return new BizResult<>(result);
    }

    /**
     * 验证是否是业主
     * @return
     * 返回值
     * item1
     *  1：是业主，并手机号没被认证
     *  2：不是业主
     *  3：是业主，但是被认证过
     *  4：操作异常
     */
    public Tuple3<Integer,String,HuaXiOwner> checkOwner(long mallId, String mobile,long userId,String ownerConfigRange,boolean isOnlyCheck){
        boolean isOwner=false;
        HuaXiOwner huaXiOwner=huaXiOwnerRepository.getOwnerByMobile(mallId,mobile);
        if(huaXiOwner!=null&&huaXiOwner.getUserId()!=null&&!huaXiOwner.getUserId().equals(userId)){
            return Tuples.of(3,"该手机号已被认证",new HuaXiOwner());
        }
        if(huaXiOwner!=null&&huaXiOwner.getUserId()!=null&&huaXiOwner.getUserId().equals(userId)){
            return Tuples.of(1,"",huaXiOwner);
        }
        try {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(mallId);
                setMethod("CDGH_VerifyOwner");
                setArgs(Arrays.asList(mobile,ownerConfigRange));
            }});
             isOwner=(resp.getCode()==1&&resp.getData().equals("True"));
        }catch (Exception ex)
        {
            isOwner=false;
        }
        if(!isOwner&&huaXiOwner==null)
        {
            return Tuples.of(2,"不是业主",new HuaXiOwner());
        }
        if(huaXiOwner==null){//新增
            huaXiOwner=new HuaXiOwner();
            huaXiOwner.setMallid(mallId);
            huaXiOwner.setMobile(mobile);
            huaXiOwner.setUserId(userId);
            huaXiOwner.setUpdateTime(LocalDateTime.now());
            huaXiOwner.setCreateTime(LocalDateTime.now());
            huaXiOwner.setIsDel(false);
            huaXiOwner.setSource(1);
            huaXiOwner.setLogs(Arrays.asList(new OperateLog(0,"", LocalDateTime.now(),"前端认证")));
            huaXiOwnerRepository.saveEntity(huaXiOwner);
            if(huaXiOwner.getId()<=0){
                return Tuples.of(4,"操作异常",new HuaXiOwner());
            }
        }else{
            //绑定UserID
            huaXiOwner=huaXiOwnerRepository.bindUserId(huaXiOwner.getId(),
                    userId,new OperateLog(0,"", LocalDateTime.now(),"前端认证"));
            if(huaXiOwner==null){
                return Tuples.of(4,"操作异常",new HuaXiOwner());
            }
        }
        return Tuples.of(1,"",huaXiOwner);
    }


    /**
     * 判断是否认证业主
     * @param request
     * @return
     */
    public BizResult  isCheckOwner(BaseMallIDRequest request){
         return  new BizResult(isCheckOwner(request.getMallID(),LoginUtil.getUserId(),""));
    }

    /**
     * 判断是否认证业主
     * @param mallId
     * @param userId
     * @return
     */
    public  boolean isCheckOwner(long mallId,long userId,String ownerConfig){
        if(StringUtils.isEmpty(ownerConfig)){
            ownerConfig = getExtConfig(mallId, "GH_Owner");
        }
        if (StringUtils.isEmpty(ownerConfig)) {
            throw  new BizException(0,"未开通此功能");
        }
        var ownerConfigArray = ownerConfig.split("\\|");
        var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setUserId(userId);
            setMallid(mallId);
        }});
        if (userTags.getValidateData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(ownerConfigArray[4])))) {
            return  false;
        }else{
            return  true;
        }
    }

    /**
     *变更会员且打标签
     *
     * @return
     */
    public void updateCard(HuaXiOwner owner,String ownerConfig) {
        var ownerConfigArray = ownerConfig.split("\\|");
        //region 获取会员
        GetMallCardResponse mallCard=null;
        try {
            var cardRes = clientuser.getMallCard(new GetMallCardRequest(owner.getMallid(),
                    owner.getUserId(), "", ""));
            if (cardRes.getCode() == 1&&cardRes.getData()!=null) {
                owner=huaXiOwnerRepository.updateCardBefore(owner.getId(), cardRes.getData().getUID(),cardRes.getData().getMobile(), cardRes.getData().getCardNo(),
                        cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息成功"));
                mallCard=cardRes.getData();
            }else{
                huaXiOwnerRepository.addLog(owner.getId(),MessageFormat.format("获取会员卡等级失败:{0}",
                        JsonUtil.obj2String(cardRes)));
                throw new BizException(0,"获取会员卡等级失败");
            }
        }catch (Exception ex){
            huaXiOwnerRepository.addLog(owner.getId(),MessageFormat.format("获取会员卡等级异常:{0}",ex.getMessage()));
            throw new BizException(0,"获取会员卡等级异常");
        }
        //endregion
        //region 调整卡等级
        try {
            //region 获取商场卡配置 &判断是否升降级
            List<MemberCardConfigModel> mallCardSetting=null;
            try {
                var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(owner.getMallid()));
                if (mallCardSettingRes.getCode() != 1||mallCardSettingRes.getData()==null) {
                    huaXiOwnerRepository.addLog(owner.getId(),MessageFormat.format("获取商场卡配置失败:{0}",JsonUtil.obj2String(mallCardSettingRes)));
                    throw new BizException(0,"获取商场卡配置失败");
                }
                mallCardSetting=mallCardSettingRes.getData();
                huaXiOwnerRepository.addLog(owner.getId(),"获取商场卡配置成功");
            }catch (Exception ex){
                huaXiOwnerRepository.addLog(owner.getId(),  MessageFormat.format("获取商场卡配置异常:{0}",ex.getMessage()));
                throw new BizException(0,"获取商场卡配置异常");
            }
            var tagCardLevel = mallCardSetting.stream().filter(x ->Long.valueOf(ownerConfigArray[0]).equals(x.getId())).findAny();
            if (tagCardLevel.isEmpty()) {
                huaXiOwnerRepository.addLog(owner.getId(),  MessageFormat.format("调整卡等级失败:{0}","目标卡等级错误"));
                throw new BizException(0,"调整卡等级失败:目标卡等级错误");
            }
            if (tagCardLevel.get().getCardLevel() <= mallCard.getCardLevel()) {
                huaXiOwnerRepository.addLog(owner.getId(),  MessageFormat.format("调整卡等级失败:{0}","会员等级等于或高于业主卡等级"));
                throw new BizException(0,"调整卡等级失败:会员等级等于或高于业主卡等级");
            }
            //endregion
            //region 变更卡等级
            try {
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(owner.getMallid());
                updateMallCardRequest.setuId(owner.getUserId());
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", ownerConfigArray[0]);
                map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {
                    huaXiOwnerRepository.addLog(owner.getId(),  MessageFormat.format("调整卡等级失败:{0}",updateCardRes.getMessage()));
                    throw new BizException(0,MessageFormat.format("调整卡等级失败:{0}",updateCardRes.getMessage()));
                }else {
                    huaXiOwnerRepository.addLog(owner.getId(),  "调整卡等级成功");
                }
            }catch (Exception ex){
                huaXiOwnerRepository.addLog(owner.getId(),  MessageFormat.format("调整卡等级异常:{0}",ex.getMessage()));
                throw new BizException(0,"调整卡等级异常");
            }
            //endregion
        }catch (Exception ex){

        }
       //endregion

        //region 打标签
        try {
            HuaXiOwner finalOwner = owner;
            var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
                setUserId(finalOwner.getUserId());
                setMallid(finalOwner.getMallid());
            }});
            if (userTags.getValidateData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(ownerConfigArray[4])))) {
                var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
                    setMallID(finalOwner.getMallid());
                    setMobile(finalOwner.getCardMobile());
                    setMemberTagIDList(new ArrayList<>() {{
                        add(Long.valueOf(ownerConfigArray[4]));
                    }});
                    setRemark("业主认证");
                }});
                if(addTag.getCode()==1){
                    huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("打标签成功:{0}",ownerConfigArray[0]));
                }else{
                    huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("打标签失败:{0}，{1}",ownerConfigArray[0],addTag.getMessage()));
                    throw new BizException(0,"打标签失败:"+addTag.getMessage());
                }
            }else{
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("无需打标签:{0}",ownerConfigArray[0]));
            }
        }catch (Exception ex){
            huaXiOwnerRepository.addLog(owner.getId(), "打标签异常:"+ex.getMessage());
            throw new BizException(0,"打标签异常:"+ex.getMessage());
        }
        //endregion
    }

    /**
     * 判断fun是否为空，为空则不执行
     * @param fun
     * @param message
     */
    public void executeFun(Function<String, Boolean> fun,String message){
        if(fun!=null){
            fun.apply(message);
        }
    }

    /**
     * 接受邀请
     * @return
     */
    public BizResult acceptInvite(AcceptInviteRequest request) {
        var ownerInviteConfig = getExtConfig(request.getMallID(), "GH_Owner_Invite");
        if (StringUtils.isEmpty(ownerInviteConfig)) {
            throw new BizException(0, "未开通此功能");
        }
        var ownerInviteConfigArray = ownerInviteConfig.split("\\|");
        //region 判断是否被邀请过
        if (ownerInviteRepository.existsBeInvite(request.getMallID(), LoginUtil.getUserId())) {
            throw new BizException(0, "您已接受过业主邀请，每人只可接受一次哦~");
        }
        //endregion
        //region判断是否超上限
        if (ownerInviteRepository.inviteCount(request.getMallID(), request.getInviteUserId()) >= 2) {
            throw new BizException(0, "抱歉，该邀约链接已失效");
        }
        //endregion
        //region  初始化数据
        OwnerInvite ownerInvite = new OwnerInvite();
        ownerInvite.setMallid(request.getMallID());
        ownerInvite.setInviteUserId(request.getInviteUserId());
        ownerInvite.setBeInviteUserId(LoginUtil.getUserId());
        ownerInvite.setCreateTime(LocalDateTime.now());
        ownerInvite.setStatus(0);
        ownerInvite.setDel(false);
        //endregion
        //region 验证邀请人是不是业主
        var inviteUser = getCurrUser(new BaseUserIdRequest(ownerInvite.getInviteUserId(), request.getMallID()));
        ownerInvite.setInviteMobile(inviteUser.getMobile());
        if (!isCheckOwner(request.getMallID(),ownerInvite.getInviteUserId(),"")) {//判断是否是业主
            throw new BizException(0, "抱歉，该邀约链接已失效");
        }
        //endregion
        //region  获取被邀请人会员信息
        var beInviteUserCard = getMallcard(new BaseUserIdRequest(ownerInvite.getBeInviteUserId(), request.getMallID()));
        ownerInvite.setBeInviteMobile(beInviteUserCard.getMobile());

        var beInviteUser = getCurrUser(new BaseUserIdRequest(ownerInvite.getBeInviteUserId(), request.getMallID()));
        ownerInvite.setBeInviteNickName(beInviteUser.getNickName());
        ownerInvite.setBeInviteAvatar(beInviteUser.getAvatar());
        //endregion
        ownerInviteRepository.saveEntity(ownerInvite);
        if(ownerInvite.getId()<=0){
            throw new BizException(0, "操作异常，请重新操作");
        }
        //region 获取商场卡配置 &判断是否升降级
        List<MemberCardConfigModel> mallCardSetting = null;
        try {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(ownerInvite.getMallid()));
            if (mallCardSettingRes.getCode() != 1 || mallCardSettingRes.getData() == null) {
                ownerInviteRepository.addLog(ownerInvite.getId(), MessageFormat.format("获取商场卡配置失败:{0}", JsonUtil.obj2String(mallCardSettingRes)));
                throw new BizException(0, "配置异常,请联系客服台");
            }
            mallCardSetting = mallCardSettingRes.getData();
        } catch (Exception ex) {
            ownerInviteRepository.addLog(ownerInvite.getId(), MessageFormat.format("获取商场卡配置异常:{0}", ex.getMessage()));
            throw new BizException(0, "配置异常,请联系客服台");
        }
        var cardLevel = mallCardSetting.stream().filter(x -> Long.valueOf(ownerInviteConfigArray[0]).equals(x.getId())).findAny();
        if (cardLevel.isEmpty()) {
            ownerInviteRepository.addLog(ownerInvite.getId(), "目标卡等级错误");
            throw new BizException(0, "配置异常,请联系客服台");
        }
        if (cardLevel.get().getCardLevel() <= beInviteUserCard.getCardLevel()) {
            ownerInviteRepository.addLog(ownerInvite.getId(), "会员等级等于获取高于" + ownerInviteConfigArray[1]);
            throw new BizException(0, MessageFormat.format("您已经是{0}啦，可直接享受对应等级权益~",beInviteUserCard.getCardTitle()));
        }
        //endregion
        //region 变更卡等级
        try {
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(ownerInvite.getMallid());
            updateMallCardRequest.setuId(ownerInvite.getBeInviteUserId());
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", ownerInviteConfigArray[0]);
            map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                ownerInviteRepository.addLog(ownerInvite.getId(), MessageFormat.format("调整卡等级失败:{0}", updateCardRes.getMessage()));
                throw new BizException(0, "邀请失败,请联系客服台");
            } else {
                ownerInviteRepository.addLog(ownerInvite.getId(), "调整卡等级成功");
            }
        } catch (Exception ex) {
            ownerInviteRepository.addLog(ownerInvite.getId(), MessageFormat.format("调整卡等级异常:{0}", ex.getMessage()));
            throw new BizException(0, "邀请异常,请联系客服台");
        }
        //endregion
        ownerInviteRepository.updateStatus(ownerInvite.getId(),1);
        return new BizResult();
    }

    /**
     * 获取邀请记录
     * @return
     */
    public BizResult<Pager<OwnerInviteDto>> getInviteRecord(BaseMallIDRequest request) {
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("InviteUserId").is(LoginUtil.getUserId()).and("Status").is(1);
        var result= ownerInviteRepository.getPage(1, 10, where, OwnerInviteDto.class);
        return new BizResult<>(result);
    }

    /**
     * 上报蓝牙数据
     * @param request
     * @return
     */
    public BizResult   locationBeaconHold(LocationBeaconHoldRequest request){
        var result = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("LocationBeaconHold");
            setMallID(request.getMallID());
            setArgs(Arrays.asList( JsonUtil.obj2String(new HashMap<>(){{put("key",request.getKey());put("data",request.getData());}})));
        }});
        if(result.getCode()==1){
            return new BizResult();
        }else{
            return new BizResult(0,result.getMessage());
        }
    }


    /**
     * 获取商户POI
     * @param request
     * @return
     */
    public BizResult   getShopPOID(ShopPOIDRequest request) {

        //region 获取商户信息
        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.ShopID = request.getShopId();
        getShopInfoRequest.MallID = request.getMallID();
        var shopInfoRes = mallClient.GetShopInfo(getShopInfoRequest);
        if (shopInfoRes.getCode() != 1) {
            return new BizResult(shopInfoRes.getCode(), shopInfoRes.getMessage());
        }
        //endregion
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("GetShopPOI");
            setMallID(request.getMallID());
            setArgs(Arrays.asList(shopInfoRes.getData().MainID, String.valueOf(shopInfoRes.getData().ShopID)));
        }});
        resp.success();
        try {
            ObjectMapper objectMapper = new ObjectMapper();
            JsonNode rootNode = objectMapper.readTree(resp.getData());
            return new BizResult(rootNode);
        } catch (Exception ex) {
            return new BizResult(0, "处理数据异常");
        }
    }
    //region 绿喵
    @Autowired
    private GHGreenConventionShopRepository greenConventionShopRepository;

    @Autowired
    private LiteAppClient liteAppClient;

    /**
     * 车场缴费事件
     * @param request
     * @return
     */
    public BizResult MQPayParkFee(MQPayParkFeeRequest request){
        if(request.UID==null||request.UID<=0){
            return new BizResult(1,"用户id不存在");
        }
        if(!StringUtils.isEmpty(request.Barcode)){
            return new BizResult(1,"无牌车");
        }
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.MallID,request.UID, "",""));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        if(StringUtils.isEmpty(request.PlateNo)){
            return new BizResult(1,"车牌号为空");
        }
        if(request.PlateNo.length()==8){
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("ExternalEvParkSync");
                setMallID(request.MallID);
                setRequestObjs(Arrays.asList(JsonUtil.obj2String(new HashMap<>(){
                    {
                        put("leaveTime",request.gettime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                        put("memberId",cardRes.getData().getCardNo());
                        put("idempotentKey",request.OrderTradeNo);
                    }})));
            }});
            if(result.code==1){
                var  mb_res = result.getFormatData(AnyInvokeBaseModel.class);
                if(mb_res!=null && mb_res.getSuccess()) {
                    return new BizResult();
                }else{
                    return new BizResult(0,mb_res.getExceptionMessage());
                }

            }else{
                return new BizResult(0,result.Message);
            }
        }else{
            return new BizResult(0,"不是新能源车牌");
        }
    }

    /**
     * 消费积分事件
     * @param request
     * @return
     */
    public BizResult MQConsumeBonus(MQConsumeBonus request) {
        if(request.ShopID==null||request.ShopID<=0){
            return new BizResult(0,"shopId不存在");
        }
        var greenConventionShop=greenConventionShopRepository.getShop(request.MallID,request.ShopID);
        if(greenConventionShop==null){
            return new BizResult(0,"不是绿色公约商户");
        }
        if(greenConventionShop.getStatus()!=1){
            return new BizResult(0,"绿色公约商户已冻结");
        }
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("GreenOrderSync");
            setMallID(request.MallID);
            setRequestObjs(Arrays.asList(JsonUtil.obj2String(new HashMap<>(){
                {
                    put("memberId",request.CardNo);
                    put("orderList",Arrays.asList(new HashMap<>(){
                        {
                            put("serialNo",request.MallID+"_"+request.TradeID);
                            put("transactionNo",request.TimeTradeTime().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
                            put("storeCode",greenConventionShop.getShopCode());
                            put("amount",(long)(request.Amount*100));
                            put("transactionTime",request.TimeTradeTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                            put("storeName",greenConventionShop.getShopName());
                        }}));
                }})));
        }});
        if(result.code==1){
            var  mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                return new BizResult();
            }else{
                return new BizResult(0,mb_res.getExceptionMessage());
            }

        }else{
            return new BizResult(0,result.Message);
        }
        //endregion
    }
    /**
     * 批量新增公约商户
     * @param request
     * @return
     */
    public  BizResult<BatchAddShopResult> batchAddShop(BatchAddShopRequest request) {
        //code 0:全部失败,1:部分失败,2：成功
        if (CollectionUtils.isEmpty(request.getShopList())) {
            return new BizResult(0, "数据为空");
        }
        List<GreenConventionShop> greenConventionShops=new ArrayList<>();
        List<ShopInfoDto> failList=new ArrayList<>();
        List<ShopInfoDto> successList=new ArrayList<>();
        for (var shopInfo : request.getShopList()) {
            if(greenConventionShops.stream().anyMatch(x->x.getShopCode().equals(shopInfo.getShopCode()))){
                shopInfo.setRemarks("同批次重复");
                failList.add(shopInfo);
            }else if(greenConventionShopRepository.existsShopCode(request.getMallID(),shopInfo.getShopCode())){
                shopInfo.setRemarks("已存在");
                failList.add(shopInfo);
            }else{
                successList.add(shopInfo);
                GreenConventionShop item=new GreenConventionShop();
                item.setShopId(shopInfo.getShopId());
                item.setShopCode(shopInfo.getShopCode());
                item.setShopName(shopInfo.getShopName());
                item.setStatus(shopInfo.getStatus());
                item.setDel(false);
                item.setMallid(request.getMallID());
                item.setCreateTime(LocalDateTime.now());
                item.setUpdateTime(LocalDateTime.now());
                greenConventionShops.add(item);
            }
        }
        BatchAddShopResult result=new BatchAddShopResult();
        result.setSuccessList(successList);
        result.setFailList(failList);
        if(CollectionUtils.isEmpty(greenConventionShops)){
            return new BizResult(0 ,"全部失败",result);
        }
        greenConventionShopRepository.batchAdd(greenConventionShops);
        if(CollectionUtils.isEmpty(failList)){
            return new BizResult(2 ,"成功",result);
        }
        return new BizResult(1 ,"部分失败",result);
    }

    /**
     * 更新公约商户状态
     * @return
     */
    public  BizResult updateShopStatus(UpdateShopStatusRequest request){
        var result=greenConventionShopRepository.updateStatus(request.getMallID(), request.getShopCode(), request.getStatus());
        if(result==null){
             return new BizResult(0,"操作失败");
        }
        return new BizResult();
    }

    /**
     * 获取累计能量值
     * @return
     */
    public  BizResult getTotalPoint(BaseMallIDRequest request){
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),LoginUtil.getUserId(), "",""));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("TotalPoint");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(cardRes.getData().getCardNo()));
        }});
        if(result.code==1){
            var  mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                JSONObject jsonObject = JSON.parseObject(mb_res.getResponse());
                String resultStr = jsonObject.getString("result");
                JSONObject resultObject = JSON.parseObject(resultStr);
                return new BizResult(resultObject.getString("point"));
            }else{
                return new BizResult(0,mb_res.getExceptionMessage());
            }

        }else{
            return new BizResult(0,result.Message);
        }
    }
    /**
     * 经纬度和步数同步
     * @return
     */
    public BizResult stepSync(BindWeChatDataRequest request){
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),LoginUtil.getUserId(), "",""));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        //region 获取微信步数
        var decryptRes = liteAppClient.DecryptWeChatData(new DecryptWeChatDataRequest() {{
            setMallId(request.getMallID());
            setAppId(request.getAppId());
            setCode(request.getCode());
            setEncryptedData(request.getEncryptedData());
            setIv(request.getIv());

        }});
        if (decryptRes.getCode() != 1) {
            return new BizResult(decryptRes.getCode(), decryptRes.getMessage());
        }
        var data = decryptRes.getData().convert(StepInfoListResponse.class);
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("StepSync");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList( JsonUtil.obj2String(new HashMap<>(){
                {
                    put("step",data.getStepInfoList().get(data.getStepInfoList().size()-1).getStep());
                    put("stepDate",data.getStepInfoList().get(data.getStepInfoList().size()-1).DateLocal().format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
                    put("location",new HashMap<>(){{
                        put("latitude",request.getLatitude());
                        put("longitude",request.getLongitude());
                    }});
                    put("memberId",cardRes.getData().getCardNo());
                }
            })));
        }});
        if(result.code==1){
            var  mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                return new BizResult();
            }else{
                return new BizResult(0,mb_res.getExceptionMessage());
            }

        }else{
            return new BizResult(0,result.Message);
        }
    }
    //endregion
    //region 会员卡号加密

    @Autowired
    private ClientCoupon clientCoupon;
    /**
     * 会员卡号加密
     * @param request
     * @return
     */
    public  BizResult  getEncryptCardNo(BaseMallIDRequest request) {
        var mallCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("GH_EncryptCardNo");
                setArgs(Arrays.asList(mallCard.getCardNo()));
            }
        });
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage(), thirdRes.getData());
    }
    /**
     * 会员卡号加密+
     * @param request
     * @return
     */
    public BizResult getEncryptCardNoAndCouponId(EncryptCardNoAndCouponIdRequest request) throws Exception {

        EncryptCardNoAndCouponIdDto result=new EncryptCardNoAndCouponIdDto();
        var mallCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("GH_EncryptCardNo");
                setArgs(Arrays.asList(mallCard.getCardNo()));
            }
        });
        if(thirdRes.getCode()!=1)
        {
            return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
        }
        result.setToken(thirdRes.getData());
        //region 获取当前用户的券
        var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = LoginUtil.getUserId();
            CVRIDList =Arrays.asList(request.getCouponId());
            MinID = 0L;
            PageSize = 200;
            UseState=3;
        }});
        if(couponListData.getCode()!=1){
            return new BizResult(couponListData.getCode(),couponListData.getMessage());
        }
        if(CollectionUtils.isEmpty(couponListData.getData())){
            return new BizResult(0,"未查询到券");
        }
        var coupon=couponListData.getData().get(couponListData.getData().size() - 1);
        result.setCouponCode(encrypt(coupon.VCode));
        var code=decrypt(result.getCouponCode());
        //endregion
        return new BizResult(result);
    }
    /**
     * 会员卡号加密+
     * @param request
     * @return
     */
    public BizResult<EncryptCardNoAndCouponIdDto> GetEncryptCardNoV2(EncryptCardNoV2Request request) throws Exception {

        EncryptCardNoAndCouponIdDto result=new EncryptCardNoAndCouponIdDto();
        //region  获取加密会员卡号
        var mallCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        result.setTokenV2(encrypt(mallCard.getCardNo()));
        var code=decrypt(result.getTokenV2());
        try {
            if(request.isHasToken()){
                var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {
                    {
                        setMallID(request.getMallID());
                        setMethod("GH_EncryptCardNo");
                        setArgs(Arrays.asList(mallCard.getCardNo()));
                    }
                });
                if(thirdRes.getCode()!=1)
                {
                    return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
                }
                result.setToken(thirdRes.getData());
            }
        }catch (Exception ex){

        }
        //endregion
        //region 获取当前用户的券
        if(request.getCouponId()!=null&&request.getCouponId()>0){
            var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                MallID = request.getMallID();
                UserID = LoginUtil.getUserId();
                CVRIDList =Arrays.asList(request.getCouponId());
                MinID = 0L;
                PageSize = 200;
                UseState=3;
            }});
            if(couponListData.getCode()!=1){
                return new BizResult(couponListData.getCode(),couponListData.getMessage());
            }
            if(CollectionUtils.isEmpty(couponListData.getData())){
                return new BizResult(0,"未查询到券");
            }
            var coupon=couponListData.getData().get(couponListData.getData().size() - 1);
            result.setCouponCode(encrypt(coupon.VCode));
        }
        //endregion
        return new BizResult(result);
    }

    //MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCkNkAm1HH0LivkaDrlnYi/sPzrI0Y/cwL4USen+nYwI1MtpfVwYaHXadWs34MSDriJ3NBogafZztlK4vaHr2BeY1/rsWthTR03cg/IIbgYt1MJkTcx0PBrPc5ER2BHL8Adctlj7F26GMb9tKUadha56RMtLQuF8kqXuOrfI9RxNQIDAQAB
    //MIICdgIBADANBgkqhkiG9w0BAQEFAASCAmAwggJcAgEAAoGBAKQ2QCbUcfQuK+RoOuWdiL+w/OsjRj9zAvhRJ6f6djAjUy2l9XBhoddp1azfgxIOuInc0GiBp9nO2Uri9oevYF5jX+uxa2FNHTdyD8ghuBi3UwmRNzHQ8Gs9zkRHYEcvwB1y2WPsXboYxv20pRp2FrnpEy0tC4XySpe46t8j1HE1AgMBAAECgYBxkWeKs1DgTHJktEVPekUSNgilYq75wMQkEpR3kzvcDQJAxs9ZWtyAS5zQw4A1o+KyzfmA3XLFq04Sgad4razaWKWrHNlbyyzIy2KFB1r4thC8WqyPvtuflOCZA+vuozxRFI/GcTRYDuPrVBbOAOzZdcMZi1yjzhrryEW516DyvQJBAP11Jxc79hJPI8lN/Ck4wIsHetiCRCNCwcfGZTs5Hu+7RN63q9Tyt2ni1CPYeet+6tNImHQ5wB/h9nnp85z6ow8CQQCl2+0XL65CIJcLVk40iWXNOsCGLHfRNV3GExbJHbGJlHshrfM10Tj9ASt1KwdlDnwMis/sNd4MTC/KrCn+Ild7AkBjeC63N5kC5nws7KYhp1wpM+5KOhVzoSdbt8jSzUAO5XfJ0FtnXzoMHDEVQEfY3B5cfQkX0/JKkOuiPOaWnOaRAkB2bMOqzIa1/KMcmzEX3grsMMkKhHHA1UPxi+u3Chabz4Ljl1qS0KLKM62d6W1MQL1eDzdKx2OWkEeHhMovBMJFAkEAmXYu/lVhwC+dRNwoxNPFmTXb5whnrOoZwKrrzap2FrCUntQPjzVwqG8RZ7HA/fk9p5YFkkf9KbJj+o7w4w7pOQ==
    /**
     * 使用公钥加密数据
     *
     * @param data      要加密的数据
     * @return Base64编码的加密数据
     * @throws Exception 如果加密失败
     */
    public String encrypt(String data) throws Exception {
        KeyFactory keyFac = KeyFactory.getInstance("RSA");
        PublicKey pubKey = keyFac.generatePublic(new X509EncodedKeySpec(Base64.getDecoder().decode("MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCkNkAm1HH0LivkaDrlnYi/sPzrI0Y/cwL4USen+nYwI1MtpfVwYaHXadWs34MSDriJ3NBogafZztlK4vaHr2BeY1/rsWthTR03cg/IIbgYt1MJkTcx0PBrPc5ER2BHL8Adctlj7F26GMb9tKUadha56RMtLQuF8kqXuOrfI9RxNQIDAQAB")));
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(1, pubKey);
        byte[] result = cipher.doFinal(data.getBytes(StandardCharsets.UTF_8));
        return Base64.getEncoder().encodeToString(result);
    }

    /**
     * 使用私钥解密数据
     *
     * @param encryptedData Base64编码的加密数据
     * @return 解密后的字符串
     * @throws Exception 如果解密失败
     */
    public String decrypt(String encryptedData) throws Exception {
        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(Base64.getDecoder().decode("MIICdgIBADANBgkqhkiG9w0BAQEFAASCAmAwggJcAgEAAoGBAKQ2QCbUcfQuK+RoOuWdiL+w/OsjRj9zAvhRJ6f6djAjUy2l9XBhoddp1azfgxIOuInc0GiBp9nO2Uri9oevYF5jX+uxa2FNHTdyD8ghuBi3UwmRNzHQ8Gs9zkRHYEcvwB1y2WPsXboYxv20pRp2FrnpEy0tC4XySpe46t8j1HE1AgMBAAECgYBxkWeKs1DgTHJktEVPekUSNgilYq75wMQkEpR3kzvcDQJAxs9ZWtyAS5zQw4A1o+KyzfmA3XLFq04Sgad4razaWKWrHNlbyyzIy2KFB1r4thC8WqyPvtuflOCZA+vuozxRFI/GcTRYDuPrVBbOAOzZdcMZi1yjzhrryEW516DyvQJBAP11Jxc79hJPI8lN/Ck4wIsHetiCRCNCwcfGZTs5Hu+7RN63q9Tyt2ni1CPYeet+6tNImHQ5wB/h9nnp85z6ow8CQQCl2+0XL65CIJcLVk40iWXNOsCGLHfRNV3GExbJHbGJlHshrfM10Tj9ASt1KwdlDnwMis/sNd4MTC/KrCn+Ild7AkBjeC63N5kC5nws7KYhp1wpM+5KOhVzoSdbt8jSzUAO5XfJ0FtnXzoMHDEVQEfY3B5cfQkX0/JKkOuiPOaWnOaRAkB2bMOqzIa1/KMcmzEX3grsMMkKhHHA1UPxi+u3Chabz4Ljl1qS0KLKM62d6W1MQL1eDzdKx2OWkEeHhMovBMJFAkEAmXYu/lVhwC+dRNwoxNPFmTXb5whnrOoZwKrrzap2FrCUntQPjzVwqG8RZ7HA/fk9p5YFkkf9KbJj+o7w4w7pOQ=="));
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");
        PrivateKey priKey = keyFactory.generatePrivate(keySpec);
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(2, priKey);
        byte[] result = cipher.doFinal(Base64.getDecoder().decode(encryptedData));
        return new String(result, StandardCharsets.UTF_8);
    }

    /**
     * 从Base64编码的字符串中加载私钥
     *
     * @param privateKeyBase64 Base64编码的私钥字符串
     * @return 私钥对象
     * @throws Exception 如果加载失败
     */
    public PrivateKey loadPrivateKey(String privateKeyBase64) throws Exception {
        // 移除PEM格式的头尾
        String privateKeyPEM = privateKeyBase64
                .replace("-----BEGIN PRIVATE KEY-----", "")
                .replace("-----END PRIVATE KEY-----", "")
                .replace("-----BEGIN RSA PRIVATE KEY-----", "")
                .replace("-----END RSA PRIVATE KEY-----", "")
                .replaceAll("\\s", "");

        // 解码Base64
        byte[] privateKeyBytes = Base64.getDecoder().decode(privateKeyPEM);

        // 创建PKCS8密钥规范
        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(privateKeyBytes);

        // 获取RSA密钥工厂
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");

        // 生成私钥
        return keyFactory.generatePrivate(keySpec);
    }
    /**
     * 从Base64编码的字符串中加载公钥
     *
     * @param publicKeyBase64 Base64编码的公钥字符串
     * @return 公钥对象
     * @throws Exception 如果加载失败
     */
    public PublicKey loadPublicKey(String publicKeyBase64) throws Exception {
        // 移除PEM格式的头尾
        String publicKeyPEM = publicKeyBase64
                .replace("-----BEGIN PUBLIC KEY-----", "")
                .replace("-----END PUBLIC KEY-----", "")
                .replaceAll("\\s", "");

        // 解码Base64
        byte[] publicKeyBytes = Base64.getDecoder().decode(publicKeyPEM);

        // 创建X509密钥规范
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(publicKeyBytes);

        // 获取RSA密钥工厂
        KeyFactory keyFactory = KeyFactory.getInstance("RSA");

        // 生成公钥
        return keyFactory.generatePublic(keySpec);
    }
    //endregion
}
