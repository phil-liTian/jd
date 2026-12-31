package com.phil.learning.labs;

import java.sql.*;
import java.util.UUID;

/** 默认使用独立 H2；live 使用 MYSQL_URL。不要用 H2 结论推断 InnoDB 索引与锁。 */
public final class SqlLab {
    private SqlLab() { }
    public static String url(boolean live) {
        return live ? LabSupport.env("MYSQL_URL", "jdbc:mysql://127.0.0.1:13306/learning?useSSL=false&allowPublicKeyRetrieval=true&serverTimezone=UTC")
                : "jdbc:h2:mem:lab" + UUID.randomUUID().toString().replace("-", "") + ";MODE=MySQL;DB_CLOSE_DELAY=-1";
    }
    public static Connection connect(String url) throws SQLException {
        boolean mysql = url.startsWith("jdbc:mysql:");
        return DriverManager.getConnection(url, mysql ? LabSupport.env("MYSQL_USER", "learning") : "sa",
                mysql ? LabSupport.env("MYSQL_PASSWORD", "learning") : "");
    }
    public static void execute(Connection c, String sql, Object... args) throws SQLException {
        try (PreparedStatement p = c.prepareStatement(sql)) { bind(p, args); p.executeUpdate(); }
    }
    public static long scalar(Connection c, String sql, Object... args) throws SQLException {
        try (PreparedStatement p = c.prepareStatement(sql)) {
            bind(p, args); try (ResultSet r = p.executeQuery()) { r.next(); return r.getLong(1); }
        }
    }
    public static void print(Connection c, String sql, Object... args) throws SQLException {
        System.out.println("SQL: " + sql);
        try (PreparedStatement p = c.prepareStatement(sql)) {
            bind(p, args); try (ResultSet r = p.executeQuery()) {
                int columns = r.getMetaData().getColumnCount();
                while (r.next()) {
                    for (int i = 1; i <= columns; i++) System.out.print(r.getMetaData().getColumnLabel(i) + "=" + r.getString(i) + "  ");
                    System.out.println();
                }
            }
        }
    }
    private static void bind(PreparedStatement p, Object[] args) throws SQLException {
        for (int i = 0; i < args.length; i++) p.setObject(i + 1, args[i]);
    }
    /** 固定实验表的索引，只在缺失时创建，支持重复运行 live。 */
    public static void ensureIndex(Connection c,String name,String columns) throws SQLException {
        String table=c.getMetaData().getDatabaseProductName().equals("MySQL")?"lab_order":"LAB_ORDER";
        try(var r=c.getMetaData().getIndexInfo(c.getCatalog(),null,table,false,false)) {
            while(r.next())if(name.equalsIgnoreCase(r.getString("INDEX_NAME")))return;
        }
        execute(c,"CREATE INDEX "+name+" ON lab_order("+columns+")");
    }
    public static void seed(Connection c) throws SQLException {
        execute(c, "CREATE TABLE IF NOT EXISTS lab_order (id BIGINT PRIMARY KEY, user_id BIGINT NOT NULL, status VARCHAR(20) NOT NULL, amount_cents BIGINT NOT NULL, create_time TIMESTAMP NOT NULL)");
        execute(c, "CREATE TABLE IF NOT EXISTS lab_order_item (id BIGINT PRIMARY KEY, order_id BIGINT NOT NULL, product VARCHAR(50) NOT NULL, quantity INT NOT NULL, FOREIGN KEY(order_id) REFERENCES lab_order(id))");
        // 固定实验表，只首次填充；live 不清空任何已有数据。
        if (scalar(c, "SELECT COUNT(*) FROM lab_order") != 0) return;
        c.setAutoCommit(false);
        try (PreparedStatement p = c.prepareStatement("INSERT INTO lab_order VALUES (?, ?, ?, ?, ?)")) {
            for (int i = 1; i <= 2000; i++) {
                bind(p, new Object[]{i, (i % 10) + 1, i % 2 == 0 ? "PAID" : "NEW", i * 100L,
                        Timestamp.valueOf("2026-01-01 00:00:00").toLocalDateTime().plusMinutes(i)});
                p.addBatch();
            }
            p.executeBatch();
            execute(c, "INSERT INTO lab_order_item VALUES (1, 1, 'Java书', 2), (2, 1, '键盘', 1), (3, 2, '鼠标', 1)");
            c.commit();
        } catch (SQLException e) { c.rollback(); throw e; }
        finally { c.setAutoCommit(true); }
    }
}
