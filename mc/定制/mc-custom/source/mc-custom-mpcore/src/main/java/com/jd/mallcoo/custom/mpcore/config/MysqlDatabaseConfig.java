// package com.jd.mallcoo.custom.mpcore.config;

// import com.baomidou.mybatisplus.annotation.DbType;
// import com.baomidou.mybatisplus.core.MybatisConfiguration;
// import com.baomidou.mybatisplus.extension.plugins.MybatisPlusInterceptor;
// import com.baomidou.mybatisplus.extension.plugins.inner.PaginationInnerInterceptor;
// import com.baomidou.mybatisplus.extension.spring.MybatisSqlSessionFactoryBean;
// import com.zaxxer.hikari.HikariDataSource;
// import org.apache.ibatis.plugin.Interceptor;
// import org.apache.ibatis.session.SqlSessionFactory;
// import org.apache.ibatis.type.JdbcType;
// import org.mybatis.spring.annotation.MapperScan;
// import org.springframework.beans.factory.annotation.Qualifier;
// import org.springframework.beans.factory.annotation.Value;
// import org.springframework.context.annotation.Bean;
// import org.springframework.context.annotation.Configuration;
// import org.springframework.core.io.support.PathMatchingResourcePatternResolver;
// import org.springframework.jdbc.datasource.DataSourceTransactionManager;

// import javax.sql.DataSource;

// /**
//  * Mysql数据源配置
//  *
//  * @author mallcoo
//  */
// @Configuration
// @MapperScan(basePackages = {"com.jd.mallcoo.custom.mpcore.repository.mysql.mapper"}, sqlSessionFactoryRef = "sqlSessionFactory")
// public class MysqlDatabaseConfig {
//     @Value("${demo.db.driver-class-name}")
//     private String driverClassName;

//     @Value("${demo.db.jdbcUrl}")
//     private String jdbcUrl;

//     @Value("${demo.db.username}")
//     private String username;

//     @Value("${demo.db.password}")
//     private String password;

//     @Bean(name = "dataSource")
//     public DataSource dataSource() throws Exception {
//         HikariDataSource dataSource = new HikariDataSource();
//         dataSource.setDriverClassName(this.driverClassName);
//         dataSource.setJdbcUrl(this.jdbcUrl);
//         dataSource.setUsername(this.username);
//         dataSource.setPassword(this.password);
//         dataSource.setConnectionTestQuery("SELECT 1");
//         dataSource.setMinimumIdle(5);
//         dataSource.setMaximumPoolSize(20);
//         dataSource.setConnectionTimeout(30000);
//         dataSource.setValidationTimeout(10000);
//         return dataSource;

//     }

//     @Bean
//     public MybatisPlusInterceptor mybatisPlusInterceptor() {
//         MybatisPlusInterceptor interceptor = new MybatisPlusInterceptor();
//         PaginationInnerInterceptor paginationInnerInterceptor = new PaginationInnerInterceptor();
//         paginationInnerInterceptor.setDbType(DbType.MYSQL);
//         interceptor.addInnerInterceptor(paginationInnerInterceptor);
//         return interceptor;
//     }

//     @Bean(name = "transactionManager")
//     public DataSourceTransactionManager transactionManager(@Qualifier("dataSource") DataSource dataSource)
//             throws Exception {
//         return new DataSourceTransactionManager(dataSource);
//     }

//     @Bean(name = "sqlSessionFactory")
//     public SqlSessionFactory sqlSessionFactory(@Qualifier("dataSource") DataSource dataSource) throws Exception {
//         MybatisSqlSessionFactoryBean sqlSessionFactoryBean = new MybatisSqlSessionFactoryBean();
//         sqlSessionFactoryBean.setDataSource(dataSource);
//         MybatisConfiguration configuration = new MybatisConfiguration();
//         configuration.setJdbcTypeForNull(JdbcType.NULL);
//         configuration.setMapUnderscoreToCamelCase(true);
//         configuration.setCacheEnabled(false);
//         sqlSessionFactoryBean.setConfiguration(configuration);

//         Interceptor[] plugins = {mybatisPlusInterceptor()};
//         sqlSessionFactoryBean.setPlugins(plugins);

//         PathMatchingResourcePatternResolver resolver = new PathMatchingResourcePatternResolver();
//         sqlSessionFactoryBean.setMapperLocations(resolver.getResources("classpath*:mapper/*.xml"));

//         return sqlSessionFactoryBean.getObject();
//     }
// }
