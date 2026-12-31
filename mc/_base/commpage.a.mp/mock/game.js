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
const infolist = {
  m: 1,
  d: {
    TotalCount: 0,
    DataList: null,
    SumCount: 0.0,
    CreateTime: "2021-06-29 16:19:22",
    CreatorID: 0,
    Creator: null,
    UpdateTime: "2021-06-29 16:19:22",
    UpdatorID: null,
    Updator: null
  },
  e: "成功"
};
module.exports = [
  {
    url: "/api/fun/Lottery/V1/LotteryType/GetLotteryTypeList",
    type: "post",
    response: config => {
      return game;
    }
  },
  {
    url: "/api/fun/Lottery/V1/LotteryType/GetLotteryInfoList",
    type: "post",
    response: config => {
      return infolist;
    }
  }
];
