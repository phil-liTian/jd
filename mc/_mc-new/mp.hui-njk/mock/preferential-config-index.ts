/*
 * @Author: phil
 * @Date: 2026-03-11
 * @Description: 活动优惠配置列表 Mock 接口
 */
import { MockMethod } from 'vite-plugin-mock';

// 优惠配置列表数据
const preferentialConfigList = [
  {
    MallID: 10008,
    OrderRecord: 1,
    TypeName: '优惠券',
    RightName: '满100减20优惠券',
    RightTypeName: '满减优惠',
    Status: 1, // 1=启用, 0=禁用
    Href: '/a/hui/PpreferentialConfig/CouponDeduction?mallID=1',
  },
  {
    MallID: 10008,
    OrderRecord: 2,
    TypeName: '折扣券',
    RightName: '8折折扣券',
    RightTypeName: '折扣优惠',
    Status: 1,
    Href: '/a/hui/PpreferentialConfig/CouponDeduction?mallID=1',
  },
  {
    MallID: 1,
    OrderRecord: 3,
    TypeName: '积分兑换',
    RightName: '100积分兑换礼品',
    RightTypeName: '积分兑换',
    Status: 0,
    Href: '/a/hui/PpreferentialConfig/CouponDeduction?mallID=1',
  },
  {
    MallID: 1,
    OrderRecord: 4,
    TypeName: '会员权益',
    RightName: '会员专享折扣',
    RightTypeName: '会员优惠',
    Status: 1,
    Href: '/a/hui/PpreferentialConfig/CouponDeduction?mallID=1',
  },
  {
    MallID: 1,
    OrderRecord: 5,
    TypeName: '活动优惠',
    RightName: '春节活动优惠',
    RightTypeName: '节日优惠',
    Status: 0,
    Href: '/a/hui/PpreferentialConfig/CouponDeduction?mallID=1',
  },
];

// 状态字典
const statusDict = {
  0: '禁用',
  1: '启用',
};

// 状态样式映射
const statusCssMap = {
  0: 'label-danger',
  1: 'label-success',
};

export default [
  {
    url: '/a/hui/PpreferentialConfig/IndexView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, MallID = 1 } = body;
      
      // 过滤数据
      let filteredList = preferentialConfigList.filter(item => item.MallID === Number(MallID));
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredList.slice(startIndex, endIndex);
      
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: filteredList.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
  {
    url: '/a/hui/PpreferentialConfig/SetDiscountSet',
    method: 'post',
    response: ({ body }) => {
      const { MallID, OrderRecord, Status } = body;
      
      // 模拟更新状态
      const config = preferentialConfigList.find(item => 
        item.MallID === Number(MallID) && item.OrderRecord === Number(OrderRecord)
      );
      
      if (config) {
        config.Status = Status;
        return {
          code: 1,
          message: 'success',
        };
      } else {
        return {
          code: 0,
          message: '未找到配置项',
        };
      }
    },
  },
] as MockMethod[];