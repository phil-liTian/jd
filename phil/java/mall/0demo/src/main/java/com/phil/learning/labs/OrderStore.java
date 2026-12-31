package com.phil.learning.labs;

import java.sql.*;
import java.util.*;

/** 订单+outbox 同事务，消费者用唯一事件ID去重；支持 H2 与 MySQL。 */
public final class OrderStore {
    public record Order(String id,String requestKey,long userId,long amount) { }
    public record Event(String id,String orderId) { }
    private final String url;
    public OrderStore(String url) throws SQLException {
        this.url=url;
        try(var c=SqlLab.connect(url)) {
            SqlLab.execute(c,"CREATE TABLE IF NOT EXISTS mini_order (id VARCHAR(50) PRIMARY KEY, request_key VARCHAR(100) NOT NULL UNIQUE, user_id BIGINT NOT NULL, amount BIGINT NOT NULL)");
            SqlLab.execute(c,"CREATE TABLE IF NOT EXISTS mini_outbox (event_id VARCHAR(50) PRIMARY KEY, order_id VARCHAR(50) NOT NULL, sent BOOLEAN NOT NULL DEFAULT FALSE)");
            SqlLab.execute(c,"CREATE TABLE IF NOT EXISTS mini_consumed (event_id VARCHAR(50) PRIMARY KEY)");
            SqlLab.execute(c,"CREATE TABLE IF NOT EXISTS mini_notice (event_id VARCHAR(50) PRIMARY KEY, message VARCHAR(200) NOT NULL)");
        }
    }
    public Order create(String key,long user,long amount) throws SQLException {
        LabSupport.check(key!=null&&!key.isBlank()&&key.length()<=100&&user>0&&amount>0,"非法下单参数");
        try(var c=SqlLab.connect(url)) {
            c.setAutoCommit(false);
            Order order=new Order(UUID.randomUUID().toString(),key,user,amount);
            try {
                SqlLab.execute(c,"INSERT INTO mini_order VALUES (?,?,?,?)",order.id(),key,user,amount);
                SqlLab.execute(c,"INSERT INTO mini_outbox VALUES (?,?,FALSE)",UUID.randomUUID().toString(),order.id());
                c.commit(); return order;
            } catch(SQLException e) {
                c.rollback();
                if(e.getSQLState()==null||!e.getSQLState().startsWith("23")) throw e;
                Order previous=find(key);
                if(previous==null) throw e;
                if(previous.userId()!=user||previous.amount()!=amount) throw new IllegalArgumentException("同一幂等键不能提交不同参数");
                return previous;
            }
        }
    }
    public Order find(String key) throws SQLException {
        try(var c=SqlLab.connect(url);var p=c.prepareStatement("SELECT * FROM mini_order WHERE request_key=?")) {
            p.setString(1,key);try(var r=p.executeQuery()) {return r.next()?new Order(r.getString("id"),key,r.getLong("user_id"),r.getLong("amount")):null;}
        }
    }
    public List<Event> pending() throws SQLException {
        try(var c=SqlLab.connect(url);var p=c.prepareStatement("SELECT event_id,order_id FROM mini_outbox WHERE sent=FALSE ORDER BY event_id");var r=p.executeQuery()) {
            List<Event> result=new ArrayList<>();while(r.next())result.add(new Event(r.getString(1),r.getString(2)));return result;
        }
    }
    public void markSent(String event) throws SQLException {
        try(var c=SqlLab.connect(url)){SqlLab.execute(c,"UPDATE mini_outbox SET sent=TRUE WHERE event_id=?",event);}
    }
    public boolean consume(Event event) throws SQLException {
        try(var c=SqlLab.connect(url)) {
            c.setAutoCommit(false);
            try {
                SqlLab.execute(c,"INSERT INTO mini_consumed VALUES (?)",event.id());
                SqlLab.execute(c,"INSERT INTO mini_notice VALUES (?,?)",event.id(),"订单通知："+event.orderId());
                c.commit();return true;
            } catch(SQLException e) {
                c.rollback();if(e.getSQLState()!=null&&e.getSQLState().startsWith("23"))return false;throw e;
            }
        }
    }
    public long orders() throws SQLException {try(var c=SqlLab.connect(url)){return SqlLab.scalar(c,"SELECT COUNT(*) FROM mini_order");}}
    public long notices() throws SQLException {try(var c=SqlLab.connect(url)){return SqlLab.scalar(c,"SELECT COUNT(*) FROM mini_notice");}}
}
