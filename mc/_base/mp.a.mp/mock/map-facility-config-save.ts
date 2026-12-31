import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Map/DoSaveFacilityConfig',
    method: 'post',
    response: ({ query, body }) => {
      const { ID, ClassID, Name, IconForSearch, IconForMap, IsDefault, mallID } = body;
      
      // 模拟保存操作
      console.log('保存设施配置:', {
        ID: ID || 0,
        ClassID,
        Name,
        IconForSearch,
        IconForMap,
        IsDefault,
        mallID
      });
      
      // 模拟保存成功
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          message: '保存成功',
          id: ID || Math.floor(Math.random() * 1000) + 1 // 返回新的ID或原ID
        },
      };
    },
  },
] as MockMethod[];