<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            style="width: 1100px; margin: 0 auto"
            ref="form"
            :model="form"
            :rules="rules"
            label-width="230px"
            size="large"
          >
            <el-form-item label="BI项目组ID" prop="projectId">
              <span
                >{{ form.projectId }}({{
                  form.projectGroupType == 1 ? "单项目" : "集团项目"
                }})</span
              >
            </el-form-item>
            <el-form-item label="所属集团" prop="groupName">
              <span>{{form.groupName }}</span>
            </el-form-item>
            <el-form-item label="绑定项目" prop="mallIds" v-if="form.projectGroupType == 1">
              <el-select
                v-model="form.mallIds"
                style="width: 60%"
                clearable
                placeholder="请选择"
                filterable
                multiple
                :multiple-limit="1"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="绑定项目" prop="mallIds" v-if="form.projectGroupType == 2">
              <el-select
                v-model="form.mallIds"
                style="width: 60%"
                clearable
                placeholder="请选择"
                multiple
                filterable
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item>
              <el-button @click="goBack">取消</el-button>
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
import { queryProjectDetailV2, bindMall } from "@/api/projectapply";
import { getMallBriList, getMallSimList } from "@/api/service";
export default {
  components: {
    Over
  },
  data() {
    return {
      id: null,
      mallList: [],
      form: {
        id: null,
        projectId: null,
        projectGroupType: null,
        groupIds: [],
        groupName: "",
        mallIds: ""
      },
      rules: {
        mallIds: [{ required: true, message: "请选择项目", trigger: "blur" }]
      }
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  async mounted() {
    await this.getDetail();
    await this.getMallList();
  },
  methods: {
    async getMallList() {
      var res = await getMallBriList();
      // if (this.form.groupIds.length > 0) {
      //   res = await getMallSimList({ groupIdList: this.form.groupIds });
      // } else {
      //   res = await getMallBriList();
      // }
      this.mallList = res.d.data || {};
    },
    async getDetail() {
      let req = {
        id: this.id
      };

      let res = await queryProjectDetailV2(req);
      this.form = res.d.data || {};
      if (this.form.mallIds == "" || this.form.mallIds == null) {
        this.form.mallIds = null;
      } else {
        this.form.mallIds = this.form.mallIds.split(",").map(Number);
      }  
    },
    // 提交工单
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        let res = await bindMall(this.form);
        this.resultCallback(res);
      });
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.goBack();
      } else {
        this.$message.error(msg);
      }
    },
    goBack() {
      this.$router.push({
        name: "projectApplyList",
        query: { a: "2" }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .avatar-uploader .el-upload {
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
  width: 200px;
  height: 200px;
  line-height: 200px;
  text-align: center;
}
.avatar {
  width: 200px;
  height: 200px;
  display: block;
}
</style>