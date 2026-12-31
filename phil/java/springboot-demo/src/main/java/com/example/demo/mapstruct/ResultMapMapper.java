package com.example.demo.mapstruct;

import com.example.demo.entity.EmployeeWithProjects;
import com.example.demo.entity.EmployeeWithResume;
import com.example.demo.vo.EmployeeWithProjectsVO;
import com.example.demo.vo.EmployeeWithResumeVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface ResultMapMapper {
    EmployeeWithResumeVO toResumeVO(EmployeeWithResume e);
    List<EmployeeWithResumeVO> toResumeVOList(List<EmployeeWithResume> list);

    EmployeeWithProjectsVO toProjectsVO(EmployeeWithProjects e);
    List<EmployeeWithProjectsVO> toProjectsVOList(List<EmployeeWithProjects> list);
}
