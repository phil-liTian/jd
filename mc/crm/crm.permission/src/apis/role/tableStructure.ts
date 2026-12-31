/*
 * @Author: phil
 * @Date: 2026-01-04 11:36:02
 */
import { defHttp } from '../index';

/**
 * 获取应用列表
 * @returns 应用列表数据
 */
export function requestGetApplications() {
  return defHttp.post({
    url: '/api/pmsn/tableStructure/getApplications',
  });
}

/**
 * 获取CRM表详情
 * @param params 请求参数
 * @returns 表详情数据
 */
export function requestGetCrmTableDetail(params: {
  /** 应用类型编码 */
  appTypeCode: number;
  /** 表id */
  tableId: number;
}) {
  return defHttp.post({
    url: '/api/pmsn/tableStructure/getCrmTableDetail',
    data: params,
  });
}

export function requestGetAllOperator() {
  return defHttp.post({
    url: '/api/pmsn/operator/getAll',
  })
}

/**
 * 获取CRM表结构
 * @param params 请求参数
 * @returns 表结构数据
 */
export function requestGetCrmTableStructure(params: {
  /** 应用类型编码 */
  appTypeCode: number;
}) {
  return defHttp.post({
    url: '/api/pmsn/tableStructure/getCrmTableStructure',
    data: params,
  });
}

// 应用信息类型定义
export interface ApplicationInfo {
  /** 应用ID */
  appId: number;
  /** 应用名称 */
  appName: string;
  /** 应用编码 */
  appCode: string;
  /** 应用描述 */
  appDesc?: string;
}

// 表结构相关类型定义
export interface TableStructure {
  /** 表id */
  tableId: number;
  /** 表名称 */
  tableName?: string;
  /** 表描述 */
  tableDesc?: string;
  /** 字段列表 */
  fields?: TableField[];
  /** 应用类型编码 */
  appTypeCode?: number;
}

export interface TableField {
  /** 字段id */
  fieldId: number;
  /** 字段名称 */
  fieldName: string;
  /** 字段类型 */
  fieldType: string;
  /** 字段描述 */
  fieldDesc?: string;
  /** 是否必填 */
  required?: boolean;
  /** 字段长度 */
  length?: number;
  /** 默认值 */
  defaultValue?: string;
}
