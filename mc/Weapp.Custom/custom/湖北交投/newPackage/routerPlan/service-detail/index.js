import * as http from '../../../extra/apis/hbjt';
const {ServiceFacilities,serviceTypes} = require('./data.config')
const {DEF_EMPTY_IMG} = require('../utils/const')
let timerId = null;
let movingFlag = false;
Page({
    data: {
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        DEF_EMPTY_IMG,
        ServiceFacilities,
        newServiceTypes:[],
        routerParams: {},
        active: '1',
        show: false,
        showPopup:true,
        showText:true,
        info: {},
        shopList: [],
        cateringData: [],      // 餐饮数据
        serviceActive: '',
        chargeData: [],
        supermarketData: [],   // 便利店数据
        dataList: [],
        oilInfo:{},
        RawDataList: [
            { code: '1', name: '服务设施' },
            { code: '2', name: '商户列表' }
        ],
        backgroundValue:'transparent',
        scrollName:'',
        scrollViewOffect:0,
        headTitle:''
    },
    onLoad(options){
        options = options || {};
        this.setData({ routerParams: options});
    },
    async onReady(){
	    await this.initInfo();
        await this.getShopList({});
        this.isShowTab1();
        this.fotmatServiceData(this.data.info);
        this.moveToAnchor(this.data.routerParams.type)
    },
    moveToAnchor(target) {
        if(!target) return
        this.setData({
            scrollName:target
        })
    },
    fotmatServiceData(info) {
        //过滤服务设施tab 下面的按钮组
        const arr = serviceTypes.filter((i) => {
            if (i.key) {
                return info[i.key] > 0;
            } else {
                const tab = this.selectComponent(`#order`)
                if (tab) {
                    return tab.data.service.length > 0;
                }
            }
        });
        this.setData({ newServiceTypes: arr });
    },
    async getShopList({ params = {}, type }){
        let res = await http.requestPostShopList({
            pageSize: 999,
            pageIndex: 1,
            orderFiel: 1,
            serviceId: this.data.info.id,
            ...params
        });
        let key = ''
        if (type === 'supermarket') {
            //便利店
            key = 'supermarketData';
        } else if (type === 'catering') {
            key = 'cateringData';
        } else {
            //全部列表
            key = 'shopList';
        }

        this.setData({
            [key]: res?.d?.data?.data || []
        })
    },
    tabChange(e){
        const code = e.detail.code
        if(code === '2'){
            this.getShopList({});
        }
        this.setData({
            show: false,
            active:code
        });
    },
    selectServiceBtn(e){
        const item = e.currentTarget.dataset.item || e.detail || {};
        this.setData({
            serviceActive:item.code
        })
        this.moveToAnchor(item.type);

    },
    //获取位置
    getLocation(){
        return new Promise((resolve, reject) => {
            wx.getLocation({
                type: 'gcj02',
                success: (res) => {
                    resolve({
                        lat: res.latitude,
                        lng: res.longitude
                    });
                },
                fail: () => {
                    resolve({});
                }
            });
        });
    },
    async initInfo(){
        const location = await this.getLocation();
        const params = {
            areaNo: this.data.routerParams.areaNo,
            ...location,
            ...this.data.routerParams
        };
       let res = await http.requestGetDetail(params);
        const obj = res?.d?.data || {}
        if(obj.publicizePicture){
            const publicizePictureList = obj.publicizePicture.split(',');
            const publicizePicture =
                publicizePictureList.length > 1
                    ? publicizePictureList.filter((v) => v.includes('fileid'))[0]
                    : publicizePictureList?.[0];

            obj.publicizePicture = publicizePicture
        }
        this.setData({
            info: obj
        })
    },
    getChildComponent(id) {
        return this.selectComponent(`#${id}`);
    },
    // 获取加油站信息
    async getOilInfo(){
        try {
            const res = await http.requestPostPartnerInfo({
                areaNo: this.data.info.areaNo
            });
            this.setData({ oilInfo: res?.d?.data || {} });
        } catch (e) {
           this.setData({ oilInfo: {} })
        }
    },
    //是否显示分类
    async isShowTab1 (){
        let tab1 = true;
        const {
            hasCatering,
            hasOilStation,
            hasChargePile,
            hasPark,
            hasWc,
            hasConvenienceStore,
            hasChauffeurHome,
            hasGuestRoom,
            guestRoomTotal,
            hasCarRepair,
            hasBathroom
        } = this.data.info
        const tab = this.selectComponent('#order')
        const orderModule = tab?.data?.service || []

        if (
            !hasCatering &&
            !hasOilStation &&
            !hasChargePile &&
            !hasPark &&
            !hasWc &&
            !hasConvenienceStore &&
            !hasChauffeurHome &&
            !hasGuestRoom &&
            !guestRoomTotal &&
            !hasCarRepair &&
            !hasBathroom &&
            orderModule.length == 0
        ) {
            //没有服务 不显示分类服务
            let dataList = this.data.RawDataList.filter((i) => i.code !== '1');
            tab1 = false
            this.setData({
                dataList
            })
        } else {
            //显示
            this.setData({
                dataList:this.data.RawDataList
            })
            if (this.data.info.hasChargePile > 0) {
                this.getChargeInfo(); // 充电信息
            }
            if (this.data.info.hasConvenienceStore > 0) {
                // 便利店信息
                this.getShopList({
                    params: { subCommercialTypeId: 144 },
                    type: 'supermarket'
                });
            }
            if (this.data.info.hasCatering > 0) {
                // 餐饮信息
                setTimeout(() => {
                    this.getShopList({ params: { subCommercialTypeId: 122 }, type: 'catering' });
                }, 100);
            }
            if (this.data.info.hasOilStation > 0) {
                // 加油站信息
                this.getOilInfo();
            }
        }
        //店铺列表是否显示
        if (this.data.shopList.length === 0) {
            let dataList = this.data.dataList.filter((i) => i.code !== '2');
            this.setData({ dataList });
        }
        if (this.data.dataList.length === 0) {
            this.setData({ active: '3' })//隐藏tab
        } else if (!tab1) {
            this.setData({ active: '2' })
        } else {
            this.setData({ active: '1' })
        }
    },
    //点击 查看全部 跳转商户列表
    async goMerchant(type){
        let params = {};
        if (type === 'catering') {
            params = { subCommercialTypeId: 122 };
        } else if (type === 'supermarket') {
            params = { subCommercialTypeId: 144 };
        }
        this.setData({
            active: '2'
        });
        let res = await http.requestPostShopList({
            pageSize: 999,
            pageIndex: 1,
            serviceId: this.data.info.id,
            orderFiel: 1,
            ...params
        });
        this.setData({ shopList: res?.d?.data?.data || [] });
    },
    closeMoreModal(){
        if (!this.data.show || movingFlag) return;
        this.setData({ show:false });
    },
    scrollEvent(e) {
    this.closeMoreModal();
      const top = e.detail.scrollTop
      const rawVal = top>20?'#fff':'transparent'
      const headTitle = top>20?this.data.info.serviceAreaSimpleName:''
      if(this.data.backgroundValue !== rawVal ){
          this.setData({
            backgroundValue:rawVal,
            headTitle
          })
      }
    },
    //处理 btn-list  按钮显示不全
    selectBtns() {
        setTimeout(() => {
            movingFlag = false;
            }, 1000);
            this.setData({
                show: !this.data.show
            });
    },
    //获取充电站信息
    async getChargeInfo(){
        const res = await http.requestPostStationsInfo({
            usePage: false,
            pageIndex: 1,
            pageSize: 999,
            serviceAreaCode: this.data.info.serviceAreaCode
        })
        const data = res?.d?.data?.data
        this.setData({ chargeData: data || [] });
    },
    showPopup(e){
        this.setData({
            showPopup:!e.detail
        })
    },
    //切换 反方向服务区
    async switchArea(){
        const location = await this.getLocation()
        const params = {
            serviceAreaSimpleCode: this.data.info.serviceAreaSimpleCode,
            id: this.data.info.id,
            ...location,
            ...this.data.routerParams
        };
        const res = await http.requestPostSwitchArea(params);
        if (!res.d.data) {
            wx.showToast({title:'没有反向服务区'});
            return;
        }
        const obj = res?.d?.data || {}
        if(obj.publicizePicture){
            const publicizePictureList = obj.publicizePicture.split(',');
            let fieldPictureList = publicizePictureList.filter((v) => v.includes('field'));
            const publicizePicture =
                publicizePictureList.length && fieldPictureList?.length
                    ? fieldPictureList[0]
                    : publicizePictureList?.[0];

            obj.publicizePicture = publicizePicture
        }
        this.setData({ info: obj });
        await this.getShopList({});
        this.isShowTab1();
        this.fotmatServiceData(this.data.info);
    },
    // 拨号
    callPhone(){
        const phone = this.data.info.officePhone || this.data.info.contactNumber;
        if (phone) {
            wx.makePhoneCall({
                phoneNumber: phone
            });
        } else {
            wx.showToast({
            title: '暂无联系电话',
            icon: 'none'
            });
        }
    },
    //导航
    onHandlerBar(){
      const { latitude, longitude,serviceAreaName,serviceAreaSimpleName  } = this.data.info
      if ( !latitude || !longitude ) {
        wx.showToast({
          title: '缺少经纬度信息，无法导航'
        })
        return 
      }
      wx.openLocation({
        latitude: Number(latitude),
        longitude: Number(longitude),
        name:serviceAreaName,
        address:serviceAreaSimpleName,
        success: res => {
          console.log('res', res);
        },
        fail: err => {
          console.log('err', err);
        }
      })
    },
    showAllText(e){
        //查看全部文字
        const v = e.currentTarget.dataset.val
        this.setData({
            showText:v
        })
    }
});