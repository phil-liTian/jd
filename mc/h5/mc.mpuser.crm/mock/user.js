const {
  ismember,
  result,
  memberdeatil,
  memberdeatinfo,
  memberrecord,
  bizrecord,
  userbizrecord,
  membercardconfig,
  userinfo,
  mobilehistory,
  bonushistory,
  bonusactions,
  userpools,
  userdetail,
} = require("./usermock");
const tokens = {
  admin: {
    token: "admin-token",
  },
  editor: {
    token: "editor-token",
  },
};

const users = {
  "admin-token": {
    roles: ["admin"],
    introduction: "I am a super administrator",
    avatar:
      "https://wpimg.wallstcn.com/f778738c-e4f8-4870-b634-56703b4acafe.gif",
    name: "Super Admin",
  },
  "editor-token": {
    roles: ["editor"],
    introduction: "I am an editor",
    avatar:
      "https://wpimg.wallstcn.com/f778738c-e4f8-4870-b634-56703b4acafe.gif",
    name: "Normal Editor",
  },
};

const list = {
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
const useractiveprojects = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      { projectId: 1, projectName: "吾悦广场2" },
      { projectId: 322, projectName: "新天地2" },
      { projectId: 13, projectName: "吾悦广场2" },
      { projectId: 233, projectName: "新天地2" },
      { projectId: 133, projectName: "吾悦广场2" },
      { projectId: 332, projectName: "新天地2" },
      { projectId: 11, projectName: "吾悦广场2" },
      { projectId: 3332, projectName: "新天地2" },
      { projectId: 111, projectName: "吾悦广场2" },
      { projectId: 32, projectName: "新天地2" },
      { projectId: 1111, projectName: "吾悦广场2" },
      { projectId: 21, projectName: "新天地2" },
      { projectId: 11111, projectName: "吾悦广场2" },
      { projectId: 2111, projectName: "新天地2" },
      { projectId: 111111, projectName: "吾悦广场2" },
      { projectId: 211, projectName: "新天地2" },
      { projectId: 1111111, projectName: "吾悦广场2" },
      { projectId: 21111, projectName: "新天地2" },
      { projectId: 11111111, projectName: "吾悦广场2" },
      { projectId: 211111, projectName: "新天地2" },
      { projectId: 111111111, projectName: "吾悦广场2" },
      { projectId: 2111111, projectName: "新天地2" },
      { projectId: 11111111111, projectName: "吾悦广场2" },
      { projectId: 2111111111111, projectName: "新天地2" },
      { projectId: 1111111111111, projectName: "吾悦广场2" },
      { projectId: 21111111111111111, projectName: "新天地2" },
      { projectId: 111111111111111111, projectName: "吾悦广场2" },
      { projectId: 21111111111111111111, projectName: "新天地2" },
      { projectId: 111111111111111111111, projectName: "吾悦广场2" },
      { projectId: 2111111111111111111111, projectName: "新天地2" },
      { projectId: 111111111111111111111111, projectName: "吾悦广场2" },
      { projectId: 2111111111111111111111111, projectName: "新天地2" },
      { projectId: 11111111111111111111111111, projectName: "吾悦广场2" },
      { projectId: 2111111111111111111111111111, projectName: "新天地2" },
    ],
  },
};
const members = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          id: "1",
          activedProjects: [
            { id: 1, name: "天宁吾悦广场333333" },
            { id: 2, name: "青浦吾悦广场" },
          ],
          mobile: "18616130193",
          cardNo: "232323233",
          bizStatus: 1,
          businessPoolName: "吾悦会员卡",
          cardLevel: "1",
          originSystem: 1,
          createTime: "2013-10-32",
          originSystem: 1,
          dataSource: 2,
          userId: "2",
          groupId: "2",
          updateTime: "2013-12-23",
        },
        {
          id: "2",
          activedProjects: [
            { id: 1, name: "天宁吾悦广场" },
            { id: 2, name: "青浦吾悦广场" },
          ],
          mobile: "18616130193",
          cardNo: "232323233",
          bizStatus: 2,
          businessPoolName: "吾悦会员卡",
          cardLevel: "1",
          originSystem: 2,
          createTime: "2013-10-32",
          originSystem: 3,
          userId: "3",
          groupId: "1",
          dataSource: 1,
          updateTime: "2013-12-23",
        },
      ],
      totalCount: 50,
    },
    msg: "",
  },
};
const membercard = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        memberPoolId: 1,
        memberPoolName: "吾悦广场2",
        memberCardConfigs: [
          { id: 1, title: "金卡" },
          { id: 2, title: "银卡" },
        ],
      },
      {
        memberPoolId: 2,
        memberPoolName: "新天地2",
        memberCardConfigs: [
          { id: 2, title: "金卡1" },
          { id: 3, title: "银卡2" },
        ],
      },
    ],
  },
};
module.exports = [
  // user login
  {
    url: "/Home/PostLogin",
    type: "post",
    response: (config) => {
      const { username } = config.body;
      const token = tokens[username];

      // mock error
      if (!token) {
        return {
          code: 60204,
          message: "Account and password are incorrect.",
        };
      }

      return {
        code: 20000,
        data: token,
      };
    },
  },
  {
    url: "/users/page",
    type: "post",
    response: (config) => {
      return list;
    },
  },
  {
    url: "/user/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/useractive/list",
    type: "get",
    response: (config) => {
      return useractiveprojects;
    },
  },
  {
    url: "/members/page",
    type: "post",
    response: (config) => {
      return members;
    },
  },
  {
    url: "/membercardconfig/bygroupid",
    type: "get",
    response: (config) => {
      return membercard;
    },
  },
  {
    url: "/member/isexistbymobile",
    type: "get",
    response: (config) => {
      return ismember;
    },
  },
  {
    url: "/member/insertwithcardno",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/member/insert",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/bonus/page",
    type: "post",
    response: (config) => {
      return members;
    },
  },
  {
    url: "/member/detail",
    type: "get",
    response: (config) => {
      return memberdeatil;
    },
  },
  {
    url: "/user",
    type: "get",
    response: (config) => {
      return userinfo;
    },
  },
  {
    url: "/graderecord/page",
    type: "post",
    response: (config) => {
      return memberrecord;
    },
  },
  {
    url: "/bizstatushistory/page/member",
    type: "post",
    response: (config) => {
      return bizrecord;
    },
  },
  {
    url: "/bizstatushistory/page/user",
    type: "post",
    response: (config) => {
      return userbizrecord;
    },
  },
  {
    url: "/member/disable",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/member/enable",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/membercardconfig/bypoolid",
    type: "get",
    response: (config) => {
      return membercardconfig;
    },
  },
  {
    url: "/memberdata/changecardlevel",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/memberprede/page",
    type: "post",
    response: (config) => {
      return members;
    },
  },
  {
    url: "/userinfo/byuserid",
    type: "get",
    response: (config) => {
      return userdetail;
    },
  },
  {
    url: "/user/disable",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/user/enable",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/user/changemobilehistory/page",
    type: "post",
    response: (config) => {
      return mobilehistory;
    },
  },
  {
    url: "/consbonushistory/page",
    type: "post",
    response: (config) => {
      return bonushistory;
    },
  },
  {
    url: "/bonushistoryuser/page",
    type: "post",
    response: (config) => {
      return bonushistory;
    },
  },
  {
    url: "/bonus/historyuser/bonusactions",
    type: "get",
    response: (config) => {
      return bonusactions;
    },
  },
  {
    url: "/businesspool/getuserwrapperpool",
    type: "post",
    response: (config) => {
      return userpools;
    },
  },
  {
    url: "/smscode/send",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/user/changemobile",
    type: "post",
    response: (config) => {
      return result;
    },
  },
  {
    url: "/userinfo/update",
    type: "post",
    response: (config) => {
      return result;
    },
  },
];
