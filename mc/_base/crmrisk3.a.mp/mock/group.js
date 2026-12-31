const list = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: 1,
          blackWhite: "1",
          userId: "12",
          marker: 'fdb',
          mobile: '18345353534',
          markTime: '2020-9'
        },
        {
          id: 2,
          blackWhite: "2",
          userId: "123",
          marker: 'fdbff',
          mobile: '18345353534',
          markTime: '2020-9'
        },
        {
          id: 1,
          blackWhite: "1",
          userId: "12",
          marker: 'fdb',
          mobile: '18345353534',
          markTime: '2020-9'
        },
        {
          id: 2,
          blackWhite: "2",
          userId: "123",
          marker: 'fdbff',
          mobile: '18345353534',
          markTime: '2020-9'
        },
        {
          id: 1,
          blackWhite: "1",
          userId: "12",
          marker: 'fdb',
          mobile: '18345353534',
          markTime: '2020-9'
        },
        {
          id: 2,
          blackWhite: "2",
          userId: "123",
          marker: 'fdbff',
          mobile: '18345353534',
          markTime: '2020-9'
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
    bizCode: 1,
    data: { id: '', mobile: '1563423423432', userName: '李四', blackWhite:''},
    msg: "重复创建",
  },
};
const result2 = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: "555555575676756745654645634534",
    msg: "重复创建",
  },
};
const list2 = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: 1,
          cardNo: '100',
          projectName: "dfasfasd",
          blackWhite: "1",
          userId: "12",
          marker: 'fdb',
          mobile: '18345353534',
          riskTime: '2020-9',
          riskType: 1,
          riskReason: 'en',
          processStatus: 1,
          processor: '李四',
          processTime: '2020-09',
          processRemark: 'Element,一套为开发者、设计师和产品经理准备的基于 Vue 2.0 的桌面端组件库 指南 了解设计指南,帮助产品设计人员搭建逻辑清晰、结构合理且高效易用的产品'
        },
        {
          id: 2,
          cardNo: '200',
          projectName: "99999",
          blackWhite: "2",
          userId: "123",
          marker: 'fdbff',
          mobile: '18345353534',
          riskTime: '2020-9',
          riskType: 2,
          riskReason: 'en2',
          processStatus: 2,
          processor: '张三',
          processTime: '2020-10'
        },
      ],
      totalCount: 50,
    },
    msg: "",
  },
};
const groupinfo = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      groupId: 1,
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

const historylist = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          createTime: "2020-09-10",
          creater: '张思',
          operateType: "1",
          operateRemark: '操作备注1',
        },
        {
          id: "2",
          createTime: "2020-10-10",
          creater: '李三',
          operateType: "2",
          operateRemark: '操作备注2',
        },
        {
          id: "1",
          createTime: "2020-09-10",
          creater: '张思',
          operateType: "1",
          operateRemark: '操作备注1',
        },
        {
          id: "2",
          createTime: "2020-10-10",
          creater: '李三',
          operateType: "2",
          operateRemark: '操作备注2',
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
      { id: 20, name: "测试项目" },
      { id: 21, name: "测试项目" },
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
    url: "/riskuserrecord/page",
    type: "post",
    response: (config) => {
      return list;
    },
  },
  {
    url: "/riskuseraudithistory/page",
    type: "post",
    response: (config) => {
      return list2;
    },
  },
  {
    url: '/riskuserhistory/page', type: "post",
    response: (config) => {
      return historylist;
    },
  },
  {
    url: "/riskuserrecord/page",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/user/simple",
    type: "get",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/riskuserrecord/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/riskuseraudithistory/audit",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/riskbonusaudit/count",
    type: "get",
    response: (config) => {
      return result2;
    },
  },
  {
    url: "/riskuseraudithistory/count",
    type: "get",
    response: (config) => {
      return result2;
    },
  },
  {
    url: "/organize",
    type: "get",
    response: (config) => {
      return detail;
    },
  }, {
    url: "/setting/organizeproject",
    type: "get",
    response: (config) => {
      return groupinfo;
    },
  },

];
