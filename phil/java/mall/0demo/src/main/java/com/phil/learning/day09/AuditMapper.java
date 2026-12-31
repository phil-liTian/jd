package com.phil.learning.day09;

import org.apache.ibatis.annotations.*;

@Mapper
public interface AuditMapper {
    @Insert("INSERT INTO transfer_audit(message) VALUES(#{message})") int insert(String message);
    @Select("SELECT COUNT(*) FROM transfer_audit") long count();
    @Delete("DELETE FROM transfer_audit") int reset();
}
