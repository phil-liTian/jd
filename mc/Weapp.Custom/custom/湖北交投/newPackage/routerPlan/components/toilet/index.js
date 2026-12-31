const {ServiceFacilities} = require('../../service-detail/data.config')
const numMap = {
	一: 1,
	二: 2,
	三: 3,
	四: 4,
	五: 5
};
Component({
    data:{
        ServiceFacilities,
        show:true,
        repeatCount:0
    },
    properties:{
        info: {
            type: Object,
            value: () => {}
	    }
    },
    observers: {
        'info': function(info) {
            const count = info.wcLevel || '0';
            const num = numMap[count ? count.slice(0, 1) : ''] || 0;
            let show = true
            const {malePitSite,femalePitSite,thirdBathroomQuantity} = info
            if(!malePitSite && !femalePitSite && !thirdBathroomQuantity){
                show = false
            }
            this.setData({
                repeatCount: num,
                show
            });
        }
  }
})