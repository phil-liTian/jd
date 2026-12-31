<template>
  <div class="footcom">
    <div class="footmain">
      <!-- <div class="footer-info">
        <div class="contact-us-box">
          <img src="@/assets/images/qrcode.jpg" alt="" class="qrcode" />
          <div class="contact-us">
            <p class="contact-us-name">联系我们</p>
            <p>总部地址：上海市虹口区东大名路1089号北外滩来福士办公楼东塔8楼</p>
          </div>
        </div>
        <div class="hotline-box">
          <img src="@/assets/images/footlogo.png" alt="" class="logo" />
          <p class="hotline-name">咨询电话</p>
          <p class="hotline">400-048-0848</p>
        </div>
      </div>
      <div class="container archival">
        <p><a href="http://beian.miit.gov.cn" target="_blank">沪ICP备13010795号-1 </a>©2013-2021 猫酷Mallcoo.cn版权所有</p>
        <p>
          <a target="_blank" href="http://www.beian.gov.cn/portal/registerSystemInfo?recordcode=31010602004878">
            <i class="pic-icon"></i>
            沪公网安备31010602004878号</a
          >
        </p>
      </div> -->
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'

export default defineComponent({
  name: 'footcom',
  components: {},
})
</script>

<style lang="scss" scoped>
.footcom {
  width: 100%;
  margin-top: 89px;
  position: relative;
  background-color: #f4f5f9;
  &::before {
    content: '';
    position: absolute;
    left: 0;
    bottom: 100%;
    z-index: -1;
    width: 100%;
    height: 89px;
    background: url('~@/assets/images/footer-bg.png');
    background-color: #f4f5f9;
    background-repeat: no-repeat;
    background-size: cover;
  }
  .footmain {
    width: 80%;
    max-width: 1200px;
    margin: 30px auto 0;
    .footer-info {
      overflow: auto;
      padding: 50px 0 18px;
      .contact-us-box {
        float: left;
        .qrcode {
          float: left;
          margin-right: 16px;
          margin-top: 3px;
          width: 130px;
          height: 130px;
        }
        .contact-us {
          overflow: auto;
          color: #777;
          line-height: 2;
          .contact-us-name {
            color: #333;
            font-size: 20px;
            font-weight: bold;
          }
        }
      }
      .hotline-box {
        float: right;
        text-align: right;
        line-height: 1.5;
        .logo {
          height: 50px;
        }
        .hotline-name {
          margin-top: 5px;
          color: #333;
          font-size: 20px;
          font-weight: bold;
        }
        .hotline {
          color: #ff750d;
          font-size: 30px;
          font-weight: bold;
        }
      }
    }
    .archival {
      padding: 16px 0 25px;
      text-align: center;
      border-top: 1px solid #ddd;
      color: #777;
      font-size: 14px;
      .pic-icon {
        display: inline-block;
        vertical-align: middle;
        width: 16px;
        height: 16px;
        margin-top: -4px;
        background: url('~@/assets/images/foot_police.png') 0 0/16px auto no-repeat;
      }
    }
  }
}
</style>
