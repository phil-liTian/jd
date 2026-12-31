//package com.jd.mallcoo.crm.job.bizlog.config;
//
//import com.baomidou.mybatisplus.core.MybatisConfiguration;
//import com.baomidou.mybatisplus.extension.spring.MybatisSqlSessionFactoryBean;
//import com.zaxxer.hikari.HikariDataSource;
//import org.apache.ibatis.session.SqlSessionFactory;
//import org.apache.ibatis.type.JdbcType;
//import org.mybatis.spring.annotation.MapperScan;
//import org.springframework.beans.factory.annotation.Qualifier;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.context.annotation.Bean;
//import org.springframework.context.annotation.Configuration;
//import org.springframework.core.io.support.PathMatchingResourcePatternResolver;
//
//import javax.sql.DataSource;
//
//@Configuration
//@MapperScan(basePackages = {"com.jd.mallcoo.crm.job.bizlog.repository.dao"}, sqlSessionFactoryRef = "informationSchemaSqlSessionFactory")
//public class InformationSchemaDBConfig {
//
//    @Value("${informationSchema.db.driver-class-name}")
//    private String driverClassName;
//    @Value("${informationSchema.db.jdbcUrl}")
//    private String url;
//
//    @Value("${informationSchema.db.username}")
//    private String username;
//
//    @Value("${informationSchema.db.password}")
//    private String password;
//
//    @Bean(name = "informationSchemaDataSource")
//    public DataSource dataSource() throws Exception {
//        HikariDataSource dataSource = new HikariDataSource();
//        dataSource.setDriverClassName(this.driverClassName);
//        dataSource.setJdbcUrl(this.url);
//        dataSource.setUsername(this.username);
//        dataSource.setPassword(this.password);
//        dataSource.setConnectionTestQuery("SELECT 1");
//        dataSource.setMinimumIdle(2);
//        dataSource.setMaximumPoolSize(5);
//        return dataSource;
//    }
//
//    @Bean(name = "informationSchemaSqlSessionFactory")
//    public SqlSessionFactory sqlSessionFactory(@Qualifier("informationSchemaDataSource") DataSource dataSource) throws Exception {
//        MybatisSqlSessionFactoryBean sqlSessionFactoryBean = new MybatisSqlSessionFactoryBean();
////        SqlSessionFactoryBean sqlSessionFactoryBean = new SqlSessionFactoryBean();
//        sqlSessionFactoryBean.setDataSource(dataSource);
//        MybatisConfiguration configuration = new MybatisConfiguration();
//        configuration.setJdbcTypeForNull(JdbcType.NULL);
//        configuration.setMapUnderscoreToCamelCase(true);
//        configuration.setCacheEnabled(false);
//        sqlSessionFactoryBean.setConfiguration(configuration);
//
//        PathMatchingResourcePatternResolver resolver = new PathMatchingResourcePatternResolver();
//        sqlSessionFactoryBean.setMapperLocations(resolver.getResources("classpath*:mapper/*.xml"));
//        //sqlSessionFactoryBean.setConfigLocation(resolver.getResource("classpath*:mybatis-config.xml"));
//
//        return sqlSessionFactoryBean.getObject();
//    }
//}
