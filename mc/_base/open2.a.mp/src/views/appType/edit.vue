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
            <el-form-item label="类型名称" prop="name">
              <el-input
                v-model="form.name"
                clearable
                placeholder="请输入类型名称"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="现有角色" prop="roleIdList">
              <div class="inner-box">
                <div class="inner-table-box">
                  <div class="tab-main mg-b-20">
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
import { getAppType, addAppType, updateAppType } from "@/api/appType";
import { getDeveloperRoleList } from "@/api/openRole";
export default {
  components: {
    Over
  },
  data() {
    return {
      devId: "",
      form: {
        name: "",
        roleIdList: []
      },
      rules: {
        name: [{ required: true, message: "请输入类型名称", trigger: "blur" }],
        roleIdList: [{ required: true, message: "请选择角色", trigger: "blur" }]
      },
      openRoleList: []
    };
  },
  created() {},
  mounted() {
    this.devId = this.$route.query.devId;
    this.getOpenRoleList();
    this.getDetail();
  },
  methods: {
    async getOpenRoleList() {
      let res = await getDeveloperRoleList({ devId: this.devId });
      this.openRoleList = res.d.data;
    },
    async getDetail() {
      var id = this.$route.query.id;
      if (id > 0) {
        let res = await getAppType({ id: id });
        this.form = res.d.data;
      }
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        this.form.devId = this.devId;
        if (this.form.id > 0) {
          await updateAppType(this.form).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          await addAppType(this.form).then(res => {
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