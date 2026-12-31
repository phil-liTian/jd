package com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardLogListRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardLogResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHOriginalStoredValueCardLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCardLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class JGHStoredValueCardLogRepository extends BaseRepository<JGHStoredValueCardLog> {

    public JGHStoredValueCardLog getCardLogByDBCard(JGHStoredValueCard cardValue){

        JGHStoredValueCardLog cardLog = JGHStoredValueCardLog.CreateEntity(JGHStoredValueCardLog.class);
        cardLog.setMallid(cardValue.getMallid());
        cardLog.setCardActivityID(cardValue.getId());

        cardLog.setOriginalCardName(cardValue.getCardName());
        cardLog.setOriginalDisplayAmount(cardValue.getDisplayAmount());
        cardLog.setOriginalSalesAmount(cardValue.getSalesAmount());
        cardLog.setOriginalMarketPrice(cardValue.getMarketPrice());
        cardLog.setOriginalUseStartTime(cardValue.getUseStartTime());
        cardLog.setOriginalUseEndTime(cardValue.getUseEndTime());
        cardLog.setOriginalStartTime(cardValue.getStartTime());
        cardLog.setOriginalEndTime(cardValue.getEndTime());
        cardLog.setOriginalStoreCount(cardValue.getStoreCount());
        cardLog.setOriginalSalesCount(cardValue.getSalesCount());
        cardLog.setOriginalLimitCount(cardValue.getLimitCount());
        cardLog.setOriginalCID(cardValue.getcID());
        cardLog.setOriginalCardImage(cardValue.getCardImage());
        cardLog.setOriginalCardDetail(cardValue.getCardDetail());
        cardLog.setOriginalStatus(cardValue.getStatus());
        cardLog.setOriginalRank(cardValue.getRank());
        cardLog.setOriginalCardType(cardValue.getCardType());
        cardLog.setOriginalShopInfoList(cardValue.getShopInfoList());

        return cardLog;
    }

    public JGHStoredValueCardLog insertJGHStoredValueCardLog(JGHStoredValueCardLog cardLog, JGHStoredValueCard cardValue){

        if(cardLog != null && cardValue != null){

            cardLog.setCurrentCardName(cardValue.getCardName());
            cardLog.setCurrentDisplayAmount(cardValue.getDisplayAmount());
            cardLog.setCurrentSalesAmount(cardValue.getSalesAmount());
            cardLog.setCurrentMarketPrice(cardValue.getMarketPrice());
            cardLog.setCurrentUseStartTime(cardValue.getUseStartTime());
            cardLog.setCurrentUseEndTime(cardValue.getUseEndTime());
            cardLog.setCurrentStartTime(cardValue.getStartTime());
            cardLog.setCurrentEndTime(cardValue.getEndTime());
            cardLog.setCurrentStoreCount(cardValue.getStoreCount());
            cardLog.setCurrentSalesCount(cardValue.getSalesCount());
            cardLog.setCurrentLimitCount(cardValue.getLimitCount());
            cardLog.setCurrentCID(cardValue.getcID());
            cardLog.setCurrentCardImage(cardValue.getCardImage());
            cardLog.setCurrentCardDetail(cardValue.getCardDetail());
            cardLog.setCurrentStatus(cardValue.getStatus());
            cardLog.setCurrentRank(cardValue.getRank());
            cardLog.setCurrentCardType(cardValue.getCardType());
            cardLog.setCurrentShopInfoList(cardValue.getShopInfoList());
            cardLog.setCreatorId(cardValue.getUpdatorId());
            cardLog.setCreator(cardValue.getUpdator());
            cardLog.setCreateTime(cardValue.getUpdateTime());
            cardLog.setVersion(cardValue.getVersion());

            cardLog = mongoTemplate.insert(cardLog);
            return cardLog;
        }
        return null;
    }


    public List<JGHStoredValueCardLog> qryStoredCardLogList(GetStoredCardLogListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("CardActivityID").is(req.getCardActivityID());
        return query(criteria);
    }

    public List<StoredCardLogResponse> qryStoredCardLogList(long mallID, Long cardID) {
        List<StoredCardLogResponse> records = new ArrayList<>();

        Criteria criteria = Criteria.where("MallID").is(mallID).and("CardActivityID").is(cardID);
        List<JGHStoredValueCardLog> cardLogList = query(criteria);

        for (JGHStoredValueCardLog tol : cardLogList) {
//            Map<String, String> dic = new HashMap<>();
            StoredCardLogResponse record = new StoredCardLogResponse();
            List<StoredCardLogResponse.StoredCardLogModel> models = new ArrayList<>();

            java.lang.reflect.Field[] fields = JGHOriginalStoredValueCardLog.class.getDeclaredFields();
            for (int i = 0; i < fields.length; i += 2 ) {
                try {
                    StoredCardLogResponse.StoredCardLogModel dic = new StoredCardLogResponse.StoredCardLogModel();

                    fields[i].setAccessible(true); // 设置属性可访问
                    fields[i+1].setAccessible(true); // 设置属性可访问
//                    String fieldName = fields[i].getName();
//                    String getterMethodName = "get" + fieldName.substring(0, 1).toUpperCase() + fieldName.substring(1);
//                    Method getterMethod = JGHStoredValueCard.class.getMethod(getterMethodName);
//                    Object val = getterMethod.invoke(tol);
//                    System.out.println("属性名：" + fieldName + "，属性值：" + val);
                    Object val = fields[i].get(tol);
                    Object val1 = fields[i + 1].get(tol);
                    if (val == null && val1 == null)
                        continue;
                    boolean flag = false;
                    if (tol.getVersion() == 0) {
                        flag = true;
                    } else if (fields[i].getName().equals("originalShopInfoList")) {
                        List<ShopInfoV2> remarks = (List<ShopInfoV2>) val;
                        List<ShopInfoV2> remarks1 = (List<ShopInfoV2>) val1;
                        if ((remarks.size() > 0) ^ (remarks1.size() > 0))
                            flag = true;
                        else if (remarks.size() > 0 && remarks1.size() > 0) {
                            if (remarks.size() != remarks1.size() || !remarks.stream().anyMatch(x -> remarks1.stream().anyMatch(y -> y.getName().equals(x.getName()) && y.getId() == x.getId())))
                                flag = true;
                        }
                    } else if (val == null || val == null || !val.equals(val1)) {
                        flag = true;
                    }
                    if (flag) {
                        String[] content = getPropertyContent(fields[i + 1].getName(), val, val1);
                        if (content.length != 3)
                            continue;
                        if (content[0].isEmpty())
                            continue;
                        if (content[1].isEmpty())
                            continue;
//                        dic.put(content[0], content[1]);
                        dic.setKey(content[0]);
                        dic.setValue(content[1]);
                        dic.setType(Integer.valueOf(content[2]));
                        models.add(dic);
                    }
                } catch (IllegalAccessException e) {
                    e.printStackTrace();
                }
            }
            if (models != null && models.stream().count() > 0) {
//                dic.put("Creator", tol.getCreator() + "，" + tol.getCreateTime().toString());
                record.setCreator(tol.getCreator());
                record.setCreatorId(tol.getCreatorId());
                record.setCreateTime(tol.getCreateTime());
                record.setVersion(tol.getVersion());
                record.setLogModels(models);

                records.add(record);
            }
        }
        return records;
    }

    private static String[] getPropertyContent(String name, Object val, Object val1) {
        String[] content = new String[3];
        String desc = "";
//        String up = "修改为";
        String text = val1 == null ? "" : val1.toString();
        String type = "1";

        switch (name) {
            case "currentCardName":
                desc = "卡名称";
                break;
            case "currentDisplayAmount":
                desc = "储值卡面额(元）";
                break;
            case "currentSalesAmount":
                desc = "储值卡售价";
                break;
            case "currentMarketPrice":
                desc = "市场价";
                break;
            case "currentUseStartTime":
                desc = "卡使用有效期开始时间";
                if(val1 != null){
                    text = DateTimeUtil.getLocalDateTimeToStr((LocalDateTime) val1, "yyyy-MM-dd");
                }
                break;
            case "currentUseEndTime":
                desc = "卡使用有效期结束时间";
                if(val1 != null){
                    text = DateTimeUtil.getLocalDateTimeToStr((LocalDateTime) val1, "yyyy-MM-dd");
                }
                break;
            case "currentStartTime":
                desc = "卡购买有效期开始时间";
                if(val1 != null){
                    text = DateTimeUtil.getLocalDateTimeToStr((LocalDateTime) val1, null);
                }
                break;
            case "currentEndTime":
                desc = "卡购买有效期结束时间";
                if(val1 != null){
                    text = DateTimeUtil.getLocalDateTimeToStr((LocalDateTime) val1, null);
                }
                break;
            case "currentStoreCount":
                desc = "总库存(张）";
                break;
            case "currentLimitCount":
                desc = "每人限购";
                break;
            case "currentCID":
                desc = "所属分类 CID";
                type = "4";
                break;
            case "currentCardImage":
                desc = "卡样图片";
                type = "2";
                break;
            case "currentCardDetail":
                desc = "卡详情说明";
                type = "3";
                break;
            case "currentStatus":
                desc = "卡状态";
                if(StringUtils.isNotEmpty(text)){
                    text = (text.equals("1") ? "上架" : "下架");
                }
                break;
            case "currentRank":
                desc = "权重";
                break;
            case "currentCardType":
                desc = "储值卡类型";
                if(StringUtils.isNotEmpty(text)){
                    text = (text.equals("0") ? "现金购买" : "积分购买");
                }
                break;
            case "currentShopInfoList":
                desc = "适用商户";
                if(StringUtils.isNotEmpty(text)){
                    List<ShopInfoV2> remarks1 = (List<ShopInfoV2>) val1;
                    text = remarks1.stream()
                            .map(x -> "【商户名：" + x.getName() + "，商户ID：" + x.getId() + "】")
                            .collect(Collectors.joining("，"));
                }
                break;
            default:
                break;
        }
        content[0] = desc;
        content[1] = text;
        content[2] = type;
        return content;
    }



}
