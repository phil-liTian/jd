// views/park/components/PickView/pickView.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    title:{
      type:String,
      value:'停车场选择',
      observer:function(newVal){
        this.setData({
          title: newVal
        })
      }
    },
    isShow:{
      type:Boolean,
      value: false,
      observer:function(newVal){
        console.log(newVal,'new');
        this.changeShow(newVal);
      }
    },
    list:{
      type: Array,
      value:[],
      observer: function (newVal){
        this.setData({
          pickTempItem: newVal.length > 0 ? newVal[0] : {},
          indexVal: 0,
          list: newVal
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    isHide: true,
    isShowX:false,
    _isShow: false,
    title:'标题',
    cfText:'确定',
    clText:'取消',
    list:[
      // { name: '上海停车场' },
      // { name: '南京停车场' },
      // { name: '上海停车场1' },
      // { name: '南京停车场1' },
      // { name: '上海停车场2' },
      // { name: '南京停车场2' },
    ],
    pickTempItem: {},
    isScroll: false,
    isClick: false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove:function(){},
    changeShow(sBool){
      const that = this;
      if (sBool){
        that.setData({
          isHide:  false,
          isShowX: sBool
        });
        setTimeout(function(){
          that.setData({
            _isShow: sBool
          })
        },200);
      }else{
        that.setData({
          _isShow: sBool,
          isShowX: sBool
        });
        setTimeout(function () {
          that.setData({
            isHide: true,
          })
        }, 250);
      }
     
    },
    start(e){
      this.setData({
        isScroll: true
      })
    },
    end(e){
      console.log("e")
      if(this.data.isClick){
        this.changeShow(false);
        const option = {
          pickItem: this.data.pickTempItem,
          indexVal: this.data.indexVal
        }
        this.triggerEvent("confirmCB", option);
      }
      this.setData({
        isScroll: false
      })
      this.data.isClick = false;
    },
    bindChange(e) {
      const val = e.detail.value;
      this.setData({
        pickTempItem: this.data.list[val[0]],
        indexVal: val[0]
      })
    },
    cancelfuc(e){
      this.data.isClick = false;
      this.changeShow(false);
      this.triggerEvent("cancelCB");

    },
    confirmfuc(e){
      this.data.isClick = true;
      if(this.data.isScroll){
        return;
      }
      this.data.isClick = false;
      this.changeShow(false);
      const option = {
        pickItem: this.data.pickTempItem,
        indexVal: this.data.indexVal
      }
      this.triggerEvent("confirmCB", option);
    },
    hidePick(e){
      this.data.isClick = false;
      this.changeShow(false);
      this.triggerEvent("cancelCB");
    }
  },
  
})
