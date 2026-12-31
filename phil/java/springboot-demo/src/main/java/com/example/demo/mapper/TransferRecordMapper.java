package com.example.demo.mapper;

import com.example.demo.entity.TransferRecord;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Options;

@Mapper
public interface TransferRecordMapper {

    @Insert("INSERT INTO transfer_record(from_id, to_id, amount) VALUES(#{fromId}, #{toId}, #{amount})")
    @Options(useGeneratedKeys = true, keyProperty = "id")
    int insert(TransferRecord record);
}
