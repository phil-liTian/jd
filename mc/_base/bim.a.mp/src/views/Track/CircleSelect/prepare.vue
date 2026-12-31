<template>
  <div class="page-prepare">
    <!--
    <div class="circleitem">
      <label>数据源：</label>
      <el-select v-model="dataSource">
        <el-option label="微信小程序" value="mini"></el-option>
        <el-option label="Web" value="web"></el-option>
      </el-select>
    </div>
    -->
    <div class="circleitem">
      <label>第三方应用：</label>
      <el-select v-model="userIdentityTypeId" @change="changeApps">
        <el-option v-for="app in thirdPartyApps" :key="app.id" :label="app.appName" :value="app.id"> </el-option>
      </el-select>
    </div>
    <div class="circleitem">
      <label>选择用户：</label>
      <div>
        <el-radio v-if="currentApp && currentApp.userIdentityType != 'mobile'" v-model="userType" label="uid">{{ currentApp.userIdentityType }}</el-radio>
        <el-radio v-model="userType" label="mobile">手机号</el-radio>
        <el-form ref="ruleForm" :inline="true" :model="formModel" :rules="rules" style="margin-top: 10px;">
          <el-form-item prop="uid" label="" v-if="userType == 'uid'">
            <el-input v-model="formModel.uid" :placeholder="'请输入第三方用户标识'"></el-input>
          </el-form-item>
          <el-form-item prop="mobile" label="" v-if="userType == 'mobile'">
            <el-input v-model="formModel.mobile" :placeholder="'请输入注册手机号'"></el-input>
          </el-form-item>
          <el-form-item>
            <el-button v-if="userType == 'mobile'" type="primary" @click="onSubmit('ruleForm')">搜索</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <div class="circleitem" v-if="userInfo">
      <label></label>
      <div class="user-info">
        <span>用户ID：{{ userInfo.userID }}</span>
        <span>手机号码：{{ userInfo.mobile }}</span>
        <span>状态：{{ userInfo.userStatus }}</span>
      </div>
    </div>
    <div class="circleitem">
      <label>用户登录：</label>
      <div>
        <p>1）请确认需要圈选的应用（如微信小程序）已集成无埋点SDK，如未集成无埋点SDK则无法进行圈选；</p>
        <p>2）打开应用并且登录后，等待 3 秒后点击【开始圈选】。</p>
      </div>
    </div>
    <div class="circleitem">
      <label></label>
      <el-button :disabled="(!formModel.mobile && !formModel.uid) || (!userInfo && userType == 'mobile')" type="primary" size="large" @click="next"
        >下一步</el-button
      >
    </div>
  </div>
</template>
<script>
import { getTrackUser } from '@/api/trackApi'
import { getEnabledThirdPartyApps } from '@/api/thirdPartyApi'
export default {
  name: 'prepare',
  props: ['mallList'],
  data() {
    var validatePass = (rule, value, callback) => {
      const reg = /^1\d{10}$/
      if (value === '') {
        callback(new Error('请输入正确的手机号'))
      } else if (!reg.test(value)) {
        callback(new Error('请输入正确的手机号'))
      } else {
        callback()
      }
    }
    return {
      dataSource: '',
      userInfo: '',
      formModel: {
        mobile: '',
        uid: '',
      },
      rules: {
        mobile: [{ required: true, validator: validatePass, trigger: 'blur' }],
        uid: [{ required: true, message: '请输入正确的第三方用户标识', trigger: 'change' }],
      },
      thirdPartyApps: [],
      userIdentityTypeId: '',
      currentApp: '',

      userType: 'uid',
    }
  },
  async created() {
    this.loadThirdPartyApps()
  },
  methods: {
    projectSelected() {},
    async loadThirdPartyApps() {
      try {
        const param = {
          keyword: '',
          pageIndex: 1,
          pageSize: 10000,
        }
        const res = await getEnabledThirdPartyApps(param)
        this.thirdPartyApps = res.data || []
        // 默认选择第一个应用
        if (this.thirdPartyApps.length > 0) {
          this.userIdentityTypeId = this.thirdPartyApps[0].id
          this.changeApps()
        }
      } catch (error) {
        console.error('加载第三方应用失败', error)
        // 如果加载失败，使用默认值
        this.thirdPartyApps = [
          { code: 'mini', name: '微信小程序' },
          { code: 'web', name: 'Web' },
        ]
        this.dataSource = 'web'
      }
    },
    async getUserInfo() {
      const param = {
        mobile: this.formModel.mobile,
        userIdentityType: this.thirdPartyApps.find(x => x.id == this.userIdentityTypeId).userIdentityType,
      }
      let res = await getTrackUser(param)
      this.userInfo = res.data
      // this.userInfo.dataSource = this.dataSource
      this.$store.commit('setTrackUsrInfo', res.data)
    },
    changeApps() {
      setTimeout(() => {
        this.currentApp = this.thirdPartyApps.find(x => x.id == this.userIdentityTypeId)
        if (this.currentApp.userIdentityType == 'mobile') {
          this.userType = 'mobile'
        } else {
          this.userType = 'uid'
        }
      }, 20)
    },
    onSubmit(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.getUserInfo()
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
    next() {
      if ((this.userType = 'uid')) {
        this.$store.commit('setTrackUsrInfo', { userID: this.formModel.uid })
      }
      setTimeout(() => {
        this.$emit('next')
      }, 20)
    },
  },
}
</script>
<style lang="scss" scoped>
.page-prepare {
  padding-top: 20px;
  padding-left: 50px;
  .circleitem {
    display: flex;
    margin-bottom: 20px;
    label {
      width: 100px;
      line-height: 32px;
      font-weight: bold;
      color: #244159;
    }
    .el-select,
    .el-input {
      width: 250px;
    }
    p {
      padding-top: 6px;
      color: #244159;
    }
    .user-info {
      margin-top: -20px;
      padding-left: 10px;
      span {
        display: block;
        line-height: 26px;
        color: #244159;
      }
    }
  }
}
.el-button {
  font-size: 16px;
}
.el-button.is-disabled {
  opacity: 0.5;
}
</style>
