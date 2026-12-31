const {requestPostGetServiceAreaPage} = require('../../../../../extra/http/request')
Component({
  data:{
    keyword:'',
    areaList:[],
    currentData:{},
  },
  methods:{
    clickArea (e){
      const item = e.currentTarget.dataset.item
      this.setData({
        currentData:item,
      })
      this.triggerEvent('clickArea', item)
    },
    inputBlur (){
      this.triggerEvent('blurArea',this.data.currentData)
    },
    inputText (e){
      if(!e.detail.value) return 
      requestPostGetServiceAreaPage(e.detail.value).then(res=>{
        if(res.length>50){
          res = res.slice(0,50)
        }
        this.setData({
          areaList:res,
        })
      })
      this.setData({
        keyword:e.detail.value,
      })
      return e.detail.value
    },
  },
  lifetimes:{
  },
})