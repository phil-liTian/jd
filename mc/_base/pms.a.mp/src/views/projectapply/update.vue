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
              <el-input v-model="form.projectId" clearable class="wd-500" disabled></el-input>
            </el-form-item>
            <el-form-item label="BI项目组名称" prop="projectName">
              <el-input
                v-model="form.projectName"
                clearable
                placeholder="请输入项目组名称"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="英文名称" prop="projectEnName">
              <el-input
                v-model="form.projectEnName"
                clearable
                placeholder="请输入英文名称"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="项目组类型" prop="projectGroupType">
              <el-select v-model="form.projectGroupType" style="width: 60%" disabled>
                <el-option :key="1" label="单项目" :value="1"></el-option>
                <el-option :key="2" label="多项目组" :value="2"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="项目组用途" prop="projectEntType">
              <el-select
                v-model="form.projectEntType"
                style="width: 60%"
                clearable
                placeholder="请选择"
                disabled
              >
                <el-option label="正式" :value="1"></el-option>
                <el-option label="演示" :value="2"></el-option>
                <el-option label="测试" :value="3"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="数据上线日期" prop="projectStartDate">
              <el-date-picker
                v-model="form.projectStartDate"
                type="date"
                style="width: 50%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="城市" prop="city">
              <el-select
                v-model="form.city"
                style="width: 60%"
                clearable
                placeholder="请选择"
                filterable
                @change="selectCityHandle($event)"
              >
                <el-option
                  v-for="item in cityList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.name"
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
import { queryProjectDetailV2, updateProjectInfo } from "@/api/projectapply";
import { getRegionListByLevel } from "@/api/service";
export default {
  components: {
    Over
  },
  data() {
    return {
      cityList: [],
      groupList: [],
      form: {
        id: "",
        projectId: "",
        projectName: "",
        projectEnName: "",
        projectGroupType: "",
        projectEntType: "",
        groupId: "",
        projectStartDate: "",
        cityId: "",
        city: ""
      },
      rules: {
        projectName: [{ required: true, message: "请输入BI项目组名称", trigger: "blur" }],
        projectEnName: [{ required: true, message: "请输入英文名称", trigger: "blur" }],
        projectGroupType: [{ required: true, message: "请选择项目组类型", trigger: "blur" }],
        projectEntType: [{ required: true, message: "请选择项目组用途", trigger: "blur" }],
        groupId: [{ required: true, message: "请选择项目组所属集团", trigger: "blur" }],
        projectStartDate: [{ required: true, message: "请选择数据上线日期", trigger: "blur" }]
      }
    };
  },
  created() {
    this.form.id = this.$route.query.id;
  },
  mounted() {
    this.getCityList();
    this.getDetail();
  },
  methods: {
    async getCityList() {
      let res = await getRegionListByLevel({ level: 2 });
      this.cityList = res.d.d.data || {};
    },
    async getDetail() {
      var req = {
        id: this.form.id
      };

      let res = await queryProjectDetailV2(req);
      this.form = res.d.data || {};
      if (this.form.cityId == 0) {
        this.form.cityId = "";
      }
      if (this.form.projectEntType == 0) {
        this.form.projectEntType = "";
      }
    },
    selectCityHandle(cityName) {
      if (cityName) {
        let city = this.cityList.find(item => item.name == cityName);
        this.form.cityId = city.id;
      } else {
        this.form.cityId = null;
      }
    },
    // 提交工单
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        let res = await updateProjectInfo(this.form);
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
