const ServiceFacilities = {
  REFUEL: 'refuel', // 加油
  CHARGE: 'charge', // 充电
  CATERING: 'catering', // 餐饮
  STAY: 'stay', // 客房
  // SUPERMARKET: 'supermarket', // 商超
  STOPCAR: 'stopCar', // 停车
  WC: 'wc',
  CONVENIENCESTORE: 'convenienceStore', // 便利店
  AUTOREPAIR: 'autoRepair', // 汽修
  CARHOME: 'carHome', // 司机之家
  SHOWER: 'shower', // 淋浴
  SELFSERVICE: 'selfService', // 自助项目
  ORDER: 'order' // 其他
};

const serviceTypes = [
  { code: '1', name: '加油', type: ServiceFacilities.REFUEL, key: 'hasOilStation' },
  { code: '2', name: '充电', type: ServiceFacilities.CHARGE, key: 'hasChargePile' },
  { code: '3', name: '餐饮', type: ServiceFacilities.CATERING, key: 'hasCatering' },
  { code: '4', name: '客房', type: ServiceFacilities.STAY, key: 'hasGuestRoom' },
  // { code: '5', name: '商超', type: ServiceFacilities.SUPERMARKET },
  { code: '6', name: '停车', type: ServiceFacilities.STOPCAR, key: 'hasPark' },
  { code: '7', name: '卫生间', type: ServiceFacilities.WC, key: 'hasWc' },
  { code: '8', name: '便利店', type: ServiceFacilities.CONVENIENCESTORE, key: 'hasConvenienceStore' },
  { code: '9', name: '汽修', type: ServiceFacilities.AUTOREPAIR, key: 'hasCarRepair' },
  { code: '10', name: '司机之家', type: ServiceFacilities.CARHOME, key: 'hasChauffeurHome' },
  { code: '11', name: '淋浴间', type: ServiceFacilities.SHOWER, key: 'hasBathroom' },
  { code: '12', name: '自助项目', type: ServiceFacilities.SELFSERVICE, key: 'hasSelfHelpProject' },
  { code: '13', name: '其他', type: ServiceFacilities.ORDER, key: '' }
];

module.exports = {
  ServiceFacilities,
  serviceTypes
}