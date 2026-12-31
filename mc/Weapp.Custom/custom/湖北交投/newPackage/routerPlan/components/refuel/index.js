const {ServiceFacilities} = require('../../service-detail/data.config')
const oilMap = {
  GASOLINE: {
    background: 'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
    btnGround: 'linear-gradient(90deg, #2DC8AD 0%, #049C82 100%)',
    name: '汽油'
  },
  DIESEL: {
    background: 'linear-gradient(270deg, rgba(233,241,252,0.00) 0%, #E9F1FC 100%)',
    btnGround: 'linear-gradient(90deg, #5B8ED5 0%, #1160CE 100%)',
    name: '柴油'
  },
  OTHER: {
    background: 'linear-gradient(270deg, rgba(235,235,235,0.00) 0%, #F5F5F5 100%)',
    btnGround: 'linear-gradient(90deg, #A1B0C4 0%, #53657C 100%)',
    name: '其他'
  }
};
Component({
    data:{
        ServiceFacilities,
        oilMap,
        processedOilArr: [],
    },
    properties:{
        info: {
            type: Object,
            value: () => {}
	    },
	    oilInfo: {
            type: Object,
            value: () => {}
        }
    },
    observers: {
        'oilInfo,info': function (oilInfo, info) {
        // show
        const show = oilInfo && Object.keys(oilInfo).length > 0;
        // twoShow
        const twoShow = !!(info && info.oilStationProvideOilNum && info.oilType);
        // oilType
        const oilType = info && info.oilType ? info.oilType.split(',') : [];
        const processedOilArr = oilInfo && oilInfo.processedOilInfo ? Object.keys(oilInfo.processedOilInfo) : [];
        this.setData({
            show,
            twoShow,
            oilType,
            processedOilArr: Object.keys(oilMap).filter(v => processedOilArr.includes(v))
        });
        }
    }
})