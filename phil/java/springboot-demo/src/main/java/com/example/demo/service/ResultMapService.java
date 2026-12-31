package com.example.demo.service;

import com.example.demo.entity.EmployeeWithProjects;
import com.example.demo.entity.EmployeeWithResume;

import java.util.List;

public interface ResultMapService {

    List<EmployeeWithResume> findAllWithResume();

    EmployeeWithResume findWithResumeById(Long id);

    List<EmployeeWithProjects> findAllWithProjects();

    EmployeeWithProjects findWithProjectsById(Long id);
}
