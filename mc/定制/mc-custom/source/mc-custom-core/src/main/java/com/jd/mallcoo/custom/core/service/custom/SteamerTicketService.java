package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.steamerticket.GetVisitorListRequest;
import com.jd.mallcoo.custom.contract.request.steamerticket.SteamerTicketSyncRequest;
import com.jd.mallcoo.custom.contract.response.steamerticket.GetUserOrderResponse;
import com.jd.mallcoo.custom.contract.response.steamerticket.GetUserTicketResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.repository.mongo.steamerticket.SteamerTicketVisitorRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.steamerticket.SteamerTicketVisitor;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.time.LocalDate;
import java.util.ArrayList;
import java.util.Base64;
import java.util.List;

@Service
public class SteamerTicketService extends ServiceBase {
    private static final String ALGORITHM = "AES";
    private static final String KEY = "E1654654764^AES^";

    @Autowired
    SteamerTicketVisitorRepository steamerTicketVisitorRepository;

    //region api
    public GetUserOrderResponse getUserAndSteamer(BaseUserIdRequest request) {

        //查询用户信息
        var userInfo = getCurrUser(request);
        if(userInfo == null){
            throw new BizException(-2, "未查询到用户信息");
        }
        var result = new GetUserOrderResponse();
        result.setAvatar(userInfo.getAvatar());
        result.setUserName(userInfo.getUserName());
        result.setMobile(userInfo.getMobile());
        result.setNickName(userInfo.getNickName());

        //查询班次信息
        var dateList = steamerTicketVisitorRepository.qryStDateList();
        List<String> dateStrList = new ArrayList<>();
        List<LocalDate> localDates = new ArrayList<>();
        result.setDateList(new ArrayList<>());
        if(!CollectionUtils.isEmpty(dateList)){
            var nowDate = LocalDate.now();
            LocalDate threeDaysLater = nowDate.plusDays(3);
            for (LocalDate adDate : dateList) {
                if(!adDate.isBefore(nowDate) && !adDate.isAfter(threeDaysLater)){
                    dateStrList.add(DateTimeUtil.getLocalDateToStr(adDate, DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                    localDates.add(adDate);
                }
            }
            result.setDateList(dateStrList);
        }
        //三天内船次
        if(!CollectionUtils.isEmpty(localDates)){
            var shipList = steamerTicketVisitorRepository.qryShipCodeList(localDates);
            if(!CollectionUtils.isEmpty(shipList)){
                result.setShipCodeList(shipList);
            }
            var voyageList = steamerTicketVisitorRepository.qryVoyageList(localDates);
            if(!CollectionUtils.isEmpty(voyageList)){
                result.setVoyageList(voyageList);
            }
        }
        return result;

    }

    public GetUserTicketResponse getUserTicket(GetVisitorListRequest request) {
//        if(StringUtils.isEmpty(request.getStDate())){
//            throw new BizException(-1, "只支持72小时内订单查询");
//        }
//        //校验日期，三天内的票据
//        LocalDate nowDate = LocalDate.now();
//        LocalDate adDate = DateTimeUtil.getLocalDateFromYYYYMMDDStr(request.getStDate());
//        LocalDate threeDaysLater = nowDate.plusDays(3);
//        if(adDate.isBefore(nowDate) || adDate.isAfter(threeDaysLater)){
//            throw new BizException(-1, "只支持72小时内订单查询");
//        }
        var ticketList = steamerTicketVisitorRepository.qryVisitorListPage(request);
        if (CollectionUtils.isEmpty(ticketList)){
            throw new BizException(-2, "当前用户未匹配到凭证");
        }
        if(ticketList.stream().count() > 1){
            throw new BizException(-3, "当前用户匹配到多张凭证请联系客服");
        }
        var ticket = ticketList.stream().findFirst().orElse(null);
        var result = ModelConverterUtil.toVo(ticket, GetUserTicketResponse.class);
        result.setBarCode(decrypt(result.getBarCode()));
        result.setQrCode(decrypt(result.getQrCode()));
        return result;
    }

    //endregion api

    //region service api
    public BizResult<String> visitorSynchronization(SteamerTicketSyncRequest request) {

        if(StringUtils.isEmpty(request.AppKey)){
            return new BizResult(1001, "AppKey无效");
        }
        if(StringUtils.isEmpty(request.ShipCode)){
            return new BizResult(1004, "英文船名不存在");
        }
        if(StringUtils.isEmpty(request.ADDate)){
            return new BizResult(1003, "抵离港时间格式非法");
        }
        LocalDate adDate = DateTimeUtil.getLocalDateFromYYYYMMDDStr(request.ADDate);
        if(adDate == null){
            return new BizResult(1003, "抵离港时间格式非法");
        }
        //查询 打标签 配置
        var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                11949L, "SteamerTicket_APPKEYConfig"));
        if (extConfig.getCode() != 1 || extConfig.getData() == null || !request.AppKey.equals(extConfig.getData().getConfigValue())) {
            return new BizResult(1001, "AppKey无效");
        }
        if(!CollectionUtils.isEmpty(request.Visitors)){
            try{
                //先查整船用户是否存在，批量删除
                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(11949L).and("StDate").is(adDate).and("StIeFlag").is(request.IeFlag)
                        .and("StIePort").is(request.IePort).and("StShipCode").is(request.ShipCode);
                var visitorList = steamerTicketVisitorRepository.query(userCriteria);
                if(!CollectionUtils.isEmpty(visitorList)){
                    for (SteamerTicketVisitor visitorDto : visitorList) {
                        steamerTicketVisitorRepository.delById(visitorDto.getId());
                    }
                }
                //新增乘客
                for (var visitor : request.Visitors) {
                    SteamerTicketVisitor entity = SteamerTicketVisitor.CreateEntity(SteamerTicketVisitor.class);
                    //船信息
                    entity.setMallid(11949L);
                    entity.setStDate(adDate);
                    entity.setStIeFlag(request.IeFlag);
                    entity.setStIePort(request.IePort);
                    entity.setStShipCode(request.ShipCode);
                    entity.setStShipType(request.ShipType);
                    entity.setVoyage(request.Voyage);

                    if(StringUtils.isNotEmpty(visitor.TeamNo)){
                        entity.setTeamNo(visitor.TeamNo);
                        //领队信息
                        var leader = request.Leaders.stream().filter(x -> x.TeamNo.equals(visitor.TeamNo)).findFirst().orElse(null);
                        if(leader != null){
                            entity.setLeaderName(leader.Name);
                            entity.setLeaderCardNo(leader.CardNo);
                            entity.setLeaderMobile(leader.Mobile);
                        }
                    }
                    //游客信息
                    entity.setCardNo(visitor.CardNo);
                    entity.setNameCh(visitor.NameCh);
                    entity.setBirthday(visitor.Birthday);
                    entity.setRoomNo(visitor.RoomNo);
                    entity.setCardType(visitor.CardType);
                    entity.setMobile(visitor.Mobile);
                    entity.setNameEn(visitor.NameEn);
                    entity.setRemark(visitor.Remark);
                    entity.setIdNum(visitor.IdNum);
                    entity.setNationality(visitor.Nationality);
                    entity.setTicketCode(visitor.TicketCode);
                    entity.setBookingNo(visitor.BookingNo);
                    entity.setQrCode(encrypt(visitor.QrCode));
                    entity.setAdTime(DateTimeUtil.getLocalDateFromYYYYMMDDStr(visitor.AdTime));
                    entity.setIeFlag(visitor.IeFlag);
                    entity.setShipCode(visitor.ShipCode);
                    entity.setBarCode(encrypt(visitor.BarCode));

                    var dbEntity = steamerTicketVisitorRepository.saveEntity(entity);
                    if(dbEntity == null){
                        return new BizResult(1007, "数据上传失败");
                    }
                }
            }catch (Exception ex){
                return new BizResult(1007, "数据上传失败");
            }
            return new BizResult(1000, "操作成功");
        }
        return new BizResult(1006, "data格式无效");
    }

    //endregion service api

    /**
     * 加密
     * @param strToEncrypt
     * @return
     */
    public static String encrypt(String strToEncrypt) {
        try {
            SecretKeySpec secretKey = new SecretKeySpec(KEY.getBytes(), ALGORITHM);
            Cipher cipher = Cipher.getInstance(ALGORITHM);
            cipher.init(Cipher.ENCRYPT_MODE, secretKey);
            byte[] encryptedBytes = cipher.doFinal(strToEncrypt.getBytes());
            return Base64.getEncoder().encodeToString(encryptedBytes);
        } catch (Exception e) {
            System.out.println("Error while encrypting: " + e.getMessage());
        }
        return null;
    }

    /**
     * 解密
     * @param strToDecrypt
     * @return
     */
    public static String decrypt(String strToDecrypt) {
        try {
            SecretKeySpec secretKey = new SecretKeySpec(KEY.getBytes(), ALGORITHM);
            Cipher cipher = Cipher.getInstance(ALGORITHM);
            cipher.init(Cipher.DECRYPT_MODE, secretKey);
            byte[] decodedBytes = Base64.getDecoder().decode(strToDecrypt);
            byte[] decryptedBytes = cipher.doFinal(decodedBytes);
            return new String(decryptedBytes);
        } catch (Exception e) {
            System.out.println("Error while decrypting: " + e.getMessage());
        }
        return null;
    }

}
