package com.jd.mallcoo.mp.mp.core.business.pqr;

import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScanRecord;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScene;
import com.jd.mallcoo.mp.pojo.entity.pqrcode.PQRLocation;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.common.enums.TargetPageType;
import com.jd.mallcoo.mp.mp.core.business.mq.PqrMqClient;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRLocationRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRScanRecordRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRSceneRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.SysfunctionResRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRLocationLogRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PQRCodeRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.WeixinArticleTemplateRepo;
import com.jd.mallcoo.mp.mp.contract.response.pqr.PqrLinkModel;
import com.jd.mallcoo.mp.mp.contract.response.pqr.PqrLinkResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * PQR涓氬姟鏈嶅姟
 * 瀵瑰簲C#鐨? Mc.Mall.MP.Business.PQRBusiness
 */
@Slf4j
@Service
public class PqrBusiness {

    private final PQRSceneRepo pqrSceneRepo;
    private final PQRLocationRepo pqrLocationRepo;
    private final PQRScanRecordRepo pqrScanRecordRepo;
    private final PQRLocationLogRepo pqrLocationLogRepo;
    private final PQRCodeRepo pqrCodeRepo;
    private final SysfunctionResRepo sysfunctionResRepo;
    private final WeixinArticleTemplateRepo weixinArticleTemplateRepo;
    private final PqrCommonService pqrCommonService;
    private final PqrMqClient pqrMqClient;

    @Autowired
    public PqrBusiness(PQRSceneRepo pqrSceneRepo,
                      PQRLocationRepo pqrLocationRepo,
                      PQRScanRecordRepo pqrScanRecordRepo,
                      PQRLocationLogRepo pqrLocationLogRepo,
                      PQRCodeRepo pqrCodeRepo,
                      SysfunctionResRepo sysfunctionResRepo,
                      WeixinArticleTemplateRepo weixinArticleTemplateRepo,
                      PqrCommonService pqrCommonService,
                      PqrMqClient pqrMqClient) {
        this.pqrSceneRepo = pqrSceneRepo;
        this.pqrLocationRepo = pqrLocationRepo;
        this.pqrScanRecordRepo = pqrScanRecordRepo;
        this.pqrLocationLogRepo = pqrLocationLogRepo;
        this.pqrCodeRepo = pqrCodeRepo;
        this.sysfunctionResRepo = sysfunctionResRepo;
        this.weixinArticleTemplateRepo = weixinArticleTemplateRepo;
        this.pqrCommonService = pqrCommonService;
        this.pqrMqClient = pqrMqClient;
    }

    /**
     * 甯﹀弬浜岀淮鐮?-鎵爜鍚庡鐞嗭紙椤圭洰鐗堬級
     *
     * @param mallId           鍟嗗満ID
     * @param locationId       浣嶇疆ID
     * @param miniProgramOpenId 灏忕▼搴廜penID
     * @param isGetFullUrl     鏄惁鑾峰彇瀹屾暣URL
     * @return 閾炬帴鍝嶅簲
     */
    public PqrLinkResponse pqrLinkDeal(Long mallId, String locationId, String miniProgramOpenId, Boolean isGetFullUrl) {
        return pqrScanDealForPp(mallId, locationId, miniProgramOpenId, isGetFullUrl);
    }

    /**
     * 甯﹀弬浜岀淮鐮?-鎵爜鍚庡鐞嗭紙椤圭洰鐗堬級
     *
     * @param mallId           鍟嗗満ID
     * @param locationId       浣嶇疆ID
     * @param miniProgramOpenId 灏忕▼搴廜penID
     * @param isGetFullUrl     鏄惁鑾峰彇瀹屾暣URL
     * @return 閾炬帴鍝嶅簲
     */
    public PqrLinkResponse pqrScanDealForPp(Long mallId, String locationId, String miniProgramOpenId, Boolean isGetFullUrl) {
        PqrLinkResponse result = new PqrLinkResponse();
        String url = "";

        if (mallId == null || mallId < 0 || locationId == null || locationId.trim().isEmpty() 
                || miniProgramOpenId == null || miniProgramOpenId.trim().isEmpty()) {
            result.setCode(-1);
            result.setMessage("浼犲叆鍙傛暟涓嶅悎娉曪紒");
            return result;
        }

        Long locationIdLong = Long.valueOf(locationId);
        
        // PQRLocation
        PQRLocation pqrLocation = pqrLocationRepo.getByMallIdAndId(mallId, locationIdLong);
        if (pqrLocation == null) {
            result.setCode(-1);
            result.setMessage(String.format("鎶曟斁鐐?%s涓嶅瓨鍦?", locationIdLong));
            return result;
        }

        // QRScene
        PQRScene pqrScene = pqrSceneRepo.get(pqrLocation.getSceneId());
        if (pqrScene == null) {
            result.setCode(-1);
            result.setMessage(String.format("涓嶅瓨鍦ㄧ浉搴斿満鏅紒浜岀淮鐮佺殑鍦烘櫙缂栧彿涓?%s", pqrLocation.getSceneId()));
            return result;
        }

        // 鎻掑叆鎵爜璁板綍
        insertScanRecord(miniProgramOpenId, pqrLocation, pqrScene);

        // 鎷兼帴url
        if (pqrScene.getUrl() != null && !pqrScene.getUrl().isEmpty()) {
            url = pqrScene.getUrl();
        } else if (pqrScene.getSysfunctionResID() != null) {
            SysfunctionRes sysfunctionRes = sysfunctionResRepo.findById(pqrScene.getSysfunctionResID());
            if (sysfunctionRes != null) {
                Integer cmsType = sysfunctionRes.getCmsType();
                if (cmsType != null && cmsType == CmsType.CustomUrl.getCode()) {
                    url = sysfunctionRes.getUrl();
                } else if (cmsType != null && cmsType == CmsType.Sysfunc.getCode()) {
                    Integer optionType = sysfunctionRes.getOptionType();
                    if (optionType != null) {
                        if (optionType == SysfuncOptionType.Category.getCode() || optionType == SysfuncOptionType.SubCategory.getCode()) {
                            url = pqrCommonService.urlCompileSp(pqrScene.getActivityType(), TargetPageType.List,
                                    mallId, pqrScene.getActivityID(), "", sysfunctionRes.getCategoryId(),
                                    sysfunctionRes.getSubCategoryId());
                        } else if (optionType == SysfuncOptionType.Detail.getCode()) {
                            url = pqrCommonService.urlCompileSp(pqrScene.getActivityType(), TargetPageType.Detail,
                                    mallId, pqrScene.getActivityID(), null, null, null);
                        }
                    }
                }
            }
        } else {
            url = pqrCommonService.urlCompileSp(pqrScene.getActivityType(), TargetPageType.Detail,
                    mallId, pqrScene.getActivityID(), null, null, null);
        }

        result.setCode(1);
        result.setMessage("success");
        PqrLinkModel linkModel = new PqrLinkModel();
        linkModel.setUrl(url);
        result.setData(linkModel);
        return result;
    }

    /**
     * 鎻掑叆鎵爜璁板綍
     */
    private void insertScanRecord(String miniProgramOpenId, PQRLocation pqrLocation, PQRScene pqrScene) {
        try {
            PQRScanRecord pqrScanRecord = new PQRScanRecord();
            pqrScanRecord.setLocationID(pqrLocation.getId());
            pqrScanRecord.setLocation(pqrLocation.getLocation());
            pqrScanRecord.setScene(pqrScene.getId());
            pqrScanRecord.setScene(pqrScene.getScene());
            pqrScanRecord.setBusinessType(pqrScene.getBusinessType());
            pqrScanRecord.setActivityType(pqrScene.getActivityType());
            pqrScanRecord.setActivityID(pqrScene.getActivityID());
            pqrScanRecord.setActivityName(pqrScene.getActivityName());
            pqrScanRecord.setActivityStartTime(pqrScene.getActivityStartTime());
            pqrScanRecord.setActivityEndTime(pqrScene.getActivityEndTime());
            pqrScanRecord.setMiniProgramOpenID(miniProgramOpenId);
            pqrScanRecord.setMallID(pqrLocation.getMallId());
            pqrScanRecord.setMallName(pqrLocation.getMallName());
            pqrScanRecord.setShopID(pqrLocation.getShopId());
            pqrScanRecord.setCreateTime(LocalDateTime.now());

            pqrScanRecordRepo.insert(pqrScanRecord);

            pqrScanRecord.setLocationID(pqrLocation.getVersion() != null && pqrLocation.getVersion() == 2
                    ? pqrLocation.getId() : 0L);
            pqrMqClient.publish(pqrScanRecord);
        } catch (Exception e) {
            log.error("鎻掑叆PQR鎵爜璁板綍澶辫触", e);
        }
    }
}
