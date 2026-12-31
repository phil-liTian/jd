import { MockMethod } from 'vite-plugin-mock';

// 维度数据
const dimensionData = [
  { item1: '2', item2: 86, item3: '0.26' },
  { item1: '3', item2: 129, item3: '0.39' },
  { item1: '4', item2: 172, item3: '0.52' },
  { item1: '5', item2: 215, item3: '0.65' },
  { item1: '6', item2: 258, item3: '0.78' },
  { item1: '7', item2: 301, item3: '0.91' },
  { item1: '8', item2: 344, item3: '1.04' },
  { item1: '9', item2: 387, item3: '1.17' },
  { item1: '10', item2: 430, item3: '1.30' },
];

// 场景列表模拟数据
const sceneListData = [
  {
    id: '59004df5697ef7c614777d48',
    scene: '周末促销活动',
    businessType: 4,
    businessTypeName: '商户店铺',
    creator: 'admin',
    updateTime: '2024-01-15 10:30:00',
    qrCodeStatus: 2,
  },
  {
    id: '59004df5697ef7c614777d49',
    scene: '停车场入口',
    businessType: 1,
    businessTypeName: '停车场',
    creator: 'zhangsan',
    updateTime: '2024-01-14 15:20:00',
    qrCodeStatus: 2,
  },
  {
    id: '59004df5697ef7c614777d50',
    scene: '免费WiFi',
    businessType: 2,
    businessTypeName: '场内WiFi',
    creator: 'lisi',
    updateTime: '2024-01-13 09:15:00',
    qrCodeStatus: 1,
  },
  {
    id: '59004df5697ef7c614777d51',
    scene: '春季海报',
    businessType: 3,
    businessTypeName: '场内海报',
    creator: 'wangwu',
    updateTime: '2024-01-12 16:45:00',
    qrCodeStatus: 0,
  },
  {
    id: '59004df5697ef7c614777d52',
    scene: '地推活动',
    businessType: 6,
    businessTypeName: '地推人员',
    creator: 'zhaoliu',
    updateTime: '2024-01-11 11:00:00',
    qrCodeStatus: 2,
  },
];

// 投放点列表模拟数据
const locationListData = [
  {
    id: 1,
    location: '一楼服务台',
    transferUrl: 'https://example.com/pqr/1',
    sceneID: '59004df5697ef7c614777d48',
  },
  {
    id: 2,
    location: '二楼扶梯口',
    transferUrl: 'https://example.com/pqr/2',
    sceneID: '59004df5697ef7c614777d48',
  },
  {
    id: 3,
    location: '三楼电梯厅',
    transferUrl: 'https://example.com/pqr/3',
    sceneID: '59004df5697ef7c614777d48',
  },
  {
    id: 4,
    location: '地下停车场出口',
    transferUrl: 'https://example.com/pqr/4',
    sceneID: '59004df5697ef7c614777d49',
  },
  {
    id: 5,
    location: '地下停车场入口',
    transferUrl: 'https://example.com/pqr/5',
    sceneID: '59004df5697ef7c614777d49',
  },
];

// 投放点修改日志模拟数据
const locationLogListData = [
  {
    locationID: 1,
    locationOld: '一楼服务台',
    location: '一楼总服务台',
    sceneID: '59004df5697ef7c614777d48',
    updator: 'admin',
    updateTime: '2024-01-10 14:30:00',
  },
  {
    locationID: 2,
    locationOld: '二楼扶梯',
    location: '二楼扶梯口',
    sceneID: '59004df5697ef7c614777d48',
    updator: 'zhangsan',
    updateTime: '2024-01-11 09:15:00',
  },
  {
    locationID: 3,
    locationOld: '三楼电梯',
    location: '三楼电梯厅',
    sceneID: '59004df5697ef7c614777d48',
    updator: 'lisi',
    updateTime: '2024-01-12 16:20:00',
  },
];

export default [
  // 场景列表
  {
    url: '/api-mock/mp/PQRCode/PQRSceneListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallId, keyword, businessType } = body;
      
      let filteredData = [...sceneListData];
      
      if (keyword && keyword.trim()) {
        filteredData = filteredData.filter(item => 
          item.scene.toLowerCase().includes(keyword.toLowerCase())
        );
      }
      
      if (businessType && businessType !== '0') {
        filteredData = filteredData.filter(item => 
          item.businessType === parseInt(businessType)
        );
      }
      
      return {
        m: 1,
        e: '',
        d: {
          data: filteredData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
  
  // 投放点列表
  {
    url: '/api-mock/mp/PQRCode/PQRLocationListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallId, sceneId, location } = body;
      
      let filteredData = [...locationListData];
      
      if (sceneId) {
        filteredData = filteredData.filter(item => item.sceneID === sceneId);
      }
      
      if (location && location.trim()) {
        filteredData = filteredData.filter(item => 
          item.location.toLowerCase().includes(location.toLowerCase())
        );
      }
      
      return {
        m: 1,
        e: '',
        d: {
          data: filteredData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
  
  // 投放点修改日志列表
  {
    url: '/api-mock/mp/PQRCode/PQRLocationLogListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, sceneID, keyword } = body;
      
      let filteredData = [...locationLogListData];
      
      if (sceneID) {
        filteredData = filteredData.filter(item => item.sceneID === sceneID);
      }
      
      if (keyword && keyword.trim()) {
        filteredData = filteredData.filter(item => 
          (item.locationOld && item.locationOld.toLowerCase().includes(keyword.toLowerCase())) ||
          (item.location && item.location.toLowerCase().includes(keyword.toLowerCase()))
        );
      }
      
      return {
        m: 1,
        e: '',
        d: {
          data: filteredData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];