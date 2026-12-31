/**
 * @Author: phil
 * @Date: 2026-02-26 11:00:00
 * @Description: 活动列表mock接口
 */
import { MockMethod } from 'vite-plugin-mock';

// 生成模拟数据
const generateMockData = (pageIndex: number = 1, pageSize: number = 10): any[] => {
  const list: any = [];
  const startId = (pageIndex - 1) * pageSize + 1;
  
  for (let i = 0; i < pageSize; i++) {
    const id = startId + i;
    const status = Math.floor(Math.random() * 3); // 0: 未开始, 1: 进行中, 2: 已结束
    const categoryId = Math.floor(Math.random() * 5) + 1;
    const subCategoryId = Math.floor(Math.random() * 10) + 1;
    
    list.push({
      ID: id,
      Name: `活动名称 ${id}`,
      MallID: 1,
      CategoryID: categoryId,
      SubCategoryID: subCategoryId,
      CategoryName: `一级分类${categoryId}`,
      SubCategoryName: `二级分类${subCategoryId}`,
      UsedForType: 1,
      Status: status,
      StatusText: getStatusText(status),
      StartTime: '2026-01-01 00:00:00',
      EndTime: '2026-12-31 23:59:59',
      ShowStartTime: '2026-01-01 00:00:00',
      ShowEndTime: '2026-12-31 23:59:59',
      NotShowInList: Math.random() > 0.8,
      NotShowInListText: Math.random() > 0.8 ? '否' : '是',
      Rank: Math.floor(Math.random() * 100) + 1,
      Photo: `https://via.placeholder.com/300x200?text=Activity${id}`,
      Plane: Math.floor(Math.random() * 3),
      PlaneText: getPlaneText(Math.floor(Math.random() * 3)),
      Version: 1,
      CreateTime: '2026-01-01 10:00:00',
      UpdateTime: '2026-02-26 11:00:00',
      NeedSignup: Math.random() > 0.5,
      NeedSignupText: Math.random() > 0.5 ? '是' : '否',
      SessionType: Math.floor(Math.random() * 3) + 1,
      SessionTypeText: getSessionTypeText(Math.floor(Math.random() * 3) + 1),
      NeedAudit: Math.random() > 0.5,
      NeedAuditText: Math.random() > 0.5 ? '是' : '否',
      TimeRange: '2026-01-01 00:00:00 - 2026-12-31 23:59:59',
      DisplayTime: '2026-01-01 00:00:00 - 2026-12-31 23:59:59'
    });
  }
  
  return list;
};

// 获取状态文本
const getStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    0: '启用',
    1: '禁用',
    2: '-'
  };
  return statusMap[status] || '未知';
};

// 获取活动阶段文本
const getPlaneText = (plane: number): string => {
  const planeMap: Record<number, string> = {
    0: '即将开始',
    1: '进行中',
    2: '已结束'
  };
  return planeMap[plane] || '未知';
};

// 获取场次类型文本
const getSessionTypeText = (sessionType: number): string => {
  const sessionTypeMap: Record<number, string> = {
    1: '单场次',
    2: '多场次',
    3: '周期场次'
  };
  return sessionTypeMap[sessionType] || '未知';
};

export default [
  {
    url: '/a/hui/Promotion/MallPromListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, Name, Status, CategoryID, SubCategoryID } = body;
      
      // 生成总数据量
      const total = 156;
      
      // 生成当前页数据
      let list = generateMockData(pageIndex, pageSize, total);
      
      // 根据搜索条件过滤数据
      if (Name) {
        list = list.filter(item => item.Name.includes(Name));
      }
      if (Status !== undefined && Status !== null) {
        list = list.filter(item => item.Status === Status);
      }
      if (CategoryID) {
        list = list.filter(item => item.CategoryID === CategoryID);
      }
      if (SubCategoryID) {
        list = list.filter(item => item.SubCategoryID === SubCategoryID);
      }
      
      return {
        code: 0,
        m: 1,
        d: {
          data: list,
          totalCount: total,
          pageIndex: pageIndex,
          pageSize: pageSize
        },
        message: 'success'
      };
    },
  },
  {
    url: '/a/hui/Promotion/GetPromotionCategoryBySubID',
    method: 'post',
    response: ({ body }) => {
      const { mallid, categoryID, usedForType } = body;
      
      // 模拟二级分类数据
      const categories: any[] = [];
      for (let i = 1; i <= 10; i++) {
        categories.push({
          ID: i,
          Name: `二级分类${i}`,
          ParentID: categoryID || 1,
          Level: 2,
          Rank: i,
          UsedForType: usedForType || 1,
          NotShowInList: false,
          MallID: mallid || 1
        });
      }
      
      return {
        code: 0,
        m: 1,
        d: categories,
        message: 'success'
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeRank',
    method: 'post',
    response: (): any => {
      // const { id, rank } = body;
      
      return {
        code: 0,
        m: 1,
        d: true,
        message: '排序权重修改成功'
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeEnabledStatus',
    method: 'post',
    response: (): any => {
      // const { id, mallID } = body;
      
      return {
        code: 0,
        m: 1,
        d: true,
        message: '启用成功'
      };
    },
  },
  {
    url: '/a/hui/Promotion/ChangeDisabledStatus',
    method: 'post',
    response: (): any => {
      // const { id, mallID } = body;
      
      return {
        code: 0,
        m: 1,
        d: true,
        message: '禁用成功'
      };
    },
  },
  {
    url: '/a/hui/Promotion/DeletePromotion',
    method: 'post',
    response: (): any => {
      // const { id, mallID } = body;
      
      return {
        code: 0,
        m: 1,
        d: true,
        message: '删除成功'
      };
    },
  },
  {
    url: '/a/hui/Activity/BonusScalerEdit',
    method: 'post',
    response: (): any => {
      // const { mallId, scaler, amount } = body;
      
      return {
        code: 0,
        m: 1,
        d: true,
        message: '积分换算比例配置成功'
      };
    },
  },
  {
    url: '/a/hui/Activity/ExportActivityList',
    method: 'post',
    response: (): any => {
      // const { pageIndex = 1, pageSize = 10, groupID } = body;
      
      // 模拟导出成功
      return {
        code: 0,
        m: 1,
        d: {
          downloadUrl: '/download/activity_export_20260226.xlsx',
          filename: '活动列表_20260226.xlsx'
        },
        message: '导出成功'
      };
    },
  },
] as MockMethod[];