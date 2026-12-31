const master = require('../../../utils/app/master.js')
const {requestPostCustomBindCar } = require('../../../extra/http/request')
        
let isReset=false //是否重置动力类型
Page(
  master.build({
    data:{
        show:false,
        show1:false,
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        bottomHeight:0,
        plateNoColor:'蓝色', //车牌颜色
        powerType:'汽油', //动力类型
        ownership:'个人',//车辆所属
        etcStatus:0, //etc
        plateNo:'',//车牌子
        list:[{
          label:'蓝色',
          value:'蓝色',
          borderColor:'#3162F5',
          color:'#FFFFFF',
          background:' #3162F5',
        },
        {
          label:'黄色',
          value:'黄色',
          borderColor:'#FBBF00',
          color:'#2C2C2C',
          background:'#FBBF00',
        },
        {
          label:'渐变绿',
          value:'渐变绿',
          borderColor:'#000000',
          color:'#000000',
          background:'linear-gradient(0deg, #4DF669 0%, #FFFFFF 100%)',
        },
        {
          label:'黄绿双拼',
          value:'黄绿双拼',
          borderColor:'#000000',
          color:'#000000',
          background:'linear-gradient(to right, #FBBF00 0%, #FBBF00 35%, #53F66F 35%, #53F66F 100%)',
        },
        {
          label:'黑色',
          value:'黑色',
          borderColor:'#2C2C2C',
          color:'#ffffff',
          background:'#2C2C2C',
        },
        {
          label:'白色',
          value:'白色',
          borderColor:'#2C2C2C',
          color:'#2C2C2C',
          background:'#ffffff',
        }],
        powerTypeList:[],
        rawPowerTypeList:[{
          label:'汽油',
          value:'汽油',
          type:1
        },
        {
          label:'柴油',
          value:'柴油',
          type:1
        },
        {
          label:'油电混动',
          value:'油电混动',
          type:1
        },
        {
          label:'纯电动',
          value:'纯电动',
          type:2
        },
        {
          label:'插电混动',
          value:'插电混动',
          type:2
        }],
        carBelongTo:[{
          label:'个人',
          value:'个人'
        },
        {
          label:'企业',
          value:'企业'
        }],
        etcList:[{
          label:'已开通',
          value:1
        },
        {
          label:'未开通',
          value:0
        }],
        phone:'', //错误提示用的 手机号
        rawPlateArr:[]
    },
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
          bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    // 过滤动力类型
    filterData(type){
      const list = this.data.rawPowerTypeList.filter(i=>i.type===type)
      this.setData({
        powerTypeList:list
      })
    },
    onLoad(){
      this.safeAreaHandle()
      this.filterData(1)
    },
    message ({icon='error',title,duration=2000}){
      wx.showToast({
        title:title,
        icon,
        duration,
      })
    },
    cancel(e){
      const k = e.currentTarget.dataset.key
      this.setData({
        [k]:false
      })
      if(k==='show1'){
        wx.navigateTo({
          url:'/newPackage/cIndex/carManagement/index'
        })
      }
    },
    inputChange(e){
      this.setData({
        plateNo:e.detail.plateNo,
        rawPlateArr:e.detail.rawPlateArr
      })
      if(e.detail.plateNo.length ===8){
        this.filterData(2)
        this.setData({
          powerType:'纯电动'
        })
        console.log(e.detail.rawPlateArr)
        isReset = true
      }else if(e.detail.plateNo.length ===7){
        this.filterData(1)
        if(isReset){
          this.setData({
            powerType:'汽油'
          })
          isReset = false
        }
      }
    },
    //车辆颜色
    handlerColor(e){
      const k = e.detail.$key
      const v = e.detail.value
      this.setData({
        [k]:v
      })
    },
    async onSubmit(){
      try{
        const rawNum = this.data.rawPlateArr
        let isEmpty = true
        if(rawNum[7]){
          const arr = rawNum.slice(0,7)
          isEmpty = arr.every(i=>!!i)
        }
        if(!this.data.plateNo || this.data.plateNo.length<7 || !isEmpty){
          return this.message({title:'车牌号不正确',icon:'none'})
        }
        const params = {
          plateNoColor:this.data.plateNoColor,
          plateNo:this.data.plateNo,
          powerType:this.data.powerType,
          ownership:this.data.ownership,
          etcStatus:this.data.etcStatus
        }
        await requestPostCustomBindCar(params)
        this.setData({
          show:true
        })
        wx.navigateTo({
          url:'/newPackage/cIndex/carManagement/index?plateNo='+ this.data.plateNo
        })
      }catch(err){
        const {m} = err
        if(m===1155){
          //重复绑定
          this.setData({
            phone:err?.d?.Mobile || '',
            show1:true
          })
        }else{
            this.message({title:err.e,icon:'none'})
        }

      }
    }
  })
)