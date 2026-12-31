export default [
  {
    url: '/a/hui/Promotion/GetMemberCard/',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body;
      
      // 模拟会员卡数据
      const mockMemberCardData = {
        isHasVip: true,
        cardLevels: [
          {
            ID: 1,
            CardLevelName: '普通会员'
          },
          {
            ID: 2,
            CardLevelName: '银卡会员'
          },
          {
            ID: 3,
            CardLevelName: '金卡会员'
          },
          {
            ID: 4,
            CardLevelName: '白金会员'
          }
        ],
        data: [
          {
            ID: 101,
            Title: '新用户专享卡',
            CardLevel: 1
          },
          {
            ID: 102,
            Title: '生日特惠卡',
            CardLevel: 2
          },
          {
            ID: 103,
            Title: '周年庆纪念卡',
            CardLevel: 3
          },
          {
            ID: 104,
            Title: 'VIP专属卡',
            CardLevel: 4
          }
        ]
      };

      return {
        success: true,
        isHasVip: mockMemberCardData.isHasVip,
        cardLevels: mockMemberCardData.cardLevels,
        data: mockMemberCardData.data,
        err: ''
      };
    }
  }
];