const getMemberCardConfigs = 
{
    m: 1,
    e: "success",
    d: {
        bizCode: 1,
        msg: "success",
        data: [
            {
                id:1,
                groupId: 1,
                memberPoolId: 1,
                title: "青铜卡22",
                code: "aaa",
                cardLevel: 1,
                isDefault: true,
            },
            {
                id:2,
                groupId: 1,
                memberPoolId: 1,
                title: "白银卡",
                code: "bbb",
                cardLevel: 2,
                isDefault: false,
            },
            {
                id:3,
                groupId: 1,
                memberPoolId: 1,
                title: "黄金卡",
                code: "ccc",
                cardLevel: 3,
                isDefault: false,
            },
        ]
    }
};



  module.exports = [
    {
      url: "/membercardconfig/getlist/byprojectid",
      type: "post",
      response: (config) => {
        return getMemberCardConfigs;
      },
    },
  ];
  