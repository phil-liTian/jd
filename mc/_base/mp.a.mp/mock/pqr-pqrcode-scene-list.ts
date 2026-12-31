import { MockMethod } from 'vite-plugin-mock';

// 维度数据 - 对应GetData()方法
const dimensionData = [
  { item1: '5', item2: 215, item3: '0.5-1.5' },
  { item1: '6', item2: 258, item3: '0.6-1.8' },
  { item1: '7', item2: 301, item3: '0.7-2.1' },
  { item1: '8', item2: 344, item3: '0.8-2.4' },
  { item1: '9', item2: 387, item3: '0.9-2.7' },
  { item1: '10', item2: 430, item3: '1.0-3.0' },
  { item1: '11', item2: 473, item3: '1.1-3.3' },
  { item1: '12', item2: 516, item3: '1.2-3.6' },
  { item1: '15', item2: 645, item3: '1.5-4.5' },
];

// 模拟场景列表数据
const mockSceneList = [
  {
    id: 1,
    sceneName: '停车场入口二维码',
    typeName: '停车场',
    status: 1,
    createTime: '2024-01-15 10:30:00',
  },
  {
    id: 2,
    sceneName: '场内免费WiFi',
    typeName: '场内WiFi',
    status: 1,
    createTime: '2024-01-16 14:20:00',
  },
  {
    id: 3,
    sceneName: '一楼宣传海报',
    typeName: '场内海报',
    status: 0,
    createTime: '2024-01-17 09:15:00',
  },
  {
    id: 4,
    sceneName: '美食区商户二维码',
    typeName: '商户店铺',
    status: 1,
    createTime: '2024-01-18 16:45:00',
  },
  {
    id: 5,
    sceneName: '春季促销推广',
    typeName: '其他',
    status: 0,
    createTime: '2024-01-19 11:00:00',
  },
  {
    id: 6,
    sceneName: '地推活动点位',
    typeName: '地推人员',
    status: 1,
    createTime: '2024-01-20 08:30:00',
  },
];

export default [
  {
    url: '/api-mock/mp/PQR/PQRCode/PQRSceneListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, keyword } = body;
      
      // 根据关键词过滤
      let filteredData = mockSceneList;
      if (keyword) {
        filteredData = mockSceneList.filter(item => 
          item.sceneName.toLowerCase().includes(keyword.toLowerCase())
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
  {
    url: '/api-mock/mp/PQR/PQRCode/PQRSceneListGetDimensionData',
    method: 'get',
    response: () => {
      return {
        m: 1,
        e: '',
        d: {
          dimensionData: dimensionData,
        },
      };
    },
  },
  {
    url: '/api-mock/mp/PQR/PQRCode/PQRSceneListLocationLog',
    method: 'post',
    response: ({ body }) => {
      const { sceneId } = body;
      
      // 模拟投放点变更记录
      const mockLogs = [
        {
          id: 1,
          locationCode: 'L001',
          oldName: '北门入口',
          newName: '北一门入口',
          operator: '张三',
          createTime: '2024-01-10 10:00:00',
        },
        {
          id: 2,
          locationCode: 'L002',
          oldName: '南门出口',
          newName: '南二门出口',
          operator: '李四',
          createTime: '2024-01-11 14:30:00',
        },
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: mockLogs,
          totalCount: mockLogs.length,
          page: 1,
          pageSize: 10,
        },
      };
    },
  },
] as MockMethod[];