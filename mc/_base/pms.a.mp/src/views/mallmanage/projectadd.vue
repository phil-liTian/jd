<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ title }}</h1>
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
            <el-form-item label="创建人姓名 " prop="applicantName">
              <el-input
                v-model="form.applicantName"
                clearable
                placeholder="请输入创建人姓名"
                class="wd-500"
                maxlength="30"
                show-word-limit
                :disabled="isEdit"
              ></el-input>
            </el-form-item>
            <el-form-item label="BI项目名称 " prop="projectName">
              <el-input
                v-model="form.projectName"
                clearable
                placeholder="请输入BI项目名称"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="项目类型" prop="projectGroupType">
              <el-radio-group v-model="form.projectGroupType" :disabled="isEdit">
                <el-radio :label="1">单项目</el-radio>
                <el-radio :label="2">多项目</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="选择项目" prop="mallIdsSingle" v-if="form.projectGroupType == 1">
              <el-select
                v-model="form.mallIdsSingle"
                placeholder="请选择项目"
                filterable
                class="wd-500"
                :multiple-limit="1"
                multiple
                :disabled="isEdit"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="选择项目" prop="mallIdsMultiple" v-if="form.projectGroupType == 2">
              <el-select
                v-model="form.mallIdsMultiple"
                placeholder="请选择项目"
                filterable
                multiple
                :disabled="isEdit"
                class="wd-500"
              >
                <el-option
                  v-for="item in mallList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="英文名 " prop="projectEnName">
              <el-input
                v-model="form.projectEnName"
                clearable
                placeholder="请输入英文名"
                class="wd-500"
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="项目用途" prop="projectEntType">
              <el-radio-group v-model="form.projectEntType" :disabled="isEdit">
                <el-radio :label="1">正式</el-radio>
                <el-radio :label="3">测试</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="数据统计开始时间" prop="projectStartDate">
              <el-date-picker
                v-model="form.projectStartDate"
                type="date"
                style="width: 50%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="城市" prop="city" v-if="isEdit">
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
              <el-button type="primary" @click.prevent="onSubmit" :loading="submitLoading"
                >提交</el-button
              >
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallBriList } from "@/api/service";
import { projectCommit, getProjectDetail } from "@/api/mallmanage";
import { getRegionListByLevel } from "@/api/service";
import { mapGetters } from "vuex";
export default {
  name: "projectadd",
  components: {},
  data() {
    return {
      title: "",
      isEdit: false,
      form: {
        id: "",
        applicantName: this.$store.getters.userInfo.NickName,
        projectName: "",
        projectGroupType: "",
        mallIds: [],
        mallIdsSingle: [],
        mallIdsMultiple: [],
        projectEnName: "",
        projectEntType: "",
        projectStartDate: "",
        cityId: "",
        city: ""
      },
      mallList: [],
      cityList: [],
      submitLoading: false,
      rules: {
        applicantName: [{ required: true, message: "创建人姓名", trigger: "change" }],
        projectName: [{ required: true, message: "请输入BI项目名称", trigger: "change" }],
        projectGroupType: [{ required: true, message: "请选择项目类型", trigger: "change" }],
        mallIdsSingle: [{ required: true, message: "请选择项目", trigger: "change" }],
        mallIdsMultiple: [{ required: true, message: "请选择项目", trigger: "change" }],
        projectEnName: [
          {
            required: true,
            pattern: /^[A-Za-z]*(\s[A-Za-z]*)*$/,
            message: "请输入正确的项目英文名称"
          }
        ],
        projectEntType: [{ required: true, message: "请选择项目用途", trigger: "change" }],
        projectStartDate: [{ required: true, message: "请选择数据统计开始时间", trigger: "change" }]
      }
    };
  },
  mounted() {
    this.getMallList();
    this.title = this.$route.query.id ? "项目编辑" : this.$route.meta.title;
    if (this.$route.query.id != null) {
      this.isEdit = true;
      this.form.id = this.$route.query.id;
      this.getDetail();
      this.getCityList();
    }
  },
  computed: {
    ...mapGetters(["userInfo"])
  },
  methods: {
    //加载集团下拉数据
    async getMallList() {
      let res = await getMallBriList();
      this.mallList = res.d.data || [];
    },
    async getCityList() {
      let res = await getRegionListByLevel({ level: 2 });
      this.cityList = res.d.d.data || {};
    },
    selectCityHandle(cityName) {
      if (cityName) {
        let city = this.cityList.find(item => item.name == cityName);
        this.form.cityId = city.id;
      } else {
        this.form.cityId = null;
      }
    },
    async getDetail() {
      var req = {
        projectApplyId: this.form.id
      };
      let res = await getProjectDetail(req);
      // this.form = res.d.data || this.form;
      this.form.id = res.d.data.id;
      this.form.applicantName = res.d.data.applicantName;
      this.form.projectName = res.d.data.projectName;
      this.form.projectGroupType = res.d.data.projectGroupType;
      this.form.projectEnName = res.d.data.projectEnName;
      this.form.projectEntType = res.d.data.projectEntType;
      this.form.projectStartDate = res.d.data.projectStartDate;
      this.form.cityId = res.d.data.cityId;
      this.form.city = res.d.data.city;
      this.form.mallIdsSingle = this.form.projectGroupType == 1 ? res.d.data.mallIdList : [];
      this.form.mallIdsMultiple = this.form.projectGroupType == 2 ? res.d.data.mallIdList : [];
    },

    goBack() {
      this.$router.push({
        name: "projectlist"
      });
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        this.form.mallIds =
          this.form.projectGroupType == 1 ? this.form.mallIdsSingle : this.form.mallIdsMultiple;
        delete this.form.mallIdsSingle;
        delete this.form.mallIdsMultiple;
        this.submitLoading = true;
        let res = await projectCommit(this.form);
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("提交成功");
          this.goBack();
        } else {
          this.$message.error(msg);
        }
        this.submitLoading = false;
      });
    }
  }
};
</script>
<style lang="scss" scoped></style>
