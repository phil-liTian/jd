const {ServiceFacilities} = require('../../service-detail/data.config')

// isEmpty 工具函数
function isEmpty(val) {
  return val === undefined || val === null || val === '' || val === 0;
}
Component({
  data:{
    stopCarData:[],
    ServiceFacilities
  },
  properties:{
      info: {
        type: Object,
        value: {}
    }
  },
  observers:{
    'info': function(info){
      const stopCarData = [
        {
          name: '乘用',
          btnColor: ['#2DC8AD', '#049C82'],
          bgColor: ['rgba(226,250,246,0.00)', '#E2FAF6'],
          isShow:!isEmpty(info.smallCarPark),
          children: [
            {
              label: '小车停车位',
              subLabel: '有小车位',
              value: 'smallCarPark'
            }
          ]
        },
        {
          name: '货车',
          btnColor: ['#5B8ED5', '#1160CE'],
          bgColor: ['rgba(233,241,252,0.00)', '#E9F1FC'],
          isShow:!(
              isEmpty(info.smallTruckPark) &&
              isEmpty(info.bigTruckPark) &&
              isEmpty(info.overlengthTruckPark) &&
              isEmpty(info.dangerousChemicalPark)
            ),
          children: [
            { label: '小货车停车位', subLabel: '有小货车位', value: 'smallTruckPark' },
            { label: '大货车停车位', subLabel: '有大货车位', value: 'bigTruckPark' },
            { label: '超长货车停车位', subLabel: '有超长货车位', value: 'overlengthTruckPark' },
            { label: '危化品停车位', subLabel: '有危险品车位', value: 'dangerousChemicalPark' }
          ]
        },
        {
          name: '客车',
          btnColor: ['#9F69CC', '#8149C1'],
          bgColor: ['rgba(255,255,255,0.00)', '#F8EFFF'],
          isShow:!(isEmpty(info.coachPark) && isEmpty(info.rvCampPark)),
          children: [
            { label: '客车停车位', subLabel: '有客车位', value: 'coachPark' },
            { label: '房车营地停车位', subLabel: '有房车营地车位', value: 'rvCampPark' }
          ]
        },
        {
          name: '特殊',
          btnColor: ['#A1B0C4', '#53657C'],
          bgColor: ['rgba(235,235,235,0.00)', '#F5F5F5'],
          isShow:!(isEmpty(info.livestockPark) && isEmpty(info.accessPark)),
          children: [
            { label: '牲畜停车位', subLabel: '有牲畜车位', value: 'livestockPark' },
            { label: '无障碍停车位', subLabel: '有无障碍车位', value: 'accessPark' }
          ]
        }
      ];
      this.setData({
        stopCarData
      })
    }
  }
});