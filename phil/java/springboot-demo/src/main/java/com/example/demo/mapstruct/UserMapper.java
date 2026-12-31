package com.example.demo.mapstruct;

import com.example.demo.entity.User;
import com.example.demo.vo.UserVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface UserMapper {
    UserVO toVO(User user);
    List<UserVO> toVOList(List<User> users);
}
