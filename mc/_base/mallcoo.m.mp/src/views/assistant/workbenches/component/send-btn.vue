<template>
  <div class="send_btn_main" v-if="false && getCurrentType() == 2">
    <div class="send_btn" @click="openSendPop"><img src="https://i1.mallcoo.cn/sp_mall/801ap274-9e5c-4066-a9c4-252e21cf2604.png" alt="" />发送用户</div>
    <div class="send_btn" @click="getCodeImg"><img src="https://i1.mallcoo.cn/sp_mall/8d13p744-77d7-4ddd-b41b-754cbde9ed84.png" alt="" />生成二维码</div>
    <div class="">
      <el-dialog title="发送用户" :visible.sync="dialogVisible" width="560px" :before-close="handleClose">
        <div>
          <el-form ref="form" :model="form" :rules="rules" label-width="120px">
            <el-form-item label="用户手机号" prop="mobile">
              <el-input maxlength="11" v-model="form.mobile" placeholder="请输入用户手机号"></el-input>
            </el-form-item>
            <el-form-item label="发送文字内容">
              <el-input type="textarea" placeholder="请输入发送文字内容" v-model="form.content"></el-input>
            </el-form-item>
            <el-form-item label="发送的链接">
              <el-button type="text">{{ shortUrl }}</el-button>
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleClose">取 消</el-button>
          <el-button type="primary" @click="sendMessage">发 送</el-button>
        </span>
      </el-dialog>
    </div>
    <!-- 二维码弹窗 -->
    <div>
      <el-dialog title="生成二维码" :visible.sync="codeDialogVisible" width="560px">
        <div class="code_pop_main">
          <div class="img_main">
            <img :src="codeImg" alt="" />
          </div>
          <div class="code_text">微信扫一扫查看或<el-button type="text">保存二维码</el-button></div>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { getShortUrlApi, sendTouserApi, getMiniProgramQrCodeUrl } from "@/api/assistant"
export default {
  props: {
    url: {
      type: String,
      default: "",
    },
  },
  inject: ["getCurrentType"],
  data() {
    return {
      dialogVisible: false,
      codeDialogVisible: false,
      form: {
        content: "",
        mobile: "",
      },
      shortUrl: "",
      codeImg: "",
      rules: {
        mobile: [
          { required: true, message: "请输入手机号码", trigger: "blur" },
          {
            pattern: /^1[3-9]\d{9}$/,
            message: "请输入正确的手机号码",
            trigger: "blur",
          },
        ],
      },
    }
  },
  created() {
    // this.getShortUrl()
  },
  methods: {
    openSendPop() {
      this.getShortUrl()
    },
    async getCodeImg() {
      let data = {
        mallId: this.$route.query.mallId,
        url: encodeURIComponent(this.url),
      }
      let { d, m } = await getMiniProgramQrCodeUrl(data)
      if (m == 1 && d.bizCode == 1) {
        this.codeDialogVisible = true
        this.codeImg = `${process.env.VUE_APP_WEIXIN_DOMAIN}a/home/service/CreateQrCode?code=${encodeURIComponent(d.data.url)}&w=440&h=440`
      } else {
        this.$message.error(d.msg)
      }
    },
    async getShortUrl() {
      if (!this.url) return
      let data = {
        mallId: this.$route.query.mallId,
        url: this.url,
      }
      try {
        let res = await getShortUrlApi(data)
        if (res.m == 1 && res.d && res.d.bizCode == 1) {
          this.shortUrl = res.d.data.LiteAppUrl
        } else {
          this.$message.error("短链获取失败")
        }
        this.dialogVisible = true
      } catch (err) {
        console.log(err)
      }
    },
    async sendMessage() {
      this.$refs["form"].validate(async valid => {
        if (valid) {
          let data = {
            mallId: this.$route.query.mallId,
            mobile: this.form.mobile,
            content: this.form.content,
            url: this.shortUrl,
          }
          try {
            let res = await sendTouserApi(data)
            if (res.m == 1 && res.d.bizCode == 1) {
              this.$message.success("发送成功")
              this.handleClose()
            } else {
              this.$message.error("发送失败")
            }
          } catch (error) {
            console.log(error)
          }
        } else {
          console.log("error submit!!")
          return false
        }
      })
    },
    handleClose() {
      this.$refs["form"].resetFields()
      this.dialogVisible = false
    },
  },
}
</script>
<style lang="scss" scoped>
.send_btn_main {
  position: absolute;
  right: -140px;
  top: 0;
  .send_btn {
    font-family: PingFangSC-Regular;
    font-size: 14px;
    color: #606266;
    text-align: left;
    line-height: 22px;
    font-weight: 400;
    padding: 5px 12px;
    background: #ffffff;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 4px 4px 4px 4px 0 0 0;
    border-radius: 4px;
    margin-top: 8px;
    display: flex;
    align-items: center;
    img {
      width: 16px;
      height: 16px;
      margin-right: 5px;
    }
    position: relative;
    &::after {
      content: "";
      width: 0;
      height: 0;
      border-top: 4px solid transparent;
      border-bottom: 4px solid transparent;
      border-right: 8px solid #ffffff;
      display: block;
      position: absolute;
      left: -8px;
      top: 50%;
      transform: translateY(-50%);
    }
  }
}
.code_pop_main {
  display: flex;
  flex-direction: column;
  align-items: center;
  .img_main {
    width: 160px;
    height: 160px;
    border: 1px solid #ccc;
    img {
      width: 100%;
      height: 100%;
    }
  }
  .code_text {
    font-family: PingFangSC-Medium;
    font-size: 14px;
    color: #606266;
    text-align: left;
    line-height: 22px;
    font-weight: 500;
    margin-top: 16px;
  }
}
</style>
