import { MockMethod } from 'vite-plugin-mock';

// PQR业务类型字典
const PQRBusinessTypeDict = {
  1: '团购',
  2: '营销活动',
  3: '自有品牌',
  4: '其他'
};

// 活动类型字典
const ActivityTypeDict = {
  1: '秒杀',
  2: '团购',
  3: '优惠券',
  4: '满减'
};

// 模拟扫码记录数据
const mockScanRecordData = [
  {
    locationID: 1001,
    location: '一楼入口',
    statisticType: 1,
    createTime: '2024-05-10 10:30:00',
    scene: '周末促销活动',
    businessType: 1,
    businessTypeDesc: PQRBusinessTypeDict[1],
    activityType: 1,
    activityTypeDesc: ActivityTypeDict[1],
    isFirstTime: true,
    openID: 'oWxGxxxxxxxxxxxxxxxxx',
    miniProgramOpenID: 'oAbcxxxxxxxxxxxxxxxxx'
  },
  {
    locationID: 1002,
    location: '二楼女装区',
    statisticType: 2,
    createTime: '2024-05-10 11:15:00',
    scene: '新品发布会',
    businessType: 2,
    businessTypeDesc: PQRBusinessTypeDict[2],
    activityType: 2,
    activityTypeDesc: ActivityTypeDict[2],
    isFirstTime: false,
    openID: 'oWxGyyyyyyyyyyyyyyyyy',
    miniProgramOpenID: 'oAbcyyyyyyyyyyyyyyyyy'
  },
  {
    locationID: 1003,
    location: '地下停车场出口',
    statisticType: 1,
    createTime: '2024-05-10 14:20:00',
    scene: '停车优惠',
    businessType: 4,
    businessTypeDesc: PQRBusinessTypeDict[4],
    activityType: null,
    activityTypeDesc: '',
    isFirstTime: true,
    openID: 'oWxGzzzzzzzzzzzzzzz',
    miniProgramOpenID: 'oAbczzzzzzzzzzzzzzz'
  },
  {
    locationID: 1004,
    location: '超市收银台',
    statisticType: 2,
    createTime: '2024-05-10 15:45:00',
    scene: '会员积分活动',
    businessType: 3,
    businessTypeDesc: PQRBusinessTypeDict[3],
    activityType: 3,
    activityTypeDesc: ActivityTypeDict[3],
    isFirstTime: true,
    openID: 'oWxGaaaaaaaaaaaaaaa',
    miniProgramOpenID: 'oAbcaaaaaaaaaaaaaaa'
  },
  {
    locationID: 1005,
    location: '餐饮区入口',
    statisticType: 1,
    createTime: '2024-05-10 17:00:00',
    scene: '美食节活动',
    businessType: 1,
    businessTypeDesc: PQRBusinessTypeDict[1],
    activityType: 4,
    activityTypeDesc: ActivityTypeDict[4],
    isFirstTime: false,
    openID: 'oWxGbbbbbbbbbbbbbbb',
    miniProgramOpenID: 'oAbcbbbbbbbbbbbbbbb'
  }
];

export default [
  {
    url: '/api-mock/mp/PQRCode/PQRScanRecordListView',
    method: 'post',
    response: ({ query, body }) => {
      const { 
        pageIndex = 1, 
        pageSize = 10, 
        mallID, 
        startTime, 
        endTime, 
        scene, 
        location, 
        businessType, 
        statisticType 
      } = body;
      
      // 简单过滤模拟数据
      let filteredData = [...mockScanRecordData];
      
      if (scene) {
        filteredData = filteredData.filter(item => 
          item.scene.includes(scene)
        );
      }
      
      if (location) {
        filteredData = filteredData.filter(item => 
          item.location.includes(location)
        );
      }
      
      if (businessType) {
        filteredData = filteredData.filter(item => 
          item.businessType === parseInt(businessType)
        );
      }
      
      if (statisticType) {
        filteredData = filteredData.filter(item => 
          item.statisticType === parseInt(statisticType)
        );
      }
      
      // 分页处理
      const start = (pageIndex - 1) * pageSize;
      const end = start + pageSize;
      const pageData = filteredData.slice(start, end);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  },
  {
    url: '/api-mock/mp/PQRCode/ExportPQRScanRecordData',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, startTime, endTime, scene, location, businessType, statisticType } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          message: '任务创建成功，请稍后至下载列表页查看'
        }
      };
    }
  }
] as MockMethod[];