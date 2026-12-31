<template>
  <div style="height: 100%">
    <!-- template对应的原始代码，为保证正常显示，已对其进行隐藏。 -->
    <template name="chat-mc">
      <template v-if="chatItem.ui.mcType == 1002 || chatItem.ui.mcType == 1000">
        <!-- parse <template is="chat-service" :data="ui, index, message"/> -->
        <template name="chat-service">
          <template v-if="chatItem.ui.mcObj.status != 4">
            <div class="li_type li_type6">
              <div class="nav_bottom_img">
                <img src="https://i1.mallcoo.cn/sp_mall/79q6f7a7-34fb-4f44-878a-82ce08aac27d.png" mode="scaleToFill" />
              </div>
              <div class="li_text">
                <div v-if="chatItem.ui.content && chatItem.ui.mcObj.status != 3 && chatItem.ui.mcObj.status != 2">
                  <span :decode="true">{{ chatItem.ui.content }}</span>
                  <div class="text_loading" v-if="!chatItem.ui.content">
                    <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                  </div>
                </div>
                <div v-if="chatItem.ui.content && chatItem.ui.mcObj.status == 3">
                  {{ chatItem.ui.content[0] }}
                  <span class="service_color">{{ chatItem.ui.mcObj.waitingNum }}</span>
                  {{ chatItem.ui.content[1] }}
                  <span class="service_color">{{ chatItem.ui.mcObj.waitingTime }}</span>
                  {{ chatItem.ui.content[2] }}
                  <div class="text_loading" v-if="!chatItem.ui.content">
                    <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                  </div>
                </div>
                <div v-if="chatItem.ui.content && chatItem.ui.mcObj.status == 2">
                  {{ chatItem.ui.content[0] }}
                  <span class="service_color">{{ chatItem.ui.mcObj.serviceTimeDesc }}</span>
                  {{ chatItem.ui.content[1] }}
                  <div class="text_loading" v-if="!chatItem.ui.content">
                    <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                  </div>
                </div>
                <div
                  class="cancel_btn"
                  @click.stop="dequeue(chatItem.ui.mcObj.kfId)"
                  v-if="!chatItem.hidden && chatItem.ui.mcObj.status == 3"
                  :data-kfId="chatItem.ui.mcObj.kfId"
                  :data-id="chatItem.messageId"
                >
                  取消排队
                </div>
                <div
                  class="cancel_btn"
                  @click.stop.prevent="transferService"
                  v-if="chatItem.ui.mcType == 1000 && chatItem.ui.mcObj.hasManualService"
                  :data-id="chatItem.messageId"
                >
                  转人工
                </div>
                <div class="cancel_btn dis" v-if="chatItem.hidden && chatItem.ui.mcObj.status == 3">取消排队</div>
              </div>
            </div>
          </template>
          <template v-if="chatItem.ui.mcType == 1002 && chatItem.ui.mcObj.status == 4 && chatIndex == -1">
            <div :class="['service_main']">
              <div class="li_type10">
                <div class="head">
                  <img :src="formatImgUrl(chatItem.ui.mcObj.kfHeadImg)" mode="scaleToFill" />
                </div>
                <div class="service_text">
                  <div class="title">{{ chatItem.ui.mcObj.kfName }}</div>
                  <div class="">人工客服</div>
                </div>
              </div>
            </div>
          </template>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1001">
        <div class="li_type li_type6">
          <div class="transfer_bottom_img">
            <img src="https://i1.mallcoo.cn/sp_mall/7dm2lc3f-34f1-467a-b224-e951852c6b7c.png" mode="scaleToFill" />
          </div>
          <div class="li_text">
            <div v-if="chatItem.ui.content">
              <span v-html="chatItem.ui.content"></span>
            </div>
          </div>
          <div class="text_loading" v-if="!chatItem.ui.content">
            <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
          </div>
        </div>
      </template>
      <template v-if="chatItem.ui.mcType == 1003">
        <!-- parse <template is="chat-point" :data="ui, index, message"/> -->
        <template name="chat-point">
          <div class="li_type li_type6" @click="gotoPage(chatItem.ui.domain + 'a/general/' + chatItem.ui.mallId + '/ocr')">
            <div class="user_info">
              <div class="left">
                <img :src="chatItem.ui.mcObj.headImg" mode="scaleToFill" />
              </div>
              <div class="right">
                <div class="right_top">
                  <div class="user_name">{{ chatItem.ui.mcObj.nickName || "--" }}</div>
                  <div class="user_card">{{ chatItem.ui.mcObj.cardTitle || "--" }}</div>
                </div>
                <div class="right_bottom">
                  当前积分
                  <span class="right_bonus">{{ chatItem.ui.mcObj.bonus + "" || "--" }}</span>
                </div>
              </div>
            </div>
            <div v-if="chatItem.ui.mcObj.pointWay.length < 2" class="nav_bottom_img">
              <img
                v-if="chatItem.ui.mcObj.pointWay[0].type == 1"
                src="https://i1.mallcoo.cn/sp_mall/7dmfta4e-461f-4f1e-8d49-9d6f05ea7711.png"
                mode="scaleToFill"
                @click.stop="gotoPage(`${chatItem.ui.domain}a/user/${chatItem.ui.mallId}/selfintegral`)"
              />
              <img
                v-if="chatItem.ui.mcObj.pointWay[0].type == 2"
                @click.stop="gotoPage(`${chatItem.ui.domain}a/home/${chatItem.ui.mallId}/general/wxBusinessCircle`)"
                src="https://i1.mallcoo.cn/sp_mall/73mdt2da-fc2b-476d-9472-a4a780e456e1.png"
                mode="scaleToFill"
              />
            </div>
            <div class="point_list" v-if="chatItem.ui.mcObj.pointWay.length == 2">
              <div class="point_item" v-for="(item, index) in chatItem.ui.mcObj.pointWay" :key="index">
                <img
                  class="point_img"
                  @click.stop="gotoPage(`${chatItem.ui.domain}a/user/${chatItem.ui.mallId}/selfintegral`)"
                  v-if="item.type == 1"
                  src="https://i1.mallcoo.cn/sp_mall/76n6y010-ae10-43a2-9774-59b43b25ec8b.png"
                  mode="scaleToFill"
                />
                <img
                  class="point_img"
                  @click.stop="gotoPage(`${chatItem.ui.domain}a/home/${chatItem.ui.mallId}/general/wxBusinessCircle`)"
                  v-if="item.type == 2"
                  src="https://i1.mallcoo.cn/sp_mall/7fn5y70a-0473-47d5-a66e-d48109cd44d9.png"
                  mode="scaleToFill"
                />
              </div>
            </div>
            <div class="li_text">
              <span :decode="true" v-if="chatItem.ui.content">{{ chatItem.ui.content }}</span>
              <div class="text_loading" v-if="!chatItem.ui.content">
                <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
              </div>
            </div>
          </div>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1004">
        <!-- parse <template is="chat-parking" :data="ui, index, message"/> -->
        <template name="chat-parking">
          <div
            class="li_type li_type6"
            @click="
              gotoPage(
                chatItem.ui.domain + 'a/parking/' + chatItem.ui.mallId + (chatItem.ui.mcObj.plateNo ? encodeURIComponent(chatItem.ui.mcObj.plateNo) : ''),
              )
            "
          >
            <div class="nav_bottom_img">
              <img src="https://i1.mallcoo.cn/sp_mall/73keec2b-535c-44a9-a63d-175156d7ae78.png" mode="scaleToFill" />
            </div>
            <div class="li_text">
              <span :decode="true" v-if="chatItem.ui.content">{{ chatItem.ui.content }}</span>
              <div class="text_loading" v-if="!chatItem.ui.content">
                <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
              </div>
            </div>
          </div>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1005">
        <!-- parse <template is="chat-navigation" :data="ui, index, message"/> -->
        <template name="chat-navigation">
          <div
            class="li_type li_type7"
            @click="
              gotoPage(
                chatItem.ui.domain +
                  'a/map/' +
                  chatItem.ui.mallId +
                  '/shop/p0#p=p1&mode=shop&fid=' +
                  chatItem.ui.mcObj.shop.floorId +
                  '&searchType=3&searchVal=' +
                  chatItem.ui.mcObj.shop.merchantId,
              )
            "
          >
            <div class="top">
              <div class="left_logo">
                <img :src="formatImgUrl(chatItem.ui.mcObj.shop.logo)" mode="scaleToFill" />
              </div>
              <div class="center">
                <div class="shop_name">{{ chatItem.ui.mcObj.shop.merchantName }}</div>
                <div class="shop_adress">{{ chatItem.ui.mcObj.shop.buildingNo }} {{ chatItem.ui.mcObj.shop.floor }} {{ chatItem.ui.mcObj.shop.doorNo }}</div>
              </div>
              <div class="right">
                到这去
                <img src="https://i1.mallcoo.cn/sp_mall/7ck5h6dd-52aa-468f-b81e-4f1731279d46.png" />
              </div>
            </div>
            <div class="li_text">
              <span v-if="chatItem.ui.content">{{ chatItem.ui.content }}</span>
              <div class="text_loading" v-if="!chatItem.ui.content">
                <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
              </div>
            </div>
          </div>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1006">
        <!-- parse <template is="chat-merchant" :data="ui, index, message"/> -->
        <template name="chat-merchant">
          <!-- 商户详情 多商户 -->
          <template v-if="chatItem.ui.mcObj && chatItem.ui.mcObj.shops && chatItem.ui.mcObj.shops.length > 1">
            <div class="li_type li_merchant">
              <div :class="'shop_list ' + (expand ? 'expand_height2' : '')">
                <div class="shop_li" v-for="(item, index) in chatItem.ui.mcObj.shops" :key="index">
                  <div class="shop_left" @click.stop="gotoPage(`${chatItem.ui.domain}a/home/${chatItem.ui.mallId}/shop/detail?id=${item.merchantId}`)">
                    <div class="shop_logo">
                      <img :src="formatImgUrl(item.logo)" mode="scaleToFill" />
                    </div>
                  </div>

                  <div class="shop_right">
                    <div class="shop_center">
                      <div class="ad_left_t">{{ item.merchantName }}</div>
                      <div class="ad_left_b">{{ item.buildingNo }} {{ item.floor }} {{ item.doorNo }}</div>
                      <div class="ad_left_b">{{ item.category }}</div>
                      <div
                        class="ad_left_c"
                        @click.stop="gotoPage(`${chatItem.ui.domain}a/hui/${chatItem.ui.mallId}/activity/polymerize?shopid=${item.merchantId}`)"
                        :style="item.hasPromotion ? '' : 'visibility: hidden;'"
                      >
                        相关活动 >
                      </div>
                    </div>
                    <div class="shop_price">
                      <div :style="item.avgSpending ? '' : 'visibility: hidden;'">
                        <div>￥{{ item.avgSpending }}</div>
                        <div>人均</div>
                      </div>
                      <img src="https://i1.mallcoo.cn/sp_mall/72kfe661-b2d5-4291-9e54-34f56f29878e.png" mode="scaleToFill" />
                    </div>
                  </div>
                </div>
              </div>
              <div class="click_btn" v-if="chatItem.ui.mcObj.shops.length > 2" @click="expandBtnClick">
                <img v-if="!expand" src="https://i1.mallcoo.cn/sp_mall/76k1ea16-4b00-4e09-85c0-d39a600707f1.png'" mode="scaleToFill" />
                <img v-if="expand" src="https://i1.mallcoo.cn/sp_mall/7fkee628-7110-4bb8-b892-ead2a019a0ee.png" mode="scaleToFill" />
              </div>
              <div class="bottom_text">
                <span :decode="true" v-if="chatItem.ui.content" v-html="chatItem.ui.content"></span>
                <div class="text_loading" v-if="!chatItem.ui.content">
                  <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                </div>
              </div>
            </div>
          </template>
          <!-- 商户详情 单商户 -->
          <template v-if="chatItem.ui.mcObj && chatItem.ui.mcObj.shops && chatItem.ui.mcObj.shops.length == 1">
            <div class="li_type li_merchant">
              <template v-if="chatItem.ui.mcObj.shops[0].banner">
                <div class="top">
                  <div
                    class="left"
                    @click.stop="gotoPage(`${chatItem.ui.domain}a/home/${chatItem.ui.mallId}/shop/detail?id=${chatItem.ui.mcObj.shops[0].merchantId}`)"
                  >
                    <img :src="formatImgUrl(chatItem.ui.mcObj.shops[0].logo)" mode="scaleToFill" />
                    <div>{{ chatItem.ui.mcObj.shops[0].merchantName }}</div>
                  </div>
                  <div class="right" :style="chatItem.ui.mcObj.shops[0].avgSpending ? '' : 'visibility: hidden;'">
                    人均￥{{ chatItem.ui.mcObj.shops[0].avgSpending }}
                  </div>
                </div>
                <div class="banner" v-if="chatItem.ui.mcObj.shops[0].banner">
                  <img :src="formatImgUrl(chatItem.ui.mcObj.shops[0].banner)" mode="scaleToFill" />
                </div>
                <div class="adress">
                  <div class="ad_left">
                    <div class="ad_left_t">
                      {{ chatItem.ui.mcObj.shops[0].buildingNo }} {{ chatItem.ui.mcObj.shops[0].floor }} {{ chatItem.ui.mcObj.shops[0].doorNo }}
                    </div>
                    <div class="ad_left_b">{{ chatItem.ui.mcObj.shops[0].category }}</div>
                  </div>
                  <div
                    class="ad_right"
                    @click.stop="
                      gotoPage(`${chatItem.ui.domain}a/hui/${chatItem.ui.mallId}/activity/polymerize?shopid=${chatItem.ui.mcObj.shops[0].merchantId}`)
                    "
                    :style="chatItem.ui.mcObj.shops[0].hasPromotion ? '' : 'visibility: hidden;'"
                  >
                    相关活动 >
                  </div>
                </div>
              </template>
              <!-- 单商户 没有banner -->
              <template v-if="!chatItem.ui.mcObj.shops[0].banner">
                <div class="merchant_no_banner">
                  <div class="merchant_no_banner_top">
                    <div class="top_left">
                      <img
                        class="left_img"
                        :src="formatImgUrl(chatItem.ui.mcObj.shops[0].logo)"
                        mode="scaleToFill"
                        lazy-load="false"
                        binderror=""
                        bindload=""
                      />
                    </div>
                    <div class="top_right">
                      <div class="li_merchantname no_banner_merchant">
                        {{ chatItem.ui.mcObj.shops[0].merchantName }}
                      </div>
                      <div
                        class="ad_right"
                        @click.stop="gotoPage(`${chatItem.ui.domain}a/hui/${ui.mallId}/activity/polymerize?shopid=${ui.mcObj.shops[0].merchantId}`)"
                        :style="[chatItem.ui.mcObj.shops[0].hasPromotion ? '' : 'display: none;']"
                      >
                        相关活动 >
                      </div>
                    </div>
                  </div>
                  <div class="merchant_no_banner_bottom" hover-class="none" hover-stop-propagation="false">
                    <div class="bottom_left">
                      <div class="">{{ chatItem.ui.mcObj.shops[0].category }}</div>
                      <div class="mt6">人均￥{{ chatItem.ui.mcObj.shops[0].avgSpending }}</div>
                    </div>
                    <div class="bottom_right">
                      {{ chatItem.ui.mcObj.shops[0].buildingNo }} {{ chatItem.ui.mcObj.shops[0].floor }} {{ chatItem.ui.mcObj.shops[0].doorNo }}
                    </div>
                  </div>
                </div>
              </template>
              <div class="bottom_text">
                <span :decode="true" v-if="chatItem.ui.content" v-html="chatItem.ui.content"></span>
                <div class="text_loading" v-if="!chatItem.ui.content">
                  <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                </div>
              </div>
              <div
                class="merchant_nav"
                v-if="chatItem.ui.mcObj.shops[0].hasMap"
                @click="
                  gotoPage(
                    chatItem.ui.domain +
                      'a/map/' +
                      chatItem.ui.mallId +
                      '/shop/p0#p=p1&mode=shop&fid=' +
                      chatItem.ui.mcObj.shops[0].floorId +
                      '&searchType=3&searchVal=' +
                      chatItem.ui.mcObj.shops[0].merchantId,
                  )
                "
              >
                <div class="img">
                  <img src="https://i1.mallcoo.cn/sp_mall/7ck5h6dd-52aa-468f-b81e-4f1731279d46.png" mode="scaleToFill" />
                </div>
                导航
              </div>
            </div>
          </template>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1007">
        <!-- parse <template is="chat-activity" :data="ui, index, message"/> -->
        <template name="chat-activity">
          <div class="li_type li_type8">
            <div class="click_btn" @click="expandBtnClick" v-if="chatItem.ui.mcObj.promotions.length > 1">
              <img v-if="!expand" src="https://i1.mallcoo.cn/sp_mall/76k1ea16-4b00-4e09-85c0-d39a600707f1.png" />
              <img v-if="expand" src="https://i1.mallcoo.cn/sp_mall/7fkee628-7110-4bb8-b892-ead2a019a0ee.png" mode="scaleToFill" />
            </div>
            <div class="top">
              <div class="banner">
                <div class="banner_tips">{{ chatItem.ui.mcObj.promotions[0].promotionType }}</div>
                <img :src="formatImgUrl(chatItem.ui.mcObj.promotions[0].banner)" mode="scaleToFill" />
              </div>
              <div class="title">{{ chatItem.ui.mcObj.promotions[0].name }}</div>
              <div class="shop_list">
                <div class="shop_title">适用商户</div>
                <div class="shop_name_li" v-for="(aiItem, aindex) in chatItem.ui.mcObj.promotions[0].showApplicableMerchants" :key="aindex">
                  {{ aiItem.merchantName }}
                </div>
              </div>
              <div class="price" v-if="chatItem.ui.mcObj.promotions[0].purchasePrice != '0'">
                <div class="sale_price">￥{{ chatItem.ui.mcObj.promotions[0].purchasePrice }}</div>
                <div class="origin_price">￥{{ chatItem.ui.mcObj.promotions[0].crossedPrice }}</div>
              </div>
              <div class="time_style" style="font-size: 24rpx; color: #999999; line-height: 28rpx">
                活动时间：{{ chatItem.ui.mcObj.promotions[0].validity }}
              </div>
            </div>
            <div :class="'bottom_list ' + (expand ? 'expand_height' : '')" v-if="chatItem.ui.mcObj.promotions.length > 1">
              <div class="bottom_li" @click="gotoPage(pitem.url)" v-for="(pitem, pindex) in chatItem.ui.mcObj.promotions" :key="pindex" v-if="pindex != 0">
                <div class="li_top">
                  <div class="li_top_left">
                    <div class="banner_tips">{{ pitem.promotionType }}</div>
                    <img :src="formatImgUrl(pitem.thumbnail)" mode="scaleToFill" />
                  </div>
                  <div class="li_top_right">
                    <div class="li_top_right_title">{{ pitem.name }}</div>
                    <div class="price" v-if="pitem.purchasePrice != '0'">
                      <span class="sale_price">￥{{ pitem.purchasePrice }}</span>
                      <span class="origin_price">￥{{ pitem.crossedPrice }}</span>
                    </div>
                  </div>
                </div>

                <div class="shop_list">
                  <div class="shop_title">适用商户</div>
                  <div class="shop_name_li" v-for="(cItem, index1) in pitem.applicableMerchants" :key="index1">
                    {{ cItem.merchantName }}
                  </div>
                </div>
              </div>
            </div>
            <div :class="'bottom_text ' + (chatItem.ui.mcObj.promotions.length > 1 ? '' : 'mt20')">
              <span :decode="true" v-if="chatItem.ui.content">{{ chatItem.ui.content }}</span>
              <div class="text_loading" v-if="!chatItem.ui.content">
                <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
              </div>
            </div>
          </div>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1101">
        <!-- parse <template is="chat-transfer" :data="ui, index, message"/> -->
        <template name="chat-transfer">
          <div class="li_type li_type6" data-url="https://chat-yanxi.jd.com/hindex.htm?entrance=20000&tenantId=282">
            <div class="transfer_bottom_img">
              <img src="https://i1.mallcoo.cn/sp_mall/7dm2lc3f-34f1-467a-b224-e951852c6b7c.png" mode="scaleToFill" />
            </div>
            <div class="li_text">
              <div v-if="chatItem.ui.content">
                <span :decode="true">{{ chatItem.ui.content }}</span>
                <div class="text_loading" v-if="!chatItem.ui.content">
                  <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                </div>
              </div>
            </div>
          </div>
        </template>
      </template>
      <template v-if="chatItem.ui.mcType == 1008">
        <public-facilities :message="chatItem" @gotoPage="gotoPage" />
      </template>
    </template>
  </div>
</template>
<script>
import { transferKf, dequeue } from "../../../../../api/assistant"
import { formatImgUrl } from "@/utils/img"
import common_ad from "@/utils/common_ad"
import publicFacilities from "./public-facilities.vue"
export default {
  props: {
    chatItem: Object,
    chatIndex: Number | String,
    targetId: String,
  },
  components: { publicFacilities },
  data() {
    return {
      domain: process.env.VUE_APP_WEIXIN_DOMAIN,
      expand: false,
    }
  },
  // inject: ["newMessageId"],
  created() {},
  methods: {
    formatImgUrl(path, type = 0) {
      let noImage = [
        "sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png",
        "sp_mall/71/oa/33/7e-ad08-4fc7-8174-b8b70f34d9e8.png",
        "sp_mall/7f/o6/33/72-66c5-4b85-9626-4c6e47cacae3.png",
        "sp_mall/77/o5/3e/72-0785-4734-b55c-83b38a7acbb9.png",
      ]
      if (!path) {
        return formatImgUrl(noImage[type])
      } else {
        return path.includes("http") ? path : formatImgUrl(path)
      }
    },
    gotoPage(url) {
      this.$emit("gotoPage", url)
    },
    async dequeue(kfId) {
      if (this.loading) return
      this.loading = true
      let data = {
        kfId,
        targetId: sessionStorage.getItem("_targetId"),
      }
      let { m } = await dequeue(data)
      this.loading = false
      if (m == 1) {
        common_ad.showToast("已取消人工客服排队")
      }
    },
    expandBtnClick() {
      this.expand = !this.expand
    },
    async transferService() {
      if (this.loading || this.chatIndex == -1) return
      this.loading = true
      let targetId = sessionStorage.getItem("_targetId")
      let data = {
        targetId,
      }
      try {
        await transferKf(data)
        this.loading = false
      } catch (error) {
        this.loading = false
      }
    },
  },
}
</script>

<style lang="scss">
@import "./mc-main.scss";
.service_color {
  font-family: PingFangSC-Semibold;
  color: #f5a623;
  text-align: right;
  font-weight: 600;
}
</style>
