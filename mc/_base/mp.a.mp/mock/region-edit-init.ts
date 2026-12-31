import { MockMethod } from 'vite-plugin-mock';

export default [
  // RegionEdit 初始化接口
  {
    url: '/api-mock/mp/Region/RegionEditInit',
    method: 'post',
    response: ({ query, body }) => {
      const { regionId } = body;

      // 如果有regionId，说明是编辑模式
      if (regionId && regionId > 0) {
        // 模拟编辑数据
        return {
          m: 1,
          e: '',
          d: {
            title: '编辑区域数据',
            isAdd: 1,
            region: {
              id: 110100,
              name: '北京市',
              depth: 2,
              parentID: 110000,
              zipCode: '100000',
              hasDeveloped: true,
              isHot: true,
              status: 1,
              createTime: '2024-01-15 10:30:00',
              version: 2
            },
            RegionProvinceID: 110000,
            RegionCityID: 0,
            RegionProvinceName: '北京市',
            RegionCityName: ''
          }
        };
      } else {
        // 新增模式
        return {
          m: 1,
          e: '',
          d: {
            title: '新增区域数据',
            isAdd: 0,
            region: {
              id: 0,
              name: '',
              depth: 1,
              parentID: 0,
              zipCode: '',
              hasDeveloped: false,
              isHot: false,
              status: 1,
              createTime: '',
              version: 0
            },
            RegionProvinceID: 0,
            RegionCityID: 0,
            RegionProvinceName: '',
            RegionCityName: ''
          }
        };
      }
    }
  }
] as MockMethod[];