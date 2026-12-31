<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px">
            <el-form-item label="层级" prop="systemlevel">
              <el-select v-model="form.systemlevel" class="wd-500" filterable disabled>
                <el-option :value="1" label="系统"></el-option>
                <el-option :value="2" label="集团"></el-option>
                <el-option :value="3" label="项目"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="所属集团" prop="groupId" v-if="form.systemlevel == 2">
              <el-select v-model="form.groupId" class="wd-500 mg-b-5" disabled>
                <el-option
                  v-for="item in groupList"
                  :key="item.id"
                  :value="item.id"
                  value-key="id"
                  :label="item.name"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="所属项目" v-if="form.systemlevel == 3" prop="projectId">
              <el-select
                v-model="form.projectId"
                clearable
                filterable
                disabled
                class="wd-500 mg-b-5"
                placeholder="请选择"
              >
                <el-option
                  :value="item.id"
                  :label="item.name"
                  v-for="item in allProjects"
                  :key="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="platformType" label="平台类型">
              <el-select
                v-model="form.platformType"
                filterable
                disabled
                placeholder="请选择"
                @change="platformTypeChange"
                class="wd-500 mg-b-5"
              >
                <el-option
                  :value="item[0]"
                  :label="item[1]"
                  v-for="item in platformTypeFilter"
                  :key="item[0]"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="appId" prop="appId">
              <el-input
                v-model.trim="form.appId"
                placeholder="请输入appId"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="公钥" prop="publicKey">
              <el-input
                v-model.trim="form.publicKey"
                placeholder="请输入publicKey"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="私钥" prop="privateKey">
              <el-input
                v-model.trim="form.privateKey"
                placeholder="请输入privateKey"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="调用地址" prop="apiUrl">
              <el-input
                v-model.trim="form.apiUrl"
                placeholder="请输入URL"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="描述" prop="desc">
              <el-input
                type="textarea"
                v-model.trim="form.desc"
                placeholder="请输入描述内容"
                maxlength="150"
                rows="5"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item class="mg-t-40">
              <el-button
                type="primary"
                @click="onSubmit"
                size="medium"
                :disabled="!checkPermission('OpenConfigEdit')"
              >提交</el-button>
              <el-button size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import {
  viewOpenConfig,
  updateOpenConfig,
  getAllProjects,
} from "@/api/group/index";
import { getGroupList } from "@/api/project/index";
import { platformType } from "@/utils/enum";

export default {
  data() {
    return {
      form: {
        apiUrl: "",
        appId: "",
        desc: "",
        groupId: "",
        platformType: "",
        privateKey: "",
        projectId: "",
        publicKey: "",
        systemlevel: 1,
      },
      groupList: [],
      allProjects: [],
      platformTypeFilter: Object.entries(platformType),
      rules: {
        appId: [{ required: true, message: "请输入appid", trigger: "foucus" }],
        publicKey: [
          { required: true, message: "请输入公钥", trigger: "foucus" },
        ],
        privateKey: [
          { required: true, message: "请输入私钥", trigger: "foucus" },
        ],
        systemlevel: [
          { required: true, message: "请选择层级", trigger: "foucus" },
        ],
        platformType: [
          { required: true, message: "请选择平台类型", trigger: "foucus" },
        ],
        projectId: [
          { required: true, message: "请选择所属项目", trigger: "foucus" },
        ],
        groupId: [
          {
            required: true,
            message: "请选择所属集团",
            trigger: "foucus",
          },
        ],
      },
    };
  },
  // /*从Detail返回List时，修改List的keepAlive为true,确保返回List页面时使用缓存不刷新页面
  //  */
  // beforeRouteLeave(to, from, next) {
  //   console.log(to, from, "detail");
  //   if (to.name === "accountConfig") {
  //     to.meta.keepAlive = true;
  //   }
  //   next();
  // },
  mounted() {
    this.getGroupList();
    this.getAllProjects();
    this.viewOpenConfig();
  },
  methods: {
    platformTypeChange(val) {
      this.validateHandle(val);
    },
    validateHandle(val) {
      val = val ? val : this.form.platformType;
      switch (val) {
        case "1":
          this.appId = "appId";
          this.publicKey = "publicKey";
          this.privateKey = "privateKey";
          break;
        default:
          this.appId = "";
          this.publicKey = "";
          this.privateKey = "";
      }
    },
    //获取集团列表
    getGroupList() {
      getGroupList({}).then((result) => {
        this.groupList = result.data || [];
      });
    },
    //获取所有项目
    getAllProjects() {
      getAllProjects({}).then((res) => {
        let { data } = res || {};
        this.allProjects = data;
      });
    },
    viewOpenConfig() {
      let { id } = this.$route.query;
      viewOpenConfig({ id }).then((res) => {
        let { groupId, projectId, platformType, configItems, level } =
          res.data || {};
        this.form = {
          groupId,
          projectId,
          platformType: String(platformType),
          systemlevel: level,
          ...configItems,
        };
        this.validateHandle();
      });
    },
    //编辑更新
    onSubmit() {
      let data = this.form,
        { id } = this.$route.query;
      data = { ...data, id: Number(id) };

      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        updateOpenConfig(data).then((res) => {
          let { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              type: "success",
              duration: 2000,
              onClose: () => {
                this.goBack();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        });
      });
    },
    goBack() {
      this.$router.back();
    },
  },
};
</script>
<style scoped lang="scss">
.radio-tip {
  font-size: 14px;
  color: #ddd;
}
::v-deep.businesstype-item {
  .el-form-item__content {
    .el-form-item__error {
      margin-top: -10px;
    }
  }
}
</style>
