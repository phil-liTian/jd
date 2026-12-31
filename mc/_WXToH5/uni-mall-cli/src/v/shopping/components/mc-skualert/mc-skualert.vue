<template>
  <view>
    <!-- 规格弹框-->
    <view class="normAlert" v-if="isShow">
      <view class="normask" @click="hideAlert" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
      <view :class="'main ' + (isShow ? 'movetop' : 'movedown')">
        <view class="close" @click="hideAlert"><text class="cicon"></text></view>
        <view class="top">
          <view class="top-l"> <image :src="defauleimage"></image></view>
          <view class="top-r" v-if="!skuInfoBoxTemp.notChoose">
            <view class="tit">
              <text v-if="skuInfoBoxTemp.Bonus > 0">{{ skuInfoBoxTemp.Bonus }}{{ jifen }}</text>
              <text v-if="skuInfoBoxTemp.SkuPrice > 0 && skuInfoBoxTemp.Bonus > 0">+{{ skuInfoBoxTemp.SkuPrice }}元</text>
              <text v-if="skuInfoBoxTemp.SkuPrice >= 0 && skuInfoBoxTemp.Bonus <= 0">{{ skuInfoBoxTemp.SkuPrice }}元</text>
            </view>
            <!-- <text wx:if="{{!pintuanIng}}">剩余{{skuInfoBoxTemp.StoreCount}}件</text> -->
          </view>
          <view class="pinstyle" v-if="skuInfoBoxTemp.IsInSeckill">秒杀价</view>
        </view>
        <view :style="(!!skuInfoBoxTemp.customQuanData ? 'height:740rpx' : originalScrollHeight) + ';overflow:auto;' + (!mcQuanIsShowModal ? '-webkit-overflow-scrolling:touch;' : '')">
          <view class="items">
            <block v-for="(fitem, idxitem) in attributes" :key="idxitem">
              <view class="item" :id="'item' + idxitem">
                <view class="item-h3"
                  >{{ fitem.an }}<text class="f_tipcolor" v-if="fitem.showTips">请选择{{ fitem.an }}</text></view
                >
                <view class="item-box colorlist clearfix" v-if="attributes.length == 1 && fitem.pp.length > 0">
                  <block v-if="idxitem === 0">
                    <view
                      v-for="(item, idx) in fitem.pp"
                      :key="idx"
                      :class="'color ' + (currentColor[idxitem] == idx && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                      >{{ item.pn }}</view
                    >
                  </block>
                </view>

                <view class="item-box colorlist clearfix" v-if="attributes.length > 1 && fitem.pp.length > 0">
                  <block v-if="idxitem === 0">
                    <view
                      v-for="(item, idx) in skuone"
                      :key="idx"
                      :class="'color ' + (currentColor[idxitem] == idx && item.canSelected && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 || (!item.canSelected && !fitem.allSelect) ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 || !item.canSelected ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                    >
                      {{ item.pn }}</view
                    >
                  </block>
                  <block v-if="idxitem === 1">
                    <view
                      v-for="(item, idx) in skutwo"
                      :key="idx"
                      :class="'color ' + (currentColor[idxitem] == idx && item.canSelected && !fitem.showTips ? 'active' : '') + ' ' + (skuInfoBoxTemp.StoreCount < 0 || (!item.canSelected && !fitem.allSelect) ? 'disabled' : '')"
                      :disabled="skuInfoBoxTemp.StoreCount < 0 || !item.canSelected ? true : false"
                      @click="checkcolor"
                      :data-current="[idxitem, idx]"
                      :data-currentid="item"
                    >
                      {{ item.pn }}</view
                    >
                  </block>
                </view>
              </view>
            </block>
            <view class="item" id="item2" v-if="!detailsData.isShoppingCartPage">
              <view class="item-h3">数量</view>
              <view class="item-box mccountfix">
                <view class="numbox clearfix">
                  <mc-count :v="skuInfoBoxTemp.countvalue" countType="small" :min="skuInfoBoxTemp.minLimit" :max="skuInfoBoxTemp.maxlimit" @callback="callbackA" :isTrue="false"></mc-count>
                </view>
                <view class="limitdes" v-if="detailsData.HasQtyLimit || detailsData.StartNum > 0">{{ detailsData.QtyLimitDesc }}</view>
              </view>
            </view>
            <view class="item" v-if="!!skuInfoBoxTemp.customQuanData">
              <view class="item-h3">券信息</view>
              <mc-quan ref="mcquan" :customQuanData="skuInfoBoxTemp.customQuanData" @handleIsShowModal="handleIsShowModal"></mc-quan>
            </view>
          </view>
        </view>

        <view class="fixb_btn" style="display: block" v-if="!skuInfoBoxTemp.notChoose">
          <button
            class="btn2"
            v-if="skuInfoBoxTemp.notChoose || (skuInfoBoxTemp.StoreCount > 0 && skuInfoBoxTemp.maxlimit > 0)"
            data-tap="tapProxy"
            @click="hideAlert"
            data-eventarg="DSSPXQskuClickOK"
            data-iconname="detailsData.Name"
            data-refid="sure"
            >确定</button
          >
          <button v-if="skuInfoBoxTemp.StoreCount < 1" class="disabled fl" disabled="disabled">已售罄</button>
          <button v-if="skuInfoBoxTemp.maxlimit < 1 && skuInfoBoxTemp.StoreCount > 0" class="disabled fl" disabled="disabled">已达上限</button>
          <view class="name" v-if="!detailsData.isShoppingCartPage">
            <text v-if="allprice.bouns > 0"
              ><text class="f-bold">{{ allprice.bouns }}</text
              >{{ jifen }}</text
            >
            <text v-if="allprice.price > 0 && allprice.bouns > 0"
              >+<text class="f-bold">{{ allprice.price }}</text
              >元</text
            >
            <text v-if="allprice.price >= 0 && allprice.bouns <= 0">
              <text class="f-bold">{{ allprice.price }}</text
              >元
            </text>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  export default {
    data() {
      return {
        skuInfoBoxTemp: {},
        detailsData: {},
        attributes: [],
        attributesarrcopy: [],
        skuone: [],
        skutwo: [],
        allprice: {},
        defauleimage: '',
        currentColor: [],
        chooseStr: [],
        sellnum: 1,
        originalScrollHeight: 480,
        jifen: '积分',
        mcQuanIsShowModal: false, // 券组件中是否显示了弹窗
        isbuynows: false,
      }
    },
    props: {
      isShow: {
        type: Boolean,
        default: false,
      },
      detailObj: {
        type: Object,
        default: () => {},
      },
    },
    watch: {
      detailObj: {
        handler: function (newVal) {
          if (newVal) {
            this.originalScrollHeight = 'height:' + ((uni.getSystemInfoSync().windowWidth / 750) * 480).toFixed(0) + 'px'
            this.detailsData = newVal
          }
        },
        immediate: true,
      },
    },
    mounted() {
      this.jifen = this.$store.getters.ext.jifen
    },
    methods: {
      //起售数量
      setStartNumber(isbuynow) {
        this.isbuynows = isbuynow
        const countss = this.skuInfoBoxTemp.StoreCount < 1 ? 0 : this.skuInfoBoxTemp.StoreCount >= this.detailsData.StartNum && this.detailsData.StartNum > 0 && isbuynow ? this.detailsData.StartNum : 1
        const allpricie = this.skuInfoBoxTemp.SkuPrice * this.detailsData.StartNum
        const allbons = this.skuInfoBoxTemp.Bonus * this.detailsData.StartNum
        this.allprice = {
          price: allpricie.toFixed(2),
          bouns: allbons.toFixed(0),
        }
        this.skuInfoBoxTemp = Object.assign({}, this.skuInfoBoxTemp, { countvalue: countss })
      },
      // 接收券组件抛出组件中是否显示了弹窗
      handleIsShowModal(val) {
        this.mcQuanIsShowModal = val
      },
      //数量获取
      callbackA(e) {
        const sellnum = parseInt(e.detail.count)
        if (sellnum > this.skuInfoBoxTemp.maxlimit) {
          this.$common.showToast('当前商品已达到购买上限')
        }
        let allprice = sellnum * parseFloat(this.skuInfoBoxTemp.SkuPrice)
        let allbons = sellnum * parseFloat(this.skuInfoBoxTemp.Bonus)
        if (sellnum < 1) {
          allbons = parseFloat(this.skuInfoBoxTemp.Bonus)
          allprice = parseFloat(this.skuInfoBoxTemp.SkuPrice)
        }
        this.sellnum = sellnum
        this.allprice = {
          price: allprice.toFixed(2),
          bouns: allbons,
        }
      },
      // 数量-1
      cutnum() {
        const sellnum = this.sellnum > 1 ? this.sellnum - 1 : 1
        let allprice = sellnum * this.skuInfoBoxTemp.SkuPrice.toFixed(2)
        let allbons = sellnum * this.skuInfoBoxTemp.Bonus.toFixed(0)
        if (sellnum < 1) {
          allbons = parseFloat(this.skuInfoBoxTemp.Bonus)
          allprice = parseFloat(this.skuInfoBoxTemp.SkuPrice)
        }
        this.sellnum = sellnum
        this.allprice = {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        }
      },
      //数量+1
      addnum() {
        let sellnum = this.sellnum + 1
        if (this.detailsData.HasQtyLimit) {
          sellnum = this.sellnum > this.detailsData.QtyLimit ? this.sellnum - 1 : this.sellnum
        }
        let allprice = sellnum * this.skuInfoBoxTemp.SkuPrice.toFixed(2)
        let allbons = sellnum * this.skuInfoBoxTemp.Bonus.toFixed(0)
        if (sellnum < 1) {
          allbons = parseFloat(this.skuInfoBoxTemp.Bonus)
          allprice = parseFloat(this.skuInfoBoxTemp.SkuPrice)
        }
        this.sellnum = sellnum
        this.allprice = {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        }
      },
      //  选择sku
      checkcolor(e) {
        const defaultChooseIdArr = this.chooseIdarr
        const defaultChooseIndex = this.currentColor
        const nowdata = e.currentTarget.dataset.currentid
        const nowid = nowdata.avi
        const nowselectindex = e.currentTarget.dataset.current
        defaultChooseIdArr.splice(nowselectindex[0], 1, nowid)
        if (this.attributes.length > 1) {
          if (this.skuInfoBoxTemp.StoreCount < 0 || (!nowdata.canSelected && !this.skuInfoBoxTemp.notChoose) || !nowdata.canSelected) {
            return
          }
          if (nowselectindex[1] == defaultChooseIndex[nowselectindex[0]] && !this.attributes[nowselectindex[0]].showTips) {
            this.attributes[nowselectindex[0]].showTips = true
            defaultChooseIdArr[nowselectindex[0]] = 0
            this.currentColor[nowselectindex[0]] = -1
          } else {
            this.attributes[nowselectindex[0]].showTips = false
          }
          if (this.attributes[0].showTips && this.attributes[1].showTips) {
            this.attributes[0].allSelect = true
            this.attributes[1].allSelect = true
          } else {
            this.attributes[0].allSelect = false
            this.attributes[1].allSelect = false
          }
        } else {
          if (this.skuInfoBoxTemp.StoreCount < 0) {
            return
          }
        }
        this.chooseIdarr = defaultChooseIdArr
        this.aVSelected(defaultChooseIdArr)
        this.selectedDeal(defaultChooseIdArr, nowselectindex, nowid)
        // this.attributes = this.attributes
      },
      //商品规格选中处理
      aVSelected(choseidarr) {
        const proidstr = choseidarr.join(',')
        const arr = this.detailsData.SkuList
        const defaultSku = arr.find((item) => {
          if (proidstr == item.PropertyValueIds) return item
        })
        if (defaultSku == null || this.attributes[0].showTips || this.attributes[0].allSelect || this.attributes[0].showTips || this.attributes[0].allSelect) {
          this.skuInfoBoxTemp = {
            notChoose: true,
          }
          return
        }
        if (this.attributes.length > 1) {
          const canContinue = this.attributes[0].showTips || this.attributes[0].allSelect || this.attributes[1].showTips || this.attributes[1].allSelect
          if (canContinue) {
            defaultSku.notChoose = true
          } else {
            defaultSku.notChoose = false
          }
        }
        defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : defaultSku.StoreCount >= this.detailsData.StartNum && this.detailsData.StartNum > 0 && this.isbuynows ? this.detailsData.StartNum : 1
        defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
        defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
        // this.pindata.propertyValueIds = defaultSku.PropertyValueIds
        if (defaultSku?.PutInIDList?.length) {
          const quanList = defaultSku.PutInIDList.map((item) => {
            return {
              ID: item,
              showCustomText: true,
              quanText: 'X1',
            }
          })
          defaultSku.customQuanData = {
            maxDisplay: '',
            //最大展示条数
            quanList: quanList,
          }
        }
        this.skuInfoBoxTemp = defaultSku
        this.pintuanIng = defaultSku.OnGroupingType == 1
        // this.pindata = this.pindata
        let allprice = this.sellnum * parseFloat(defaultSku.SkuPrice)
        let allbons = this.sellnum * parseFloat(defaultSku.Bonus)
        if (defaultSku.StoreCount < 1) {
          allbons = 0
          allprice = 0.0
        }
        if (this.sellnum < 1) {
          allbons = parseFloat(defaultSku.Bonus)
          allprice = parseFloat(defaultSku.SkuPrice)
        }
        this.allprice = {
          price: allprice.toFixed(2),
          bouns: allbons.toFixed(0),
        }
        this.judgeShowPinOrSkill()
      },
      initAttributeData() {
        const attrl = this.detailsData.PropertyValueList

        if (!attrl) {
          return
        }
        this.defauleimage = this.detailsData?.PhotoDefault
        const attributesarr = []
        const skuarr = this.detailsData.SkuList
        attrl.forEach((item, i) => {
          let index = 0
          const needpush = skuarr.some((items) => {
            return items.PropertyValueIds.indexOf(item.ID) > -1
          })
          if (needpush) {
            index = attributesarr.findIndex((item1) => {
              return item1.ai === item.PropertyID
            })
            index = index >= 0 ? index : 0
            if (attributesarr.length > 0 && attributesarr[index].ai === item.PropertyID) {
              attributesarr[index].pp.push({
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
                infor: [],
              })
              attributesarr[index].ids.push({
                id: item.ID,
                infor: [],
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
            } else {
              attributesarr.push({
                ai: item.PropertyID,
                an: item.PropertyName,
                pp: [],
                ids: [],
              })
              attributesarr.length !== 1 ? index++ : ''
              attributesarr[index].pp.push({
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
              attributesarr[index].ids.push({
                id: item.ID,
                infor: [],
                avi: item.ID,
                pn: item.PropertyValue,
                img: item.PropertyImg,
              })
            }
          }
        })
        attributesarr.forEach((item, i) => {
          const idsecd = item.ids
          item.pp?.forEach((items, g) => {
            let inforpushArray = []
            const idsg = items.avi
            skuarr.forEach((item0, j) => {
              const proidia = item0.PropertyValueIds
              if (attributesarr.length < 2 && proidia.indexOf(idsg) > -1) {
                inforpushArray = attributesarr[0].pp
              }
              if (proidia.indexOf(idsg) > -1 && attributesarr.length > 1) {
                let indexi = 0
                if (i === 1) {
                  indexi = 0
                }
                if (i === 0) {
                  indexi = 1
                }
                const ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
                ppArray.forEach((item2) => {
                  const secids = item2.avi
                  if (proidia.indexOf(secids) > -1) {
                    item2.canSelected = true
                    inforpushArray.push(JSON.parse(JSON.stringify(item2)))
                  }
                })
              }
            })
            idsecd[g].infor = inforpushArray
          })
        })
        if (attributesarr.length > 1) {
          attributesarr.forEach((item, i) => {
            const idsecd = item.ids
            let indexi
            if (i === 1) {
              indexi = 0
            }
            if (i === 0) {
              indexi = 1
            }
            const ppArray = JSON.parse(JSON.stringify(attributesarr[indexi].pp))
            ppArray.forEach((items, m) => {
              const secids = items.avi
              idsecd.forEach((item2, w) => {
                let iscontain = false
                const inforArray = JSON.parse(JSON.stringify(item2.infor))
                inforArray.forEach((item3, p) => {
                  const inforAvi = item3.avi
                  if (inforAvi == secids) {
                    iscontain = true
                  }
                  if (p == inforArray.length - 1 && !iscontain) {
                    items.canSelected = false
                    inforArray.push(items)
                  }
                })
                item2.infor = inforArray.sort(this.compare('avi'))
              })
            })
          })
        }
        this.attributes = attributesarr
      },

      setDefaultSku() {
        const skuData = this.detailsData.SkuList
        const defaultSku = skuData.find((item) => {
          if (item.isDefault) {
            return item
          }
        })
        if (!this.$common.isNullOrEmpty(defaultSku)) {
          if (defaultSku.HasSeckillPreview) {
            defaultSku.secPreTime = this.$common.dateFormat(defaultSku.SeckillPreviewBeginTime, 'MM月dd日 HH:mm')
          }
          defaultSku.SkuPrice = parseFloat(defaultSku.SkuPrice)
          defaultSku.Bonus = parseFloat(defaultSku.Bonus)
          defaultSku.countvalue = defaultSku.StoreCount < 1 ? 0 : 1
          defaultSku.minLimit = defaultSku.StoreCount < 1 ? 0 : 1
          defaultSku.QtyLimit = this.$common.isNullOrEmpty(defaultSku.QtyLimit) ? defaultSku.StoreCount : defaultSku.QtyLimit
          defaultSku.maxlimit = defaultSku.StoreCount < 1 ? 0 : Math.min(defaultSku.StoreCount, defaultSku.QtyLimit)
          const proidArray = defaultSku.PropertyValueIds.split(',')
          if (defaultSku?.PutInIDList?.length) {
            const quanList = defaultSku.PutInIDList.map((item) => {
              return {
                ID: item,
                showCustomText: true,
                quanText: 'X1',
              }
            })
            defaultSku.customQuanData = {
              maxDisplay: '',
              //最大展示条数
              quanList: quanList,
            }
          }
          const allpricie = defaultSku.SkuPrice
          const allbons = defaultSku.Bonus
          this.allprice = {
            price: allpricie.toFixed(2),
            bouns: allbons.toFixed(0),
          }
          this.chooseIdarr = proidArray
          this.skuInfoBoxTemp = defaultSku
          this.selectedDeal(proidArray, '')
          this.judgeShowPinOrSkill(true)
        }
      },
      // 选中商品处理
      selectedDeal(chooseidarr, nowselectindex, nowid) {
        const proidArray = chooseidarr
        const arr = this.attributes
        let indexarr = []
        let skuNameStr = []
        let skuones = this.skuone
        let skutwos = this.skutwo
        let nowindex = []
        if (!this.$common.isNullOrEmpty(nowid)) {
          nowindex = this.checkID(nowselectindex, nowid)
        }
        if (nowselectindex[0] == 0) {
          if (!this.$common.isNullOrEmpty(skuones[nowindex[1]].img)) {
            this.defauleimage = this.$common.formatImgUrl(skuones[nowindex[1]].img, 160, 160, 0, 100, 'png')
          }
          skutwos = JSON.parse(JSON.stringify(arr[0].ids[nowindex[1]].infor))
          if (chooseidarr[nowselectindex[0]] == 0) {
            skutwos.forEach((item) => {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
            if (this.attributes[0].allSelect) {
              skuones.forEach((item) => {
                if (!item.canSelected) {
                  item.canSelected = true
                }
              })
            }
          }
          const datanow = this.chooseid(chooseidarr, skutwos)
          if (arr.length > 1) {
            skuNameStr = [skuones[nowselectindex[1]].pn, datanow.skuNameStr]
            indexarr = [nowselectindex[1], datanow.id]
          }
        }
        if (nowselectindex[0] == 1) {
          skuones = JSON.parse(JSON.stringify(arr[1].ids[nowindex[1]].infor))
          //如果关联规格全部没选中则当前规格可全部选中
          if (chooseidarr[nowselectindex[0]] == 0) {
            skuones.forEach((item) => {
              if (!item.canSelected) {
                item.canSelected = true
              }
            })
            if (this.attributes[0].allSelect) {
              skutwos.forEach((item) => {
                if (!item.canSelected) {
                  item.canSelected = true
                }
              })
            }
          }
          const datanow = this.chooseid(chooseidarr, skuones)
          skuNameStr = [datanow.skuNameStr, skutwos[nowselectindex[1]].pn]
          indexarr = [datanow.id, nowselectindex[1]]
        }

        if (nowselectindex == '' || arr.length < 2) {
          proidArray.forEach((item) => {
            const proid = parseInt(item)
            arr.forEach((items, j) => {
              items.pp.forEach((item1, k) => {
                if (item1.avi === proid) {
                  indexarr.push(k)
                  skuNameStr.push(item1.pn)
                  if (!this.$common.isNullOrEmpty(item1.img)) {
                    this.defauleimage = this.$common.formatImgUrl(item1.img, 160, 160, 0, 100, 'png')
                  }
                  return
                }
              })
            })
          })
          skuones = arr.length > 1 ? arr[1].ids[indexarr[1]].infor : arr[0].ids
          skutwos = arr.length > 1 ? arr[0].ids[indexarr[0]].infor : []
        }
        this.currentColor = indexarr
        this.chooseStr = skuNameStr.join(';')
        this.skuone = skuones
        this.skutwo = skutwos
      },
      copyattriArray(copyarray) {
        let arry1 = []
        copyarray.forEach((item) => {
          arry1 = arry1.concat(item)
        })
        return arry1
      },
      //判断显示拼团还是 秒杀
      judgeShowPinOrSkill(isdefault) {
        const skutempledata = this.skuInfoBoxTemp
        let showPrice = 0
        let showPoint = 0
        if (skutempledata.OnGroupingType == 1) {
          //正在拼团
          skutempledata.showOnActiveTime = true
          skutempledata.showPreviewActiveTime = false
          skutempledata.onactiveTime = skutempledata.GroupETime
          showPrice = skutempledata.GroupSalePrice
          showPoint = skutempledata.GroupPoint
        } else if (skutempledata.IsInSeckill) {
          //正在秒杀
          skutempledata.showOnActiveTime = true
          skutempledata.showPreviewActiveTime = false
          skutempledata.onactiveTime = skutempledata.SeckillEndTime
          showPrice = skutempledata.SkuPrice
          showPoint = skutempledata.Bonus
        } else {
          if (skutempledata.HasSeckillPreview && skutempledata.OnGroupingType == 2) {
            //秒杀拼团预告
            const sekilltime = +new Date(this.$common.dateFormat(skutempledata.SeckillPreviewBeginTime, 'yyyy/MM/dd HH:mm:ss'))
            const groupTime = +new Date(this.$common.dateFormat(skutempledata.GroupSTime, 'yyyy/MM/dd HH:mm:ss'))
            skutempledata.showPreviewActiveTime = true
            skutempledata.showOnActiveTime = false

            if (sekilltime > groupTime) {
              skutempledata.onactiveTime = skutempledata.GroupSTime
              skutempledata.showgroupPreview = true
              showPrice = skutempledata.GroupSalePrice
              showPoint = skutempledata.GroupPoint
            } else {
              skutempledata.onactiveTime = skutempledata.SeckillPreviewBeginTime
              skutempledata.showskillPreview = true
              showPrice = skutempledata.SeckillPreviewPrice
              showPoint = skutempledata.SeckillPreviewPoints
            }
          } else {
            if (skutempledata.HasSeckillPreview) {
              skutempledata.onactiveTime = skutempledata.SeckillPreviewBeginTime
              skutempledata.showskillPreview = true
              skutempledata.showPreviewActiveTime = true
              skutempledata.showOnActiveTime = false
              showPrice = skutempledata.SeckillPreviewPrice
              showPoint = skutempledata.SeckillPreviewPoints
            }

            if (skutempledata.OnGroupingType == 2) {
              skutempledata.showPreviewActiveTime = true
              skutempledata.showOnActiveTime = false
              skutempledata.onactiveTime = skutempledata.GroupSTime
              skutempledata.showgroupPreview = true
              showPrice = skutempledata.GroupSalePrice
              showPoint = skutempledata.GroupPoint
            }
          }
        }
        skutempledata.showPrice = showPrice
        skutempledata.showPoint = showPoint
        skutempledata.showMarkting = skutempledata.showPreviewActiveTime || skutempledata.showOnActiveTime
        this.skuInfoBoxTemp = this.addActiveMark(skutempledata)
        if (isdefault) {
          this.$emit('chooseSkuObjFuc', { isSure: false, chooseStr: this.chooseStr, chooseCount: this.sellnum, chooseIdarr: this.chooseIdarr, skuObj: this.skuInfoBoxTemp, allprice: this.allprice })
        }
      },
      //处理选中的id
      chooseid: function (chooseidarr, arr) {
        const chooseidstr = chooseidarr.join(',')
        let handlereturnobj = {}
        arr.forEach((items, indexs) => {
          if (chooseidstr.indexOf(items.avi) > -1) {
            handlereturnobj = { id: indexs, skuNameStr: items.pn }
          }
        })
        return handlereturnobj
      },
      // 选中的id
      checkID: function (nowselectindex, nowid) {
        const selectedindexarr = [nowselectindex[0]]
        let index = 0
        index = this.attributes[nowselectindex[0]].ids.findIndex((item) => {
          return nowid === item.id
        })
        selectedindexarr.push(index)
        return selectedindexarr
      },
      addActiveMark(skuData) {
        skuData.isShowActiveMark = false //是否展示 活动标签
        if (skuData.IsInSeckill || skuData.OnDisType == 1) {
          skuData.isShowActiveMark = true
          skuData.activeMarkData = []
          if (skuData.OnDisType == 1) {
            skuData.activeMarkData.push({
              tit: '推广',
              subtit: '该商品正在参与“小分享，赚大钱”活动',
            })
          } else {
            skuData.activeMarkData.push({
              tit: '秒杀',
              subtit: '该商品参与秒杀活动，不与其他优惠同享',
            })
          }
        }
        return skuData
      },
      compare: function (property) {
        return function (a, b) {
          var value1 = a[property]
          var value2 = b[property]
          return value1 - value2
        }
      },
      hideAlert(e) {
        this.$emit('cancleSkuAlert')
        const isSure = !this.$common.isNullOrEmpty(e.currentTarget.dataset.refid)
        this.$emit('chooseSkuObjFuc', { isSure: isSure, chooseStr: this.chooseStr, chooseCount: this.sellnum, chooseIdarr: this.chooseIdarr, skuObj: this.skuInfoBoxTemp, allprice: this.allprice })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .normAlert {
    position: fixed;
    top: 0;
    left: 0;
    z-index: 999;
    width: 100%;
    height: 100%;

    .normask {
      background: rgba(0, 0, 0, 0.6);
      position: fixed;
      top: 0;
      left: 0;
      z-index: 100;
      width: 100%;
      height: 100%;
    }
    .main {
      width: 100%;
      position: absolute;
      left: 0;
      bottom: -100%;
      padding: 32rpx;
      padding-bottom: calc(100rpx + var(--safe-bottom));
      background: #ffffff;
      border-radius: 24rpx 24rpx 0 0;
      z-index: 101;
      //animation: movetop 0.5s forwards;
      &.movetop {
        animation: movetop 0.5s forwards;
      }
      &.movedown {
        animation: movedown 0.5s forwards;
      }
      .close {
        position: absolute;
        top: 30rpx;
        right: 20rpx;
        width: 50rpx;
        height: 50rpx;
        z-index: 22;
        &:before,
        &:after {
          position: absolute;
          left: 20rpx;
          content: ' ';
          height: 42rpx;
          width: 2rpx;
          background-color: #999;
        }
        &:before {
          transform: rotate(45deg);
        }
        &:after {
          transform: rotate(-45deg);
        }
      }
    }

    .top {
      display: flex;
      align-items: center;
      padding-bottom: 32rpx;
      border-bottom: 1px solid $bg-gray-color;

      .top-l {
        width: 160rpx;
        height: 160rpx;
        border-radius: 16rpx;
        image {
          width: 160rpx;
          height: 160rpx;
          border-radius: 16rpx;
        }
      }

      .pinstyle {
        border: 1rpx solid #f76a49;
        margin-top: -5rpx;
        margin-left: 10rpx;
        width: 76rpx;
        height: 30rpx;
        font-size: 20rpx;
        color: #f76a49;
        opacity: 0.5;
        border-radius: 4rpx;
        display: flex;
        align-items: center;
        justify-content: center;
      }

      .top-r {
        margin-left: 20rpx;
        .tit {
          font-size: 32rpx;
          color: #444;
          margin-bottom: 10rpx;
        }

        > text {
          font-size: 22rpx;
          color: #999;
        }
      }
    }
    .items {
      position: relative;
      .item {
        padding: 16rpx 0;
        .item-h3 {
          font-size: 28rpx;
          color: #666;
          line-height: 50rpx;
          .f_tipcolor {
            margin-left: 20rpx;
          }
        }
        .item-box {
          display: flex;
          flex-direction: row;
          align-content: space-between;
          flex-wrap: wrap;
          &.colorlist {
            .color {
              float: left;
              background: #eeeeee;
              padding: 0 35rpx;
              line-height: 56rpx;
              border-radius: 28rpx;
              font-size: 28rpx;
              color: #444444;
              border: 1px solid #eeeeee;
              margin: 14rpx;
              &.active {
                background: rgba(245, 166, 35, 0.08);
                border: 1px solid $theme-color;
                color: $theme-color;
              }
              &.disabled {
                opacity: 0.3;
                text-decoration: line-through;
              }
            }
          }
          .numbox {
            margin-left: 14rpx;
          }
          &.mccountfix {
            display: flex;
            align-items: center;
          }
          .limitdes {
            font-size: 24rpx;
            color: #f76a49;
            padding-left: 20rpx;
          }
        }
      }
    }

    .fixb_btn {
      position: absolute;
      .name {
        float: right;
        line-height: 80rpx;
        font-size: 24rpx;
        color: #999;
        text {
          font-size: 32rpx;
          color: $theme-color;
          text-align: right;
          margin: 0 6rpx;
        }
      }
      button {
        width: 232rpx;
        float: right;
        margin-left: 20rpx;
        font-size: 32rpx;
        &.disabled {
          color: #fff;
        }
      }
    }
  }
  @keyframes movetop {
    0% {
      bottom: -100%;
    }
    100% {
      bottom: 0;
    }
  }
  @keyframes movedown {
    0% {
      bottom: 0;
    }
    100% {
      bottom: -100%;
    }
  }
</style>
