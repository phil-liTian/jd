import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Sysfunction/CommonSysfunctionInit',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body;
      
      // 模拟系统功能选项列表
      const optionList = [
        {
          MSysfunction: 1,
          Name: "活动",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 11,
              Name: "活动详情",
              OptionType: 6,
              JsEvent: null
            },
            {
              MSysfunction: 12,
              Name: "活动报名",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 2,
          Name: "优惠",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 21,
              Name: "优惠详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 3,
          Name: "团购",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 31,
              Name: "团购分类",
              OptionType: 4,
              JsEvent: null
            },
            {
              MSysfunction: 32,
              Name: "团购详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 4,
          Name: "商户",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 41,
              Name: "商户详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 5,
          Name: "影院",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 51,
              Name: "影院详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 6,
          Name: "礼品",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 61,
              Name: "礼品详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 7,
          Name: "商品",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 71,
              Name: "商品详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        },
        {
          MSysfunction: 231,
          Name: "客服",
          OptionType: 1,
          ChildrenList: [
            {
              MSysfunction: 2311,
              Name: "客服详情",
              OptionType: 6,
              JsEvent: null
            }
          ]
        }
      ];
      
      return {
        m: 1,
        e: "",
        d: {
          optionList: optionList
        }
      };
    },
  },
] as MockMethod[];