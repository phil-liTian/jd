const list = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          name: "王小虎2",
          businessType: "",
          groupId: "",
          groupName: "",
          bizStatus: "1",
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "32" },
            { id: 3, name: "3456" },
            { id: 3, name: "34563" },
          ],
        },
        {
          id: "2",
          name: "王小虎1",
          businessType: "",
          groupId: "",
          groupName: "",
          bizStatus: "2",
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "34" },
            { id: 3, name: "3256" },
          ],
        },
      ],
      totalCount: 50,
      pageIndex: 1,
      pageSize: 10,
    },
    msg: "",
  },
};
const projectOptions = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: "1",
        name: "王小虎2",
      },
      {
        id: "2",
        name: "王小虎1",
      },
    ],
    msg: "",
  },
};
const memberDetail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      id: "1",
      name: "业务池名称	",
      projects: [
        {
          id: "1",
          name: "王小虎2",
        },
        {
          id: "2",
          name: "王小虎1",
        },
      ],
    },
    msg: "",
  },
};
const memberSet = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      id: "1",
      businessPoolId: "1",
      businessPoolName: "会员池名称",
      fiscalStartMonth: 12,
      cardnoPre: "",
      cardnoLength: "",
      isCardnoDefault: 1,
      isAutoUpgrade: 1,
      isDegradeCalculate: 1,
      isAutoDegrade: 0,
      projects: [
        {
          id: "1",
          name: "王小虎2",
        },
        {
          id: "2",
          name: "王小虎1",
        },
      ],
    },
    msg: "",
  },
};
const cardLevelList1 = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: 123,
        title: "石头卡",
        cardLevel: 2,
        isDefault: 1,
        creater: "admin",
        createTime: "2020-05-12 15:12:20",
        updater: "admin",
        updateTime: "2020-05-12 15:12:20",
      },
      {
        id: 111,
        title: "钻石卡",
        cardLevel: 3,
        isDefault: 1,
        creater: "admin",
        createTime: "2020-05-12 15:12:20",
        updater: "admin",
        updateTime: "2020-05-12 15:12:20",
      },
      {
        id: 121,
        title: "金卡",
        cardLevel: 4,
        isDefault: 1,
        creater: "admin",
        createTime: "2020-05-12 15:12:20",
        updater: "admin",
        updateTime: "2020-05-12 15:12:20",
      },
    ],
    msg: "",
  },
};
const cardLevelTimeList = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        value: 1,
        name: "自变更为当前等级之日起",
      },
      {
        value: 2,
        name: "本财年",
        children: [
          {
            value: 21,
            name: "一年内",
          },
          {
            value: 22,
            name: "二年内",
          },
        ],
      },
    ],
    msg: "",
  },
};
const cardLevelLimitList = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        value: 1,
        name: "消费次数小于",
      },
      {
        value: 2,
        name: "消费积分小于",
      },
    ],
    msg: "",
  },
};
const mmpConfig = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: 1,
    msg: "",
  },
};
const levelrules = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        businessPoolId: 123,
        currentMccId: 123,
        positionMccId: 111,
        gradeType: 1,
        id: 1,
        gradeConditions: [
          {
            degradeTimeCondition: 1,
            degradeCondition: 1,
            upgradeTimeCondition: 1,
            upgradeCondition: 1,
            conditionValue: "2000",
            gradetimeYearCondition: "",
            id: 1,
            gradeChangeRuleId: 1,
          },
        ],
      },
      {
        businessPoolId: 1233,
        currentMccId: 123,
        positionMccId: 123,
        gradeType: 1,
        id: 1,
        gradeConditions: [
          {
            degradeTimeCondition: 1,
            degradeCondition: 1,
            upgradeTimeCondition: 1,
            upgradeCondition: 1,
            conditionValue: "2000",
            gradetimeYearCondition: "",
            id: 1,
            gradeChangeRuleId: 1,
          },
          {
            degradeTimeCondition: 2,
            degradeCondition: 2,
            upgradeTimeCondition: 2,
            upgradeCondition: 2,
            conditionValue: "2000",
            gradetimeYearCondition: 21,
            id: 1,
            gradeChangeRuleId: 1,
          },
        ],
      },
      {
        businessPoolId: 123,
        currentMccId: 123,
        positionMccId: 123,
        gradeType: 2,
        id: 1,
        gradeConditions: [
          {
            degradeTimeCondition: 1,
            degradeCondition: 1,
            upgradeTimeCondition: 1,
            upgradeCondition: 1,
            conditionValue: "2000",
            gradetimeYearCondition: 21,
            id: 1,
            gradeChangeRuleId: 1,
          },
          {
            degradeTimeCondition: 2,
            degradeCondition: 2,
            upgradeTimeCondition: 2,
            upgradeCondition: 2,
            conditionValue: "2000",
            gradetimeYearCondition: 21,
            id: 1,
            gradeChangeRuleId: 1,
          },
        ],
      },
    ],
    msg: "",
  },
};
const levelwarningset = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      id: 1,
      businessPoolId: 1,
      groupId: 12,
      upRemindSwitch: 1,
      upRemindRuleList: [
        {
          id: 1,
          currentMccId: 123,
          positionMccId: 123,
          gradeConditions: [
            {
              timeCondition: 1,
              gradeCondition: 1,
              conditionValue: "2000",
              gradetimeYearCondition: "",
              preRemindValue: 2000,
            },
          ],
        },
        {
          id: 2,
          currentMccId: 123,
          positionMccId: 123,
          gradeConditions: [
            {
              timeCondition: 1,
              gradeCondition: 1,
              conditionValue: "2000",
              gradetimeYearCondition: "",
              preRemindValue: 2000,
            },
            {
              timeCondition: 2,
              gradeCondition: 2,
              conditionValue: "2000",
              gradetimeYearCondition: "",
              preRemindValue: 2000,
            },
          ],
        },
      ],
      deRemindSwitch: 1,
      deRemindRuleList: [
        {
          days: 1,
          time: "12:01:22",
        },
        {
          days: 2,
          time: "12:01:22",
        },
      ],
    },
    msg: "",
  },
};
const memberlist = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          activedProjects: [
            { id: 1, name: "天宁吾悦广场" },
            { id: 2, name: "青浦吾悦广场" },
          ],
          groupId: 2,
          userId: 2,
          projectId: 1,
          mobile: "186161301934",
          bizStatus: 1,
          createTime: "2013-10-32",
          originSystem: 1,
          dataSource: 2,
          updateTime: "2013-12-23",
        },
        {
          id: "2",
          activedProjects: [
            { id: 1, name: "上海新天地" },
            { id: 2, name: "新城吾悦广场" },
          ],
          mobile: "18616133334",
          bizStatus: 1,
          groupId: 1,
          userId: 2,
          projectId: 1,
          createTime: "2013-10-32",
          originSystem: 1,
          dataSource: 2,
          updateTime: "2013-12-23",
        },
      ],
      totalCount: 50,
    },
    msg: "",
  },
};
const shopslist = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: 123,
        name: "黄焖鸡米饭",
      },
      {
        id: 111,
        name: "黄焖鸡米饭2",
      },
      {
        id: 121,
        name: "黄焖鸡米饭",
      },
    ],
    msg: "",
  },
};
module.exports = [
  {
    url: "/businesspools/page",
    type: "post",
    response: () => {
      return list;
    },
  },
  {
    url: "/baselist/bygroup",
    type: "get",
    response: () => {
      return projectOptions;
    },
  },
  {
    url: "/businesspool",
    type: "get",
    response: () => {
      return memberDetail;
    },
  },
  {
    url: "/memberpoolconfig/getwrapper",
    type: "get",
    response: () => {
      return memberSet;
    },
  },
  {
    url: "/memberpoolconfig/update",
    type: "post",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/membercardconfig/bypoolid",
    type: "get",
    response: () => {
      return cardLevelList1;
    },
  },
  {
    url: "/membercardconfig/insert",
    type: "post",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/membercardconfig/update",
    type: "post",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/membercardconfig/delete",
    type: "post",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/gradechangerule/bymemberpoolid",
    type: "get",
    response: () => {
      return levelrules;
    },
  },
  {
    url: "/gradechangerule/timecondition",
    type: "get",
    response: () => {
      return cardLevelTimeList;
    },
  },
  {
    url: "/gradechangerule/contentcondition",
    type: "get",
    response: () => {
      return cardLevelLimitList;
    },
  },
  {
    url: "/gradechangerule/delete",
    type: "get",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/gradechangerule/update",
    type: "post",
    response: () => {
      return mmpConfig;
    },
  },
  {
    url: "/memberupderemindsetting/getbybusinesspoolid",
    type: "get",
    response: () => {
      return levelwarningset;
    },
  },
  {
    url: "/members/projectlevel/page",
    type: "post",
    response: () => {
      return memberlist;
    },
  },
  {
    url: "/category/getbaselist",
    type: "post",
    response: () => {
      return shopslist;
    },
  },
];
