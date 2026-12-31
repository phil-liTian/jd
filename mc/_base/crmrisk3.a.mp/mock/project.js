const list = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          pjName: "项目1",
          groupId: "2",
          isTest: 1,
          city: "北京",
          groupName: "新城集团",
          bizStatus: 1,
          projectType: 1,
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "32" },
            { id: 3, name: "3456" },
            { id: 3, name: "34563" },
          ],
        },
        {
          id: "2",
          pjName: "项目2",
          groupId: "2",
          isTest: 1,
          city: "北京2",
          groupName: "新城集团",
          bizStatus: 2,
          projectType: 2,
          projects: [
            { id: 1, name: "1" },
            { id: 2, name: "32" },
            { id: 3, name: "3456" },
            { id: 3, name: "34563" },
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
    bizCode: 1,
    data: {
      msg: "",
    },
  },
};
const detail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      address: "13333",
      pjName: "天宁吾悦广场",
      city: "",
      projectType: 1,
      pjDesc: "新天地是一个吃饭的好地方",
      groupId: "3",
      groupName: "新城",
      memberPoolName: "吾悦广场会员",
      memberPoolId: "323",
      bonusPoolName: "吾悦广场积分",
      bonusPoolId: "3232",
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
        id: "3",
        name: "新天地广场会员",
        businessType: 1,
      },
      {
        id: "1",
        name: "吾悦广场会员",
        businessType: 3,
      },
      {
        id: "2",
        name: "新城吾悦",
        businessType: 2,
      },
    ],
    totalCount: 50,
    msg: "",
  },
};
const groups = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: "1",
        name: "新城集团",
        businessPoolType: 2,
      },
      {
        id: "2",
        name: "新天地",
        businessPoolType: 3,
      },
      {
        id: "3",
        name: "新天地集团",
        businessPoolType: 1,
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

const getcity = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        depth: "3",
        id: "1",
        name: "安徽",
        parentId: 0,
        version: "0.2323",
        zipCode: "097422224",
      },
      {
        depth: "3",
        id: "2",
        name: "陕西",
        parentId: 0,
        version: "0.2323",
        zipCode: "097422224",
      },
    ],
  },
};

const groupprojects = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      { id: 1, name: "吾悦广场" },
      { id: 2, name: "新天地" },
    ],
  },
};
module.exports = [
  {
    url: "/projects/page",
    type: "post",
    response: (config) => {
      return list;
    },
  },
  {
    url: "/project/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/project/wrap",
    type: "get",
    response: (config) => {
      return detail;
    },
  },
  {
    url: "/project/baseupdate",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/organize/all",
    type: "get",
    response: (config) => {
      return groups;
    },
  },
  {
    url: "/regions/byparentid",
    type: "get",
    response: (config) => {
      return getcity;
    },
  },
  {
    url: "/project/baseupdate",
    type: "get",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/businesspools/base/group",
    type: "get",
    response: (config) => {
      return pools;
    },
  },
  {
    url: "/project/baselist/bygroup",
    type: "get",
    response: (config) => {
      return groupprojects;
    },
  },
];
