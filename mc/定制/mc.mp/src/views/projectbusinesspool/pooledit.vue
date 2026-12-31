<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px">
            <el-form-item label="项目组名称" prop="name">
              <el-input
                v-model.trim="form.name"
                placeholder="请输入项目组名称"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="项目组编码" prop="code">
              <el-input
                v-model.trim="form.code"
                placeholder="请输入项目组编码"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="所属集团" prop="groupId">
              <el-select
                v-model="form.groupId"
                class="wd-500"
                filterable
                clearable
                :disabled="isEdit"
                placeholder="请选择所属集团"
                @change="onGroupChange"
              >
                <el-option
                  v-for="item in groupBriList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="关联项目" prop="projectIdList">
              <el-select
                v-model="form.projectIdList"
                class="wd-500"
                multiple
                filterable
                :disabled="!form.groupId"
                placeholder="请先选择所属集团"
              >
                <el-option
                  v-for="item in filteredProjects"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="描述" prop="description">
              <el-input
                type="textarea"
                v-model.trim="form.description"
                placeholder="请输入描述信息"
                maxlength="500"
                rows="5"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item class="mg-t-40">
              <el-button
                type="primary"
                @click="onSubmit"
                size="medium"
                >提交</el-button
              >
              <el-button size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getGroupBriList } from "@/api/group/groupapi";
import { getMallBriListByGroupId } from "@/api/mall/mallapi";
import { addOrUpdateProjectBusinessPool, getProjectBusinessPoolDetail } from "@/api/projectbusinesspool";

export default {
  data() {
    return {
      form: {
        id: undefined,
        name: "",
        code: "",
        groupId: "",
        projectIdList: [],
        description: "",
      },
      groupBriList: [],
      filteredProjects: [],
      rules: {
        name: [{ required: true, message: "请输入项目组名称", trigger: "blur" }],
        code: [{ required: true, message: "请输入项目组编码", trigger: "blur" }],
        groupId: [{ required: true, message: "请选择所属集团", trigger: "change" }],
      },
    };
  },
  computed: {
    isEdit() {
      return !!this.$route.query.id;
    },
  },
  mounted() {
    this.getGroupBriList();
    if (this.isEdit) {
      this.form.id = Number(this.$route.query.id);
      this.getDetail();
    }
  },
  methods: {
    getGroupBriList() {
      getGroupBriList({}).then((res) => {
        let { data } = res.d || {};
        this.groupBriList = data || [];
      });
    },
    onGroupChange() {
      this.form.projectIdList = [];
      this.filteredProjects = [];
      if (!this.form.groupId) {
        return;
      }
      getMallBriListByGroupId({ groupId: this.form.groupId }).then((res) => {
        let { data } = res.d || {};
        this.filteredProjects = data || [];
      });
    },
    getDetail() {
      getProjectBusinessPoolDetail({ id: this.form.id }).then((res) => {
        let { bizCode, data, msg } = res.d || {};
        if (bizCode == 1 && data) {
          this.form.name = data.name || "";
          this.form.code = data.code || "";
          this.form.description = data.description || "";
          this.form.groupId = data.groupId || "";
          if (this.form.groupId) {
            getMallBriListByGroupId({ groupId: this.form.groupId }).then((mallRes) => {
              let { data: mallData } = mallRes.d || {};
              this.filteredProjects = mallData || [];
              this.form.projectIdList = data.projectIdList || [];
            });
          } else {
            this.form.projectIdList = data.projectIdList || [];
          }
        } else {
          this.$message({
            message: msg || "获取详情失败",
            type: "warning",
          });
        }
      });
    },
    onSubmit() {
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        addOrUpdateProjectBusinessPool(this.form).then((res) => {
          let { bizCode, msg } = res.d || {};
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
