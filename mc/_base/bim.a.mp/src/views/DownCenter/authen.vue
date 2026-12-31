<template>
  <el-dialog custom-class="authenbox" title="数据下载保护已开启" :close-on-click-modal="false" :before-close="close" :visible.sync="visible">
    <div class="authen-main">
      <div class="authen-top">
        <span>请在手机中 身份宝/Authenticator，查看6位动态码</span>
      </div>
      <div class="authen-input">
        <el-input prefix-icon="el-icon-lock" maxlength="6" @input="correct" placeholder="请输入6位数字验证码" v-model="authvalue"></el-input>
      </div>
      <div class="authen-foot">
        <el-button type="primary" @click="submit">确认</el-button>
        <span>如无法提供安全码，请联系系统管理员解绑设备后重新绑定</span>
      </div>
    </div>
  </el-dialog>
</template>

<script>
import { validateTwoFactorPIN } from './../../api/api'
import config from '@/utils/config'
export default {
  props: {
    visible: {
      type: Boolean,
      default: function() {
        return false
      },
    },
    id: {
      type: String,
      default: function() {
        return ''
      },
    },
  },
  data() {
    return {
      authvalue: '',
    }
  },
  created() {},
  methods: {
    async submit() {
      if (!this.authvalue || this.authvalue.trim().length != 6) {
        this.$message('请输入6位数字验证码!')
        return
      }
      let res = await validateTwoFactorPIN(this.authvalue)
      if (res.data) {
        window.location.href = `${config.bimapi}/downCenter/download?id=${this.id}`
        this.close()
      } else {
        this.$message.error('输入的验证码无效!')
      }
    },
    close() {
      this.$emit('close')
    },
    correct() {
      if (this.authvalue) {
        this.authvalue = this.authvalue.toString().replace(/[^\d]/g, '')
      }
    },
  },
}
</script>

<style lang="scss">
.authenbox {
  width: 50%;
  max-width: 600px;
  min-width: 400px;
  .el-dialog__header {
    border-bottom: 1px solid #ccc;
  }
}
</style>
<style lang="scss" scoped>
::v-deep .authen-main {
  .authen-top {
    span {
      display: block;
      text-align: center;
      color: #333;
      font-weight: bold;
    }
  }
  .authen-input {
    margin-top: 50px;
    border-bottom: 1px solid #ccc;
    .el-input {
      .el-input__inner {
        border: none;
        padding-left: 40px;
        font-size: 14px;
      }
      .el-input__icon {
        font-size: 24px;
        color: #409fff;
      }
    }
  }
  .authen-foot {
    .el-button {
      display: block;
      width: 100%;
      margin: 20px 0 15px;
      font-size: 18px;
    }
    > span {
      color: #999;
    }
  }
}
</style>
