var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require( '../../../utils/common.js' )
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showDetail: false,
      searchTxt: '',
      headTitle: '自助寻车',
      currentSwiperIndex: 0,
      bannerList: [
      ],
      // 楼层列表（树形结构）
      floorList: [],
      // 当前选中的楼层索引
      floorIndex: 0,
      // 当前选中的电梯厅索引
      elevatorIndex: 0,
      startType: 'elevator',
      searchDetail: {
        // Area: '3区',
        // CarImage:
        //   'https://i1.mallcoo.cn/mc/549f005c-3440-4fd4-a852-7f39759da3ef_500x1_3_0_0.jpg',
        // FloorID: 1,
        // FloorName: 'B2',
        // MapAreaID: 'B33001',
        // PlateNo: '鲁LST232',
        // SpaceNo: '3001',
        // isNav: true,
      },
      //埋点信息
      _st_data: {
        _cp: 'Park/FindCar',
        _tit: '智能寻车',
      },
      shareData: {
        ShareTitle: '智能寻车',
      },
      pid: -1, //车场id
      tabBarHeight: 0,
      noBtn: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    /**
     * 将扁平楼层列表转换为树形结构
     * @param {Array} flatList 扁平的楼层列表
     * @return {Array} 树形结构的楼层列表
     */
    convertToTreeStructure (flatList) {
      // 如果列表为空，直接返回空数组
      if (!flatList || !flatList.length) return []
      
      // 创建一个对象来存储按楼层分组的结果
      const floorMap = {}
      
      // 遍历扁平列表，按楼层名称分组
      flatList.forEach(item => {
        // 从名称中提取楼层前缀（如 B1、B2、F1 等）
        const floorPrefix = item.name.split('-')[0]
        
        // 如果该楼层还没有在 floorMap 中创建，则初始化
        if (!floorMap[floorPrefix]) {
          floorMap[floorPrefix] = {
            name: floorPrefix,
            children: [],
          }
        }
        
        // 将当前项添加到对应楼层的 children 数组中
        floorMap[floorPrefix].children.push({
          name: item.name,
          shopId: item.shopId,
        })
      })
      
      // 将 floorMap 对象转换为数组
      return Object.values(floorMap)
    },
    
    getConfig () {
      getDataByTemplate( 'findCar', 'banner', ['image'] ).then( res => {
        if (res.show) {
          this.setData( {
            bannerList: res.list,
          })
        }
      })
      getDataByTemplate( 'findCar', 'floor', ['shopId'] ).then( res => {
        if ( res.show ) {
          const flatFloorList = res.list
          // 将扁平列表转换为树形结构
          const treeFloorList = this.convertToTreeStructure(flatFloorList)
          
          this.setData({
            // 设置树形结构的楼层列表
            floorList: treeFloorList,
            areaList: treeFloorList[0].children || [],
          })
        }
      })
    },
    plateNoChange (e) {
      this.setData({
        searchTxt: e.detail.plateNo,
      })
    },
    onLoad: function ( options ){
      this.getConfig()
      const curHandle = this
      this.setData({
        mallID: getApp().globalData.mallId,
        noBtn: options._nobtn == 'true',
        pid: parseInt(options.pid || 0),
        payurl: options.payurl || '',
        redicturl: `${curHandle.data.siteDaomain_map_url}${
          getApp().globalData.mallId
        }/shop/p0#parkfn=findcar&payurl=`,
      })
      wx.createSelectorQuery()
        .select('#topWrap')
        .boundingClientRect(rect => {
          if (rect != null) {
            this.setData({
              sHeight:
                this.data.minHeight -
                (rect.height || 0) -
                this.data.topPx -
                20 -
                32,
            })
          }
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const curHandle = this
      curHandle.inputHandle(curHandle.data.searchTxt)
      curHandle.getCarKeyList(true)
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.shareData.ShareTitle,
        query: `pid=${this.data.pid}&payurl${this.data.payurl}&changeMid=${
          getApp().globalData.mallId
        }`,
      }
    },
    getTabBarDomInfo (e) {
      this.setData({
        tabBarHeight: e.detail.bottom,
      })
    },
    // 处理swiper切换事件
    swiperChange (e) {
      this.setData({
        currentSwiperIndex: e.detail.current,
      })
    },
    // 选择起点类型
    selectStartType (e) {
      const type = e.currentTarget.dataset.type
      this.setData({
        startType: type,
      })
    },
    // 楼层选择变化
    onFloorChange ( { detail: { value} } ) {
      this.setData({
        floorIndex: value,
      } )
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.data.floorList[value]?.children )
      this.setData( {
        areaList: this.data.floorList[value]?.children || [],
        elevatorIndex: '',
      })
    },
    // 电梯厅选择变化
    onElevatorChange (e) {
      this.setData({
        elevatorIndex: e.detail.value,
      })
    },
    enterInput (e) {
      this.inputHandle(e.detail.value)
      this.data.focusInput = false
    },
    inputHandle (val) {
      val = util.trim(val)
      this.setData({
        isDelIcon: val.length > 1,
        hasContent: val.length >= 3,
        searchTxt: val.toUpperCase(),
      })
    },
    icon_del (e) {
      this.setData({
        searchTxt: '',
        hasContent: false,
        focusInput: true,
        isDelIcon: false,
        showList: false,
      })
      this.getCarKeyList()
    },
    getCarLocation (e) {
      let curHandle = this
      if (curHandle.data.isSearch) {
        return
      }
      curHandle.data.isSearch = true

      //添加历史搜索
      let ckVal = `${curHandle.data.searchTxt},${common.getCookie(
        this.data.ck_hisS_fc
      ) || ''}`
      common.setCookie(this.data.ck_hisS_fc, ckVal)
      let postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        PlateNo: curHandle.data.searchTxt,
        PageIndex: curHandle.data.pageIndex,
        PageSize: curHandle.data.pageSize,
      }
      util
        .invokeAPI_Util(util.apiPrefix('/Park/GetCarLocation'), postData, {
          isShowLoading: true,
        })
        .then(res => {
          if (res.m === 1 ) {
            let data = res.d?.[0]
            if (data) {       
              if (!curHandle.data.noBtn) {
                // 构建支付URL部分
                let payUrlPart = ''
                if (curHandle.data.payurl !== '') {
                  // 解码原始payurl，添加车牌号，然后重新编码
                  const decodedPayUrl = decodeURIComponent(curHandle.data.payurl)
                  const payUrlWithPlate = `${decodedPayUrl}&plateNo=${data.PlateNo}`
                  payUrlPart = encodeURIComponent(payUrlWithPlate)
                }
                // 构建完整URL
                data.dataHref = `${curHandle.data.redicturl}${payUrlPart}&maid=${data.MapAreaID}&fid=${data.FloorID}&plateNo=${encodeURIComponent(data.PlateNo)}&spaceNo=${data.SpaceNo}`
              }
              data.SpaceNo = data.SpaceNo
              curHandle.setData( {
                searchDetail: data,
                showDetail: true,
              })
            }else{
              common.showToast('车辆未入场')
            }
           
            console.log(curHandle.data.searchPicList)
          }else {
            common.showToast(res.e)
          }
          curHandle.data.isSearch = false
          curHandle.setData({
            curSearchTxt: curHandle.data.searchTxt,
          })
        })
        .catch(res => {
          common.showToast(res.e)
          curHandle.data.isSearch = false
          curHandle.setData({
            curSearchTxt: curHandle.data.searchTxt,
          })
        })
    },
    hist_tap (e) {
      console.log(e)
      this.inputHandle(e.currentTarget.dataset.his)
      this.getCarLocation()
    },
    delHis (e) {
      common.setCookie(this.data.ck_hisS_fc, '')
      this.setData({
        hisList: [],
      })
    },
    getCarKeyList (isDef) {
      let val = common.getCookie(this.data.ck_hisS_fc) || ''
      if (util.toNullTrim(val) != '') {
        let carKeyList = val.split(',').filter((x, index, self) => {
          return x != '' && self.indexOf(x) === index
        })
        if (carKeyList.length > 0) {
          this.setData({
            hisList: carKeyList,
          })
          //this.inputHandle(carKeyList[0]);
        }
      }
      isDef && this.parkBase()
    },
    parkBase () {
      const curHandle = this
      let postData = {
        ParkID: curHandle.data.pid,
      }
      util
        .invokeAPI_Util(
          util.apiPrefix('/Park/ParkBaseInfoWithoutDesc'),
          postData
        )
        .then(res => {
          if (util.isHasData(res)) {
            if (
              res.d.DefaultProvince != undefined &&
              util.toNullTrim(res.d.DefaultProvince) != ''
            ) {
              curHandle.setData({
                dfProvice: res.d.DefaultProvince,
                searchTxt: res.d.DefaultProvince,
              })
            }
          }
        })
    },
    scroll (e) {
      const curHandle = this
      let sH = e.detail.scrollHeight,
        sT = e.detail.scrollTop
      if (sH - curHandle.data.sHeight - sT < 268) {
        if (curHandle.data.isSearch) {
          return
        }
        curHandle.data.pageIndex++
        curHandle.getCarLocation()
      }
    },
    goToFee ( e, carInputType = '' ) {
      const plate = this.data.searchTxt
      const {mallId} = getApp().globalData
      let url = util.createWholeUrl(`/${mallId}/ParkFee/FeeDetails?pid=${this.options.pid}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : this.data.carInputType}`)
      util.newGoToPage(url)
    },
    async getPosition ( FloorID, mapAreaId ) {
      if (!this.mapInfoPromise ){
        this.mapInfoPromise = {}
      }
      if (!this.mapInfoPromise[FloorID]){
        const {domain, mallId} = getApp().globalData
        this.mapInfoPromise[FloorID] = new Promise( (resolve, reject) =>
        {
          wx.request( {
            method: 'POST',
            url: `${domain}a/map/${mallId}/Shop/GetSVG`,
            header: {
              'content-type': 'application/x-www-form-urlencoded',
            },
            data: `floorID=${FloorID}`,
            success ( res ){
              resolve(res?.data?.res || '')
            },
            fail (res){
              reject(res)
            },
          })
        })
      }
      const svgString = await this.mapInfoPromise[FloorID]
      
      // 使用正则表达式匹配指定id的元素并提取cxy属性
      // 注意：SVG字符串中的格式是 <g id="F1S1458" class="_area_merchant" cxy="74.394,78.349">
      const regex = new RegExp(`<g id="${mapAreaId}" [^>]*cxy="([^"]*)"`)
      const match = svgString.match(regex)
      
      console.log('SVG匹配结果:', match)
      
      if (match && match[1]) {
        // 提取cxy属性值中的x和y坐标
        const [x, y] = match[1].split(',').map(Number)
        return {
          dx: x,
          dy: y,
        }
      }
      
      return null
    },
    async findCar (){
      const {domain, mallId} = getApp().globalData
      const { searchDetail: { MapAreaID,FloorID ,PlateNo}, floorIndex, elevatorIndex } = this.data
      const info = await this.getPosition( 0 || FloorID, MapAreaID )
      const start = this.data.startType === 'elevator' ? this.data.floorList?.[floorIndex]?.children?.[elevatorIndex].shopId : ''
      const end = info ? `ex=${info.dx}&ey=${info.dy}&efid=${FloorID}&ename=${PlateNo}` : ''
      const url = `${domain}a/map/${mallId}/Shop/P2?#p=p2&${end}&${start}`
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', url)
      common.goRoutePage(url)
    },
  })
)
