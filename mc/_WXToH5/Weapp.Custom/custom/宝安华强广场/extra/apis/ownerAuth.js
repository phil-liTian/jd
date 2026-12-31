/*
 * @Author: JoyCode Agent
 * @Date: 2025-01-27 16:00:00
 * @LastEditors: JoyCode Agent
 * @LastEditTime: 2025-01-27 16:00:00
 * @FilePath: \Weapp.Custom\custom\宝安华强广场\extra\apis\ownerAuth.js
 * @Description: 业主认证相关API接口
 */
import instance from './instance'
import {customV3BaseUrl,customV3Options} from './apiConfig'

/**
 * @describe: 查询商场关联的小区列表
 * @user: JoyCode Agent
 * @date: 2025/01/27
 * @params: data[Object] => 请求参数 { MallID: number }
 * @return: Promise<Array> => 小区列表数据
 */
export const getCommunityList=data => instance(`${customV3BaseUrl}/BAHQOwner/getCommunityList`,data,false,customV3Options)

/**
 * @describe: 查询小区的楼栋|楼层|室号数据
 * @user: JoyCode Agent
 * @date: 2025/01/27
 * @params: data[Object] => 请求参数 { MallID: number, communityCode: string }
 * @return: Promise<Array> => 楼栋数据列表
 */
export const getCommunityBuildings=data => instance(`${customV3BaseUrl}/BAHQOwner/getCommunityBuildings`,data,false,customV3Options)

/**
 * @describe: 提交业主认证信息
 * @user: JoyCode Agent
 * @date: 2025/01/27
 * @params: data[Object] => 认证信息 {
 *   MallID: number,
 *   ownerName: string,
 *   ownerIDNumber: string,
 *   communityName: string,
 *   communityCode: string,
 *   buildingName: string,
 *   buildingCode: string,
 *   floor: string,
 *   roomNo: string,
 *   affixes: Array<string>
 * }
 * @return: Promise<number> => 认证记录ID
 */
export const submitOwnerVerifyInfo=data => instance(`${customV3BaseUrl}/BAHQOwner/submitOwnerVerifyInfo`,data,false,customV3Options)

/**
 * @describe: 查询个人最新一条业主认证信息
 * @user: JoyCode Agent
 * @date: 2025/01/27
 * @params: data[Object] => 请求参数 {}
 * @return: Promise<Object> => 认证信息详情
 */
export const getOwnerVerifyInfo=data => instance(`${customV3BaseUrl}/BAHQOwner/getOwnerVerifyInfo`,data,false,customV3Options)

/**
 * 业主认证状态枚举
 */
export const OWNER_VERIFY_STATUS={
  PENDING: 0, // 待审核
  APPROVED: 2, // 审核通过
  REJECTED: 1, // 审核拒绝
}

/**
 * 业主认证状态描述映射
 */
export const OWNER_VERIFY_STATUS_TEXT={
  [OWNER_VERIFY_STATUS.PENDING]: '待审核',
  [OWNER_VERIFY_STATUS.APPROVED]: '审核通过',
  [OWNER_VERIFY_STATUS.REJECTED]: '审核拒绝',
}