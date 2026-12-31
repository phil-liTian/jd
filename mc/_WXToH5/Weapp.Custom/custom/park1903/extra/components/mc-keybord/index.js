// components/mc-popgift/mc-popgift.js
const common = require('../../../utils/common.js')
let arrval = [];
let flag = true;

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showBoard: { //显示弹窗
      type: Boolean,
      value: false
    },
    canChangePoint:{  //最多可兑换积分
      type:Number,
      value:0
    },
    showPoint:{
      type:Boolean,
      value:true

    },
    bonusAmount:{
      type:Number,
      value:''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
   numbers:[1,2,3,4,5,6,7,8,9],
   numTxt:'',
   arrval:[],
   isMax:false
  },
  lifetimes : {
    attached () {
      this.data.numTxt = ''
      arrval = []
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    delNum () {
      console.log('arrval',arrval)
      if (!this.data.showPoint) { //积分
        if (this.data.isMax) {
          arrval.pop()
          arrval.pop()
        } else {
          arrval.pop();
        }
      } else {
        arrval.pop();
      }
     
      const numTxt = arrval.join('')
      this.setData({
        numTxt
      })
      flag = true
      this.triggerEvent('inputChange', this.data.numTxt);
    },
    close () {
      this.triggerEvent('hideKeyBoard');
      const numTxt = this.data.numTxt;
      if (numTxt) {
      this.triggerEvent('inputClick', numTxt);

      } 
    },
    ismoney(money) {
      var reg = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/;
      if (reg.test(money)) {
          return true;
      } else {
          return false;
      };
  },
    confirmClick () {
      const numTxt = this.data.numTxt;
      const showPoint = this.data.showPoint;
      let errMsg = showPoint?'请输入正确消费金额':'输入积分格式非法'
      
      if (!numTxt || numTxt == 0) {
        common.showToast(errMsg)
        return;
      }
      if (!this.ismoney(numTxt)) {
        common.showToast(errMsg)
        return;
      }
      if (!this.data.showPoint) {  //积分兑换
        const canChangePoint = this.data.canChangePoint
        const bonusAmount = this.data.bonusAmount;
        if (numTxt > canChangePoint) {
          common.showToast(`最多兑换${canChangePoint}积分`)
          return;
        }
        if (numTxt % bonusAmount !=0 ) {
          common.showToast(`必须输入${bonusAmount}的整数倍`)
          return;
        }
      }
      this.triggerEvent('inputClick', numTxt);
    },
    bindNum (e) {
      if (!flag) {
        return;
      }
      const value = e.currentTarget.dataset.value
      arrval.push(value)
      const numTxt = arrval.join('')
      if (!this.data.showPoint) {
        const canChangePoint = this.data.canChangePoint;
        if (numTxt > canChangePoint) {
          common.showToast(`最多兑换${canChangePoint}积分`);
          flag = false
          this.setData({
            isMax:true
          })
          return;
        }
      }
      this.setData({
        numTxt
      })
      flag = true;
      this.triggerEvent('inputChange', this.data.numTxt);

    },
    closepal () {
      this.triggerEvent('btnevent')
    }
  }
})