package com.jd.mallcoo.custom.mpcore.config;

import com.jd.mallcoo.custom.mp.contract.dto.suning.MemberTradeRecordDto;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLogExtend;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLogExtend;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeBatch;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.IFSBabyInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.SJPhotoPointConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongReceiveRecords;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKMarketingActivitiesConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.MemberTradeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.RecordOpLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.StackingCouponConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xadyc.XADYCTongShouShop;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.XGLLUserBindData;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGCompany;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGUserType;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class MongoRepositoryConfiguration {
    @Bean
    public IRepository<SJPhotoPointConfig> getSJPhotoPointConfigRepository() {
        return new BaseRepository<SJPhotoPointConfig>() {
        };
    }

    @Bean
    public IRepository<SKMarketingActivitiesConfig> getSKMarketingActivitiesConfig() {
        return new BaseRepository<SKMarketingActivitiesConfig>() {
        };
    }

    @Bean
    public IRepository<SKLongReceiveRecords> getSKLongReceiveRecords() {
        return new BaseRepository<SKLongReceiveRecords>() {
        };
    }

    @Bean
    public IRepository<IFSBabyInfo> getIFSBabyInfoRepository() {
        return new BaseRepository<IFSBabyInfo>() {
        };
    }


    @Bean
    public IRepository<ExchangePointsRule> getExchangePointsRule() {
        return new BaseRepository<ExchangePointsRule>() {
        };
    }

    @Bean
    public IRepository<ExchangePointsRecord> getExchangePointsRecord() {
        return new BaseRepository<ExchangePointsRecord>() {
        };
    }

    @Bean
    public IRepository<XGLLUserBindData> getXGLLUserBindData() {
        return new BaseRepository<XGLLUserBindData>() {
        };
    }

    @Bean
    public IRepository<YDGCompany> getYDGCompany() {
        return new BaseRepository<YDGCompany>() {
        };
    }

    @Bean
    public IRepository<YDGUserType> ydgUserTypeIRepository() {
        return new BaseRepository<YDGUserType>(YDGUserType.class);
    }


    @Bean
    public IRepository<XADYCTongShouShop> getXADYCTongShouShop() {
        return new BaseRepository<XADYCTongShouShop>() {
        };
    }

    @Bean
    public IRepository<OperateLogExtend> getOperateLogExtend() {
        return new BaseIDRepository<OperateLogExtend>() {
        };
    }

    @Bean
    public IRepository<BonusChangeBatch> getBonusChangeBatch() {
        return new BaseRepository<BonusChangeBatch>() {};
    }

    @Bean
    public IRepository<BonusChangeRecord> getBonusChangeRecord() {
        return new BaseRepository<BonusChangeRecord>() {
        };
    }

    @Bean
    public IRepository<StackingCouponConfig> getStackingCouponConfig() {
        return new BaseRepository<StackingCouponConfig>() {
        };
    }

    @Bean
    public IRepository<MemberTradeRecord> getMemberTradeRecord() {
        return new BaseIDRepository<MemberTradeRecord>() {
        };
    }

    @Bean
    public IRepository<RecordOpLog> getRecordOpLog() {
        return new BaseIDRepository<RecordOpLog>() {
        };
    }

    //region 住宅积分转化

    @Bean
    public IRepository<XTDExchangePointsRule> getXTDExchangePointsRule() {
        return new BaseRepository<XTDExchangePointsRule>() {
        };
    }

    @Bean
    public IRepository<XTDExchangePointsRecord> getXTDExchangePointsRecord() {
        return new BaseRepository<XTDExchangePointsRecord>() {
        };
    }

    //endregion

}