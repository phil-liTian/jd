// formePackage/components/signin/index.js
import _interface from '../../utils/interface';
import Ajax from '../../utils/ajax.js';
import {
  eventTracking
} from '../../utils/utils';
const app = getApp();
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //控制弹窗的显示
    isShow: {
      type:Boolean,
      value:true
    },
    firstSignIn:{
      type:Object,
      value:{},
      observer: function (newVal, oldVal) {
        if (newVal && Object.keys(newVal).length != 0) {
         console.log(newVal)
         let signDayList = newVal.signData?.filter(item=>item.sign == 1);
         let signData = [...newVal.signData];
         let firstSignData = signData.splice(0,6);
         this.setData({
           signDayNum:signDayList.length || 0,
           firstSignData:firstSignData,
           lastSignData:signData[0] || {}
         })
        }
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    firstSignData:[],
    lastSignData:{},
    day:1,
    signDayNum:0,
  },

  created(){
    // this.sign();
  },

  /**
   * 组件的方法列表
   */
  methods: {
    close(){
      this.triggerEvent("closeSignin");
    },
    async sign(fn){
      try{
        let res = await new Ajax({
          path: _interface.missionSign,
          reqtype:"GET",
          data: {}
        })
        const data = res.data || {};
        
        let signList = this.data.firstSignIn.signData || [];
        let signObj = signList.find(item=>item.day == data.day) || {};
        app.JGlobalData.userInfo.meCoinsBalance = app.JGlobalData?.userInfo?.meCoinsBalance + Number(signObj.meCoins || 0);
        this.setData({
          day:data.day || 1,
          'firstSignIn.signCount':this.data.firstSignIn.signCount + 1
        },()=>{
          eventTracking({
            event_id:'100010',
            event_type:'onClick',
            point:signObj.meCoins || 0,
            days:this.data.firstSignIn.signCount
          })
        })
        fn && fn();
        
      }catch(err){}
    }
  }
})
