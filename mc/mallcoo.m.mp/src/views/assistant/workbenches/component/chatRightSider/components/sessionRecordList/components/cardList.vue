<template>
  <div>
    <div class="mgsearchtit">
      <div class="mgsearchtit">
        <el-table ref="multipleTable" stripe :data="clist" style="width: 100%">
          <el-table-column prop="sessionId" label="会话ID" width="160" />
          <el-table-column prop="uuid" label="游客ID" width="160" />
          <el-table-column prop="userId" label="用户ID" width="160" />
          <el-table-column prop="memberCardNo" label="会员卡号" width="160" />
          <el-table-column prop="displayName" label="用户名称" width="160" />
          <el-table-column prop="customerType" label="会话用户类型" width="160">
            <template slot-scope="{ row }">
              {{ { 1: "游客", 2: "普通用户", 3: "会员", 4: "后台用户" }[row.customerType] }}
            </template>
          </el-table-column>
          <!-- <el-table-column prop="scene" label="应用场景" width="160">
            <template slot-scope="{ row }">
              {{ { 1: "消费助手", 2: "客服助理" }[row.scene] }}
            </template>
          </el-table-column> -->
          <el-table-column prop="chatWithKf" label="是否客服接入" width="160">
            <template slot-scope="{ row }">
              {{ { true: "是", false: "否" }[row.chatWithKf] }}
            </template>
          </el-table-column>
          <el-table-column prop="lastKfName" label="最终客服坐席" width="160" />
          <el-table-column prop="beginTime" label="会话发起时间" width="180" />
          <el-table-column prop="endTime" label="会话结束时间" width="180" />
          <el-table-column label="操作" fixed="right" width="160">
            <template slot-scope="scope">
              <el-button type="primary" size="small" @click="exchangecus(scope.$index)">查看会话详情</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="pagingation_foot">
        <el-pagination :page.sync="sub.pageIndex" :limit.sync="sub.pageSize" :total="sub.totalCount" @pagination="doPagination" />
      </div>
    </div>
    <el-dialog :visible.sync="dialogModel" :title="`会话记录（会话组ID：${curcustomtag}）`" width="700px">
      <div class="mg-operation-box disflex">
        <!--客户列表&聊天记录列表-->
        <div class="conleftlist" style="display: none">
          <div class="conslist">
            <h4>客户</h4>
            <div class="clist">
              <div class="bar" :class="cindex == index ? 'active' : ''" v-for="(item, index) in clist" :key="index" @click="exchangecus(index)">
                <img :src="item.headImg" />
                <div class="con">
                  <div>
                    {{ item.displayName }} <span :class="'custype' + item.customerType" v-if="item.customName">@{{ item.customName }}</span>
                  </div>
                  <div class="chatwords" ref="highlightedText" v-html="item.highlightKeyword"></div>
                </div>
              </div>
            </div>
          </div>
          <!-- 加载更多 -->
          <el-button
            v-if="clist.length && !sub.isOver"
            :loading="sub.loading"
            type="primary"
            size="default"
            style="display: block; margin: 15px auto"
            @click="getCustomerList(false)"
            >{{ sub.loading ? "加载中" : "点击加载更多" }}</el-button
          >

          <!-- 暂无数据 -->
          <div v-if="sub.pageIndex === 1 && !clist.length" class="no-session-data">暂无数据</div>
        </div>

        <!--会话记录-->
        <div class="conright">
          <div class="mainwrap" id="thirdListWrapper">
            <!-- 加载更多 -->
            <el-button
              v-if="aiContentArr.length && !sublist.isOver"
              :loading="sublist.loading"
              type="primary"
              size="default"
              style="display: block; margin: 15px auto"
              @click="getSessionList(curcustomtag, false)"
              >{{ sublist.loading ? "加载中" : "点击加载更多" }}</el-button
            >

            <div class="main_li" v-for="(item, index) in aiContentArr" :key="index">
              <div class="timetip" v-if="item.showtime">{{ item.sendtimenew }}</div>
              <!--提示语-->
              <div class="wordtips" v-if="item.showtips">
                <span>{{ item.searchableContent }}</span>
              </div>

              <div class="mainitem" :class="item.fromType == 1 ? 'right' : 'left'" v-else>
                <img :src="item.headImg" class="mainlogo" v-if="item.showheadimg" />

                <!--人工客服-->
                <template v-if="item.messageType == 1001 || item.messageType == 1002">
                  <!--位于中间的-->
                  <div class="service_main" v-if="item.uiobj.status == 4">
                    <div class="li_type10">
                      <div class="head">
                        <img :src="item.uiobj.kfHeadImg" mode="scaleToFill" />
                      </div>
                      <div class="service_text">
                        <div class="title">{{ item.uiobj.kfName }}</div>
                        <div class="">人工客服</div>
                      </div>
                    </div>
                  </div>
                  <!--卡片式-->
                  <div class="li_type li_type6" v-else>
                    <div class="nav_bottom_img">
                      <img src="https://i1.mallcoo.cn/sp_mall/71k1ee03-e8b2-44cf-a60d-92ff8c596140.png" mode="scaleToFill" />
                    </div>
                    <div class="li_text">
                      <div v-if="item.searchableContent">
                        <span>{{ item.searchableContent }}</span>
                      </div>
                      <div class="cancel_btn" v-if="item.uiobj.status == 3">取消排队</div>
                    </div>
                  </div>
                </template>

                <!--录入积分-->
                <template v-else-if="item.messageType == 1003">
                  <div class="li_type li_type6">
                    <div class="user_info">
                      <div class="left">
                        <img :src="item.uiobj.binaryContent.headImg || 'https://i1.mallcoo.cn/sp_mall/73naod4d-2715-4f0d-87e2-9c3818677968.png'" />
                      </div>
                      <div class="right">
                        <div class="right_top">
                          <div class="user_name">{{ item.uiobj.binaryContent.nickName || "--" }}</div>
                          <div class="user_card">{{ item.uiobj.binaryContent.cardTitle || "--" }}</div>
                        </div>
                        <div class="right_bottom">
                          当前积分
                          <div class="right_bonus">{{ item.uiobj.binaryContent.bonus || "--" }}</div>
                        </div>
                      </div>
                    </div>
                    <div
                      v-if="item.uiobj.binaryContent && item.uiobj.binaryContent.pointWay && item.uiobj.binaryContent.pointWay.length < 2"
                      class="nav_bottom_img"
                    >
                      <img v-if="item.uiobj.binaryContent.pointWay[0].type == 1" src="https://i1.mallcoo.cn/sp_mall/7dmfta4e-461f-4f1e-8d49-9d6f05ea7711.png" />
                      <img v-if="item.uiobj.binaryContent.pointWay[0].type == 2" src="https://i1.mallcoo.cn/sp_mall/73mdt2da-fc2b-476d-9472-a4a780e456e1.png" />
                    </div>
                    <div
                      class="point_list"
                      v-if="item.uiobj.binaryContent && item.uiobj.binaryContent.pointWay && item.uiobj.binaryContent.pointWay.length == 2"
                    >
                      <div class="point_item" v-for="(pointItem, pointIndex) in item.uiobj.binaryContent.pointWay" :key="pointIndex">
                        <img class="point_img" v-if="pointItem.type == 1" src="https://i1.mallcoo.cn/sp_mall/76n6y010-ae10-43a2-9774-59b43b25ec8b.png" />
                        <img class="point_img" v-if="pointItem.type == 2" src="https://i1.mallcoo.cn/sp_mall/7fn5y70a-0473-47d5-a66e-d48109cd44d9.png" />
                      </div>
                    </div>
                    <div class="li_text">
                      <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                    </div>
                  </div>
                </template>

                <!--停车缴费-->
                <template v-else-if="item.messageType == 1004">
                  <div class="li_type li_type6">
                    <div class="nav_bottom_img">
                      <img src="https://i1.mallcoo.cn/sp_mall/73keec2b-535c-44a9-a63d-175156d7ae78.png" />
                    </div>
                    <div class="li_text">
                      <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                    </div>
                  </div>
                </template>

                <!--导航-->
                <template v-else-if="item.messageType == 1005">
                  <div class="li_type li_type7">
                    <div class="top">
                      <div class="left_logo">
                        <img :src="item.uiobj.binaryContent.shop.logo" />
                      </div>
                      <div class="center">
                        <div class="shop_name">{{ item.uiobj.binaryContent.shop.merchantName }}</div>
                        <div class="shop_adress">
                          {{ item.uiobj.binaryContent.shop.buildingNo }} {{ item.uiobj.binaryContent.shop.floor }} {{ item.uiobj.binaryContent.shop.doorNo }}
                        </div>
                      </div>
                      <div class="right">
                        到这去
                        <img src="https://i1.mallcoo.cn/sp_mall/7ck5h6dd-52aa-468f-b81e-4f1731279d46.png" />
                      </div>
                    </div>
                    <div class="li_text">
                      <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                    </div>
                  </div>
                </template>

                <!--商户-->
                <template v-else-if="item.messageType == 1006">
                  <!-- 商户详情 多商户 -->
                  <template v-if="item.uiobj && item.uiobj.binaryContent.shops && item.uiobj.binaryContent.shops.length > 1">
                    <div class="li_type li_merchant">
                      <div class="shop_list">
                        <div class="shop_li" v-for="(shopItem, shopIndex) in item.uiobj.binaryContent.shops" :key="shopIndex">
                          <div class="shop_left">
                            <div class="shop_logo">
                              <img :src="shopItem.logo || formatImgUrl('sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png', 60, 60)" />
                            </div>
                          </div>
                          <div class="shop_right">
                            <div class="shop_center">
                              <div class="ad_left_t">{{ shopItem.merchantName }}</div>
                              <div class="ad_left_b">{{ shopItem.buildingNo }} {{ shopItem.floor }} {{ shopItem.doorNo }}</div>
                            </div>
                            <div class="shop_price">
                              <div>
                                <div>￥{{ shopItem.avgSpending }}</div>
                                <div>人均</div>
                              </div>
                              <img src="https://i1.mallcoo.cn/sp_mall/72kfe661-b2d5-4291-9e54-34f56f29878e.png" />
                            </div>
                          </div>
                        </div>
                      </div>
                      <div class="bottom_text">
                        <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                      </div>
                    </div>
                  </template>

                  <!-- 商户详情 单商户 -->
                  <template v-if="item.uiobj && item.uiobj.binaryContent.shops && item.uiobj.binaryContent.shops.length == 1">
                    <div class="li_type li_merchant">
                      <div class="top">
                        <div class="left">
                          <img :src="item.uiobj.binaryContent.shops[0].logo" />
                          <div>{{ item.uiobj.binaryContent.shops[0].merchantName }}</div>
                        </div>
                        <div class="right">人均￥{{ item.uiobj.binaryContent.shops[0].avgSpending }}</div>
                      </div>
                      <div class="banner">
                        <img :src="item.uiobj.binaryContent.shops[0].banner" />
                      </div>
                      <div class="adress">
                        <div class="ad_left">
                          <div class="ad_left_t">
                            {{ item.uiobj.binaryContent.shops[0].buildingNo }} {{ item.uiobj.binaryContent.shops[0].floor }}
                            {{ item.uiobj.binaryContent.shops[0].doorNo }}
                          </div>
                          <div class="ad_left_b">{{ item.uiobj.binaryContent.shops[0].category }}</div>
                        </div>
                        <div class="ad_right" style="visibility: hidden">相关活动 ></div>
                      </div>
                      <div class="bottom_text">
                        <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                      </div>
                      <div class="merchant_nav">
                        <div class="img">
                          <img src="https://i1.mallcoo.cn/sp_mall/7ck5h6dd-52aa-468f-b81e-4f1731279d46.png" />
                        </div>
                        导航
                      </div>
                    </div>
                  </template>
                </template>

                <!--活动-->
                <template v-else-if="item.messageType == 1007">
                  <div class="li_type li_type8">
                    <div class="top">
                      <div class="banner">
                        <img :src="item.uiobj.binaryContent.promotions[0].banner" />
                      </div>
                      <div class="title">{{ item.uiobj.binaryContent.promotions[0].name }}</div>
                      <div class="shop_list">
                        <div class="shop_title">适用商户</div>
                        <div
                          class="shop_name_li"
                          v-for="(merchantItem, merchantIndex) in item.uiobj.binaryContent.promotions[0].applicableMerchants"
                          :key="merchantIndex"
                        >
                          {{ merchantItem.merchantName }}
                        </div>
                      </div>
                      <div class="price" v-if="item.uiobj.binaryContent.promotions[0].purchasePrice != '0'">
                        <div class="sale_price">￥{{ item.uiobj.binaryContent.promotions[0].purchasePrice }}</div>
                        <div class="origin_price">￥{{ item.uiobj.binaryContent.promotions[0].crossedPrice }}</div>
                      </div>
                      <div class="time_style">活动时间：{{ item.uiobj.binaryContent.promotions[0].validity }}</div>
                    </div>
                    <div class="bottom_list" :class="{ expand_height: item.expand }" v-if="item.uiobj.binaryContent.promotions.length > 1">
                      <div class="bottom_li" v-for="(promoItem, promoIndex) in item.uiobj.binaryContent.promotions" :key="promoIndex" v-if="promoIndex != 0">
                        <div class="li_top">
                          <div class="li_top_left">
                            <div class="banner_tips">{{ promoItem.promotionType }}</div>
                            <img :src="promoItem.banner" />
                          </div>
                          <div class="li_top_right">
                            <div class="li_top_right_title">{{ promoItem.name }}</div>
                            <div class="price" v-if="promoItem.purchasePrice != '0'">
                              <span class="sale_price">￥{{ promoItem.purchasePrice }}</span>
                              <span class="origin_price">￥{{ promoItem.crossedPrice }}</span>
                            </div>
                          </div>
                        </div>
                        <div class="shop_list">
                          <div class="shop_title">适用商户</div>
                          <div class="shop_name_li" v-for="(cItem, cIndex) in promoItem.applicableMerchants" :key="cIndex">
                            {{ cItem.merchantName }}
                          </div>
                        </div>
                      </div>
                    </div>
                    <div class="bottom_text" :class="{ mt20: item.uiobj.binaryContent.promotions.length <= 1 }">
                      <span v-if="item.searchableContent">{{ item.searchableContent }}</span>
                    </div>
                  </div>
                </template>

                <!-- 纯文字 -->
                <template v-else-if="item.messageType == 1 || item.messageType == 1000">
                  <div class="maincon">
                    <div @click="getMessageTracing(item.id)" class="tag">{{ item.searchableContent }}</div>
                    <div class="tracbtns" v-if="item.fromType == 1 && item.showmsgtrac">
                      <el-link type="primary" @click="linkurl(tracdata.url1)">链路跟踪</el-link>
                      <el-link type="primary" @click="linkurl(tracdata.url2)">会话记录</el-link>
                    </div>
                  </div>
                </template>

                <!-- 公共设施 -->
                <template v-else-if="item.messageType == 1008">
                  <div class="maincon">
                    <div class="li_type9">
                      <div class="header">
                        <div class="left">
                          <img
                            class="left_img"
                            :src="item.uiobj && item.uiobj.convenience ? item.uiobj.convenience.icon : ''"
                            mode="aspectFit|aspectFill|widthFix"
                          />
                          <div class="left_title">{{ item.uiobj && item.uiobj.convenience ? item.uiobj.convenience.name : "" }}</div>
                          <div class="left_phone">
                            <img class="phone_img" src="https://i1.mallcoo.cn/sp_mall/73p17444-70f2-4914-9d7b-26868eb11243.png" />
                            电话
                          </div>
                        </div>
                        <div class="right">
                          <div class="tips">更多服务</div>
                          <img class="img" src="https://i1.mallcoo.cn/sp_mall/72kfe661-b2d5-4291-9e54-34f56f29878e.png" />
                        </div>
                      </div>
                      <div class="bottom">
                        <div class="bottom_left">
                          <div
                            class="left_main"
                            v-if="
                              item.uiobj &&
                                item.uiobj.binaryContent &&
                                item.uiobj.binaryContent.convenience &&
                                item.uiobj.binaryContent.convenience.locationModels &&
                                item.uiobj.binaryContent.convenience.locationModels.length > 0
                            "
                          >
                            <div :class="['floor_items', currentFloorIndex == -1 ? 'actives' : currentFloorIndex == 0 ? 'actives_up' : '']">全部</div>
                            <div
                              :class="[
                                'floor_items',
                                currentFloorIndex == index
                                  ? 'actives'
                                  : currentFloorIndex == index - 1
                                  ? 'actives_down'
                                  : currentFloorIndex == index + 1
                                  ? 'actives_up'
                                  : '',
                              ]"
                              v-for="(locationItem, locationIndex) in item.uiobj.binaryContent.convenience.locationModels"
                              :key="locationIndex"
                            >
                              {{ locationItem.floorName }}
                            </div>
                          </div>
                        </div>
                        <div class="bottom_right">
                          <div v-for="(aItem, aIndex) in showArray" :key="aIndex">
                            <div class="location_main" v-if="(currentFloorId == aItem.floorID || currentFloorId == -1) && aIndex < 3">
                              <div class="location_title">
                                <div class="location_title_floor">
                                  <img class="location_img" src="https://i1.mallcoo.cn/sp_mall/71p17c38-4082-4c12-993b-536816c31fe1.png" />
                                  {{ aItem.blockName ? aItem.blockName + " " : "" }}{{ aItem.floorName }}
                                </div>
                                <div class="nav" v-if="aItem.hasLocationInfo">
                                  <img
                                    class="nav_img"
                                    src="https://i1.mallcoo.cn/sp_mall/7cp7f5e8-b973-4dd8-9d98-ba0669155f1b.png"
                                    mode="aspectFit|aspectFill|widthFix"
                                    lazy-load="false"
                                  />
                                  到这去
                                </div>
                              </div>
                              <div class="location_desc">{{ aItem.frontTitle }}</div>
                            </div>
                          </div>
                          <div v-for="(aItem, aIndex) in showArray" :key="'b' + aIndex">
                            <div class="location_main" v-if="(currentFloorId == aItem.floorID || currentFloorId == -1) && aIndex >= 3">
                              <div class="location_title">
                                <div class="location_title_floor">
                                  <img class="location_img" src="https://i1.mallcoo.cn/sp_mall/71p17c38-4082-4c12-993b-536816c31fe1.png" />
                                  {{ aItem.blockName ? aItem.blockName + " " : "" }}{{ aItem.floorName }}
                                </div>
                                <div class="nav" v-if="aItem.hasLocationInfo">
                                  <img
                                    class="nav_img"
                                    src="https://i1.mallcoo.cn/sp_mall/7cp7f5e8-b973-4dd8-9d98-ba0669155f1b.png"
                                    mode="aspectFit|aspectFill|widthFix"
                                    lazy-load="false"
                                  />
                                  到这去
                                </div>
                              </div>
                              <div class="location_desc">{{ aItem.frontTitle }}</div>
                            </div>
                          </div>
                        </div>
                      </div>
                      <div class="bottom_text">
                        <span v-if="item.uiobj.binaryContent.text">{{ item.uiobj.binaryContent.text }}</span>
                      </div>
                    </div>
                  </div>
                </template>
              </div>
            </div>

            <!-- 暂无数据 -->
            <div v-if="sublist.pageIndex === 1 && !aiContentArr.length && sublist.isOver" class="no-session-data">暂无数据</div>
          </div>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { numberValue, timeFormat } from "./utils"
import { formatImgUrl } from "@/utils/index"

export default {
  name: "CardList",

  props: {
    sessionForm: {
      type: Object,
      default: () => ({
        beginTime: "",
        endTime: "",
      }),
    },
  },

  data() {
    return {
      mallID: this.$route.query.mallID || "0",
      aiContentArr: [],
      sub: {
        pageIndex: 1,
        pageSize: 10,
        isOver: false,
        loading: false,
        list: [],
        totalCount: 0,
      },
      sublist: {
        pageIndex: 1,
        pageSize: 30,
        isOver: false,
        loading: false,
        list: [],
      },
      clist: [],
      cindex: 0,
      currentFloorId: -1,
      currentFloorIndex: -1,
      listHeight: 0,
      showArray: [],
      curcustomtag: "",
      activecursor: "",
      tracdata: {},
      isSubmit: false,
      dialogModel: false,
    }
  },

  methods: {
    doPagination(row) {
      this.sub.pageIndex = row.page
      this.sub.pageSize = row.limit
      this.getCustomerList()
    },

    getPostData() {
      let postdata = {}
      let objdata = this.sessionForm
      if (this.sub.pageIndex != 1) {
        postdata = {
          prePageIndex: this.sub.pageIndex - 1,
          lastId: this.clist[this.clist.length - 1].user_id,
          pageIndex: this.sub.pageIndex,
          pageSize: this.sub.pageSize,
          kfId: this.sessionForm.kfId || "0",
          sessionId: this.sessionForm.sessionId || null,
          ...objdata,
        }
      } else {
        postdata = {
          prePageIndex: 0,
          lastId: 0,
          pageIndex: this.sub.pageIndex,
          pageSize: this.sub.pageSize,
          kfId: this.sessionForm.kfId || "0",
          sessionId: this.sessionForm.sessionId || null,
          ...objdata,
        }
      }
      return postdata
    },

    async getCustomerList(first = false) {
      if (this.sub.loading) return
      this.sub.loading = true

      let postdata = this.getPostData()
      const res = await getMessageSessionListApi(postdata)
      if (res.bizCode === 1 && res.data) {
        let result = res.data.data
        this.sub.totalCount = res.data.totalCount
        if (result && result.length) {
          this.clist = [...result]
        } else {
          this.clist = []
        }

        this.sub.loading = false
      }
    },

    // 调用方法处理字符串并高亮关键字
    highlightKeyword(a, b) {
      // 使用正则表达式将关键字替换为带有样式的HTML
      const highlightedText = a.replace(new RegExp(b, "gi"), '<span class="highlighted">$&</span>')
      // 将处理后的字符串保存到数据中
      return highlightedText
    },

    // 获取会话列表
    async getSessionList(target, first = false) {
      let postdata = {
        ...this.sessionForm,
        limit: 30,
        target,
      }
      if (!first) {
        postdata.cursor = this.activecursor
      }

      await this.$nextTick()
      const ele = document.getElementById("thirdListWrapper")
      const beforeScrollHeight = ele.scrollHeight

      // if (this.sublist.isOver || this.sublist.loading) return
      this.sublist.loading = true

      const res = await getSessionDetail(postdata)
      if (res.bizCode === 1) {
        this.sublist.nextCursor = res.data && res.data.nextCursor
        this.activecursor = res.data && res.data.nextCursor
        let result = res.data && res.data.data
        // const result = reverseResult.reverse() // 倒序排
        if (result && result.length > 0) {
          let resultfilter = []
          // fromType 1客户 2机器人 3客服
          let lastTimestamp = 0
          result.forEach(item => {
            let abcd = item.binaryContent && item.messageType != 3 ? JSON.parse(item.binaryContent) : ""
            item.uiobj = item.binaryContent ? Object.assign({}, { binaryContent: abcd }, abcd) : ""
            //出提示
            let tiparr = [1101, 1102, 1103, 1105, 1201, 1202, 1203, 1204]
            item.showtips = tiparr.includes(item.messageType) ? true : false

            //显示头像
            let typearrnew = [1, 1000, 1003, 1004, 1005, 1006, 1007, 1008]
            let abc = (item.messageType == 1001 || item.messageType == 1002) && item.uiobj.status != 4

            item.showheadimg = typearrnew.includes(item.messageType) || abc ? true : false

            //显示时间
            let sendTimetrans = new Date(item.sendTime).getTime()
            item.showtime = numberValue(sendTimetrans) - lastTimestamp > 2 * 60 * 1000 && !tiparr.includes(item.messageType)
            item.sendtimenew = timeFormat(sendTimetrans)
            lastTimestamp = numberValue(sendTimetrans)

            //处理头像
            if (item.headImg == "") {
              item.headImg = "https://i1-t.mallcoo.cn/sp_mall/7691o191-4197-499f-8ca1-2c2db55eec87_50x50_0_0_90.jpg"
            } else {
              if (item.headImg.includes("https://") || item.headImg.includes("http://")) {
                item.headImg = item.headImg
              } else {
                item.headImg = formatImgUrl(item.headImg, 40, 40)
              }
            }

            //客服头像
            if (item.uiobj.kfHeadImg) {
              item.uiobj.kfHeadImg = formatImgUrl(item.uiobj.kfHeadImg, 100, 100)
            }

            if (item.messageType == "1008" && item.uiobj) {
              if (item.uiobj.convenience && item.uiobj.convenience.icon) {
                item.uiobj.convenience.icon = formatImgUrl(item.uiobj.convenience.icon, 46, 46)
                this.handleData(item.uiobj.convenience)
              }
            }

            //过滤数据
            let typearr = [1, 1000, 1001, 1002, 1003, 1004, 1005, 1006, 1007, 1008, 1101, 1102, 1103, 1105, 1201, 1202, 1203, 1204]

            if (typearr.includes(item.messageType)) {
              resultfilter.push(item)
            }
          })

          if (first) {
            resultfilter = []
            resultfilter = [...result]
          } else {
            resultfilter = this.aiContentArr
            resultfilter.unshift(...result)
          }
          this.aiContentArr = this.concatUiMsgs(resultfilter)
          // console.log('aiContentArr', this.aiContentArr)
        } else {
          if (this.sublist.pageIndex === 1) {
            this.aiContentArr = []
          }
          this.sublist.isOver = true
        }
        if (result && result.length < this.sublist.pageSize) {
          this.sublist.isOver = true
        } else {
          this.sublist.pageIndex++
        }

        this.sublist.loading = false

        // 滚动到底部
        await this.$nextTick()
        const eleHeight = ele.scrollHeight - beforeScrollHeight
        const boxTop = eleHeight % ele.clientHeight
        ele.scrollTop = eleHeight + (boxTop > 30 ? 30 : boxTop - 30)
      } else {
        this.$message({
          message: res && res.msg,
          type: "error",
        })
      }
    },

    handleData(data) {
      data.Icon = formatImgUrl(data.Icon)
      let narr = []
      data.locationModels.forEach(element => {
        element.locationModelItems.forEach(item => {
          narr.push(item)
        })
      })
      this.showArray = narr
      console.log("showArray", this.showArray)
    },

    // 合并ai的分段消息
    concatUiMsgs(uiMsgs) {
      const idMap = {}
      const result = []
      uiMsgs.forEach(obj => {
        if (obj.uiobj && obj.uiobj.messageGroupId) {
          const messageGroupId = obj.uiobj.messageGroupId
          if (idMap[messageGroupId]) {
            let aabb = JSON.parse(obj.binaryContent)
            idMap[messageGroupId].searchableContent = (aabb.text || "") + (idMap[messageGroupId].uiobj.text || "")
            idMap[messageGroupId].uiobj.binaryContent = Object.assign({}, idMap[messageGroupId].uiobj.binaryContent, aabb)
            idMap[messageGroupId].uiobj.binaryContent.headImg = formatImgUrl(idMap[messageGroupId].uiobj.binaryContent.headImg, 40, 40)

            if (idMap[messageGroupId].uiobj && idMap[messageGroupId].uiobj.binaryContent.shops && idMap[messageGroupId].uiobj.binaryContent.shops.length > 0) {
              idMap[messageGroupId].uiobj.binaryContent.shops.forEach(item => {
                item.logo = formatImgUrl(item.logo, 40, 40)
                item.banner = formatImgUrl(item.banner, 232, 99)
              })
            }

            if (idMap[messageGroupId].uiobj && idMap[messageGroupId].uiobj.binaryContent.shop) {
              idMap[messageGroupId].uiobj.binaryContent.shop.logo = formatImgUrl(idMap[messageGroupId].uiobj.binaryContent.shop.logo, 40, 40)
            }

            if (
              idMap[messageGroupId].uiobj &&
              idMap[messageGroupId].uiobj.binaryContent.promotions &&
              idMap[messageGroupId].uiobj.binaryContent.promotions.length > 0
            ) {
              idMap[messageGroupId].uiobj.binaryContent.promotions.forEach(item => {
                item.banner = formatImgUrl(item.banner, 40, 40)
              })
            }
          } else {
            idMap[messageGroupId] = obj
            result.push(obj)
          }
        } else {
          result.push(obj)
        }
      })
      return result
    },

    //切换客户
    exchangecus(e) {
      // this.dialogModel = true
      // this.cindex = e
      // this.aiContentArr = []
      let tg = this.clist[e].sessionId
      let startTime = this.clist[e].beginTime
      let endTime = this.clist[e].endTime
      // this.curcustomtag = tg
      // this.activecursor = ''
      // this.getSessionList(tg, true)
      window.open(`/a/console/assistant/sessionrecordingdetail?mallID=${this.mallID}&sessionId=${tg}&startTime=${startTime}&endTime=${endTime}`, "_blank")
    },

    //重置数据
    resetStatus() {
      this.sub.list = []
      this.sub.pageIndex = 1
      this.sub.isOver = false
    },

    //点击发送人获取记录跟踪
    async getMessageTracing(id) {
      const res = await getMessageTracingApi({ messageId: id })
      if (res.bizCode === 1) {
        let result = res.data
        this.tracdata = result
        this.aiContentArr.forEach(item => {
          item.showmsgtrac = item.id == id ? true : false
        })
        this.tracdata.url1 = `https://tracing.mallcoo.cn/?traceId=${result.tracingId}`
        this.tracdata.url2 = `${process.env.VUE_APP_DOMAIN}/a/pms2/aigc/textHistory?sessionID=${result.sessionId}&startTime=${this.sessionForm.beginTime}&endTime=${this.sessionForm.endTime}`
      }
    },

    //链路跟踪跳转
    linkurl(url) {
      window.open(url)
    },
  },
}
</script>

<style lang="scss" scoped>
// @import "@/styles/chat.scss";
@import "./chat.scss";
.disflex {
  display: flex;
}
:deep(.highlighted) {
  color: green;
}
.conleftlist {
  width: 250px;
  margin-top: -10px;
  border-right: 1px solid #e4e7ed;
  .conslist {
    margin-bottom: 50px;

    .clist {
      overflow-y: scroll;
      max-height: 600px;
      .bar {
        display: flex;
        align-items: flex-start;
        padding: 10px 0;
        &.active {
          background: #f4f4f4;
        }
        img {
          width: 40px;
          height: 40px;
          border-radius: 100%;
          margin-right: 15px;
        }
        .chatwords {
          font-size: 14px;
          margin-top: 5px;
          text-overflow: ellipsis;
          overflow: hidden;
          white-space: nowrap;
          width: 180px;
        }
        .custype0,
        .custype4 {
          color: #e05d2a;
        }
        .custype1 {
          color: #5dc6f6;
        }
        .custype2 {
          color: #edb467;
        }
        .custype3 {
          color: #86af45;
        }
      }
    }
  }
}

.conright {
  width: 100%;
  .ctit {
    border-bottom: 1px solid #e4e7ed;
    padding: 10px 20px;
    margin: 0;
  }
}
</style>
