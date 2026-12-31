import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/BlockFloorConfigInit',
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
                FloorList: [
                  { ID: -1, Name: 'B1', Tag: '', IsHavePark: true, IsHaveShop: false },
                  { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
                  { ID: 1, Name: '2F', Tag: '', IsHavePark: false, IsHaveShop: true },
                  { ID: 2, Name: '3F', Tag: '', IsHavePark: false, IsHaveShop: true },
                ],
              },
              {
                ID: 2,
                Name: 'B区',
                Description: 'B区域-餐饮美食',
                FloorList: [
                  { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
                  { ID: 1, Name: '2F', Tag: '', IsHavePark: false, IsHaveShop: true },
                ],
              },
              {
                ID: 3,
                Name: 'C区',
                Description: 'C区域-休闲娱乐',
                FloorList: [
                  { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
                ],
              },
            ],
            FloorList: [
              { ID: -1, Name: 'B1' },
              { ID: 0, Name: '1F' },
              { ID: 1, Name: '2F' },
              { ID: 2, Name: '3F' },
              { ID: 3, Name: '4F' },
              { ID: 4, Name: '5F' },
            ],
          },
        },
      };
    },
  },
  {
    url: '/api-mock/mp/Mall/EditBlockFloorList',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID;
      const blockID = body.blockID;
      const floordata = body.floordata;

      if (!mallID) {
        return {
          success: false,
          err: '参数错误，不存在此项目',
        };
      }

      if (!blockID) {
        return {
          success: false,
          err: '街区不能为空',
        };
      }

      if (floordata) {
        try {
          const floorList = JSON.parse(floordata);
          // 模拟验证：检查名称是否重复
          const names = floorList.map((f: any) => f.Name);
          if (new Set(names).size < names.length) {
            return {
              success: false,
              err: '楼层不得重复',
            };
          }
        } catch (e) {
          return {
            success: false,
            err: '请按正确格式填写楼层信息',
          };
        }
      }

      return {
        success: true,
        err: '',
      };
    },
  },
  {
    url: '/api-mock/mp/Mall/GetBlockFloor',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID;
      const blockID = body.blockID;

      if (!mallID) {
        return {
          success: false,
          err: '参数错误',
        };
      }

      // 模拟返回不同街区的楼层数据
      const floorMap: Record<string, any[]> = {
        '1': [
          { ID: -1, Name: 'B1', Tag: '', IsHavePark: true, IsHaveShop: false },
          { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
          { ID: 1, Name: '2F', Tag: '', IsHavePark: false, IsHaveShop: true },
          { ID: 2, Name: '3F', Tag: '', IsHavePark: false, IsHaveShop: true },
        ],
        '2': [
          { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
          { ID: 1, Name: '2F', Tag: '', IsHavePark: false, IsHaveShop: true },
        ],
        '3': [
          { ID: 0, Name: '1F', Tag: '', IsHavePark: false, IsHaveShop: true },
        ],
      };

      return {
        success: true,
        err: '',
        r: floorMap[String(blockID)] || [],
      };
    },
  },
] as MockMethod[];