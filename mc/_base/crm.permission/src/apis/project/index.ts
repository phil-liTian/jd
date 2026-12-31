/*
 * @Author: phil
 * @Date: 2026-01-26 18:00:00
 */
import { defHttp } from '../index';

// 项目管理接口 - 获取项目列表
export const requestGetProjectList = data => {
  return defHttp.post({
    url: '/api/pmsn/project/getList',
    data,
  });
};

// 项目管理接口类型定义
export interface ProjectListParams {
  // 页码
  pageNum?: number;
  // 每页条数
  pageSize?: number;
  // 项目名称
  projectName?: string;
  // 项目状态
  status?: string;
  // 开始时间
  startTime?: string;
  // 结束时间
  endTime?: string;
}

export interface ProjectListItem {
  // 项目ID
  projectId: string;
  // 项目名称
  projectName: string;
  // 项目编码
  projectCode: string;
  // 项目状态
  status: string;
  // 项目负责人
  projectManager: string;
  // 项目描述
  description?: string;
  // 创建时间
  createTime: string;
  // 更新时间
  updateTime: string;
}

export interface ProjectListResponse {
  // 总条数
  total: number;
  // 项目列表
  list: ProjectListItem[];
  // 页码
  pageNum: number;
  // 每页条数
  pageSize: number;
}

export default {
  name: 'ProjectReq',
  requestGetProjectList,
};