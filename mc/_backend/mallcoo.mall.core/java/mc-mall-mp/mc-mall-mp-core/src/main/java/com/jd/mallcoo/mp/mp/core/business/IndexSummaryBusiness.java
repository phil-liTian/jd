package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.pojo.entity.bi.IndexSummaryCE;
import com.jd.mallcoo.mp.mp.contract.response.IndexSummaryModel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.TotalStatsRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.AppUserRegisterDailyCountRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.CardMemberDailyCountRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.MemberBonusChangeDailyRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.CardVoucherTypeCountRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.GrouponDailyCountV2Repository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.ParkingDailyCountRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.MemberBonusUseDailyRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.List;
import java.util.concurrent.TimeUnit;

/**
 * MP-棣栭〉姹囨?荤粺璁? Business
 * 瀵瑰簲C#涓殑 Mc.BI.Library.Business.IndexSummaryBusiness
 *
 * @author mallcoo
 */
@Service
public class IndexSummaryBusiness {

    private static final String INDEX_SUMMARY_CACHE_KEY = "IndexSummary:";
    private static final long CACHE_TIMEOUT = 10;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private AppUserRegisterDailyCountRepository appUserRegisterDailyCountRepository;

    @Autowired
    private CardMemberDailyCountRepository cardMemberDailyCountRepository;

    @Autowired
    private TotalStatsRepository totalStatsRepository;

    @Autowired
    private MemberBonusChangeDailyRepository memberBonusChangeDailyRepository;

    @Autowired
    private CardVoucherTypeCountRepository cardVoucherTypeCountRepository;

    @Autowired
    private GrouponDailyCountV2Repository grouponDailyCountV2Repository;

    @Autowired
    private ParkingDailyCountRepository parkingDailyCountRepository;

    @Autowired
    private MemberBonusUseDailyRepository memberBonusUseDailyRepository;

    @Autowired
    private RedisTemplate<String, Object> redisTemplate;

    /**
     * 鑾峰彇姹囨?绘暟鎹?
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getIndexSummaryData(Long mallID) {
        IndexSummaryModel finalSummaryData = new IndexSummaryModel();
        
        try {
            // 鍏堜粠缂撳瓨涓彇鏁版嵁
            String cacheKey = INDEX_SUMMARY_CACHE_KEY + mallID;
            IndexSummaryCE cachedData = getCacheValue(cacheKey);
            
            if (cachedData != null) {
                return convertFromCache(cachedData);
            }

            // 鍚勬ā鍧楁暟鎹?
            Integer tillNowWXCount = null;
            Integer thisYearFollowCount = 0;
            Long tillNowMemberCount = 0L;
            Long thisYearMemberCount = 0L;
            Long thisYearAddBonus = 0L;
            Long thisYearUseBonus = 0L;
            Integer thisYearRecieveCount = 0;
            Integer thisYearVerificateCount = 0;
            BigDecimal thisYearVerificateRate = BigDecimal.ZERO;
            Integer thisYearSaleCount = 0;
            BigDecimal thisYearSaleAmount = BigDecimal.ZERO;
            Integer thisYearAmontTimes = 0;
            BigDecimal thisYearOrderPrice = BigDecimal.ZERO;
            Long thisYearGiftBonus = 0L;
            Long thisYearGiftNumber = 0L;

            try {
                IndexSummaryModel appUserData = getAppUserData(mallID);
                tillNowWXCount = appUserData.getTillNowWXCount();
                thisYearFollowCount = appUserData.getThisYearFollowCount();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel cardMemberData = getCardMemberDataV2(mallID);
                tillNowMemberCount = cardMemberData.getTillNowMemberCount();
                thisYearMemberCount = cardMemberData.getThisYearMemberCount();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel memberBonusData = getMemberBonusData(mallID);
                thisYearAddBonus = memberBonusData.getThisYearAddBonus();
                thisYearUseBonus = memberBonusData.getThisYearUseBonus();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel cardVoucherData = getCardVoucherDataV2(mallID);
                thisYearRecieveCount = cardVoucherData.getThisYearRecieveCount();
                thisYearVerificateCount = cardVoucherData.getThisYearVerificateCount();
                thisYearVerificateRate = cardVoucherData.getThisYearVerificateRate();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel grouponData = getGrouponData(mallID);
                thisYearSaleCount = grouponData.getThisYearSaleCount();
                thisYearSaleAmount = grouponData.getThisYearSaleAmount();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel parkingData = getParkingData(mallID);
                thisYearAmontTimes = parkingData.getThisYearAmontTimes();
                thisYearOrderPrice = parkingData.getThisYearOrderPrice();
            } catch (Exception e) {
                // ignore
            }

            try {
                IndexSummaryModel memberGiftUseData = getMemberGiftUseData(mallID);
                thisYearGiftBonus = memberGiftUseData.getThisYearGiftBonus();
                thisYearGiftNumber = memberGiftUseData.getThisYearGiftNumber();
            } catch (Exception e) {
                // ignore
            }

            finalSummaryData.setMallID(mallID);
            finalSummaryData.setTillNowWXCount(tillNowWXCount);
            finalSummaryData.setThisYearFollowCount(thisYearFollowCount);
            finalSummaryData.setTillNowMemberCount(tillNowMemberCount);
            finalSummaryData.setThisYearMemberCount(thisYearMemberCount);
            finalSummaryData.setThisYearAddBonus(thisYearAddBonus);
            finalSummaryData.setThisYearUseBonus(thisYearUseBonus);
            finalSummaryData.setThisYearRecieveCount(thisYearRecieveCount);
            finalSummaryData.setThisYearVerificateCount(thisYearVerificateCount);
            finalSummaryData.setThisYearVerificateRate(thisYearVerificateRate);
            finalSummaryData.setThisYearSaleCount(thisYearSaleCount);
            finalSummaryData.setThisYearSaleAmount(thisYearSaleAmount);
            finalSummaryData.setThisYearAmontTimes(thisYearAmontTimes);
            finalSummaryData.setThisYearOrderPrice(thisYearOrderPrice);
            finalSummaryData.setThisYearGiftBonus(thisYearGiftBonus);
            finalSummaryData.setThisYearGiftNumber(thisYearGiftNumber);

            // 鍐欏叆缂撳瓨
            IndexSummaryCE cacheData = convertToCache(finalSummaryData);
            setCacheValue(cacheKey, cacheData, CACHE_TIMEOUT, TimeUnit.MINUTES);

        } catch (Exception e) {
            // ignore
        }

        return finalSummaryData;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-鐢ㄦ埛
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getAppUserData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime lastDate = LocalDateTime.now().minusDays(1).toLocalDate().atStartOfDay();

        var listTillNow = appUserRegisterDailyCountRepository.getByDate(mallID, lastDate);
        var listThisYear = appUserRegisterDailyCountRepository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setTillNowWXCount(listTillNow == null ? 0 : listTillNow.getWXCount());
        result.setThisYearFollowCount(listThisYear.stream()
            .mapToInt(x -> x.getFollowCount() != null ? x.getFollowCount() : 0)
            .sum());
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-浼氬憳
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getCardMemberData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listTillNow = cardMemberDailyCountRepository.getListByDate(mallID, null, now);
        var listThisYear = cardMemberDailyCountRepository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setTillNowMemberCount(listTillNow.stream().mapToLong(x -> x.getCount() != null ? x.getCount() : 0).sum());
        result.setThisYearMemberCount(listThisYear.stream().mapToLong(x -> x.getCount() != null ? x.getCount() : 0).sum());
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-浼氬憳V2
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getCardMemberDataV2(Long mallID) {
        var totalStats = totalStatsRepository.getByMallID(mallID);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setTillNowMemberCount(totalStats == null ? 0 : totalStats.getMemberCount());
        result.setThisYearMemberCount(totalStats == null ? 0 : totalStats.getMemberCountCurrentYear());
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-浼氬憳绉垎
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getMemberBonusData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listThisYear = memberBonusChangeDailyRepository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearAddBonus(listThisYear.stream()
            .mapToLong(x -> x.getAddBonus() != null ? x.getAddBonus() : 0)
            .sum());
        result.setThisYearUseBonus(listThisYear.stream()
            .mapToLong(x -> x.getUseBonus() != null ? x.getUseBonus() : 0)
            .sum());
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-鍒?
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getCardVoucherData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listThisYear = cardVoucherTypeCountRepository.getListByDate(mallID, newYear, now);

        int thisYearRecieveCount = listThisYear.stream()
            .mapToInt(x -> x.getRecieveCount() != null ? x.getRecieveCount() : 0)
            .sum();
        int thisYearVerificateCount = listThisYear.stream()
            .mapToInt(x -> x.getVerificateCount() != null ? x.getVerificateCount() : 0)
            .sum();
        BigDecimal thisYearVerificateRate = BigDecimal.ZERO;

        if (thisYearRecieveCount > 0 && thisYearVerificateCount > 0) {
            thisYearVerificateRate = BigDecimal.valueOf(thisYearVerificateCount)
                .divide(BigDecimal.valueOf(thisYearRecieveCount), 4, RoundingMode.HALF_UP)
                .multiply(BigDecimal.valueOf(100))
                .setScale(2, RoundingMode.HALF_UP);
        }

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearRecieveCount(thisYearRecieveCount);
        result.setThisYearVerificateCount(thisYearVerificateCount);
        result.setThisYearVerificateRate(thisYearVerificateRate);
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-鍒竀2
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getCardVoucherDataV2(Long mallID) {
        var totalStats = totalStatsRepository.getByMallID(mallID);
        int thisYearRecieveCount = totalStats != null && totalStats.getCardVoucherRecieveCountCurrentYear() != null 
            ? totalStats.getCardVoucherRecieveCountCurrentYear().intValue() : 0;
        int thisYearVerificateCount = totalStats != null && totalStats.getCardVoucherVerificateCountCurrentYear() != null 
            ? totalStats.getCardVoucherVerificateCountCurrentYear().intValue() : 0;
        BigDecimal thisYearVerificateRate = BigDecimal.ZERO;

        if (thisYearRecieveCount > 0 && thisYearVerificateCount > 0) {
            thisYearVerificateRate = BigDecimal.valueOf(thisYearVerificateCount)
                .divide(BigDecimal.valueOf(thisYearRecieveCount), 4, RoundingMode.HALF_UP)
                .multiply(BigDecimal.valueOf(100))
                .setScale(2, RoundingMode.HALF_UP);
        }

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearRecieveCount(thisYearRecieveCount);
        result.setThisYearVerificateCount(thisYearVerificateCount);
        result.setThisYearVerificateRate(thisYearVerificateRate);
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-鍥㈣喘
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getGrouponData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listThisYear = grouponDailyCountV2Repository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearSaleCount(listThisYear.stream()
            .mapToInt(x -> x.getSaleCount() != null ? x.getSaleCount() : 0)
            .sum());
        double saleAmountSum = listThisYear.stream()
            .mapToDouble(x -> x.getSaleAmount() != null ? Double.valueOf(String.valueOf(x.getSaleAmount())) : 0.0)
            .sum();
        result.setThisYearSaleAmount(BigDecimal.valueOf(saleAmountSum));
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-杞﹀満
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getParkingData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listThisYear = parkingDailyCountRepository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearAmontTimes(listThisYear.stream()
            .mapToInt(x -> x.getAmontTimes() != null ? x.getAmontTimes() : 0)
            .sum());
        double orderPriceSum = listThisYear.stream()
            .mapToDouble(x -> x.getOrderPrice() != null ?Double.valueOf(String.valueOf(x.getOrderPrice())) : 0.0)
            .sum();
        result.setThisYearOrderPrice(BigDecimal.valueOf(orderPriceSum));
        return result;
    }

    /**
     * 鑾峰彇姹囨?绘暟鎹?-绉垎鎹㈢ぜ
     *
     * @param mallID 鍟嗗満ID
     * @return IndexSummaryModel
     */
    public IndexSummaryModel getMemberGiftUseData(Long mallID) {
        LocalDateTime newYear = LocalDateTime.of(LocalDateTime.now().getYear(), 1, 1, 0, 0);
        LocalDateTime now = LocalDateTime.now();

        var listThisYear = memberBonusUseDailyRepository.getListByDate(mallID, newYear, now);

        IndexSummaryModel result = new IndexSummaryModel();
        result.setThisYearGiftBonus(listThisYear.stream()
            .mapToLong(x -> x.getGiftBonus() != null ? x.getGiftBonus() : 0)
            .sum());
        result.setThisYearGiftNumber(listThisYear.stream()
            .mapToLong(x -> x.getGiftNumber() != null ? x.getGiftNumber() : 0)
            .sum());
        return result;
    }

    // ==================== 缂撳瓨鎿嶄綔宸ュ叿鏂规硶 ====================

    @SuppressWarnings("unchecked")
    private IndexSummaryCE getCacheValue(String key) {
        try {
            Object value = redisTemplate.opsForValue().get(key);
            if (value instanceof IndexSummaryCE) {
                return (IndexSummaryCE) value;
            }
            return null;
        } catch (Exception e) {
            return null;
        }
    }

    private void setCacheValue(String key, Object value, long timeout, TimeUnit unit) {
        try {
            redisTemplate.opsForValue().set(key, value, timeout, unit);
        } catch (Exception e) {
            // 缂撳瓨璁剧疆澶辫触涓嶅奖鍝嶄富娴佺▼
        }
    }

    private IndexSummaryModel convertFromCache(IndexSummaryCE cachedData) {
        IndexSummaryModel model = new IndexSummaryModel();
        model.setMallID(cachedData.getMallID());
        model.setTillNowWXCount(cachedData.getTillNowWXCount());
        model.setThisYearFollowCount(cachedData.getThisYearFollowCount());
        model.setTillNowMemberCount(cachedData.getTillNowMemberCount());
        model.setThisYearMemberCount(cachedData.getThisYearMemberCount());
        model.setThisYearAddBonus(cachedData.getThisYearAddBonus());
        model.setThisYearUseBonus(cachedData.getThisYearUseBonus());
        model.setThisYearRecieveCount(cachedData.getThisYearRecieveCount());
        model.setThisYearVerificateCount(cachedData.getThisYearVerificateCount());
        model.setThisYearVerificateRate(cachedData.getThisYearVerificateRate());
        model.setThisYearSaleCount(cachedData.getThisYearSaleCount());
        model.setThisYearSaleAmount(cachedData.getThisYearSaleAmount());
        model.setThisYearAmontTimes(cachedData.getThisYearAmontTimes());
        model.setThisYearOrderPrice(cachedData.getThisYearOrderPrice());
        model.setThisYearGiftBonus(cachedData.getThisYearGiftBonus());
        model.setThisYearGiftNumber(cachedData.getThisYearGiftNumber());
        return model;
    }

    private IndexSummaryCE convertToCache(IndexSummaryModel model) {
        IndexSummaryCE cachedData = new IndexSummaryCE();
        cachedData.setMallID(model.getMallID());
        cachedData.setTillNowWXCount(model.getTillNowWXCount());
        cachedData.setThisYearFollowCount(model.getThisYearFollowCount());
        cachedData.setTillNowMemberCount(model.getTillNowMemberCount());
        cachedData.setThisYearMemberCount(model.getThisYearMemberCount());
        cachedData.setThisYearAddBonus(model.getThisYearAddBonus());
        cachedData.setThisYearUseBonus(model.getThisYearUseBonus());
        cachedData.setThisYearRecieveCount(model.getThisYearRecieveCount());
        cachedData.setThisYearVerificateCount(model.getThisYearVerificateCount());
        cachedData.setThisYearVerificateRate(model.getThisYearVerificateRate());
        cachedData.setThisYearSaleCount(model.getThisYearSaleCount());
        cachedData.setThisYearSaleAmount(model.getThisYearSaleAmount());
        cachedData.setThisYearAmontTimes(model.getThisYearAmontTimes());
        cachedData.setThisYearOrderPrice(model.getThisYearOrderPrice());
        cachedData.setThisYearGiftBonus(model.getThisYearGiftBonus());
        cachedData.setThisYearGiftNumber(model.getThisYearGiftNumber());
        return cachedData;
    }

    public void removeCache(Long mallID) {
        try {
            String cacheKey = INDEX_SUMMARY_CACHE_KEY + mallID;
            redisTemplate.delete(cacheKey);
        } catch (Exception e) {
            // ignore
        }
    }
}
