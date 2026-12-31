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
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "34" },
            { id: 3, name: "3256" },
          ],
        },
      ],
      totalCount: 50,
    },
    msg: "",
  },
};
const result = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 105,
    data: {},
    msg: "重复创建",
  },
};
const detail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      businessPoolType: "1",
      name: "新天地",
      ogDesc: "新天地是一个吃饭的好地方",
    },
  },
};
const groupinfo = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      businessPoolType: 1,
      projectId: 2,
      projectName: "天宁吾悦广场",
    },
  },
};
const pools = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: "1",
        groupId: 1,
        name: "王小虎2",
        businessType: 2,
        projects: [
          { id: 1, name: "1" },
          { id: 2, name: "34" },
          { id: 3, name: "3256" },
        ],
      },
      {
        id: "2",
        groupId: 1,
        name: "王小虎1",
        businessType: 1,
        projects: [
          { id: 1, name: "1" },
          { id: 2, name: "34" },
          { id: 3, name: "3256" },
        ],
      },
      {
        id: "3",
        groupId: 1,
        name: "王小虎3",
        businessType: 3,
        projects: [
          { id: 1, name: "1" },
          { id: 2, name: "34" },
          { id: 3, name: "3256" },
        ],
      },
    ],
    totalCount: 50,
    msg: "",
  },
};
const pooldetail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      businessType: "3",
      name: "新天地",
      desc: "新天地是一个吃饭的好地方",
      projects: [
        { id: 1, name: "天宁吾悦广场" },
        { id: 2, name: "青浦吾悦广场" },
      ],
    },
  },
};
const poolproject = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      { id: 1, name: "天宁吾悦广场" },
      { id: 2, name: "青浦吾悦广场" },
      { id: 3, name: "常州吾悦广场" },
    ],
  },
};

const configlist = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          bizStatus: "1",
          projectName: "王小虎2",
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "32" },
            { id: 3, name: "3456" },
            { id: 3, name: "34563" },
          ],
        },
        {
          id: "2",
          projectName: "王小虎1",
          bizStatus: "2",
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "34" },
            { id: 3, name: "3256" },
          ],
        },
      ],
      totalCount: 50,
    },
    msg: "",
  },
};

const allprojects = {
  m: 1,
  e: "success",
  d: {
    bizCode: 1,
    msg: "",
    data: [
      { id: 1, name: "写字楼1111" },
      { id: 2, name: "写字楼222" },
      { id: 3, name: "大能会所" },
      { id: 4, name: "大能超级会所" },
      { id: 5, name: "大能超级会所2" },
      { id: 6, name: "大能超级会所3" },
      { id: 7, name: "上海" },
      { id: 8, name: "测试项目" },
      { id: 9, name: "正式项目" },
      { id: 10, name: "猫酷项目" },
      { id: 11, name: "大宁" },
      { id: 12, name: "积分项目" },
      { id: 13, name: "积分项目" },
      { id: 14, name: "测试11" },
      { id: 15, name: "测试11111111" },
      { id: 16, name: "vue项目" },
      { id: 17, name: "23423" },
      { id: 18, name: "3333333333333333333" },
      { id: 19, name: "测试项目" },
      { id: 20, name: "测试商场" },
      { id: 21, name: "测试商场" },
      { id: 22, name: "测试100" },
      { id: 23, name: "测试100" },
      { id: 24, name: "23232     232323232" },
      { id: 25, name: "单个项目（没有选择集团项目）" },
      { id: 26, name: "部分集团项目1" },
      { id: 27, name: "部分集团项目2" },
      { id: 28, name: "部分集团项目3" },
    ],
  },
};
const configdetail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      platformType: 1,
      groupId: 1,
      projectId: 2,
      cnfigItems: {
        apiUrl: "sdfsdf3333",
        appId: "dfsdfs2222",
        desc: "22342423",
        privateKey: "dfasdfa",
        publicKey: "3223323",
      },
    },
  },
};
module.exports = [
  {
    url: "/organizes/page",
    type: "post",
    response: (config) => {
      return list;
    },
  },
  {
    url: "/organize/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/organize",
    type: "get",
    response: (config) => {
      return detail;
    },
  },
  {
    url: "/organize/update",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/businesspools/group",
    type: "get",
    response: (config) => {
      return pools;
    },
  },
  {
    url: "/businesspools",
    type: "get",
    response: (config) => {
      return pooldetail;
    },
  },
  {
    url: "/project/baselist/bygroup/exclude",
    type: "get",
    response: (config) => {
      return poolproject;
    },
  },
  {
    url: "/businesspool/update",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/setting/organizeproject",
    type: "get",
    response: (config) => {
      return groupinfo;
    },
  },
  {
    url: "/openconfig/page",
    type: "post",
    response: (config) => {
      return configlist;
    },
  },
  {
    url: "/openconfig/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/openconfig/update",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/openconfig",
    type: "get",
    response: (config) => {
      return configdetail;
    },
  },
  {
    url: "/project/baselist/all",
    type: "get",
    response: (config) => {
      return allprojects;
    },
  },
  {
    url: "/smssenderconfig/page",
    type: "post",
    response: (config) => {
      return configlist;
    },
  },
  {
    url: "/smssenderconfig/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/smssenderconfig/update",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/smssenderconfig",
    type: "get",
    response: (config) => {
      return configdetail;
    },
  },
];
