<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="ht == 2 ? '查看业态' : '编辑业态'" :link="-1" />
      <div class="m-tabs">
        <div class="set-main">
          <el-form
            ref="formData"
            :model="formData"
            label-width="170px"
            size="large"
            :rules="rules"
            :disabled="ht == 2"
          >
            <el-row>
              <el-col :span="10">
                <el-form-item label="项目" prop="consumeProject">
                  <span>{{ formData.consumeProject }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="业态ID" prop="id">
                  <span>{{ formData.id }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="业态名称" prop="name">
                  <el-input
                    v-model="formData.name"
                    clearable
                    placeholder="请输入"
                    maxlength="8"
                    @change="formatName"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="业态层级" prop="level">
                  <span>{{ formData.level ? levels[formData.level] : "" }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="formData.level == 2">
              <el-col :span="10">
                <el-form-item label="父业态" prop="parentName">
                  <span>{{ formData.parentName }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="10">
                <el-form-item label="第三方业态id" prop="thirdCategoryId">
                  <el-input
                    v-model="formData.thirdCategoryId"
                    clearable
                    placeholder="请输入"
                    maxlength="32"
                    @change="formatId"
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <el-form label-width="170px" size="large">
            <el-row style="margin-top: 20px">
              <el-col :span="10">
                <el-form-item label>
                  <template v-if="ht == 1">
                    <el-button
                      v-if="checkPermission('CategoryEdit')"
                      type="primary"
                      :loading="loading"
                      @click="submitHandle"
                      >提 交</el-button
                    >
                  </template>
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
import { getProjectFormat, updateFormat, getFormatDetail } from "@/api/projectbase";
export default {
  name: "BonusChange",
  data() {
    return {
      name: "format-edit",
      formData: {
        consumeProject: "",
        name: "",
        level: "",
        parentId: "",
        thirdCategoryId: "",
        id: ""
      },
      rules: {
        name: [{ required: true, trigger: "blur", message: "请输入业态名称" }],
        level: [{ required: true, trigger: "change", message: "请选择业态层级" }],
        parentId: [{ required: true, trigger: "change", message: "请选择父业态" }]
      },
      levels: {
        1: "一级",
        2: "二级"
      },
      parentOptions: [],
      loading: false
    };
  },
  created() {
    this.ht = this.$route.query.ht;
    this.getProjecDetail();
    this.getOptions();
    this.getFormatDetail();
  },
  methods: {
    getFormatDetail() {
      getFormatDetail({ id: this.$route.query.id })
        .then(res => {
          if (res && res.bizCode == 1) {
            Object.assign(this.formData, res.data);
          }
        })
        .catch(err => {});
    },
    formatName(value) {
      this.formData.name = value.replace(/^\s+|\s+$/g, "");
    },
    formatId(value) {
      this.formData.thirdCategoryId = value.replace(/\s+/g, "");
    },
    getProjecDetail() {
      getProjecDetail({ id: this.$store.getters.projectId })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.formData.consumeProject = res.data.pjName;
          }
        })
        .catch(err => {});
    },
    getOptions() {
      getProjectFormat({
        groupId: this.$store.getters.groupId,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.parentOptions = res.data.map(m => {
              const children =
                m.children && m.children.length
                  ? m.children.map(_m => {
                      return {
                        label: _m.name,
                        value: _m.code
                      };
                    })
                  : null;
              return {
                label: m.name,
                value: m.code,
                children: children
              };
            });
          }
        })
        .catch(err => {});
    },
    submitHandle() {
      this.$refs.formData.validate(val => {
        if (val) {
          this.loading = true;
          updateFormat({
            id: this.formData.id,
            name: this.formData.name,
            thirdCategoryId: this.formData.thirdCategoryId
          })
            .then(res => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: `编辑成功!`
                });
                setTimeout(() => {
                  this.$router.push(
                    `/projectbase/formatlist?projectId=${this.$route.query.projectId}&groupId=${this.$store.getters.groupId}`
                  );
                }, 500);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.loading = false;
            });
        }
      });
    }
  }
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
