/*
 * @Author: phil
 * @Date: 2026-02-28 11:27:00
 * @Description: 活动/优惠列表 Mock 接口
 */
import { MockMethod } from 'vite-plugin-mock';

// UsedForType: 1=活动, 2=优惠
// SessionType: 1=单场次, 2=多场次, 3=周期性
// Status: 0=已结束, 1=进行中, 2=即将开始
// StatusEnum: 0=已结束, 1=进行中, 2=即将开始, 99=已删除

// Category mock data
const categoryList = [
  { ID: 1, Name: '节日活动', Level: 1, ParentID: 0, NotShowInList: false, Rank: 100 },
  { ID: 2, Name: '春节', Level: 2, ParentID: 1, NotShowInList: false, Rank: 90 },
  { ID: 3, Name: '亲子活动', Level: 1, ParentID: 0, NotShowInList: false, Rank: 80 },
  { ID: 4, Name: 'DIY', Level: 2, ParentID: 3, NotShowInList: false, Rank: 70 },
  { ID: 5, Name: '折扣优惠', Level: 1, ParentID: 0, NotShowInList: false, Rank: 60 },
  { ID: 6, Name: '品牌折扣', Level: 2, ParentID: 5, NotShowInList: false, Rank: 50 },
  { ID: 7, Name: '会员权益', Level: 1, ParentID: 0, NotShowInList: false, Rank: 40 },
  { ID: 8, Name: '会员优惠', Level: 2, ParentID: 7, NotShowInList: false, Rank: 30 },
];

const statusDict = {
  0: '已结束',
  1: '进行中',
  2: '即将开始',
  99: '已删除',
};

const memberCardList = [
  { ID: 1, Title: '普通会员卡', CardLevel: 1, LevelName: '普通会员' },
  { ID: 2, Title: '银卡会员', CardLevel: 2, LevelName: '银卡会员' },
  { ID: 3, Title: '金卡会员', CardLevel: 3, LevelName: '金卡会员' },
];

const memberCardLevels = [
  { ID: 1, CardLevelName: '普通会员' },
  { ID: 2, CardLevelName: '银卡会员' },
  { ID: 3, CardLevelName: '金卡会员' },
];

const signFieldList = [
  {
    ID: 1,
    Desc: '姓名',
    Type: 1,
    PlaceHolder: '请输入姓名',
    MinLength: 0,
    MaxLength: 20,
    Rank: 1,
    IsChecked: false,
    FieldSource: 2,
    Status: 1,
  },
  {
    ID: 2,
    Desc: '手机号',
    Type: 9,
    PlaceHolder: '请输入手机号',
    MinLength: 11,
    MaxLength: 11,
    Rank: 2,
    IsChecked: false,
    FieldSource: 2,
    Status: 1,
  },
];

const signFieldPreset = [
  { ID: 1, Desc: '姓名', Icon: '', Type: 1 },
  { ID: 2, Desc: '手机号', Icon: '', Type: 9 },
  { ID: 3, Desc: '性别', Icon: '', Type: 4 },
  { ID: 4, Desc: '年龄', Icon: '', Type: 9 },
];

// 领取记录列表数据
const receiveList = [
  {
    OrderID: 'ORD20260228001',
    PromotionName: '春节促销活动优惠券',
    UserName: '张三',
    UserMobile: '13800138000',
    CVRName: '满100减20优惠券',
    ReceiveTime: '2026-02-28T10:30:00',
    ReceiveStatus: 2, // Success
    ReceiveStatusStr: '领取成功',
    ErrMess: '',
  },
  {
    OrderID: 'ORD20260228002',
    PromotionName: '春节促销活动优惠券',
    UserName: '李四',
    UserMobile: '13800138001',
    CVRName: '满200减50优惠券',
    ReceiveTime: '2026-02-28T11:20:00',
    ReceiveStatus: 1, // Executing
    ReceiveStatusStr: '领取中',
    ErrMess: '',
  },
  {
    OrderID: 'ORD20260228003',
    PromotionName: '周末亲子DIY活动',
    UserName: '王五',
    UserMobile: '13900139002',
    CVRName: 'DIY体验券',
    ReceiveTime: '2026-02-28T14:15:00',
    ReceiveStatus: 3, // Failure
    ReceiveStatusStr: '领取失败',
    ErrMess: '库存不足',
  },
  {
    OrderID: 'ORD20260228004',
    PromotionName: '会员专享优惠',
    UserName: '赵六',
    UserMobile: '13700137003',
    CVRName: '会员折扣券',
    ReceiveTime: '2026-02-28T16:45:00',
    ReceiveStatus: 2,
    ReceiveStatusStr: '领取成功',
    ErrMess: '',
  },
];

 export default [
  {
    url: '/api/promotion/category/list',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        data: categoryList,
      };
    },
  },
  {
    url: '/api/promotion/category/sub',
    method: 'post',
    response: ({ body }) => {
      const { mallid, categoryID, usedForType } = body;
      const subCategories = categoryList.filter(cat => cat.ParentID === Number(categoryID));
      return {
        success: true,
        list: subCategories,
      };
    },
  },
  {
    url: '/api/promotion/category/tree',
    method: 'post',
    response: ({ body }) => {
      const { mallId, usedForType } = body;
      const treeData = categoryList.map(cat => ({
        id: String(cat.ID),
        text: cat.Name,
        parent: cat.ParentID === 0 ? '#' : String(cat.ParentID),
        children: cat.Level === 1 ? categoryList.filter(c => c.ParentID === cat.ID).map(c => ({ id: String(c.ID), text: c.Name })) : undefined,
      }));
      return {
        success: true,
        data: treeData,
      };
    },
  },
  {
    url: '/api/promotion/category/detail',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID } = body;
      const category = categoryList.find(cat => cat.ID === Number(id));
      return {
        success: true,
        data: category,
      };
    },
  },
  {
    url: '/api/promotion/category/save',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/api/promotion/category/update-parent',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/api/promotion/category/delete',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID } = body;
      return {
        success: true,
      };
    },
  },
  {
    url: '/api/promotion/category/check',
    method: 'post',
    response: ({ body }) => {
      const { usedForType, categoryID, parentCategoryID } = body;
      return {
        success: true,
        hasPromotion: false,
        promIDList: '',
      };
    },
  },
  {
    url: '/api/promotion/status/dict',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        data: statusDict,
      };
    },
  },
  {
    url: '/a/hui/Promotion/MallPromListView',
    method: 'post',
    response: ({ query, body }) => {
      const listData = [
        {
          ID: 1001,
          Name: '春节促销活动',
          CategoryName: '节日活动',
          SubCategoryName: '春节',
          NotShowInList: false,
          StartTime: '2026-01-20 00:00:00',
          EndTime: '2026-02-10 23:59:59',
          ShowStartTime: '2026-01-15 00:00:00',
          ShowEndTime: '2026-02-15 23:59:59',
          IsNeedSign: true,
          SessionType: 1,
          SessionTypeName: '单场次',
          IsAudit: true,
          UpdateTime: '2026-02-01 10:30:00',
          Updator: '张三',
          Creator: '李四',
          Status: 1,
          StatusName: '进行中',
          Rank: 100,
          MallID: 1,
          UsedForType: 1,
          Version: 2,
        },
        {
          ID: 1002,
          Name: '周末亲子DIY活动',
          CategoryName: '亲子活动',
          SubCategoryName: 'DIY',
          NotShowInList: false,
          StartTime: '2026-02-28 14:00:00',
          EndTime: '2026-02-28 18:00:00',
          ShowStartTime: '2026-02-25 00:00:00',
          ShowEndTime: '2026-02-28 12:00:00',
          IsNeedSign: true,
          SessionType: 1,
          SessionTypeName: '单场次',
          IsAudit: false,
          UpdateTime: '2026-02-26 09:15:00',
          Updator: '王五',
          Creator: '赵六',
          Status: 1,
          StatusName: '进行中',
          Rank: 90,
          MallID: 1,
          UsedForType: 1,
          Version: 2,
        },
      ];
      return {
        success: true,
        d: {
          data: listData,
          totalCount: listData.length,
        },
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeEnabledStatus',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeDisabledStatus',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Promotion/DeletePromotion',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Activity/ExportActivityList',
    method: 'post',
    response: () => {
      return {
        success: true,
        message: '导出成功',
        downloadUrl: '#',
      };
    },
  },
  {
    url: '/api/promotion/list',
    method: 'get',
    response: ({ query }) => {
      const {
        mallID = 1,
        groupID = 1,
        usedForType = 1,
        CategoryID = '',
        SubCategoryID = '',
        NotShowInList = '',
        StartTime = '',
        EndTime = '',
        Name = '',
        ID = '',
        Status = '',
        Plane = '',
        SessionType = '',
        page = 1,
        pageSize = 20,
        sortFiled = '',
        sortDirection = '',
      } = query;

      const list = [
        {
          ID: 1001,
          Name: '春节促销活动',
          CategoryName: '节日活动',
          SubCategoryName: '春节',
          NotShowInList: false,
          StartTime: '2026-01-20 00:00:00',
          EndTime: '2026-02-10 23:59:59',
          ShowStartTime: '2026-01-15 00:00:00',
          ShowEndTime: '2026-02-15 23:59:59',
          IsNeedSign: true,
          SessionType: 1,
          IsAudit: true,
          UpdateTime: '2026-02-01 10:30:00',
          Updator: '张三',
          Creator: '李四',
          Status: 1,
          Rank: 100,
          MallID: Number(mallID),
          UsedForType: Number(usedForType),
          Version: 2,
        },
        {
          ID: 1002,
          Name: '周末亲子DIY活动',
          CategoryName: '亲子活动',
          SubCategoryName: 'DIY',
          NotShowInList: false,
          StartTime: '2026-02-28 14:00:00',
          EndTime: '2026-02-28 18:00:00',
          ShowStartTime: '2026-02-25 00:00:00',
          ShowEndTime: '2026-02-28 12:00:00',
          IsNeedSign: true,
          SessionType: 1,
          IsAudit: false,
          UpdateTime: '2026-02-26 09:15:00',
          Updator: '王五',
          Creator: '赵六',
          Status: 1,
          Rank: 90,
          MallID: Number(mallID),
          UsedForType: Number(usedForType),
          Version: 2,
        },
        {
          ID: 1003,
          Name: '品牌折扣周',
          CategoryName: '折扣优惠',
          SubCategoryName: '品牌折扣',
          NotShowInList: false,
          StartTime: '2026-03-01 00:00:00',
          EndTime: '2026-03-07 23:59:59',
          ShowStartTime: '2026-02-28 00:00:00',
          ShowEndTime: '2026-03-08 00:00:00',
          IsNeedSign: false,
          SessionType: 0,
          IsAudit: false,
          UpdateTime: '2026-02-20 15:45:00',
          Updator: '',
          Creator: '管理员',
          Status: 2, // 进行中
          Rank: 80,
          MallID: Number(mallID),
          UsedForType: Number(usedForType),
          Version: 2,
        },
        {
          ID: 1004,
          Name: '会员专享优惠',
          CategoryName: '会员权益',
          SubCategoryName: '会员优惠',
          NotShowInList: true,
          StartTime: '2026-02-01 00:00:00',
          EndTime: '2026-02-28 23:59:59',
          ShowStartTime: '2026-01-30 00:00:00',
          ShowEndTime: '2026-03-01 00:00:00',
          IsNeedSign: false,
          SessionType: 0,
          IsAudit: false,
          UpdateTime: '2026-02-01 08:20:00',
          Updator: '',
          Creator: '运营部',
          Status: 0,
          Rank: 70,
          MallID: Number(mallID),
          UsedForType: Number(usedForType),
          Version: 2,
        },
        {
          ID: 1005,
          Name: '儿童节主题活动',
          CategoryName: '节日活动',
          SubCategoryName: '儿童节',
          NotShowInList: false,
          StartTime: '2026-06-01 00:00:00',
          EndTime: '2026-06-03 23:59:59',
          ShowStartTime: '2026-05-25 00:00:00',
          ShowEndTime: '2026-06-05 23:59:59',
          IsNeedSign: true,
          SessionType: 2,
          IsAudit: true,
          UpdateTime: '2026-02-10 16:30:00',
          Updator: '管理员',
          Creator: '市场部',
          Status: 0,
          Rank: 60,
          MallID: Number(mallID),
          UsedForType: Number(usedForType),
          Version: 2,
        },
      ];

      const startIndex = (page - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = list.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        data: {
          list: pageData,
          total: list.length,
          page: Number(page),
          pageSize: Number(pageSize),
          sortFiled: sortFiled,
          sortDirection: sortDirection,
        },
      };
    },
  },
  {
    url: '/api/promotion/status',
    method: 'post',
    response: ({ body }) => {
      return {
        code: 0,
        message: '状态更新成功',
        data: null,
      };
    },
  },
  {
    url: '/api/promotion/rank',
    method: 'post',
    response: ({ body }) => {
      return {
        code: 0,
        message: '排序更新成功',
        data: null,
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeRank',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Activity/BonusScalerEdit',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  // 领取记录列表视图 - 返回HTML片段
  {
    url: '/a/hui/promotion/ReceiveListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10 } = body || {};
      
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = receiveList.slice(startIndex, endIndex);
      
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: receiveList.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
  {
    url: '/a/hui/promotion/ExportReceiveList',
    method: 'post',
    response: () => {
      return {
        success: true,
        message: '导出成功',
        downloadUrl: '#',
      };
    },
  },
  {
    url: '/a/hui/Promotion/PromotionSignFieldListView1',
    method: 'post',
    response: ({ query, body }) => {
      return {
        success: true,
        data: signFieldList,
      };
    },
  },
  {
    url: '/a/hui/Promotion/PromotionSignFieldChangeStatus',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Promotion/PromotionSignFieldGetData',
    method: 'post',
    response: ({ body }) => {
      const { id } = body;
      const field = signFieldList.find(f => f.ID === Number(id));
      return {
        success: true,
        data: field,
        dictdata: [],
      };
    },
  },
  {
    url: '/a/hui/Promotion/PromotionSignFieldDoEdit',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Promotion/GetWriteRIIInfoPreset',
    method: 'post',
    response: () => {
      return {
        d: signFieldPreset,
      };
    },
  },
  {
    url: '/a/hui/Promotion/AddWriteRIIInfoPreset',
    method: 'post',
    response: () => {
      return {
        success: true,
      };
    },
  },
  {
    url: '/a/hui/Promotion/GetMemberCard',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body;
      return {
        success: true,
        data: memberCardList,
        cardLevels: memberCardLevels,
        isHasVip: true,
      };
    },
  },
] as MockMethod[];
