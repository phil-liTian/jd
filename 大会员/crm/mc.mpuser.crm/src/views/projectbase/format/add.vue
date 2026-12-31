<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head name="新增业态" :link="-1"></page-head>
      <div class="m-tabs">
        <div class="set-main">
          <el-form
            :model="formData"
            label-width="170px"
            size="large"
            :rules="rules"
            ref="formData"
          >
            <el-row>
              <el-col :span="24">
                <el-form-item label="项目" prop="consumeProject">
                  <span>{{ formData.consumeProject }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="业态名称" prop="name">
                  <el-input
                    v-model="formData.name"
                    clearable
                    placeholder="请输入"
                    @change="formatName"
                    maxlength="8"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="业态层级" prop="level">
                  <el-select
                    v-model="formData.level"
                    style="width: 100%"
                    clearable
                  >
                    <el-option
                      v-for="(item, index) in levelOptions"
                      :key="index"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.level == 2">
              <el-col :span="24">
                <el-form-item label="父业态" prop="parentId">
                  <el-select
                    v-model="formData.parentId"
                    style="width: 100%"
                    clearable
                  >
                    <el-option
                      v-for="(item, index) in parentOptions"
                      :key="index"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="第三方业态id" prop="thirdCategoryId">
                  <el-input
                    v-model="formData.thirdCategoryId"
                    clearable
                    placeholder="请输入"
                    maxlength="32"
                    @change="formatId"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row style="margin-top: 20px">
              <el-col :span="24">
                <el-form-item label="" prop="">
                  <el-button
                    type="primary"
                    @click="submitHandle"
                    :loading="loading"
                    :disabled="!checkPermission('CategoryEdit')"
                    >提 交</el-button
                  >
                  <el-button @click="$router.go(-1)">取 消</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
  
</template>

<script>
import { getProjecDetail } from "@/api/memberpool";
import { getProjectFormat, addFormat } from "@/api/projectbase";
export default {
  name: "bonus-change",
  data() {
    return {
      name: "format-add",
      formData: {
        consumeProject: "",
        name: "",
        level: "",
        parentId: "",
        thirdCategoryId: "",
      },
      rules: {
        name: [{ required: true, trigger: "blur", message: "请输入业态名称" }],
        level: [
          { required: true, trigger: "change", message: "请选择业态层级" },
        ],
        parentId: [
          { required: true, trigger: "change", message: "请选择父业态" },
        ],
      },
      levelOptions: [
        { id: 1, name: "一级" },
        { id: 2, name: "二级" },
      ],
      parentOptions: [],
      loading: false,
    };
  },
  created() {
    this.getProjecDetail();
    this.getOptions();
  },
  methods: {
    formatName(value) {
      this.formData.name = value.replace(/^\s+|\s+$/g, "");
    },
    formatId(value) {
      this.formData.thirdCategoryId = value.replace(/\s+/g, "");
    },
    getProjecDetail() {
      getProjecDetail({ id: this.$store.getters.projectId })
        .then((res) => {
          if (res && res.bizCode == 1) {
            this.formData.consumeProject = res.data.pjName;
          }
        })
        .catch((err) => {});
    },
    getOptions() {
      getProjectFormat({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId,
      })
        .then((res) => {
          if (res && res.bizCode == 1) {
            this.parentOptions = res.data.map((m) => {
              return {
                name: m.name,
                id: m.code,
              };
            });
          }
        })
        .catch((err) => {});
    },
    submitHandle() {
      this.$refs.formData.validate((val) => {
        if (val) {
          this.loading = true;
          addFormat({
            groupId: this.$store.getters.groupId,
            name: this.formData.name,
            parentId: this.formData.parentId || 0,
            projectId: this.$store.getters.projectId,
            thirdCategoryId: this.formData.thirdCategoryId,
          })
            .then((res) => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: `新增成功!`,
                });
                setTimeout(() => {
                  this.$router.push(
                    `/projectbase/formatlist?projectId=${this.$route.query.projectId}&groupId=${this.$route.query.groupId}`
                  );
                }, 500);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.loading = false;
            });
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.mmp-m-main {
  padding: 10px 0px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
  }
  ::v-deep .el-form-item__content {
    width: 380px;
  }
}
</style>