const common = require('../../../../utils/common')
Component({
    properties:{
        info: {
            type: Object,
            value: {}
        },
        chargeData: {
            type: Array,
            value:[]
        }
    },
    data: {
        show: false,
        currentArr: [],
        equipmentTypeMap: {
        1: '直流设备',
        2: '交流设备',
        3: '交直流一体设备',
        4: '无线设备',
        5: '其他'
        },
        dataMap: {
            1: {
                name: '家用插座',
                background: 'linear-gradient(270deg, rgba(255,255,255,0.00) 0%, #F8EFFF 100%)',
                btnBackground: 'linear-gradient(90deg, #9F69CC 0%, #8149C1 100%)'
            },
            2: {
                name: '交流接口插座',
                background: 'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
                btnBackground: 'linear-gradient(90deg, #2DC8AD 0%, #0CA88D 100%)'
            },
            3: {
                name: '交流接口插头',
                background: 'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
                btnBackground: 'linear-gradient(90deg, #2DC8AD 0%, #0CA88D 100%)'
            },
            4: {
                name: '直流接口枪头',
                background: 'linear-gradient(270deg, rgba(233,241,252,0.00) 0%, #E9F1FC 100%)',
                btnBackground: 'linear-gradient(90deg, #5B8ED5 0%, #1160CE 100%)'
            },
            5: {
                name: '无线充电座',
                background: 'linear-gradient(270deg, rgba(241,239,238,0.00) 0%, #F1EFEE 100%)',
                btnBackground: 'linear-gradient(101deg, #C4BAB4 0%, #87847B 100%)'
            },
            6: {
                name: '其他',
                background: 'linear-gradient(270deg, rgba(235,235,235,0.00) 0%, #F5F5F5 100%)',
                btnBackground: 'linear-gradient(90deg, #A1B0C4 0%, #53657C 100%)'
            }
        }
    },
    methods: {
          // 获取当前计费时段
        getCurrentData(data) {
            if (data && data.length > 0) {
                for (let i = 0; i < data.length; i++) {
                    if (data[i].isNow) return data[i];
                }
            }
            return {};
        },
        // 显示弹窗
        showPopup(e) {
            // e.currentTarget.dataset.arr 传递的数组
            this.setData({
                show: true,
                currentArr: e.currentTarget.dataset.arr || []
            });
            this.triggerEvent('showPopup',true)
        },
          // 跳转充电
        handleCharge() {
            try {
                common.goRoutePage(`${getApp().globalData.domain}a/liteapp/${getApp().globalData.mallId}/navigateToMiniProgram?appId=wx215704b67d86b274&path=/pages/loadHome/index?_needLogin%3D1%26_needTicket%3D1`)
            } catch (error) {
                console.log(error);
                wx.showToast({ title: '当前环境不支持该功能', icon: 'none' });
            }
        },
        onPopupClose(){
            this.setData({ show: false });
            this.triggerEvent('showPopup',false)
        }
    }
})