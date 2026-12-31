package com.jd.mallcoo.custom.core.config;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.SalesDataSyncLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CDBMemberQuery;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.InvoiceOrderShip;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.InvoiceSingleOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.IFSBabyInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.SJPhotoPointConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongReceiveRecords;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKLongUserWeChatStep;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKMarketingActivitiesConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet.SKUserConsume;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.XGLLUserBindData;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.CarNOChangeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGCompany;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGUserType;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class MongoRepositoryConfiguration {
    @Bean
    public IRepository<SJPhotoPointConfig> getSJPhotoPointConfigRepository(){
        return new BaseRepository<SJPhotoPointConfig>(){} ;
    }
    @Bean
    public IRepository<SKLongUserWeChatStep> getSKLongUserWeChatStepRepository(){
        return new BaseRepository<SKLongUserWeChatStep>(){} ;
    }
    @Bean
    public IRepository<SKUserConsume> getSKUserConsumeRepository(){
        return new BaseRepository<SKUserConsume>(){} ;
    }
    @Bean
    public IRepository<SKMarketingActivitiesConfig> getSKMarketingActivitiesConfigRepository(){
        return new BaseRepository<SKMarketingActivitiesConfig>(){} ;
    }
    @Bean
    public IRepository<SKLongReceiveRecords> getSKLongReceiveRecordsRepository(){
        return new BaseRepository<SKLongReceiveRecords>(){} ;
    }
    @Bean
    public IRepository<XGLLUserBindData> getXGLLUserBindDataRepository(){
        return new BaseRepository<XGLLUserBindData>(){} ;
    }
    @Bean
    public IRepository<SalesDataSyncLog> getSalesDataSyncLogRepository(){
        return new BaseRepository<SalesDataSyncLog>(){} ;
    }

    @Bean
    public IRepository<ExchangePointsRule> getExchangePointsRule (){
        return new BaseRepository<ExchangePointsRule>(){} ;
    }

    @Bean
    public IRepository<ExchangePointsRecord> getExchangePointsRecord (){
        return new BaseRepository<ExchangePointsRecord>(){} ;
	}
    @Bean
    public IRepository<IFSBabyInfo> getIFSBabyInfoRepository(){
        return new BaseRepository<IFSBabyInfo>(){} ;
    }
    @Bean
    public IRepository<CDBMemberQuery> CDBMemberQueryRepository(){
        return new BaseRepository<CDBMemberQuery>(){} ;
    }


    @Bean
    public IRepository<YDGUserType> ydgUserTypeIRepository(){
        return new BaseRepository<YDGUserType>(){} ;
    }

    @Bean
    public IRepository<YDGCompany> ydgCompanyIRepository(){
        return new BaseRepository<YDGCompany>(){} ;
    }


    @Bean
    public IRepository<CarNOChangeRecord> carNOChangeRecordIRepository(){
        return new BaseRepository<CarNOChangeRecord>(){} ;
    }

    @Bean
    public IRepository<InvoiceOrderShip> invoiceOrderShipIRepository(){
        return new BaseIDRepository<InvoiceOrderShip>(){} ;
    }

    @Bean
    public IRepository<InvoiceSingleOrder> invoiceSingleOrderIRepository(){
        return new BaseIDRepository<InvoiceSingleOrder>(){} ;
    }

    //region 住宅积分转化
    @Bean
    public IRepository<XTDExchangePointsRule> getXTDExchangePointsRule(){
        return new BaseRepository<XTDExchangePointsRule>(){} ;
    }

    @Bean
    public IRepository<XTDExchangePointsRecord> getXTDExchangePointsRecord(){
        return new BaseRepository<XTDExchangePointsRecord>(){} ;
    }
    //endregion

}
