import common from '../../../../utils/common'
// 下午茶选择组件
Component( {
  /**
   * 组件的属性列表
   */
  properties: {
    // 下午茶选项数据
    teaOptions: {
      type: Array,
      value: [
      
      ],
    },
    userFreeCount: {
      type: Object,
      value: Object,
    },
    
  },

  /**
   * 组件的初始数据
   */
  data: {
    showTeaPopup: false,
    selectedOption: null, // 当前选中的下午茶选项，null表示未选择，'none'表示不需要下午茶
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 选择下午茶选项
     * @param {Object} e 事件对象
     */
    onSelectOption ( e ) {
      const { option } = e.currentTarget.dataset
      
      // 更新选中状态
      this.setData({
        selectedOption: option,
      })
      
      // 触发选择事件，通知父组件
      this.triggerEvent( 'select', {
        option: option,
        type: 'tea',
      } )
    },

    /**
     * 选择不需要下午茶
     */
    onSelectNoTea () {
      // 更新选中状态
      this.setData({
        selectedOption: 'none',
      })
    },

    /**
     * 上一步操作
     */
    onPrevStep () {
      this.triggerEvent('preStep')
    },
    show () {
      this.setData({
        showTeaPopup: true,
      })
    },
    hidden () {
      this.setData({
        showTeaPopup: false,
      })
    },
    /**
     * 确认预约
     */
    onConfirm () {
      // 触发确认事件，通知父组件
      if ( !this.data.selectedOption ) { 
        common.showToast( '请选择下午茶' )
        return
      } 
      this.setData({
        showTeaPopup: false,
      })
      this.triggerEvent( 'confirm', this.data.selectedOption === 'none' ? null :  this.data.selectedOption )
    },
  },
} )