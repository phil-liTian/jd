const {requestPostBindCarList } = require('../../../../../extra/http/request')
const common = require('../../../../../utils/common.js')
import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
    behaviors: [commonBehavior],
    data:{
      list:[],
      loading:false,
      noStart:'',
      noEnd:'',
      noUrl:'',
    },
    methods:{
        addCar (){
            if(!common.isLogin()){
                this.triggerEvent('goLogin')
                return
            }
            wx.navigateTo({
                url:'/newPackage/cIndex/addCar/index',
            })
        },
        toMyCar (){
            if(!common.isLogin()){
                this.triggerEvent('goLogin')
                return
            }
            wx.navigateTo({
                url:'/newPackage/cIndex/carManagement/index',
            })
        },
        async getList (){
            if(!common.isLogin()) return
            const {BindCarInfo} = await requestPostBindCarList()
            this.setData({
                list:BindCarInfo,
            })
            if(BindCarInfo.length>0){
                const first = BindCarInfo[0].PlateNo
                const carType = BindCarInfo[0].PlateNoColor
                const url = carType === '黄色' || carType === '黄绿双拼' ?
                'https://i1.chudy.cn/sp_mall/8006r6d9-8948-4476-ba5a-0d85b1dc282d.png'
                :
                'https://i1.chudy.cn/sp_mall/870dj547-a3ef-41ba-bcb8-405a740fc97c.png'
                this.setData({
                    noStart:first.slice(0,2),
                    noEnd:first.slice(2),
                    noUrl:url,
                })
            }
        },
    },
    lifetimes:{
        async created (){
            this.setData({loading:true})
            await this.getList() 
            this.setData({loading:false})
        },
    },
    pageLifetimes:{
        show (){
            this.getList()
        },
    },
})