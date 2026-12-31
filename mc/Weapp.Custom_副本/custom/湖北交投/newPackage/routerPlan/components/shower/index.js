const {ServiceFacilities} = require('../../service-detail/data.config')
Component({
    data:{
        ServiceFacilities,
        show:true
    },
    properties:{
        info:{
            type:Object,
            value:()=>{}
        }
    },
    observers:{
        'info':function(info){
            const {bathroomTotal,bathroomQuantityMale,bathroomPositionMale,bathroomQuantityFemale,bathroomPositionFemale} = info
            if(!bathroomTotal&&!bathroomQuantityMale&&!bathroomPositionMale && !bathroomQuantityFemale && !bathroomPositionFemale){
                this.setData({
                    show:false
                })
            }
        }
    }
})