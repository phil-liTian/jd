Component({
    properties: {
        info: {
            type: Object,
            value: () => ({})
        }
  },
  data: {
    service: []
  },
  observers: {
    'info': function(info) {
      // 监听 info 变化，自动计算 service
      const arr = [
        {
          title: info.hasOtc > 0 ? '非处方药' : '',
          icon: 'feichufangyao'
        },
        {
          title: info.hasAddWater > 0 ? '加水' : '',
          icon: 'jiashui'
        },
        {
          title: info.hasVendingMachine > 0 ? '自助售货机' : '',
          icon: 'zizhushouhuoji',
          num: info.vendingMachineQuantity
        },
        {
          title: info.hasBoiledWater > 0 ? '开水' : '',
          icon: 'kaishui'
        },
        {
          title: info.hasYongjunStation > 0 ? '拥军驿站' : '',
          icon: 'yongjunyizhan'
        },
        {
          title: info.hasFreeBarrier > 0 ? '无障碍设施' : '',
          icon: 'wuzhangaisheshi'
        },
        {
          title: info.hasRvCamp > 0 ? '房车营地' : '',
          icon: 'fangcheyingdi'
          // num: info.rvCampPark
        },
        {
          title: info.hasMotherBathroom > 0 ? '母婴室' : '',
          icon: 'muyingshi'
        }
      ].filter(i => i.title);
      this.setData({ service: arr });
    }
  }
})