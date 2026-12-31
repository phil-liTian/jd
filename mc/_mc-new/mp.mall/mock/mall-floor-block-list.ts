import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/FloorList',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      // 模拟楼层数据
      const mockFloorData = [
        { ID: 1, Name: '一楼', MallID: mallID || 10296 },
        { ID: 2, Name: '二楼', MallID: mallID || 10296 },
        { ID: 3, Name: '三楼', MallID: mallID || 10296 },
        { ID: 4, Name: '四楼', MallID: mallID || 10296 },
        { ID: 5, Name: '五楼', MallID: mallID || 10296 }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockFloorData,
          totalCount: mockFloorData.length,
          page: 1,
          pageSize: 50
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BlockList',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      // 模拟街区数据
      const mockBlockData = [
        { ID: 1, Name: 'A区', MallID: mallID || 10296 },
        { ID: 2, Name: 'B区', MallID: mallID || 10296 },
        { ID: 3, Name: 'C区', MallID: mallID || 10296 },
        { ID: 4, Name: 'D区', MallID: mallID || 10296 }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockBlockData,
          totalCount: mockBlockData.length,
          page: 1,
          pageSize: 50
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/GetBlockFloor',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, blockID } = body;

      // 根据街区ID返回楼层数据
      const mockFloorData = [
        { ID: 1, Name: '一楼' },
        { ID: 2, Name: '二楼' },
        { ID: 3, Name: '三楼' }
      ];

      return {
        success: true,
        r: mockFloorData
      };
    }
  }
] as MockMethod[];