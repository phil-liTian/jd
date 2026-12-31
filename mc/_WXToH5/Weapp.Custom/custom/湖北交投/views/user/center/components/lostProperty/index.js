const common = require('../../../../../utils/common.js')
import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
    behaviors: [commonBehavior],
    data:{
        lostUrls:[{
            title:'物品认领',
            icon:'https://i1.chudy.cn/sp_mall/800fj6e9-0588-42fd-a1e5-3e19c9bea4dd.png',
            tab:0,
            mrk: '4c0d9c',
        },{
            title:'失物登记',
            icon:'https://i1.chudy.cn/sp_mall/8202q09d-7f2c-48d2-a04d-aee3ad45925d.png',
            tab:1,
            mrk: 'b99e7f',
        }],
    },
    methods:{
        toLostPage (e){
            if(!common.isLogin()){
                this.triggerEvent('goLogin')
                return
            }
            const tab = e.currentTarget.dataset.tab
            wx.navigateTo({
                url:`/views/home/lostAndFound/lostRegister/index?tab=${tab}`,
            })
        },
        toMyLost (){
            wx.navigateTo({
                url: '/views/home/lostAndFound/foundList/index',
            })
        },
    },
})