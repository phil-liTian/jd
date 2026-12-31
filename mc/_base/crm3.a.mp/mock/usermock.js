const ismember = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: false,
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
const memberdeatil = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      cardNo: "3222332",
      memberPoolName: "吾悦广场会员",
      memberPoolId: "323",
      createTime: "2020-09-10",
      bizStatus: "2",
      title: "金卡",
      mobile: "18616139123",
      projectName: "天宁吾悦广场",
    },
  },
};
//用户资料
const userdetail = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      nickName: "王先生",
      userName: "王先生",
      bizStatus: 2,
      mobile: "133333222332",
      dataSource: "2",
      gender: 1,
      birthday: "2020-09-12",
      originSystem: "1",
      businessSourceId: "2",
      credentialsType: "2",
      provinceId: 1,
      cityId: 1,
      districts_id: 1,
      businessSourceData: "32323xcv1",
      projectName: "天宁吾悦广场",
      hobbyList: ["1", "2"],
    },
  },
};
//用户信息
const userinfo = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      bizStatus: 1,
      nickName: "王先生",
      mobile: "133333222332",
      dataSource: "2",
      originSystem: "1",
      businessSourceId: "2",
      businessSourceData: "32323xcv1",
      projectName: "天宁吾悦广场",
    },
  },
};
const memberrecord = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          cardNo: "133333222332",
          memberPoolName: "吾悦广场",
          mobile: "13333",
          businessSourceId: "2",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          titleAfter: "金卡",
          remark: "天宁吾dfsdfs悦广场",
        },
        {
          cardNo: "45555",
          memberPoolName: "吾悦广dd场",
          mobile: "13333333",
          businessSourceId: "3",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          titleAfter: "金卡",
          remark: "3333",
        },
      ],
      totalCount: 20,
    },
  },
};
const bizrecord = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          cardNo: "133333222332",
          memberPoolName: "吾悦广场",
          creater: "2323",
          mobile: "13333",
          businessSourceId: "2",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          busStatus: "1",
          titleAfter: "金卡",
          remark: "天宁吾dfsdfs悦广场",
        },
        {
          cardNo: "45555",
          memberPoolName: "吾悦广dd场",
          creater: "2323",
          mobile: "13333333",
          businessSourceId: "3",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          busStatus: "2",
          titleAfter: "金卡",
          remark: "3333",
        },
      ],
      totalCount: 20,
    },
  },
};
const userbizrecord = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          userId: "133333222332",
          memberPoolName: "吾悦广场",
          creater: "2323",
          mobile: "13333",
          businessSourceId: "2",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          busStatus: 1,
          titleAfter: "金卡",
          remark: "天宁吾dfsdfs悦广场",
        },
        {
          cardNo: "45555",
          memberPoolName: "吾悦广dd场",
          creater: "2323",
          mobile: "13333333",
          businessSourceId: "3",
          gradeChangeType: 1,
          createTime: "2332-230",
          titleBefore: "银卡",
          busStatus: 2,
          titleAfter: "金卡",
          remark: "3333",
        },
      ],
      totalCount: 20,
    },
  },
};
const membercardconfig = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      {
        id: "1",
        title: "金卡",
      },
      {
        id: "2",
        title: "银卡",
      },
    ],
  },
};
const mobilehistory = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          oldMobile: "13423423",
          newMobile: "金32423432卡",
          updateTime: "342342",
          updater: "23223",
        },
        {
          oldMobile: "13423423",
          newMobile: "金32423432卡",
          updateTime: "342342",
          updater: "23223",
        },
      ],
      totalCount: 10,
    },
  },
};
const bonushistory = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          cardNo: "133333222332",
          memberPoolName: "吾悦广场",
          creater: "2323",
          mobile: "13333",
          projectName: "天宁吾悦广场",
          shopName: "KFC",
          businessSourceId: "2",
          bonusPoolName: "吾悦广场哈哈",
          gradeChangeType: 1,
          createTime: "2332-230",
          amount: 220,
          bonus: 233,
          titleBefore: "银卡",
          busStatus: "1",
          titleAfter: "金卡",
          remark: "天宁吾dfsdfs悦广场",
          //积分变更记录
          actionName: "变更1",
          bonusTime: "2012-23-23",
          bhuDesc: "我爱你呀",
        },
        {
          cardNo: "133333222332",
          memberPoolName: "吾悦广场",
          creater: "2323",
          mobile: "13333",
          projectName: "天宁吾悦广场",
          shopName: "KFC",
          businessSourceId: "2",
          bonusPoolName: "吾悦广场哈哈",
          gradeChangeType: 1,
          createTime: "2332-230",
          amount: 220,
          bonus: 233,
          titleBefore: "银卡",
          busStatus: "1",
          titleAfter: "金卡",
          remark: "天宁吾dfsdfs悦广场",
          //积分变更记录
          actionName: "变更2",
          bonusTime: "2012-23-23",
          bhuDesc: "我爱你呀",
        },
      ],
      totalCount: 20,
    },
  },
};
const bonusactions = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: [
      { code: 1, desc: "积分类型1" },
      { code: 2, desc: "积分类型2" },
    ],
  },
};
const userpools = {
  m: "1",
  e: "msg",
  d: {
    bizCode: 1,
    data: {
      list: [
        {
          name: "天宁吾悦广场",
          businessType: 1,
          cardNo: 13234234,
          cardTitle: "金卡",
          bonus: 23,
          createTime: "2020-10-23",
          projects: [
            { id: 1, name: "青浦吾悦广场1" },
            { id: 2, name: "天宁吾悦广场1" },
          ],
        },
        {
          name: "天宁吾悦广场1",
          businessType: 2,
          cardNo: 13234234,
          cardTitle: "金卡",
          bonus: 23,
          createTime: "2020-10-23",
          projects: [
            { id: 1, name: "青浦吾悦广场2" },
            { id: 2, name: "天宁吾悦广场2" },
          ],
        },
        {
          name: "天宁吾悦广场3",
          businessType: 3,
          cardNo: 13234234,
          cardTitle: "金卡",
          bonus: 23,
          createTime: "2020-10-23",
          projects: [
            { id: 1, name: "青浦吾悦广场3" },
            { id: 2, name: "天宁吾悦广场3" },
          ],
        },
      ],
      totalCount: 10,
    },
  },
};
module.exports = {
  ismember,
  result,
  memberdeatil,
  userdetail,
  memberrecord,
  bizrecord,
  userbizrecord,
  membercardconfig,
  userinfo,
  mobilehistory,
  bonushistory,
  bonusactions,
  userpools,
};
