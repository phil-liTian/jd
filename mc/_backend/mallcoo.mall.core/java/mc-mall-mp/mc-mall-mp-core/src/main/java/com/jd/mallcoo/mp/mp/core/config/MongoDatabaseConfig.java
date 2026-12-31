//package com.jd.mallcoo.mp.mp.core.config;
//
//import com.jd.mallcoo.mongo.MongoSequence;
//import org.springframework.beans.factory.annotation.Qualifier;
//import org.springframework.boot.autoconfigure.mongo.MongoProperties;
//import org.springframework.boot.context.properties.ConfigurationProperties;
//import org.springframework.context.annotation.Bean;
//import org.springframework.context.annotation.Configuration;
//import org.springframework.context.annotation.Primary;
//import org.springframework.data.mongodb.core.MongoTemplate;
//import org.springframework.data.mongodb.core.SimpleMongoClientDatabaseFactory;
//
///**
// * MongoDB 多数据源配置
// * 支持8个数据库：SP_Mall、MallcooStatistics、Mallcoo、SP_UserCenter、OpenPlatform_Ext、SP_OPService、MallcooVersion、SP_Content
// *
// * @author mallcoo
// */
//@Configuration
//public class MongoDatabaseConfig {
//
////    // ==================== 1. SP_Mall (主数据源) ====================
////
//////    @Bean(name = "spMallMongoProperties")
//////    @Primary
//////    @ConfigurationProperties("spring.data.mongodb.sp-mall")
//////    public MongoProperties spMallMongoProperties() {
//////        return new MongoProperties();
//////    }
//////
//////    @Bean(name = "spMallMongoSequence")
//////    @Primary
//////    public MongoSequence spMallMongoSequence() {
//////        return createMongoSequence();
//////    }
//////
//////    @Bean(name = "spMallMongoTemplate")
//////    @Primary
//////    public MongoTemplate spMallMongoTemplate(
//////            @Qualifier("spMallMongoProperties") MongoProperties mongoProperties) {
//////        return createMongoTemplate(mongoProperties);
//////    }
////
////    // ==================== 2. MallcooStatistics (BI统计) ====================
////
////    @Bean(name = "statisticsMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.statistics")
////    public MongoProperties statisticsMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "statisticsMongoSequence")
////    public MongoSequence statisticsMongoSequence() {
////        MongoSequence sequence = new MongoSequence();
////        sequence.setSequenceName("Sequence");
////        sequence.setCollectionName("CollectionName");
////        sequence.setIncrementID("IncrementID");
////        return sequence;
////    }
////
////    @Bean(name = "statisticsMongoTemplate")
////    public MongoTemplate statisticsMongoTemplate(
////            @Qualifier("statisticsMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
//    // ==================== 3. Mallcoo (Mall基础) ====================
//
//    @Bean(name = "mallcooMongoProperties")
//    @ConfigurationProperties("spring.data.mongodb.mallcoo")
//    public MongoProperties mallcooMongoProperties() {
//        return new MongoProperties();
//    }
//
//    @Bean(name = "mallcooMongoDbFactory")
//    public SimpleMongoClientDatabaseFactory mallcooMongoDbFactory(
//            @Qualifier("mallcooMongoProperties") MongoProperties mallcooMongoProperties) {
//        return new SimpleMongoClientDatabaseFactory(mallcooMongoProperties.determineUri());
//    }
//
//    @Bean(name = "mallcooMongoSequence")
//    public MongoSequence mallcooMongoSequence() {
//        MongoSequence sequence = new MongoSequence();
//        return sequence;
//    }
//
//    @Bean(name = "mallcooMongoTemplate")
//    public MongoTemplate mallcooMongoTemplate(
//            @Qualifier("mallcooMongoDbFactory") SimpleMongoClientDatabaseFactory mallcooMongoDbFactory) {
//        MongoTemplate mongoTemplate = new MongoTemplate(mallcooMongoDbFactory);
//        MongoConverter converter = mongoTemplate.getConverter();
//        if (converter.getTypeMapper().isTypeKey("_class")) {
//            ((MappingMongoConverter) converter).setTypeMapper(new DefaultMongoTypeMapper(null));
//        }
//        return mongoTemplate;
//    }
////    // ==================== 4. SP_UserCenter ====================
////
////    @Bean(name = "userCenterMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.user-center")
////    public MongoProperties userCenterMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "userCenterMongoSequence")
////    public MongoSequence userCenterMongoSequence() {
////        return createMongoSequence();
////    }
////
////    @Bean(name = "userCenterMongoTemplate")
////    public MongoTemplate userCenterMongoTemplate(
////            @Qualifier("userCenterMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
////    // ==================== 5. OpenPlatform_Ext ====================
////
////    @Bean(name = "openPlatformMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.open-platform")
////    public MongoProperties openPlatformMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "openPlatformMongoSequence")
////    public MongoSequence openPlatformMongoSequence() {
////        return createMongoSequence();
////    }
////
////    @Bean(name = "openPlatformMongoTemplate")
////    public MongoTemplate openPlatformMongoTemplate(
////            @Qualifier("openPlatformMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
////    // ==================== 6. SP_OPService ====================
////
////    @Bean(name = "opServiceMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.op-service")
////    public MongoProperties opServiceMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "opServiceMongoSequence")
////    public MongoSequence opServiceMongoSequence() {
////        return createMongoSequence();
////    }
////
////    @Bean(name = "opServiceMongoTemplate")
////    public MongoTemplate opServiceMongoTemplate(
////            @Qualifier("opServiceMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
////    // ==================== 7. MallcooVersion ====================
////
////    @Bean(name = "versionMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.version")
////    public MongoProperties versionMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "versionMongoSequence")
////    public MongoSequence versionMongoSequence() {
////        return createMongoSequence();
////    }
////
////    @Bean(name = "versionMongoTemplate")
////    public MongoTemplate versionMongoTemplate(
////            @Qualifier("versionMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
////    // ==================== 8. SP_Content ====================
////
////    @Bean(name = "contentMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.content")
////    public MongoProperties contentMongoProperties() {
////        return new MongoProperties();
////    }
////
////    @Bean(name = "contentMongoSequence")
////    public MongoSequence contentMongoSequence() {
////        return createMongoSequence();
////    }
////
////    @Bean(name = "contentMongoTemplate")
////    public MongoTemplate contentMongoTemplate(
////            @Qualifier("contentMongoProperties") MongoProperties mongoProperties) {
////        return createMongoTemplate(mongoProperties);
////    }
////
////    // ==================== 兼容旧配置 (逐步弃用) ====================
////
//////    @Bean(name = "mpMongoProperties")
//////    @ConfigurationProperties("spring.data.mongodb.mp")
//////    @Deprecated
//////    public MongoProperties mpMongoProperties() {
//////        return spMallMongoProperties();
//////    }
//////
//////    @Bean(name = "mpMongoSequence")
//////    @Deprecated
//////    public MongoSequence mpMongoSequence() {
//////        return spMallMongoSequence();
//////    }
//////
//////    @Bean(name = "mpMongoTemplate")
//////    @Deprecated
//////    public MongoTemplate mpMongoTemplate(
//////            @Qualifier("mpMongoProperties") MongoProperties mongoProperties) {
//////        return spMallMongoTemplate(mongoProperties);
//////    }
////
////    @Bean(name = "biMongoProperties")
////    @ConfigurationProperties("spring.data.mongodb.bi")
////    @Deprecated
////    public MongoProperties biMongoProperties() {
////        return statisticsMongoProperties();
////    }
////
////    @Bean(name = "biMongoSequence")
////    @Deprecated
////    public MongoSequence biMongoSequence() {
////        return statisticsMongoSequence();
////    }
////
////    @Bean(name = "biMongoTemplate")
////    @Deprecated
////    public MongoTemplate biMongoTemplate(
////            @Qualifier("biMongoProperties") MongoProperties mongoProperties) {
////        return statisticsMongoTemplate(mongoProperties);
////    }
////
//////    @Bean(name = "mallMongoProperties")
//////    @ConfigurationProperties("spring.data.mongodb.mall")
//////    @Deprecated
//////    public MongoProperties mallMongoProperties() {
//////        return mallcooMongoProperties();
//////    }
//////
//////    @Bean(name = "mallMongoSequence")
//////    @Deprecated
//////    public MongoSequence mallMongoSequence() {
//////        return mallcooMongoSequence();
//////    }
//////
//////    @Bean(name = "mallMongoTemplate")
//////    @Deprecated
//////    public MongoTemplate mallMongoTemplate(
//////            @Qualifier("mallMongoProperties") MongoProperties mongoProperties) {
//////        return mallcooMongoTemplate(mongoProperties);
//////    }
////
////    // ==================== 私有工具方法 ====================
////
////    private MongoSequence createMongoSequence() {
////        MongoSequence sequence = new MongoSequence();
////        return sequence;
////    }
////
////    private MongoTemplate createMongoTemplate(MongoProperties mongoProperties) {
////        return new MongoTemplate(
////            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
////        );
////    }
//}
