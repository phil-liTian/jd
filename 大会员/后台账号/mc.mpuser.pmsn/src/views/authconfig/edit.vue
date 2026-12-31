<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- title -->
      <page-head :name="$route.meta.title" :link="-1" />
      <div class="mg-box-con">
        <el-row>
          <el-form
            ref="Form"
            :model="formData"
            size="large"
            label-width="260px"
            :rules="formRules"
            class="mg-t-50"
          >
            <el-form-item label="用户类型" prop="authOrganizationType">
              <el-select
                v-model="formData.authOrganizationType"
                class="wd-350"
                clearable
                placeholder="全部"
                :disabled="userTypeDisabled"
              >
                <el-option
                  v-if="this.$store.getters.userType !== 2"
                  :value="1"
                  label="集团商场用户"
                />
                <el-option :value="2" label="单商场用户" />
                <el-option :value="3" label="单商家用户" />
              </el-select>
            </el-form-item>
            <el-form-item
              v-if="formData.authOrganizationType == 1"
              label="所属集团"
              prop="groupId"
              :rules="[
                { required: true, message: '请选择所属集团', trigger: 'blur' },
              ]"
            >
              <el-select
                v-model="formData.groupId"
                class="wd-350"
                placeholder="请选择"
                clearable
                filterable
                :disabled="groupDisabled"
                @change="groupChanged"
              >
                <el-option
                  v-for="item in groupIds"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item
              v-if="
                formData.authOrganizationType == 2 ||
                formData.authOrganizationType == 3
              "
              label="所属商场"
              prop="mallId"
              :rules="[
                { required: true, message: '请选择所属商场', trigger: 'blur' },
              ]"
            >
              <el-select
                v-model="formData.mallId"
                class="wd-350"
                clearable
                placeholder="请选择"
                filterable
                :disabled="mallDisabled"
                @change="mallChanged"
              >
                <el-option
                  v-for="item in mallIds"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="生效账号范围" prop="hasAppointUser">
              <el-radio-group v-model="formData.hasAppointUser">
                <el-radio :label="0">全部用户生效</el-radio>
                <el-radio :label="1">指定用户生效</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item
              v-if="formData.hasAppointUser === 1"
              prop="appointUserName"
              :rules="[
                {
                  required: true,
                  message: '请输入指定的用户名',
                  trigger: 'blur',
                },
              ]"
            >
              <el-input
                type="textarea"
                :rows="2"
                placeholder="请输入指定的用户名，多个用户请用英文输入法分号;分隔"
                v-model="formData.appointUserName"
              >
              </el-input>
            </el-form-item>
            <el-form-item label="登录二次验证" prop="auth">
              <el-switch
                v-model="formData.auth"
                on-value="true"
                off-value="false"
                @change="authChange"
              />开启后，登录需验证动态口令或手机验证码
            </el-form-item>
            <el-form-item
              v-if="formData.auth === true"
              prop="authType"
              :rules="[
                {
                  required: true,
                  message: '请选择登录二次验证类型',
                  trigger: 'blur',
                },
              ]"
            >
              <el-radio-group v-model="formData.authType">
                <el-radio :label="1">手机验证码</el-radio>
                <el-radio :label="2">动态口令</el-radio>
              </el-radio-group>
              <el-tooltip class="item" effect="dark" placement="bottom">
                <div slot="content">
                  开启后登录需谷歌动态令牌进行二次验证，
                  <br />依据提示绑定谷歌安全令牌，输入令牌上
                  <br />的6位验证码进行验证登录
                </div>
                <i class="el-icon-question" />
              </el-tooltip>
            </el-form-item>
            <el-form-item label="闲置自动退出" prop="autoLogout">
              <el-switch
                v-model="formData.autoLogout"
                on-value="true"
                off-value="false"
              />
            </el-form-item>
            <el-form-item v-if="formData.autoLogout == true">
              <el-form-item
                label="闲置时长设置"
                label-width="50"
                class="wd-350"
                prop="autoLogoutMinute"
              >
                <el-input
                  v-model="formData.autoLogoutMinute"
                  class="wd-100 mg-r-5"
                  type="number"
                  placeholder="分钟"
                  min="0"
                />分钟
              </el-form-item>
            </el-form-item>
            <el-form-item label="定期强制修改密码" prop="forceModifyPassword">
              <el-switch
                v-model="formData.forceModifyPassword"
                on-value="true"
                off-value="false"
              />开启后，所有账号首次登录需重置密码
            </el-form-item>
            <el-form-item v-if="formData.forceModifyPassword == true">
              <el-form-item
                label="修改密码周期"
                label-width="50"
                class="wd-350"
                prop="modifyValidDays"
              >
                <el-input
                  v-model="formData.modifyValidDays"
                  class="wd-100 mg-r-5"
                  type="number"
                  placeholder="天"
                />天
              </el-form-item>
            </el-form-item>

            <el-form-item label-width="260px" class="mg-t-30">
              <el-button type="primary" size="large" @click="save"
                >保存</el-button
              >
            </el-form-item>
          </el-form>
        </el-row>
      </div>
    </div>
  </div>
</template>
<script>
import {
  getMallListApi,
  getGroupListApi,
  insertAuthConfigApi,
  updateAuthConfigApi,
  getAuthConfigApi,
} from "@/api/authconfig/login";
export default {
  components: {},
  data() {
    return {
      formData: {
        autoLogout: false,
        autoLogoutMinute: 15,
        auth: false,
        hasAppointUser:0,
        forceModifyPassword: false,
        modifyValidDays: 30,
      }, // 表单数据
      formRules: {
        authOrganizationType: [
          { required: true, message: "请选择用户类型", trigger: "change" },
        ],
        autoLogoutMinute: [
          { required: true, message: "请输入闲置时长", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入一个正整数" },
        ],
        modifyValidDays: [
          { required: true, message: "请输入修改密码周期", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入一个正整数" },
        ],
      },
      groupIds: [],
      mallIds: [],
      userTypeDisabled: false,
      groupDisabled: false,
      mallDisabled: false,
    };
  },
  created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name: "noauth",
      });
    }
    this.getGroupList();
    this.getMallList();
    this.setData();
  },
  beforeDestroy() {
    window.localStorage.removeItem("authconfig_edit");
  },
  mounted() {},
  methods: {
    setData() {
      const data = JSON.parse(window.localStorage.getItem("authconfig_edit"));
      if (data) {
        this.getAuthConfig(data.id).then((config) => {
          this.formData = {
            id: data.id,
            authOrganizationType: data.userType,
            auth: data.auth,
            authType: data.authType,
            hasAppointUser: config.hasAppointUser | 0,
            appointUserName: config.appointUserName,
            autoLogout: data.autoLogout,
            autoLogoutMinute: config.autoLogoutMinute,
            forceModifyPassword: config.forceModifyPassword,
            modifyValidDays: config.modifyValidDays,
            groupId: data.userType === 1 ? data.organizationId : null,
            mallId: data.userType !== 1 ? data.organizationId : null,
          };
        });
        this.userTypeDisabled = true;
        this.groupDisabled = true;
        this.mallDisabled = true;
      }
    },
    async getAuthConfig(id) {
      try {
        const res = await getAuthConfigApi(id);
        if (res.d) {
          return res.d;
        }
      } catch (e) {}
    },
    save() {
      this.$refs.Form.validate((val) => {
        if (val) {
          if (!this.formData.autoLogout) {
            this.$delete(this.formData, "autoLogoutMinute");
          }
          if (!this.formData.auth) {
            this.$delete(this.formData, "authType");
          }
          if (!this.formData.forceModifyPassword) {
            this.$delete(this.formData, "modifyValidDays");
          }
          if (!this.formData.id) {
            this.insertAuthConfig();
          } else {
            this.updateAuthConfig(this.formData.id);
          }
        }
      });
    },
    authChange(auth) {
      if (auth === true) {
        if (!this.formData.authType) {
          this.formData = { ...this.formData, authType: 1 };
        }
      } else {
        this.formData = { ...this.formData, authType: null };
      }
    },
    groupChanged(id) {
      let selectedGroup = {};
      selectedGroup = this.groupIds.find((item) => {
        return item.id === id;
      });
      this.formData.organizationId = id;
      this.formData.organizationName = selectedGroup.name;
    },
    mallChanged(id) {
      let selectedMall = {};
      selectedMall = this.mallIds.find((item) => {
        return item.id === id;
      });
      this.formData.organizationId = id;
      this.formData.organizationName = selectedMall.name;
    },

    async insertAuthConfig() {
      try {
        const res = await insertAuthConfigApi(this.formData);
        if (res.d) {
          this.$router.push({
            name: "authConfigList",
            query: { mallID: this.$store.getters.mallInfo.MallID },
          });
        }
      } catch (e) {}
    },
    async updateAuthConfig(id) {
      try {
        const res = await updateAuthConfigApi(this.formData, id);
        if (res.m === 1) {
          this.$router.push({
            name: "authConfigList",
            query: { mallID: this.$store.getters.mallInfo.MallID },
          });
        }
      } catch (e) {}
    },
    async getGroupList() {
      try {
        const res = await getGroupListApi();
        if (res.d) {
          this.groupIds = res.d;
        }
      } catch (e) {
        this.groupIds = [];
      }
    },
    async getMallList() {
      try {
        const res = await getMallListApi();
        if (res.d) {
          this.mallIds = res.d;
        }
      } catch (e) {
        this.mallIds = [];
      }
    },
  },
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>

