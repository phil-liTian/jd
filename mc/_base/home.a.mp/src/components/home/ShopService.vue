<template>
  <div class="app-box mb-10">
    <div class="app-box-title">商场服务</div>
    <div class="app-box-con">
      <el-carousel :interval="5000" arrow="always" height="222px" indicator-position="none">
        <el-carousel-item>
          <div class="app-service-item-img">
            <img :src="MallPhoto" />
          </div>
          <div class="app-service-item">
            <div class="app-service-line" v-show="isEnd &&MaintenanceEndTime!=''&& MaintenanceEndTime != '无'">
              <span class="app-service-text"> 产品到期时间：{{ MaintenanceEndTime }}</span
              ><span class="app-service-tip ml-5" v-show="isEnd">即将到期</span>
            </div>
            <div class="app-service-line" v-if="surplusMessage">
              <span class="app-service-text">短信条数：{{ surplusMessage }}</span>
            </div>
          </div>
        </el-carousel-item>
        <el-carousel-item>
          <div class="app-service-item-img" v-if="WeAppImageBASE64Data">
            <img :src="WeAppImageBASE64Data" />
          </div>
          <div class="app-service-item-img no-img" v-else>
            <img src="https://i1.mallcoo.cn/sp_mall/6dwdp0db-2d86-434c-b72d-de8e8ffd6b26.png" />
          </div>
          <div class="app-service-item" v-if="WeAppImageBASE64Data">
            <div class="app-service-line">
              <span class="app-service-text">扫描二维码 </span>
            </div>
            <div class="app-service-line">
              <span class="app-service-text">进入 </span>
              <span class="app-service-tip2">微信小程序</span>
            </div>
          </div>
          <div class="app-service-item" v-else>
            <div class="app-service-line">
              <span class="app-service-text">微信小程序尚未绑定 </span>
            </div>
            <div class="app-service-line">
              <a
                class="app-service-btn"
                :href="'/a/opapp/weixin/mini?mallID=' + mallid + '&groupID=4'"
                target="_blank"
                >立即绑定</a
              >
            </div>
          </div>
        </el-carousel-item>
        <el-carousel-item>
          <div class="app-service-item-img" v-if="WeixinUrl">
            <img :src="WeixinUrl" />
          </div>
          <div class="app-service-item-img no-img" v-else>
            <img src="https://i1.mallcoo.cn/sp_mall/68w7p668-8313-468b-a50c-adfd64a65194.png" />
          </div>
          <div class="app-service-item" v-if="WeixinUrl">
            <div class="app-service-line">
              <span class="app-service-text">扫描二维码 </span>
            </div>
            <div class="app-service-line">
              <span class="app-service-text">进入 </span>
              <span class="app-service-tip2">微信公众号</span>
            </div>
          </div>
          <div class="app-service-item" v-else>
            <div class="app-service-line">
              <span class="app-service-text">微信公众号尚未绑定 </span>
            </div>
            <div class="app-service-line">
              <a
                class="app-service-btn"
                :href="'/a/opapp/weixin/mpApp?mallID=' + mallid + '&groupID=4'"
                target="_blank"
                >立即绑定</a
              >
            </div>
          </div>
        </el-carousel-item>
        <el-carousel-item>
          <div class="app-service-item-img" v-if="WeSiteUrl">
            <img :src="WeSiteUrl" />
          </div>
          <div class="app-service-item-img no-img" v-else>
            <img src="https://i1.mallcoo.cn/sp_mall/68w7p668-8313-468b-a50c-adfd64a65194.png" />
          </div>
          <div class="app-service-item" v-if="WeSiteUrl">
            <div class="app-service-line">
              <span class="app-service-text">扫描二维码 </span>
            </div>
            <div class="app-service-line">
              <span class="app-service-text">进入 </span>
              <span class="app-service-tip2">微网站</span>
            </div>
          </div>
          <div class="app-service-item" v-else>
            <div class="app-service-line">
              <span class="app-service-text">三步搞定微网站</span>
            </div>
            <div class="app-service-line">
              <a
                class="app-service-btn"
                :href="'/Config/ConfigCenter?mallID=' + mallid + '&groupID=4'"
                target="_blank"
                >进入配置中心</a
              >
            </div>
          </div>
        </el-carousel-item>
      </el-carousel>
    </div>
  </div>
</template>
<script>
import { getMallSurvey,getMallMaintInfo, getMallAccountsBalance } from "@/api/home/index";
export default {
  name: "ShopService",
  props: ["mallid"],
  data() {
    return {
      MaintenanceEndTime: "",
      WeSiteUrl: "",
      WeixinUrl: "",
      WeAppImageBASE64Data: "",
      MallPhoto: "",
      isEnd: "",
      surplusMessage: '',
    };
  },
  mounted() {
    this.getMallSurveyData();
    this.getMallMaintInfoData();
    this.getMallAccountsBalanceData();
  },
  methods: {
    getMallSurveyData() {
      let MallID = this.mallid;
      getMallSurvey({ MallID }).then(res => {
        let result = res.d;
        this.WeSiteUrl = result.WeSiteUrl;
        this.WeixinUrl = result.WeixinUrl;
        this.WeAppImageBASE64Data = result.WeAppImageBASE64Data;
        this.MallPhoto = result.MallPhoto;
        
      });
    },
    getMallMaintInfoData(){
      let mallId = this.mallid;
      getMallMaintInfo({ mallId }).then(res => {
        let result = res.d.data;
        let m = result.endTime ? result.endTime.replace(/-/g, "/") : null;
        this.MaintenanceEndTime =
          result.endTime && m.split("/")[0] != "0001"
            ? new Date(m).toLocaleDateString()
            : "无";
        if (result.endTime && m.split("/")[0] != "0001") {
          let start = new Date(m).getTime();
          let end = new Date().getTime();
          let t = start - end > 0 && start - end < 3 * 30 * 24 * 60 * 60 * 1000;
          this.isEnd = t;
        }
      });
    },
    getMallAccountsBalanceData() {
      let mallID = this.mallid;
      getMallAccountsBalance({ mallID }).then(res => {
        let result = res.d;
        if(result.length>0){
          let arr = []
          result.forEach(item => {
            item.bar = item.name + item.balance + '条';
            arr.push(item.bar)
          });
          this.surplusMessage = arr.join('，')
        }else{
          this.surplusMessage = ''
        }  
      });
    }
  }
};
</script>
<style scoped lang="scss">
.app-box-title {
  font-weight: bold;
}
.app-service-item {
  margin: 0px auto;
  text-align: center;
  .app-service-line {
    padding: 5px 0px;
  }
}
.app-service-item-img {
  width: 212px;
  margin: 0 auto;
  margin-top: 10px;
  height: 130px;
  text-align: center;
  img {
    width: 130px;
    height: 130px;
  }
}
.no-img {
  img {
    margin-top: 20px;
    width: 90px;
    height: 90px;
  }
}
.app-service-text {
  color: #303133;
  font-size: 12px;
}
.app-service-tip {
  color: #fff;
  font-size: 9px;
  background: #f56c6c;
  border-radius: 85px !important;
  padding: 1px 5px;
}
.app-service-tip2 {
  color: #00b658;
  font-size: 14px;
}
.app-service-btn {
  display: inline-block;
  margin: 0 auto;
  padding: 0 10px;
  color: #fff;
  font-size: 14px;
  background: #28c445;
  border-radius: 18px !important;
  height: 28px;
  text-align: center;
  line-height: 28px;
}
::v-deep .el-carousel__arrow {
  top: 38% !important;
  background: none;
  font-size: 25px;
  color: #909399;
  &:hover {
    background: none;
  }
}
.mt20 {
  margin-top: 20px !important;
}
::v-deep .el-carousel__item.is-active {
  z-index: 0;
}
.app-service-btn {
  border-radius: 18px !important;
}
</style>
