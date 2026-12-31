package com.jd.mallcoo.mp.config;

import com.baomidou.mybatisplus.core.MybatisConfiguration;
import com.baomidou.mybatisplus.extension.spring.MybatisSqlSessionFactoryBean;
import com.zaxxer.hikari.HikariDataSource;
import org.apache.ibatis.session.SqlSessionFactory;
import org.apache.ibatis.type.JdbcType;
import org.mybatis.spring.annotation.MapperScan;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.core.io.support.PathMatchingResourcePatternResolver;

import javax.sql.DataSource;

/** 只读 Doris 数据源配置。 */
@Configuration
@MapperScan(basePackages = "com.jd.mallcoo.mp.repository.doris",
        sqlSessionFactoryRef = "dorisSqlSessionFactory")
public class DorisConfig {
    @Value("${doris.datasource.driver-class-name}")
    private String driverClassName;
    @Value("${doris.datasource.url}")
    private String url;
    @Value("${doris.datasource.username}")
    private String username;
    @Value("${doris.datasource.password}")
    private String password;

    @Bean(name = "dorisDataSource")
    public DataSource dorisDataSource() {
        var dataSource = new HikariDataSource();
        dataSource.setDriverClassName(driverClassName);
        dataSource.setJdbcUrl(url);
        dataSource.setUsername(username);
        dataSource.setPassword(password);
        dataSource.setConnectionTestQuery("SELECT 1");
        dataSource.setMinimumIdle(1);
        dataSource.setMaximumPoolSize(10);
        dataSource.setConnectionTimeout(30000L);
        dataSource.setValidationTimeout(10000L);
        dataSource.setReadOnly(true);
        return dataSource;
    }

    @Bean(name = "dorisSqlSessionFactory")
    public SqlSessionFactory dorisSqlSessionFactory(
            @Qualifier("dorisDataSource") DataSource dataSource) throws Exception {
        var factoryBean = new MybatisSqlSessionFactoryBean();
        factoryBean.setDataSource(dataSource);
        var configuration = new MybatisConfiguration();
        configuration.setJdbcTypeForNull(JdbcType.NULL);
        configuration.setMapUnderscoreToCamelCase(true);
        configuration.setCacheEnabled(false);
        factoryBean.setConfiguration(configuration);
        var resolver = new PathMatchingResourcePatternResolver();
        factoryBean.setMapperLocations(resolver.getResources("classpath*:mapper/*.xml"));
        return factoryBean.getObject();
    }
}
