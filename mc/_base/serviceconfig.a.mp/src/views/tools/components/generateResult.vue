<template>
  <el-dialog :visible="dialogVisible" :title="title" width="800px" :before-close="handleClose">
    <div class="info">
      <div class="info-item">
        <span class="item-label">页面地址：</span>
        <div class="item-value">{{ newCommonCode }}</div>
      </div>
      <div class="info-item">
        <span class="item-label">通用二维码：</span>
        <div class="item-value">
          可用上方勾选的任意app扫码打开
          <a class="el-link el-link--primary" style="margin-top: -2px" id="downloadNormalQrCode">下载通用二维码</a>
          <div id="normalQrCode" ref="normalQrCode" class="qrCode"></div>
        </div>
      </div>
      <div v-if="isSupportWxMini" class="info-item">
        <span class="item-label">微信小程序码：</span>
        <div class="item-value">
          <template v-if="!wxCode">
            <el-button type="primary" :loading="loading" @click="handleGetWxCode">获取</el-button>
          </template>
          <template v-else>
            仅可使用微信扫码打开微信小程序指定页面
            <el-link
              type="primary"
              :underline="false"
              :href="wxCode"
              :download="wxCodeDownloadName"
              target="_blank"
              style="margin-top: -2px"
            >下载微信小程序码</el-link>
            <img :src="wxCode" class="qrCode" />
          </template>
        </div>
      </div>
    </div>
  </el-dialog>
</template>

<script>
import QRCode from "qrcodejs2"
import { formatTime } from '@/utils/common'
import { getWxMiniCode } from '@/api/tools'
export default {
  components: {
    QRCode
  },
  props: {
    // 项目ID
    mallId: {
      type: Number,
      required: true
    },
    // 选中系统对应的funcId
    funcId: {
      type: Number,
      required: true
    },
    // 选中微信小程序appId
    wxAppId: {
      type: String,
      required: true
    },
    // 通用码code
    newCommonCode: {
      type: String,
      required: true
    },
    // 是否支持微信小程序打开
    isSupportWxMini: {
      type: Boolean,
      required: true
    }
  },
  data() {
    return {
      // dialog显示隐藏
      dialogVisible: false,
      // dialog标题
      title: '生成结果',
      // 获取按钮loading
      loading: false,
      // 微信小程序太阳码
      wxCode: '',
      // 微信小程序太阳码下载图片的名称
      wxCodeDownloadName: ''
    };
  },
  created() {},
  mounted() {},
  methods: {
    /**
     * 打开弹窗
     */
    handleOpen () {
      this.dialogVisible = true
      this.$nextTick(() => {
        this.createQRCode()
      })
    },

    /**
     * 关闭弹窗
     */
    handleClose () {
      this.dialogVisible = false
      this.wxCode = ''
      this.wxCodeDownloadName = ''
    },

    /**
     * 生成普通二维码
     */
    createQRCode () {
      const normalQrCode = document.getElementById('normalQrCode')
      normalQrCode.innerHTML = ''
      new QRCode(this.$refs['normalQrCode'], {
        text: this.newCommonCode,
        width: 360,
        height: 360,
        colorDark: "#000000", // 生成的二维码的深色部分
        colorLight: "#ffffff", // 生成二维码的浅色部分
        correctLevel: QRCode.CorrectLevel.H
      })
      // 获取到生成的base64格式二维码给到下载按钮
      const img = normalQrCode.getElementsByTagName('img')[0]
      img.onload = () => {
        const imgUrl = img.getAttribute("src")
        const link = document.getElementById('downloadNormalQrCode')
        link.setAttribute("href", imgUrl)
        link.setAttribute("target", '_blank')
        link.setAttribute("download", `通用二维码 ${formatTime(Date.now())}`)
      }
    },

    /**
     * 点击获取微信小程序太阳码
     */
    async handleGetWxCode () {
      this.loading = true
      const para = {}
      para.mallId = this.mallId
      para.appId = this.wxAppId
      para.funcId = this.funcId
      const res = await getWxMiniCode(para)
      if (res.m === 1) {
        this.wxCode = `data:image/png;base64,${res.d?.base64Image}`
        this.wxCodeDownloadName = `微信小程序太阳码 ${formatTime(Date.now())}`
      } else {
        this.$message.error(`${res.e}`);
      }
      this.loading = false
    }
  }
};
</script>

<style lang="scss" scoped>
.info {
  .info-item {
    display: flex;
    margin-bottom: 16px;
    &:last-child {
      margin-bottom: 0;
    }
    .item-label {
      flex: none;
      width: 160px;
      text-align: right;
      margin-right: 16px;
    }
    .item-value {
      .qrCode {
        display: block;
        width: 180px;
        margin: 10px 0 0;
        ::v-deep img {
          display: block;
          width: 100%;
          height: 100%;
        }
      }
    }
  }
}
</style>
