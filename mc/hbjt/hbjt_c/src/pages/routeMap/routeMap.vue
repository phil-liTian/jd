<template>
  <view class="page-body">

    <view class="map-search-view">
      <view class="point-view"/>
      <view class="input-view">
        <input class="from-view" placeholder="请输入起点" v-model="fromName" :confirm-type="'search'"
               @input="confirmFrom"/>
        <input class="to-view" placeholder="请输入终点" v-model="toName" :confirm-type="'search'" @input="confirmTo"/>
      </view>
      <view class="change-view" @tap="changePoint"/>
	  <view class="del-view" v-if="tempData.length>0"  @tap="delRoute"/>

    </view>

<!--    <view class="btn-view">
      <view class="item-module" v-for="(item,index) in itemList" :key="index"
            @tap="toPage">
        <image class="item-img" :src="item.img" mode="scaleToFill"></image>
        <view class="item-name">{{ item.name }}</view>
      </view>
    </view>-->

    <view class="suggest-view" v-if="addressList.length > 0 && ifShowAddress">
      <view class="address-item" v-for="(item,index) in addressList" :key="index" @tap="chooseAddress(item)">
        <view class="address-title">{{ item.title }}</view>
        <view class="address-desc">{{ item.address }}</view>
        <view></view>
      </view>
    </view>

    <view class="page-section page-section-gap">
      <map id="map" style="width: 100%; height: 1200rpx;" :latitude="latitude" :longitude="longitude"
           :polyline="polyline" :markers="markers" :include-points="includePoints">
      </map>
    </view>

    <view class="plan-view">
      <scroll-view class="plan-scroll" :scroll-x="true" :show-scrollbar="false">
        <view class="plan-item" v-for="(item,index) in planList" :key="index" @tap="changePlan(index)">
          <view class="plan-text" :class="index==lineIndex?'plan-text0':''">
            <view class="plan-title">{{ index == 0 ? '方案一' : index == 1 ? '方案二' : '方案三' }}</view>
<!--            <view class="nav-icon-end" @tap.stop="toEndPoint()"></view>-->

            <view class="plan-km">{{ (item.distance / 1000).toFixed(2) }}公里</view>
            <view class="plan-time">预计{{ item.duration |minTime }}</view>
          </view>
          <view class="plan-btn cu-btn" v-if="index==lineIndex" @tap.stop="toEndPoint()">
           <view style="display: flex;align-items: center;flex-direction: column;gap: 10rpx">
             <image :src="icon" style="width: 40rpx;height: 40rpx"/>
              <view>去导航</view>
           </view>
          </view>
          <view class="plan-btn plan-btn0 cu-btn" v-else>
             <view style="display: flex;align-items: center;flex-direction: column;gap: 10rpx">
             <image :src="icon" style="width: 40rpx;height: 40rpx"/>
              <view>去导航</view>
           </view>
          </view>

        </view>
      </scroll-view>


    </view>

    <view class="service-area-view">
      <scroll-view class="scroll-h" :scroll-x="true" :show-scrollbar="false">
        <view v-for="(tab,index) in tabLists" :key="tab.serviceName" class="tab-item" :id="tab.serviceName"
              :data-current="index"
              @tap="chooseTab(index,tab.typeId)">
          <text class="tab-item-title" :class="tabIndex===index ? 'tab-item-title-active' : ''">
            {{ tab.serviceName }}{{ tab.listSize > 0 ? '(' + tab.listSize + ')' : '' }}
          </text>
          <view :class="tabIndex===index ? 'line-view' : ''"></view>
        </view>
      </scroll-view>

      <view class="service-area-list">
        <view class="service-item" v-for="(item,index) in passList" :key="index"
              @tap="selectService(item)">

          <view class="item-top">
            <image class="service-img" :src="item.mainPic?item.mainPic:serviceAreaImg"></image>
            <view class="service-info">
              <view class="service-info-title">
                <view class="service-title">{{ item.serviceAreaName }}</view>
<!--                <view class="service-dir">（{{ item.serviceAreaWay }}）</view>-->
              </view>
              <view class="service-tag">
                <view class="tag-status"
                      :class="item.operatingStatus==0?'status-0':item.operatingStatus==1?'status-1':item.operatingStatus==2?'status-2':''"></view>
                <view :class="item.operatingStatus==1?'tag-open':'tag-close'">
                  {{ item.operatingStatus == 1 ? '开启' : '关闭' }}
                </view>
                <view class="tag-2 tag-wh" v-if="getTag(item.featureLabel,0)"></view>
                <view class="tag-3 tag-wh" v-if="getTag(item.featureLabel,1)"></view>
                <view class="tag-4 tag-wh" v-if="getTag(item.featureLabel,2)"></view>
              </view>
              <view class="service-g">{{ item.expresswayName }}
                <view class="service-distance">{{ (item.distance / 1000).toFixed(2) }} km</view>
              </view>
            </view>
            <view class="nav-icon" @tap.stop="openLoc(item)"></view>
          </view>

          <view class="item-bottom" v-if="item.serviceList&&item.serviceList.length>0">
            <view class="service-list-item" v-for="(item0,index0) in item.serviceList" :key="index0">
              <view class="img-view">
                <view class="tag-24h tag" v-if="item0.isAllDay==1"></view>
                <view class="tag-favour tag" v-if="item0.serviceTypeId==2&&item0.isPreferential==1"></view>
                <image class="service-img0" :src="serviceItemList[item0.serviceTypeId]"></image>
              </view>
              <view class="item0-title">
                <view>{{ item0.shopName }}</view>
                <view class="item0-title-desc">{{ item0.offerService }}</view>
              </view>
              <button class="buy-btn cu-btn" @tap.stop="toBuy(item0,item.serviceAreaWay)"
                      v-if="item0.isJump==1 &&(item0.serviceTypeId==2||item0.serviceTypeId==5)">
                去购买
              </button>
              <button class="buy-btn cu-btn" @tap.stop="toCharge()" v-if="item0.isJump==1 &&(item0.serviceTypeId==7)">
                去充电
              </button>
            </view>

          </view>

        </view>
        <no-more :total="total" node-height="calc(100vh - 1320rpx)" :pageNum="pageNum" :pageSize="pageSize"/>

      </view>


    </view>

  </view>
</template>


<script>

import md5 from './@/common/md5.js';
import {getAllServiceAreaList, getNearOrPassList, serviceTypeListSize} from '@/common/requestUtil/api.js';
import {debounce} from "@/common/util";
import EventManger from "@/common/utils/eventManager";
import icon from '@/static/image/navIcon.png'
export default {
  data() {
    return {
      icon,
      iconPath: 'https://jtminio.chudaoyi.com/hbjt-prod/sas0lnq3nd48z2twnm12.png',
      latitude: 0,
      longitude: 0,
      fromLatitude: 0,
      fromLongitude: 0,

      toLatitude: 0,
      toLongitude: 0,

      fromName: '我的位置',
      toName: '',
      toAddress: '',
      chooseFlag: '',

      polyline: [],
      markers: [],
      includePoints: [],

      tempList: [],
      pageNum: 1,
      pageSize: 10,
      total: 0,
      pageIndex: 1,
      minLat: 0,
      minLnt: 0,
      maxLat: 0,
      maxLnt: 0,
      rectangle: '',

      key: getApp().globalData.KEY,
      sk: getApp().globalData.SK,

      mapApiUrl: 'https://apis.map.qq.com',

      tabLists: [
        {serviceName: '全部', typeId: '', listSize: 0},
        {serviceName: '加油', typeId: '1', listSize: 0},
        {serviceName: '充电', typeId: '7', listSize: 0},
        {serviceName: '商超', typeId: '2', listSize: 0},
        {serviceName: '住宿', typeId: '6', listSize: 0},
        {serviceName: '餐饮', typeId: '5', listSize: 0},
      ],
      serviceItemList: {
        1: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/43dny3ebxd35rf26h2rx.png',
        7: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/qlr0jfr1tcw5r20axfu3.png',
        2: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/iwomhcvduov641s9w31f.png',
        6: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/tc8srba4r50fpogkyi99.png',
        5: 'https://jtminio-uat.chudaoyi.com/hbjt-uat/etd5ieyl18bhf50fey0q.png',
      },
      tabIndex: 0,

      planList: [],

      lineIndex: 0,
      linePl: [],

      tempData: '',

      addressList: [],
      ifShowAddress: true,

      serviceAreaList: [],
      ids: [],
      typeId: '',
      passList: [],
      serviceAreaImg: this.$serviceAreaImg,

      itemList: [
        {
          img: 'https://jtminio.chudaoyi.com/hbjt-prod/o5xa0randptcwyffn7ue.png',
          name: '实时监控'
        },
        {
          img: 'https://jtminio.chudaoyi.com/hbjt-prod/ii184bk7vsuugmbtrqpv.png',
          name: '路况公告'
        },
        {
          img: 'https://jtminio.chudaoyi.com/hbjt-prod/bii9yzuqylns8odwv2pk.png',
          name: '车友互助'
        },
        {
          img: 'https://jtminio.chudaoyi.com/hbjt-prod/y8cogtm9hpt8yp6qax9o.png',
          name: '一键救援'
        },
      ]

    }
  },
  async onLoad(options) {


    console.log(options)
    if (options.ifEdit == 1) {
		await this.getAllList();
      this.fromName = options.fromName;
      this.toName = options.toName;

      this.fromLatitude = options.fromLatitude
      this.fromLongitude = options.fromLongitude

      this.toLatitude = options.toLatitude
      this.toLongitude = options.toLongitude

      this.getMap()

    } else {
		this.getAllList();
      this.fromLatitude = wx.getStorageSync('latitude')
      this.fromLongitude = wx.getStorageSync('longitude')
    }

    this.latitude = wx.getStorageSync('latitude')
    this.longitude = wx.getStorageSync('longitude')

    this.markers.push({
      latitude: this.latitude,
      longitude: this.longitude,
      iconPath: 'https://jtminio.chudaoyi.com/hbjt-prod/y1jxav0mkvt3jdj6a1o1.png',
      width: 25,
      height: 30,
      id: -1
    })
  },
  methods: {
    async getAllList() {
      let that = this
      let data = {};
      await getAllServiceAreaList(data).then(res => {
        that.serviceAreaList = res.data
      });
    },


    async getMap() {
      let that = this
      let reqUrl = `/ws/direction/v1/driving/?from=${this.fromLatitude},${this.fromLongitude}&get_mp=1&key=${this.key}&to=${this.toLatitude},${this.toLongitude}`

      let sig = md5.hexMD5(`${reqUrl}${this.sk}`)
      await uni.request({
        url: `${that.mapApiUrl}${reqUrl}&sig=${sig}`,
        success(res) {
          that.decompressionPoints(res);
          that.rectangle = `${that.minLat},${that.minLnt},${that.maxLat},${that.maxLnt}`

          that.latitude = (that.minLat + that.maxLat) / 2
          that.longitude = (that.minLnt + that.maxLnt) / 2

          let mapContext = wx.createMapContext("map")
          mapContext.includePoints({
            points: [{latitude: that.minLat, longitude: that.minLnt}, {latitude: that.maxLat, longitude: that.maxLnt}]
          })

          console.log('rectangle', that.rectangle)


          that.tempData = that.serviceAreaList.map((item, index) => {
            return {
              id: item.id,
              latitude: item.lat,
              longitude: item.lng,
              iconPath: that.iconPath,
              width: 25,
              height: 30
            };
          });

          that.setpointList(that.tempData);
        }
      })
    },


    setpointList(tempData) {

      let tempPolyline = this.polyline[this.polyline.length - 1];
      let tempMarkers = tempData;
      let endMarkers = [];
      this.ids = []

      for (let i = 0; i < tempMarkers.length; i++) {
        for (let j = 0; j < tempPolyline.points.length; j++) {
          if (this.GetMapDistance(tempPolyline.points[j].latitude, tempPolyline.points[j].longitude, tempMarkers[i].latitude, tempMarkers[i].longitude) <= 0.3
              && this.isRight(tempPolyline, tempMarkers, j, i)) {
            endMarkers.push(tempMarkers[i]);
            this.ids.push(tempMarkers[i].id)
          }
        }
      }

      endMarkers = [...new Set(endMarkers)];

      this.markers = []
      this.markers = endMarkers;

      //设置起点icon
      this.markers.unshift({
        latitude: this.linePl[0][0].latitude,
        longitude: this.linePl[0][0].longitude,
        iconPath: 'https://jtminio.chudaoyi.com/hbjt-prod/y1jxav0mkvt3jdj6a1o1.png',
        width: 25,
        height: 30,
        id: -1
      })

      //设置终点icon
      this.markers.push({
        latitude: this.linePl[0][this.linePl[0].length - 1].latitude,
        longitude: this.linePl[0][this.linePl[0].length - 1].longitude,
        iconPath: 'https://jtminio.chudaoyi.com/hbjt-prod/e0z9icwr8awjo089whtx.png',
        width: 25,
        height: 30,
        id: -2
      })
      this.getNum()
      this.getPassList(true)

    },


    getPassList(ifClean) {
      if (ifClean) {
        this.pageNum = 1
      }
      let that = this
      this.ids = [...new Set(this.ids)]
      let data = {
        ids: this.ids.length > 0 ? this.ids : [0],
        locationLat: wx.getStorageSync('latitude'),
        locationLng: wx.getStorageSync('longitude'),
        typeId: this.typeId,
        pageNum: this.pageNum,
        pageSize: this.pageSize
      };
      getNearOrPassList(data).then(res => {
        that.total = res.data.total;
        if (ifClean) {
          that.passList = res.data.records
        } else {
          that.passList = [...that.passList, ...res.data.records]
        }

      });
    },

    getNum() {
      let that = this
      let data = {
        ids: this.ids.length > 0 ? this.ids.toString() : '0',
      };
      serviceTypeListSize(data).then(res => {
        that.tabLists.forEach(item => {
          if (res.data.length == 0) {
            item.listSize = 0
          } else {
            res.data.forEach(item0 => {
              if (item.typeId == item0.typeId) {
                item.listSize = item0.listSize < 99 ? item0.listSize : 99
              }
            })
          }

        })

      });
    },

    selectService(serviceItem) {
      if (!this.$store.state.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
        return
      }
      uni.navigateTo({
        url: `/pages/serviceArea/serviceAreaDetail?serviceFlag=${this.typeId}&serviceAreaId=${serviceItem.id}`,
      })
    },
    openLoc(item) {
      console.log(item)
      uni.openLocation({
        latitude: parseFloat(item.lat),
        longitude: parseFloat(item.lng),
        name: item.serviceAreaName,
        address: item.address,
        success: function () {
        },
        fail: function (ss) {
        }
      });
    },

    toEndPoint(){
      uni.openLocation({
        latitude: parseFloat(this.toLatitude),
        longitude: parseFloat(this.toLongitude),
        name: this.toName,
        // address: item.address,
        success: function () {
        },
        fail: function (ss) {
        }
      });

    },

    // 计算两点距离
    GetMapDistance(lat1, lng1, lat2, lng2) {
      let MathLeb = Math.PI / 180.0;//经纬度转换成三角函数中度分表形式。
      let radLat1 = Number(lat1 * MathLeb);
      let radLat2 = Number(lat2 * MathLeb);
      let a = radLat1 - radLat2;
      let b = Number(lng1 * MathLeb) - Number(lng2 * MathLeb);
      let s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) +
          Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)));
      s = s * 6378.137;//地球半径;
      s = Math.round(s * 10000) / 10000;//以Km输出
      s = s.toFixed(2);
      return s;
    },
    decompressionPoints(ret) {
      //坐标解压（返回的点串坐标，通过前向差分进行压缩）
      let kr = 1000000;
      const _this = this;
      _this.linePl = []
      _this.planList = []

      ret.data.result.routes.forEach((item) => {
        let coors = item.polyline, pl = [];
        for (let i = 2; i < coors.length; i++) {
          coors[i] = Number(coors[i - 2]) + Number(coors[i]) / kr;
        }
        //将解压后的坐标放入点串数组pl中
        for (let i = 0; i < coors.length; i += 2) {
          if (i === 0) {
            _this.minLat = coors[i];
            _this.maxLat = coors[i];
            _this.minLnt = coors[i + 1];
            _this.maxlnt = coors[i + 1];
          } else {
            if (coors[i] < _this.minLat) {
              _this.minLat = coors[i];
            }
            if (coors[i] > _this.maxLat) {
              _this.maxLat = coors[i];
            }
            if (coors[i + 1] < _this.minLnt) {
              _this.minLnt = coors[i + 1];
            }
            if (coors[i + 1] > _this.maxLnt) {
              _this.maxLnt = coors[i + 1];
            }
          }
          pl.push({latitude: coors[i], longitude: coors[i + 1]})
        }

        _this.linePl.push(pl)

        _this.planList.push({
          distance: item.distance,
          duration: item.duration
        })


      })

      this.setLine(this.lineIndex)

    },

    setLine(lineIndex) {
      this.polyline = []
      this.linePl.forEach((item, index) => {
        if (index != lineIndex) {
          this.polyline.push({
            points: this.linePl[index],
            color: '#a2dcc8',
            width: 6,
            arrowLine: 'true'
          });
        }

      })

      this.polyline.push({
        points: this.linePl[this.lineIndex],
        color: '#4bc76e',
        width: 6,
        arrowLine: 'true'
      });
    },

    //计算坐标是否为线路右侧
    isRight(tempPolyline, tempMarkers, j, i) {
      let m = j + 1;
      let n = j - 1;
      if (j == 0) {
        n = j;
      } else if (j == tempPolyline.points.length - 1) {
        m = j;
      }
      let markrLat = tempMarkers[i].latitude; //服务区点纬度
      let markrLno = tempMarkers[i].longitude; //服务区点经度

      let polylineLat1 = tempPolyline.points[m].latitude; //当前线路前进一个点纬度
      let polylineLno1 = tempPolyline.points[m].longitude; //当前线路前进一个点纬度

      let polylineLat2 = tempPolyline.points[n].latitude; //当前线路后退一个点纬度
      let polylineLno2 = tempPolyline.points[n].longitude; //当前线路后退一个点纬度

      let x2 = parseFloat(polylineLat1) - parseFloat(polylineLat2)
      let x1 = parseFloat(polylineLno1) - parseFloat(polylineLno2)

      let y2 = parseFloat(markrLat) - parseFloat(polylineLat2)
      let y1 = parseFloat(markrLno) - parseFloat(polylineLno2)
      // console.log('x1*y2 - x2*y1', x1 * y2 - x2 * y1)
      return x1 * y2 - x2 * y1 < 0
    },

    async changePlan(index) {
      if (index == this.lineIndex) {
        return
      }
      this.lineIndex = index

      await this.setLine(this.lineIndex)
      await this.setpointList(this.tempData)

    },

    choosePlan(index) {
      let pages = getCurrentPages();

      let prevPage = pages[pages.length - 2].$vm;

      prevPage.ids = this.ids.length > 0 ? this.ids : [0]
      prevPage.fromName = this.fromName;
      prevPage.toName = this.toName;

      prevPage.fromLatitude = this.fromLatitude
      prevPage.fromLongitude = this.fromLongitude
      prevPage.toLatitude = this.toLatitude
      prevPage.toLongitude = this.toLongitude

      uni.navigateBack({
        delta: 1
      });

    },

    chooseTab(index, typeId) {
      this.tabIndex = index
      this.typeId = typeId
      this.getPassList(true)
    },

    confirmFrom: debounce(function () {
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.fromName = this.fromName.replace(/\s+/g, '').replace(regStr, '');
      if (!this.fromName) {
        this.ifShowAddress = false
        return
      }
      this.suggestionAddress(this.fromName)
      this.chooseFlag = 0
    }),

    confirmTo: debounce(function () {
      let regStr = /[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF][\u200D|\uFE0F]|[\uD83C|\uD83D|\uD83E][\uDC00-\uDFFF]|[0-9|*|#]\uFE0F\u20E3|[0-9|#]\u20E3|[\u203C-\u3299]\uFE0F\u200D|[\u203C-\u3299]\uFE0F|[\u2122-\u2B55]|\u303D|[\A9|\AE]\u3030|\uA9|\uAE|\u3030/ig;
      this.toName = this.toName.replace(/\s+/g, '').replace(regStr, '');
      if (!this.toName) {
        this.ifShowAddress = false
        return
      }
      this.suggestionAddress(this.toName)
      this.chooseFlag = 1
    }),

    changePoint() {
      [this.fromName, this.toName] = [this.toName, this.fromName];
      [this.fromLatitude, this.toLatitude] = [this.toLatitude, this.fromLatitude];
      [this.fromLongitude, this.toLongitude] = [this.toLongitude, this.fromLongitude];
      if (this.fromName && this.toName) {
        this.getMap()
      }
    },
	async delRoute(){
		let that = this
		uni.showModal({
		  title: '提示',
		  content: '确认重置路线？',
		  success: function (res) {
		    if (res.confirm) {
				EventManger.emit("delRoute",this.forceDelRoute);
				uni.redirectTo({
					url:"/pages/routeMap/routeMap?ifEdit=0"
				})
		    }
		  }
		});

	},

    chooseAddress(item) {
      console.log(item)

      if (this.chooseFlag == 0) {
        this.fromLatitude = item.location.lat
        this.fromLongitude = item.location.lng
        this.fromName = item.title
      } else {
        this.toLatitude = item.location.lat
        this.toLongitude = item.location.lng
        this.toName = item.title
      }
      this.ifShowAddress = false

      if (this.fromName && this.toName) {
        this.getMap()
      }
    },

    suggestionAddress(keyword) {
      let that = this
      let reqUrl = `/ws/place/v1/suggestion?key=${this.key}&keyword=${keyword}`

      let sig = md5.hexMD5(`${reqUrl}${this.sk}`)
      uni.request({
        url: `${that.mapApiUrl}${reqUrl}&sig=${sig}`,
        success(res) {
          if (res.data.status == 0) {
            console.log(res.data.data,'=========aaa=-----')
            that.addressList = res.data.data
            that.ifShowAddress = true
          }

        }
      })
    },
    toBuy(item, serviceAreaWay) {
      if (!this.$store.state.ifLogin) {
        uni.navigateTo({
          url: '/pages/loginPage/loginPage'
        })
      } else {
        uni.navigateTo({
          url: `/pages/shop/shopDetails?shopId=${item.id}&goodsType=${item.serviceTypeId}&shopName=${item.shopName}&serviceAreaName=${item.serviceAreaName}&serviceAreaWay=${serviceAreaWay}&tel=${item.phone}`
        })
      }
    },

    toCharge() {
      uni.navigateToMiniProgram({
        appId: 'wx215704b67d86b274',
        path: 'page_index/pages/station/detail?stationId=2'
      })
    },

    getTag(tag, type) {
      let flag = false
      if (tag && tag.indexOf('优惠') != -1 && type == 0) {
        flag = true
      }
      if (tag && tag.indexOf('娱乐') != -1 && type == 1) {
        flag = true
      }
      if (tag && tag.indexOf('休闲') != -1 && type == 2) {
        flag = true
      }
      return flag
    },


    toPage(){
      uni.navigateTo({
        url:'/pages/stayTuned/stayTuned'
      })
    }

  },

  onReachBottom() {
    this.pageNum++;
    this.getPassList(false)
  },

  filters: {
    minTime(min) {
      let minTime = "";
      let h = Math.floor(min / 60);
      min -= h * 60;
      if (min == 0) {
        minTime = h ? h + "小时" : "";
      } else {
        minTime = (h ? h + "小时" : "") + (min ? min + "分钟" : "");
      }
      return minTime;
    }
  }
}
</script>

<style lang="scss" scoped>

.service-area-view {
  padding: 0 20rpx 20rpx;

  .scroll-h {
    width: 710rpx;
    height: 60rpx;
    margin-top: 20rpx;
    flex-direction: row;
    white-space: nowrap;

    .tab-item {
      display: inline-block;
      flex-wrap: nowrap;
      min-width: 118rpx;
      text-align: center;
    }

    .tab-item-title {
      color: #666666;
      font-size: 26rpx;
      height: 56rpx;
      line-height: 56rpx;
      flex-wrap: nowrap;
      white-space: nowrap;
    }

    .tab-item-title-active {
      color: #131313;
      font-weight: 700;
      font-size: 30rpx;

    }

    .line-view {
      background: #3388ff;
      height: 4rpx;
      width: 28rpx;
      border-radius: 2rpx;
      margin: 0 auto;
    }
  }

  .service-area-list {
    padding-top: 20rpx;

    .service-item {
      background: #FFFFFF;
      border-radius: 20rpx;
      padding: 30rpx 30rpx 0;
      margin-bottom: 20rpx;

      .item-top {
        width: 100%;
        display: flex;
        position: relative;
        padding-bottom: 30rpx;

        .nav-icon {
          position: absolute;
          right: 0;
          top: 0;
          width: 60rpx;
          height: 60rpx;
          background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/d27nx5rajzsc1lfa1g0t.png");
          background-repeat: no-repeat;
          background-size: 100%;
        }

        .service-img {
          width: 140rpx;
          height: 140rpx;
          border-radius: 15rpx;
        }

        .service-info {
          margin-left: 24rpx;
          display: flex;
          flex-direction: column;
          justify-content: space-around;
          flex: 1;

          .service-info-title {
            display: flex;
            height: 32rpx;
            line-height: 32rpx;

            .service-title {
              font-size: 32rpx;
              font-weight: 700;
            }

            .service-dir {
              font-size: 26rpx;
              color: #666666;
            }
          }

          .service-tag {
            display: flex;
            align-items: center;

            .tag-2 {
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/h1s71q32nplztk7paw7x.png");
              background-repeat: no-repeat;
              background-size: 100%;
            }

            .tag-3 {
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/yd9uhgm6i7zmwkci2i7y.png");
              background-repeat: no-repeat;
              background-size: 100%;
            }

            .tag-4 {
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/m3xjqkn5f53jrrb8ndo8.png");
              background-repeat: no-repeat;
              background-size: 100%;
            }

            .tag-wh {
              width: 46rpx;
              height: 26rpx;
              margin-left: 10rpx;
            }
          }

          .service-g {
            color: #666666;
            font-size: 26rpx;
            display: flex;
            justify-content: space-between;
          }
        }
      }

      .item-bottom {

        .service-list-item {
          height: 140rpx;
          border-top: 1rpx solid #e9e9e9;
          display: flex;
          align-items: center;
          position: relative;
          justify-content: space-between;

          .img-view {
            position: relative;

            .service-img0 {
              width: 80rpx;
              height: 80rpx;
            }

            .tag-24h {
              width: 36rpx;
              height: 22rpx;
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/bypv2v7g8nfgyagwec79.png");
            }

            .tag-favour {
              left: 57rpx;
              width: 30rpx;
              height: 30rpx;
              background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/pdf805zaho7zrha9bcui.png");
            }

            .tag {
              position: absolute;
              background-size: 100%;
              background-repeat: no-repeat;
              z-index: 100;
            }

          }


          .item0-title {
            margin-left: 20rpx;
            flex: 1;

            .item0-title-desc {
              padding-right: 5rpx;
              font-size: 22rpx;
              color: #666666;
            }
          }

          .buy-btn {
            width: 120rpx;
            height: 46rpx;
            padding: 0;
            font-size: 20rpx;
            background: #3388ff;
            color: white;
            border-radius: 10rpx;
          }
        }
      }

    }
  }

}

.plan-view {
  color: #2d2d2d;
  display: flex;

  .plan-scroll {
    width: 750rpx;
    flex-direction: row;
    white-space: nowrap;
    padding: 0 20rpx;
  }

  .plan-item:last-child {
    margin-right: 0;
  }

  .plan-item {
    padding: 30rpx 25rpx 15rpx;
    width: 346rpx;
    height: 164rpx;
    background: white;
    border-radius: 20rpx;
    position: relative;
    margin-right: 20rpx;
    display: inline-block;
    flex-wrap: nowrap;

    .plan-text {
      width: 100%;
      height: 100%;
      display: flex;
      flex-direction: column;
      justify-content: space-around;
      color: #2d2d2d;

      .plan-title {
        font-size: 22rpx;
        font-weight: 700;
      }

      .plan-km {
        font-size: 28rpx;
        font-weight: 700;
      }

      .plan-time {
        font-size: 20rpx;
      }
    }

    .plan-text0 {
      color: #3388ff;
    }


    .plan-btn {
      position: absolute;
      right: 25rpx;
      bottom: 25rpx;
      width: 104rpx;
      height: 94rpx;
      padding: 0;
      font-size: 20rpx;
      background: #3388ff;
      color: white;
      border-radius: 10rpx;
    }

    .plan-btn0 {
      background: #999999;
    }

    .nav-icon-end {
      position: absolute;
      right: 25rpx;
      top: 20rpx;
      width: 50rpx;
      height: 50rpx;
      background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/d27nx5rajzsc1lfa1g0t.png");
      background-repeat: no-repeat;
      background-size: 100%;
    }

  }
}


.map-search-view {
  background: #FFFFFF;
  border-top-right-radius: 20rpx;
  border-top-left-radius: 20rpx;
  width: 710rpx;
  height: 166rpx;
  margin: 25rpx 20rpx 0;
  position: absolute;
  z-index: 1000;
  display: flex;
  align-items: center;
  padding: 0 40rpx;

  .point-view {
    width: 18rpx;
    height: 88rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/gsy1gzukp8e6ntuw4wum.png");
    background-size: 100%;
    background-repeat: no-repeat;
    background-position: center;
  }

  .change-view {
    width: 29rpx;
    height: 36rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/ls3wtxv2b4ttu14bvavx.png");
    background-size: 100%;
    background-repeat: no-repeat;
    background-position: center;
    margin-left: 25rpx;
  }
  .del-view {
    width: 40rpx;
    height: 40rpx;
    background-image: url("https://jtminio.chudaoyi.com/hbjt-prod/9xsbaa9u4qms0j6ciqo4.png");
    background-size: 100%;
    background-repeat: no-repeat;
    background-position: center;
	position: absolute;
	right: 32rpx;
	bottom:5rpx;
  }


  .input-view {
    margin-left: 19rpx;
    line-height: 83rpx;
    padding: 20rpx 0;
    width: 100%;

    .from-view {
      height: 63rpx;
      border-bottom: 1rpx solid #e6e6e6;
    }

    .to-view {
      height: 63rpx;
    }
  }
}

.btn-view{
  background: #FFFFFF;
  border-bottom-left-radius: 20rpx;
  border-bottom-right-radius: 20rpx;
  width: 710rpx;
  height: 120rpx;
  margin: 0 20rpx ;
  position: absolute;
  top: 191rpx;
  z-index: 1000;
  display: flex;
  padding: 0 40rpx;


  .item-module {
    //border-top: 1rpx solid #e6e6e6;
    padding-top: 10rpx;
    width: 157.5rpx;
    text-align: center;
    display: flex;
    flex-direction: column;
    align-items: center;

    .item-img {
      width: 50rpx;
      height: 50rpx;
    }

    .item-name {
      font-size: 24rpx;
      color: #666666;
      margin-top: 5rpx;
    }
  }

}

.suggest-view {
  background: #FFFFFF;
  border-radius: 20rpx;
  width: 710rpx;
  height: 500rpx;
  margin: 200rpx 20rpx 0;
  position: absolute;
  z-index: 1000;
  overflow: auto;
  padding: 0 40rpx;
  box-shadow: 0 2px 20px 0 rgba(0, 0, 0, 0.3);

  .address-item {
    height: 100rpx;
    border-bottom: 1rpx solid #e6e6e6;
    display: flex;
    flex-direction: column;
    justify-content: center;

    &:last-child {
      border-bottom: none;
    }

    .address-desc {
      font-size: 24rpx;
      color: #666666;
    }
  }

}
</style>
