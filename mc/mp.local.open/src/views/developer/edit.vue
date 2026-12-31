<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1200px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
            <el-form-item label="第三方名称" prop="name">
              <el-input
                v-model="form.name"
                clearable
                placeholder="请输入第三方名称"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="第三方简介" prop="desc">
              <el-input
                v-model="form.desc"
                clearable
                placeholder="请输入第三方简介"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="第三方邮箱" prop="email">
              <el-input
                v-model="form.email"
                clearable
                placeholder="请输入第三方邮箱"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="对接人姓名" prop="realName">
              <el-input
                v-model="form.realName"
                clearable
                placeholder="请输入对接人姓名"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="对接人手机号码" prop="phoneNumber">
              <el-input
                v-model="form.phoneNumber"
                clearable
                placeholder="请输入对接人手机号码"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="选择角色" prop="roleIdList">
              <div class="inner-box">
                <div class="inner-table-box">
                  <div class="tab-main mg-b-20">
                    <div class="inner-table-box">
                      <div class="tab-head">
                        <strong>角色数据</strong>
                      </div>
                      <div class="tab-body">
                        <el-checkbox-group v-model="form.roleIdList">
                          <el-checkbox
                            v-for="child in openRoleList"
                            :label="child.id"
                            :key="child.id"
                          >
                            {{ child.roleName }}
                          </el-checkbox>
                        </el-checkbox-group>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="禁止获取用户敏感信息" prop="isCheckSensitiveInfo">
              <el-switch
                v-model="form.isCheckSensitiveInfo"
                active-color="#13ce66"
                inactive-color="#909399"
                @change="selectSensitiveInfo()"
              >
              </el-switch>
              <p>打开开关后，此开发者无法获取用户敏感信息，需要勾选下方不可获取的字段名称。</p>
            </el-form-item>
            <el-form-item label="" v-if="form.isCheckSensitiveInfo">
              <el-checkbox v-model="form.disableOutputMobile" label="手机号"> </el-checkbox>
              <el-checkbox v-model="form.disableOutputAddress" label="地址"> </el-checkbox>
              <el-checkbox v-model="form.disableOutputEmail" label="邮箱"> </el-checkbox>
              <el-checkbox v-model="form.disableOutputWXID" label="微信号"> </el-checkbox>
              <el-checkbox v-model="form.disableOutputQQ" label="QQ号"> </el-checkbox>
              <el-checkbox v-model="form.disableOutputPlateNumber" label="车牌号"> </el-checkbox>
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit()">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import Over from "@/components/Over";
import { getDeveloper, addDeveloper, updateDeveloper } from "@/api/developer";
import { getOpenRoleEnableList } from "@/api/openRole";
export default {
  components: {
    Over
  },
  data() {
    return {
      form: {
        name: "",
        roleIdList: [],
        isCheckSensitiveInfo: true,
        disableOutputMobile: true,
        disableOutputAddress: true,
        disableOutputEmail: true,
        disableOutputWXID: true,
        disableOutputQQ: true,
        disableOutputPlateNumber: true
      },
      rules: {
        name: [{ required: true, message: "请输入第三方名称", trigger: "blur" }],
        desc: [{ required: true, message: "请输入第三方简介", trigger: "blur" }],
        email: [
          { required: true, message: "请输入第三方邮箱", trigger: "blur" },
          {
            pattern: /^[A-Za-z0-9\u4e00-\u9fa5]+@[a-zA-Z0-9_-]+(\.[a-zA-Z0-9_-]+)+$/,
            message: "邮箱格式不正确"
          }
        ],
        roleIdList: [{ required: true, message: "请选择角色", trigger: "blur" }],
        phoneNumber: [
          {
            pattern:
              /^([1]\d{10}|([\(（]?0[0-9]{2,3}[）\)]?[-]?)?([2-9][0-9]{6,7})+(\-[0-9]{1,4})?)$/,
            message: "号码格式不正确"
          }
        ]
      },
      openRoleList: []
    };
  },
  created() {},
  mounted() {
    this.getOpenRoleList();
    this.getDetail();
  },
  methods: {
    async getOpenRoleList() {
      let res = await getOpenRoleEnableList({});
      this.openRoleList = res.d.data;
    },
    async getDetail() {
      var id = this.$route.query.id;
      if (id > 0) {
        let res = await getDeveloper({ id: id });
        this.form = res.d.data;
      }
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.form.id > 0) {
          await updateDeveloper(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          await addDeveloper(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        }
      });
    },
    selectSensitiveInfo() {
      if (!this.form.isCheckSensitiveInfo) {
        this.form.disableOutputMobile = false;
        this.form.disableOutputAddress = false;
        this.form.disableOutputEmail = false;
        this.form.disableOutputWXID = false;
        this.form.disableOutputQQ = false;
        this.form.disableOutputPlateNumber = false;
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.inner-box {
  padding: 0px;
  font-size: 14px;
}
.inner-table-box {
  .tab-main {
    border: 1px solid #dcdfe6;
    border-radius: 2px;
  }
  .tab-head {
    line-height: 40px;
    padding: 0 20px;
    background: #f5f7fa;
    border-bottom: 1px solid #dcdfe6;
    strong {
      margin-right: 10px;
    }
  }
  .tab-body {
    padding: 20px;
    .functionbtn {
      margin-left: 0px;
      margin-right: 10px;
    }
  }
}
</style>