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
            <el-form-item label="角色名称" prop="roleName">
              <el-input
                v-model="form.roleName"
                clearable
                placeholder="请输入角色名称"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="角色简介" prop="roleDesc">
              <el-input
                v-model="form.roleDesc"
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 10 }"
                clearable
                placeholder="请输入角色简介"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="授权接口" prop="authIdList">
              <div class="inner-box">
                <div class="inner-table-box">
                  <div v-for="(item, index) in authorityList" :key="index" class="tab-main mg-b-20">
                    <div class="tab-head">
                      <strong>{{ item.name }}</strong>
                    </div>
                    <div class="tab-body">
                      <el-checkbox-group v-model="form.authIdList">
                        <el-checkbox
                          v-for="child in item.authorityDTOList"
                          :label="child.id"
                          :key="child.id"
                        >
                          {{ child.name }}[{{ child.apiName }}]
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
import { getOpenRoleDetail, addOpenRole, updateOpenRole } from "@/api/openRole";
import { getAuthorityList } from "@/api/authority";
export default {
  components: {
    Over
  },
  data() {
    return {
      form: {
        roleDesc: "",
        roleName: "",
        authIdList: []
      },
      rules: {
        roleName: [{ required: true, message: "请输入角色名称", trigger: "blur" }],
        roleDesc: [{ required: true, message: "请输入角色简介", trigger: "blur" }],
        authIdList: [{ required: true, message: "请选择授权接口", trigger: "blur" }]
      },
      authorityList: []
    };
  },
  created() {},
  mounted() {
    this.getAuthorityList();
    this.getDetail();
  },
  methods: {
    async getAuthorityList() {
      let res = await getAuthorityList({});
      this.authorityList = res.d.data;
    },
    async getDetail() {
      var id = this.$route.query.id;
      if (id > 0) {
        let res = await getOpenRoleDetail({ id: id });
        this.form = res.d.data;
      }
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        let req = this.form;

        if (this.form.id > 0) {
          await updateOpenRole(req).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("保存成功");
              this.$router.go(-1);
            } else {
              this.$message.error(msg);
            }
          });
        } else {
          await addOpenRole(req).then(res => {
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