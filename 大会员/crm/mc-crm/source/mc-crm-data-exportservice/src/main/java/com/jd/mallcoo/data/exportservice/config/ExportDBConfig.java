package com.jd.mallcoo.data.exportservice.config;

import com.baomidou.mybatisplus.annotation.DbType;
import com.baomidou.mybatisplus.core.MybatisConfiguration;
import com.baomidou.mybatisplus.extension.plugins.MybatisPlusInterceptor;
import com.baomidou.mybatisplus.extension.plugins.inner.PaginationInnerInterceptor;
import com.baomidou.mybatisplus.extension.spring.MybatisSqlSessionFactoryBean;
import com.jd.mallcoo.common.core.config.MobileInterceptor;
import com.zaxxer.hikari.HikariDataSource;
import org.apache.ibatis.plugin.Interceptor;
import org.apache.ibatis.session.SqlSessionFactory;
import org.apache.ibatis.type.JdbcType;
import org.apache.shardingsphere.api.config.masterslave.MasterSlaveRuleConfiguration;
import org.apache.shardingsphere.shardingjdbc.api.MasterSlaveDataSourceFactory;
import org.mybatis.spring.annotation.MapperScan;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.core.io.support.PathMatchingResourcePatternResolver;
import org.springframework.jdbc.datasource.DataSourceTransactionManager;

import javax.sql.DataSource;
import java.sql.SQLException;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Properties;

@Configuration
@MapperScan(basePackages = {"com.jd.mallcoo.data.exportservice.repository.dao"}, sqlSessionFactoryRef = "exportSqlSessionFactory")
public class ExportDBConfig {

    @Value("${crm.db.driver-class-name}")
    private String driverClassName;
    @Value("${crm.db.jdbcUrl}")
    private String jdbcUrl;

    @Value("${crm.db.username}")
    private String username;

    @Value("${crm.db.password}")
    private String password;

    @Value("${crm.db.slavejdbcUrl}")
    private String slavejdbcUrl;

    @Value("${crm.db.slaveusername}")
    private String slaveusername;

    @Value("${crm.db.slavepassword}")
    private String slavepassword;

    @Bean(name = "mainExportDS")
    public DataSource mainExportDS() throws Exception {
        HikariDataSource dataSource = new HikariDataSource();
        dataSource.setDriverClassName(this.driverClassName);
        dataSource.setJdbcUrl(this.jdbcUrl);
        dataSource.setUsername(this.username);
        dataSource.setPassword(this.password);
        dataSource.setConnectionTestQuery("SELECT 1");
        dataSource.setMinimumIdle(20);
        dataSource.setMaximumPoolSize(30);
        dataSource.setConnectionTimeout(30000);
        dataSource.setValidationTimeout(10000);
        return dataSource;
    }

    //第一个订单库
    @Bean(name = "slaveExportDS")
    public DataSource slaveExportDS() {
        HikariDataSource dataSource = new HikariDataSource();
        dataSource.setDriverClassName(this.driverClassName);
        dataSource.setJdbcUrl(this.slavejdbcUrl);
        dataSource.setUsername(this.slaveusername);
        dataSource.setPassword(this.slavepassword);
        dataSource.setConnectionTestQuery("SELECT 1");
        dataSource.setMinimumIdle(20);
        dataSource.setMaximumPoolSize(30);
        dataSource.setConnectionTimeout(30000);
        dataSource.setValidationTimeout(10000);
        return dataSource;
    }

    @Primary
    @Bean(name = "masterSlaveDS")
    public DataSource dataSource(@Qualifier("slaveExportDS") DataSource crmSlave01,
                                 @Qualifier("mainExportDS") DataSource crmMasterDB) throws SQLException {
        // 配置真实数据源
        Map<String, DataSource> dataSourceMap = new HashMap<>();
        dataSourceMap.put("mainExportDS", crmMasterDB);
        dataSourceMap.put("slaveExportDS", crmSlave01);
        MasterSlaveRuleConfiguration ruleConfig = new MasterSlaveRuleConfiguration("db-crm", "mainExportDS"
                , List.of("slaveExportDS"));

        Properties p = new Properties();
        p.setProperty("sql.show", "false");
        // 获取数据源对象
        DataSource dataSource = MasterSlaveDataSourceFactory.createDataSource(dataSourceMap, ruleConfig, p);
        return dataSource;
    }


    @Bean(name = "exportMybatisPlusInterceptor")
    public MybatisPlusInterceptor exportmybatisPlusInterceptor() {
        MybatisPlusInterceptor interceptor = new MybatisPlusInterceptor();
        PaginationInnerInterceptor paginationInnerInterceptor = new PaginationInnerInterceptor();
        paginationInnerInterceptor.setDbType(DbType.MYSQL);
        interceptor.addInnerInterceptor(paginationInnerInterceptor);
        return interceptor;
    }

    @Bean(name = "exportMobileInterceptor")
    public MobileInterceptor exportMobileInterceptor() {
        return new MobileInterceptor();
    }

    @Primary
    @Bean(name = "exportTransactionManager")
    public DataSourceTransactionManager exportTransactionManager(@Qualifier("masterSlaveDS") DataSource dataSource)
            throws Exception {
        return new DataSourceTransactionManager(dataSource);
    }

    @Primary
    @Bean(name = "exportSqlSessionFactory")
    public SqlSessionFactory exportSqlSessionFactory(@Qualifier("masterSlaveDS") DataSource dataSource) throws Exception {
        MybatisSqlSessionFactoryBean sqlSessionFactoryBean = new MybatisSqlSessionFactoryBean();
        sqlSessionFactoryBean.setDataSource(dataSource);
        MybatisConfiguration configuration = new MybatisConfiguration();
        configuration.setJdbcTypeForNull(JdbcType.NULL);
        configuration.setMapUnderscoreToCamelCase(true);
        configuration.setCacheEnabled(false);
        sqlSessionFactoryBean.setConfiguration(configuration);
        Interceptor[] plugins = {exportmybatisPlusInterceptor(), exportMobileInterceptor()};
        sqlSessionFactoryBean.setPlugins(plugins);

        PathMatchingResourcePatternResolver resolver = new PathMatchingResourcePatternResolver();
        sqlSessionFactoryBean.setMapperLocations(resolver.getResources("classpath*:mapper/*.xml"));

        return sqlSessionFactoryBean.getObject();
    }
}
