// formePackage/components/alert/index.js
import {debounce} from '../../utils/utils';
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow:{
      type: Boolean,
      value: true,
      observer: function (newVal, oldVal) {}
    },
    /**
     * 
     * cancelText:'取消',
     * submitText:'确认',
     * title:'',
     */
    alertData: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {}

    }
  },

  /**
   * 组件的初始数据
   */
  data: {

  },

  /**
   * 组件的方法列表
   */
  methods: {
    submitHandle:debounce(function(evt){
      this.triggerEvent("submitHandle");
    }),
    cancelHandle(){
      this.triggerEvent("cancelHandle");
    },
  }
})
