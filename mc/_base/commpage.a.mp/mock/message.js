const game = {
  m: 1,
  d: [
    { Code: "5", Name: "幸运大转盘" },
    { Code: "6", Name: "盲盒" },
    { Code: "7", Name: "砸金蛋" },
    { Code: "8", Name: "扭蛋机" },
    { Code: "9", Name: "幸运摇一摇" },
    { Code: "10", Name: "幸运刮刮乐" },
    { Code: "11", Name: "幸运滚滚乐" }
  ],
  e: "成功"
};
const applist = {
  m: "1",
  e: "msg",
  d: [
    { appId: "wx324234243", name: "新天地" },
    { appId: "wx324234232", name: "吾悦广场" }
  ]
};
const category = {
  m: "1",
  e: "msg",
  d: [
    { firstName: "服务", secondId: 1, secondName: "dadfas" },
    { firstName: "服务2", secondId: 2, secondName: "dadfas2" }
  ]
};
const template = {
  m: "1",
  e: "msg",
  d: {
    list: [
      { tid: 1, title: 1111, keyWords: "dadfas111", categoryName: "服务111" },
      { tid: 2, title: 2222, keyWords: "dadfas222", categoryName: "服务2222" }
    ],
    totalCount: 0
  }
};
const privatetemplate = {
  m: "1",
  e: "msg",
  d: {
    list: [
      {
        template_id: 1,
        title: "订单发货通知",
        content: "{{自提人}}",
        example: "张三",
        primary_industry: "消费品",
        deputy_industry: "消费品2",
        category: "服务111"
      },
      {
        template_id: 2,
        title: "订单发货通知2",
        content: "{{自提人2}}",
        example: "张三2",
        primary_industry: "消费品2",
        deputy_industry: "消费品3",
        category: "服务111"
      }
    ],
    totalCount: 20
  }
};
const tpltemplate = {
  m: "1",
  e: "msg",
  d: {
    content: [
      {
        kid: 1,
        name: "头部消息",
        rule: "thing"
      },
      {
        kid: 2,
        name: "物品名称",
        rule: "thing"
      },
      {
        kid: 3,
        name: "订单号",
        rule: "number"
      },
      {
        kid: 4,
        name: "底部消息",
        rule: "number"
      }
    ],
    totalCount: 20
  }
};
const baseargs = {
  m: "1",
  e: "msg",
  d: [
    { name: "商品名称", desc: "机械键盘", label: "productName1", canSelect: true, type: 1 },
    { name: "自提点", desc: "肇家浜路", label: "productName2", canSelect: true, type: 2 },
    { name: "自提时间", desc: "2020-12", label: "productName3", canSelect: true, type: 2 },
    { name: "自提人", desc: "张三", label: "productName4", canSelect: true, type: 2 }
  ]
};

const eventargs = {
  m: "1",
  e: "msg",
  d: [
    {
      argName: "商品名称2",
      argDesc: "机械键盘1",
      argLabel: "1productName",
      argType: 1,
      ruleTypes: ["thing", "amount", "date"]
    },
    {
      argName: "自提点2",
      argDesc: "肇家浜路2",
      argLabel: "2productName",
      argType: 2,
      ruleTypes: ["thing", "amount"]
    },
    {
      argName: "自提时间2",
      argDesc: "2020-122",
      argLabel: "3productName",
      argType: 3,
      ruleTypes: ["thing"]
    },
    {
      argName: "自提人2",
      argDesc: "张三2",
      argLabel: "4productName",
      argType: 4,
      ruleTypes: ["date"]
    }
  ]
};

const channellist = {
  m: 1,
  e: "msg",
  d: [
    {
      label: "微信",
      remark: "用户需在微信内通过小程序或公众号H5登录后才可发送",
      options: [
        {
          value: "1",
          label: "微信小程序订阅消息",
          remark: "多用于节点服务项目；需用户主动订阅；触达率极高；需按模板配置内容"
        },
        {
          value: "2",
          label: "微信模板消息",
          remark: "关注公众号用户可收到消息；内容配置灵活；营销内容可能被微信封禁模板"
        }
      ]
    },
    {
      label: "运营商",
      remark: "通过手机号发送",
      options: [
        {
          value: "3",
          label: "短信",
          remark: "消息触达率高；发送产生费用"
        },
        {
          value: "4",
          label: "彩信",
          remark: "支持文字、图片、视频、音频多媒体内容，发送费用较高"
        }
      ]
    }
  ]
};

const tkeywords = {
  m: 1,
  e: "msg",
  d: {
    data: [
      {
        kid: 1,
        name: "物品名称",
        rule: "thing"
      },
      {
        kid: 2,
        name: "订单号",
        rule: "number"
      }
    ]
  }
};

const titlelist = {
  m: 1,
  e: "成功",
  d: {
    list: [
      {
        tid: 372,
        title: "预约提醒通知",
        type: 2,
        keywords: "预约内容,开始时间",
        usedEvent: "休闲娱乐",
        sceneDesc: "fdb",
        dataMap:
          '{"thing1":{"value":"{{curScore}}"},"time2":{"value":"{{scoreType}}{{changeRemark}}"}}'
      },
      {
        tid: 468,
        title: "电影出票成功通知",
        type: 2,
        keywords: "电影名称,影院名称,影院地址",
        usedEvent: "休闲娱乐",
        sceneDesc: "fdsds",
        dataMap:
          '{"thing1":{"value":"{{curScore}}"},"time2":{"value":"{{scoreType}}{{changeRemark}}"}}'
      }
    ],
    totalCount: 468,
    pageSize: 10,
    pageIndex: 1
  }
};

module.exports = [
  {
    url: "/template/getMiniPriTemp",
    type: "post",
    response: config => {
      return titlelist;
    }
  },
  {
    url: "/channel/getMiniAppList",
    type: "post",
    response: config => {
      return applist;
    }
  },
  {
    url: "/channel/getChannels",
    type: "post",
    response: config => {
      return channellist;
    }
  },
  {
    url: "/template/getCategorySet",
    type: "post",
    response: config => {
      return category;
    }
  },
  //获取订阅消息里的模板
  {
    url: "/template/getPubTemplateTitleList",
    type: "post",
    response: config => {
      return template;
    }
  },
  //获取模板消息里的模板
  {
    url: "/template/getAllPrivateTemplate",
    type: "post",
    response: config => {
      return privatetemplate;
    }
  },
  //获取基础参数
  {
    url: "/arg/getBaseEventArgs",
    type: "post",
    response: config => {
      return baseargs;
    }
  },
  //获取业务参数
  {
    url: "/arg/getArgByEventId",
    type: "post",
    response: config => {
      return eventargs;
    }
  },
  //获取订阅号单个模板内容
  {
    url: "/template/getPubTemplateKeyWordsById",
    type: "post",
    response: config => {
      return tkeywords;
    }
  },
  //获取模板消息单个模板内容
  {
    url: "/template/getSinglePrivateTemplate",
    type: "post",
    response: config => {
      return tpltemplate;
    }
  },
  {
    url: "/project/baselist/bygroup/exclude",
    type: "get",
    response: config => {
      return poolproject;
    }
  },
  {
    url: "/businesspool/update",
    type: "post",
    response: config => {
      return result;
    }
  },
  {
    url: "/setting/organizeproject",
    type: "get",
    response: config => {
      return groupinfo;
    }
  },
  {
    url: "/openconfig/page",
    type: "post",
    response: config => {
      return configlist;
    }
  },
  {
    url: "/openconfig/insert",
    type: "post",
    response: config => {
      return result;
    }
  },
  {
    url: "/openconfig/update",
    type: "post",
    response: config => {
      return result;
    }
  },
  {
    url: "/openconfig",
    type: "get",
    response: config => {
      return configdetail;
    }
  },
  {
    url: "/project/baselist/all",
    type: "get",
    response: config => {
      return allprojects;
    }
  },
  {
    url: "/smssenderconfig/page",
    type: "post",
    response: config => {
      return configlist;
    }
  },
  {
    url: "/smssenderconfig/insert",
    type: "post",
    response: config => {
      return result;
    }
  },
  {
    url: "/smssenderconfig/update",
    type: "post",
    response: config => {
      return result;
    }
  },
  {
    url: "/smssenderconfig",
    type: "get",
    response: config => {
      return configdetail;
    }
  }
];
