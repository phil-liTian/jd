const master = require('../../../utils/app/master.js')
const {requestPostBindCarList,requestPostCustomUnbindCar } = require('../../../extra/http/request')
Page(
master.build({
        data:{
            bottomHeight:0,
            navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
            list:[],
            currentData:{},
            bindCarNumber:0,
            listMap:{
                '蓝色':{
                    borderColor:'#3162F5',
                    color:'#FFFFFF',
                    background:' #3162F5',
                    url:'https://i1.chudy.cn/sp_mall/8004ma4e-99d8-43d0-8d09-b6a8afd51de0.png'
                },
                '黄色':{
                    borderColor:'#FBBF00',
                    color:'#2C2C2C',
                    background:'#FBBF00',
                    url:'https://i1.chudy.cn/sp_mall/820fm02a-2302-45d5-a959-d663f11319fb.png'
                },
                '渐变绿':{
                    borderColor:'#000000',
                    color:'#000000',
                    background:'linear-gradient(0deg, #4DF669 0%, #FFFFFF 100%)',
                    url:'https://i1.chudy.cn/sp_mall/820em6d1-16c8-4708-a572-9073d59dffa7.png'
                },
                '黄绿双拼':{
                    borderColor:'#000000',
                    color:'#000000',
                    background:'linear-gradient(to right, #FBBF00 0%, #FBBF00 40%, #53F66F 40%, #53F66F 100%)',
                    url:'https://i1.chudy.cn/sp_mall/8e03m46e-6647-4f13-a104-a8695c9eded8.png'
                },
                '黑色':{
                    borderColor:'#2C2C2C',
                    color:'#ffffff',
                    background:'#2C2C2C',
                    url:'https://i1.chudy.cn/sp_mall/880fm098-98f2-44d9-9968-6ff41017cafa.png'
                },
                '白色':{
                    borderColor:'#2C2C2C',
                    color:'#2C2C2C',
                    background:'#ffffff',
                    url:'https://i1.chudy.cn/sp_mall/8c08m41c-dc1c-4501-8b55-50f73bef7bb9.png'
                }   
            },
            show:false,
            show1:false,
            plateNo:''
        },
        message ({icon='error',title,duration=2000}){
            wx.showToast({
                title:title,
                icon,
                duration,
            })
        },
        async safeAreaHandle () {
            let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
            this.setData({
                bottomHeight: (screenHeight - bottom) * pixelRatio,
            })
            console.log(this.data.bottomHeight)
        },
        onLoad(option){
            const {plateNo} = option
            if(plateNo){
                this.setData({
                    plateNo,
                    show1:true
                })

            }
            this.safeAreaHandle()
            this.getList()
        },
        async getList(){
           const {BindCarInfo,BindCarNumber} = await requestPostBindCarList()
           const list = BindCarInfo.map(i=>{
                const item = this.data.listMap[i.PlateNoColor]
                return {...i,...item}
           })
           this.setData({
            list,
            bindCarNumber:BindCarNumber
           })
        },
        addCar(){
            wx.navigateTo({
                url:'/newPackage/cIndex/addCar/index'
            })
        },
        //解绑
        unbind(e){
            this.setData({
                show:true,
                currentData:e.currentTarget.dataset.item 
            })
        },
        cancel(e){
            const k = e.currentTarget.dataset.key
            this.setData({
                [k]:false
            })
        },
        async onConfirm(){

            await requestPostCustomUnbindCar({plateNo:this.data.currentData.PlateNo})
            this.setData({
                show:false
            })
            this.getList()
            this.message({title:'解绑成功',icon:'success'})
        },
    }),

)