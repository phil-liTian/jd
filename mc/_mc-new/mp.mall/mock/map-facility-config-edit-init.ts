import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Map/FacilityConfigEditInit',
    method: 'get',
    response: ({ query, body }) => {
      const { mallID, id } = body;
      
      // 模拟编辑页面初始化数据
      let facility = null;
      
      if (id && id > 0) {
        // 编辑模式 - 返回现有数据
        facility = {
          ID: parseInt(id),
          ClassID: 'facility_001',
          Name: '停车场',
          IconForSearch: '//i1.mallcoo.cn/sp_mall/parking_60x60_2_0_0.png',
          IconForMap: '//i1.mallcoo.cn/sp_mall/parking_map_60x60_2_0_0.png',
          IsDefault: true
        };
      } else {
        // 新增模式 - 返回空对象
        facility = {
          ID: 0,
          ClassID: '',
          Name: '',
          IconForSearch: '',
          IconForMap: '',
          IsDefault: false
        };
      }
      
      return {
        m: 1,
        e: '',
        d: {
          ID: facility.ID,
          MallID: mallID || 10296,
          facility: facility
        },
      };
    },
  },
] as MockMethod[];