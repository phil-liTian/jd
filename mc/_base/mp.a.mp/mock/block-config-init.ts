import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/BlockConfigInit',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID || 10296;

      return {
        m: 1,
        e: '',
        d: {
          mall: {
            ID: parseInt(mallID),
            BlockList: [
              {
                ID: 1,
                Name: 'A区',
                Description: 'A区域-主力店',
              },
              {
                ID: 2,
                Name: 'B区',
                Description: 'B区域-餐饮美食',
              },
              {
                ID: 3,
                Name: 'C区',
                Description: 'C区域-休闲娱乐',
              },
            ],
          },
        },
      };
    },
  },
  {
    url: '/api-mock/mp/Mall/EditBlockList',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID;
      const blockdata = body.blockdata;

      if (!mallID) {
        return {
          success: false,
          err: '参数错误，不存在此项目',
        };
      }

      if (blockdata) {
        try {
          const blockList = JSON.parse(blockdata);
          // 模拟验证：检查ID是否重复
          const ids = blockList.map((b: any) => b.ID);
          if (new Set(ids).size < ids.length) {
            return {
              success: false,
              err: '街区ID不得重复',
            };
          }
          // 模拟验证：检查名称是否重复
          const names = blockList.map((b: any) => b.Name);
          if (new Set(names).size < names.length) {
            return {
              success: false,
              err: '街区名称不得重复',
            };
          }
        } catch (e) {
          return {
            success: false,
            err: '请按正确格式填写街区信息，街区ID必须是整数',
          };
        }
      }

      return {
        success: true,
        err: '',
      };
    },
  },
] as MockMethod[];