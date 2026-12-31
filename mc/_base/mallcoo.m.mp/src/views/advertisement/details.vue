<template>
  <div class="details pg_hd">
    <!--详情-->
    <div class="inner">
      <img class="timg " :src="detailsData.Photo" alt="" />
      <div class="adinfor">
        <div class="con">
          <div class="tit tit_t">{{ detailsData.Title }}</div>
          <div class="sub sub_t">销量 {{ detailsData.SaleCount }}</div>
        </div>
        <div class="price">{{ detailsData.Price }}</div>
      </div>
      <div class="parinfor" v-if="!!detailsData">
        <div class="parcell" @click="handleDialog(1)" v-if="!!detailsData.Location">
          <div class="tit">位置</div>
          <div class="sub">{{ detailsData.Location.LocationStr }}</div>
          <div class="iconfont2 icon2-location"></div>
        </div>
        <div class="parcell">
          <div class="tit">时间</div>
          <div class="sub">{{ detailsData.Time }}</div>
        </div>
        <div class="parcell ">
          <div class="tit">分类</div>
          <div class="sub">{{ detailsData.Cagegory }}</div>
        </div>
        <div class="parcell" @click="handleDialog(2)">
          <div class="tit">参数</div>
          <div class="sub">{{ detailsData.ParametersStr }}</div>
          <div class="iconfont2 icon2-jiantou"></div>
        </div>
      </div>
      <div class="adinfor" v-if="!!detailsData && !!detailsData.Infor">
        <div class="co">
          <div class="tit tit_t">详情</div>
          <div class="richtext" v-html="detailsData.Infor"></div>
        </div>
      </div>
    </div>
    <div class="bottom-btns dis-flex ">
      <div class="bottom-btn" @click="handleApply">
        立即申请
      </div>
    </div>
    <Dialog :isShow="showDialog" :dialogContent="dialogContent" @cancle="HandleDialogCancel" @confirm="HandleDialogConfirm">
      <div class="dis_column" v-if="dialogType == 2">
        <div class="diacell" v-for="(item, index) in detailsData.Parameters" :key="index">
          <div class="tit">{{ item.Name }}</div>
          <div class="sub">{{ item.Infor }}</div>
        </div>
      </div>
      <div class="dis_column" v-if="dialogType == 1 && !!detailsData.Location">
        <div class="diacell">
          <div class="tit">位置</div>
          <div class="subl">{{ detailsData.Location.LocationStr }}</div>
        </div>
        <div class="diacell">
          <div class="tit">示意图</div>
          <img class="locationImg" :src="detailsData.Location.LocationPhoto" alt="" />
        </div>
      </div>
    </Dialog>
  </div>
</template>

<script>
import common from "@/utils/common"
import common_ad from "@/utils/common_ad"
import { getAdDetails } from "@/api/advertisement"
import Dialog from "@/components/Advertisement/Dialog"

export default {
  name: "Management",
  components: {
    Dialog: Dialog,
  },
  data() {
    Dialog
    return {
      detailsData: {},
      id: "",
      showDialog: false,
      dialogContent: {
        title: "dddd",
        subTit: "",
        showCancel: false,
        comfirmText: "确定",
      },
      dialogType: 1, //1 location 2 parameters
    }
  },
  created() {
    this.id = this.$route.query.id
    this.getDetailData()
  },
  destroyed() {
    window.removeEventListener("scroll", this.onReachBottom)
  },
  mounted() {
    window.addEventListener("scroll", this.onReachBottom, false)
  },
  methods: {
    HandleDialogCancel() {
      this.showDialog = false
    },
    HandleDialogConfirm() {
      this.showDialog = false
    },
    handleApply() {
      this.$router.push({
        path: "/m/advertisement/order/confirm",
        query: { id: this.id },
      })
    },
    handleDialog(type) {
      this.showDialog = true
      this.dialogType = type
      if (type == 1) {
        this.dialogContent.title = "位置详情"
      } else {
        this.dialogContent.title = "参数详情"
      }
    },
    async getDetailData() {
      let res = await getAdDetails({
        AdId: this.id,
      })
      if (res?.m == 1 && res?.d) {
        let result = res.d
        let pst = ""
        result.Parameters.forEach(item => {
          pst += `${!!item.Name ? item.Name : ""}:${!!item.Infor ? item.Infor : ""}`
        })
        result.ParametersStr = pst
        this.detailsData = result
      } else {
        // common_ad.showToast({
        //   title: res.e,
        // })
      }
    },
  },
}
</script>

<style lang="scss" scoped>
@import "~@/assets/advertisement/css/variables";
body {
  background-color: #f4f4f4;
}
.details {
  padding-bottom: 100px;
  .inner {
    position: relative;
    z-index: 1;
    padding: 0 16px;
    margin-top: -40px;
    .timg {
      width: 100%;
      height: 100%;
      border-radius: 10px;
    }
    .adinfor {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 10px 0;
      .price {
        font-size: 18px;
        color: $theme-color;
        white-space: nowrap;
      }
      .co {
        width: 100%;
      }
      .richtext {
        margin-top: 10px;
        overflow: hidden;
      }
    }
    .parinfor {
      padding: 10px 16px;
      margin: 10px 0;
      background: #f7f7f7;
      border-radius: 16px;
      .parcell {
        padding: 10px;
        display: flex;
        align-items: center;
        padding: 10px 0;
        width: calc(100% - 32px);
        position: relative;
        .iconfont2 {
          font-size: 14px;
          color: $theme-color;
          position: absolute;
          right: -36px;
        }
      }
    }
    .tit {
      font-size: 14px;
      color: $color_333;
      margin-right: 10px;
      min-width: 2em;
      &_t {
        font-size: 18px;
      }
    }
    .sub {
      font-size: 12px;
      color: $color_999;
      @include ellipsis(1);
      word-break: break-all;
      &_t {
        margin-top: 10px;
      }
    }
  }
  .diacell {
    margin-bottom: 10px;
    padding: 10px 16px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    .tit {
      font-size: 14px;
      color: $color_333;
      margin-right: 10px;
      white-space: nowrap;
    }
    .sub {
      font-size: 14px;
      color: $color_999;
      @include ellipsis(1);
      text-align: right;
    }
    .subl {
      font-size: 14px;
      color: $color_999;
      text-align: right;
    }
    .locationImg {
      width: 225px;
      height: 225px;
    }
  }
}
.bottom-btns {
  padding-left: 16px;
  padding-right: 16px;
}
</style>
