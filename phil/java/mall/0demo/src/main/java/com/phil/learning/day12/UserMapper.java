package com.phil.learning.day12;

import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import java.util.List;

@Mapper
public interface UserMapper {
    UserRow findById(long id);
    UserDetail findDetail(long id);
    List<UserRoleAssignment> findAssignments(long id);
    List<UserRow> findPage(@Param("keyword") String keyword, @Param("limit") int limit, @Param("offset") long offset);
    long count(String keyword);
    List<UserRow> findFiltered(String keyword);
    int insert(UserRow user);
    int update(UserRow user);
    int logicalDelete(long id);
}
