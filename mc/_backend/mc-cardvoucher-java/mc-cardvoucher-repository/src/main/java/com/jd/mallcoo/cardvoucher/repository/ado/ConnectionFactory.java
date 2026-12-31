//package com.jd.mallcoo.cardvoucher.repository.ado;
//
//import com.mysql.cj.jdbc.MysqlDataSource;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Component;
//
//import javax.annotation.PostConstruct;
//import javax.sql.DataSource;
//import java.sql.Connection;
//import java.sql.SQLException;
//
///**
// * 数据库连接工厂
// */
//@Component
//public class ConnectionFactory {
//
//    @Value("${spring.datasource.coupon-doris.url}")
//    private String jdbcUrl;
//
//    @Value("${spring.datasource.coupon-doris.username}")
//    private String username;
//
//    @Value("${spring.datasource.coupon-doris.password}")
//    private String password;
//
//    private static DataSource dataSource;
//
//    @PostConstruct
//    public void init() {
//        MysqlDataSource ds = new MysqlDataSource();
//        ds.setUrl(jdbcUrl);
//        ds.setUser(username);
//        ds.setPassword(password);
//        dataSource = ds;
//    }
//
//    /**
//     * 创建数据库连接
//     *
//     * @return 数据库连接
//     */
//    public static Connection createConnection() {
//        try {
//            Connection connection = dataSource.getConnection();
//            // 不做 use database 会报错：Current database is not set
//            connection.setCatalog(connection.getCatalog());
//            return connection;
//        } catch (SQLException e) {
//            throw new RuntimeException("Failed to create database connection", e);
//        }
//    }
//}
