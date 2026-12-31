const {ServiceFacilities} = require('../../service-detail/data.config')
const common = require('../../../../utils/common')
const {formatImgUrl} = require('../../utils/imgUtils');
const { frontBaseUrl } = require('../../../../extra/apis/apiConfig');

const typeMap = {
	1:'普通',
	2:'餐饮',
	3:'影院',
	4:'KTV',
	5:'冰场' 
}
Component({
    // behaviors: [computedBehavior],
    data:{
        ServiceFacilities,
        list:[]
    },
    properties:{
        info:{
            type:Array,
            value:{}
        },
        title:{
            type:String,
            value:'餐饮'
        },
        idKey:{
            type:String,
            value:ServiceFacilities.CATERING //餐饮 默认
        },
        icon:{
            type:String,
            value:'icon-shiwu'
        }
    },
    observers:{
        'info':function(info){
            info.forEach(item=>{
                item.logo = formatImgUrl(item.logo)
                item.typeName = typeMap[item.type] || '普通'
            })
            this.setData({
                list:info.length>3?info.slice(0,3):info
            })
        }
    },
    computed:{
        shopInfo(data){
            data.info.forEach(item=>{
                item.logo = formatImgUrl(item.logo)
                item.typeName = typeMap[item.type] || '普通'
            })
            return data.info.length>3?data.info.slice(0,3):info
        }
    },
    methods:{
        toDetailPage (e){
            const app = getApp()
            const {item} = e.currentTarget.dataset;
            const mallId = app.globalData.MallID || app.globalData.mallId
            common.goRoutePage(`${getApp().globalData.domain}${frontBaseUrl}/routerPlanner/merchantDetail?mallId=${mallId}&shopId=${item.id}`)

        },
        lookAll() {
            if (this.data.idKey === ServiceFacilities.CATERING) {
                //餐饮
                this.triggerEvent('goMerchant', 'catering');
            } else {
            // 便利店
                this.triggerEvent('goMerchant', 'supermarket');
            }
        }
    }
})