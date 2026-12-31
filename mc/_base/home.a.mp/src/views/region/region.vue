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
            <el-form-item label="区域ID" prop="id">
              <el-input
                v-model="form.id"
                :disabled="id > 0"
                placeholder="请输入区域ID"
                class="wd-500"
              >
              </el-input>
            </el-form-item>
            <el-form-item label="区域名称" prop="name">
              <el-input v-model="form.name" placeholder="请输入区域名称" class="wd-500"> </el-input>
            </el-form-item>
            <el-form-item label="级别" prop="depth">
              <el-select
                v-model="form.depth"
                placeholder="请选择"
                class="wd-500"
                @change="selectDepth($event)"
              >
                <el-option label="省" :value="1"></el-option>
                <el-option label="市" :value="2"></el-option>
                <el-option label="区" :value="3"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="所属父级" prop="parentId" v-if="form.depth != 1">
              <el-select
                v-model="form.provinceId"
                style="width: 25%"
                clearable
                placeholder="请选择省份"
                filterable
                @change="selectProvice($event)"
              >
                <el-option
                  v-for="item in provinceList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
              <el-select
                class="mg-l-15"
                v-model="form.cityId"
                v-if="form.depth == 3"
                style="width: 25%"
                clearable
                placeholder="请选择城市"
                filterable
              >
                <el-option
                  v-for="item in cityList"
                  :key="item.id"
                  :label="'[' + item.id + ']' + item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="邮编" prop="zipCode">
              <el-input v-model="form.zipCode" placeholder="请输入邮编" class="wd-500"> </el-input>
            </el-form-item>
            <el-form-item label="是否已开发城市" v-if="form.depth == 2">
              <el-switch
                v-model="form.hasDeveloped"
                :active-value="true"
                :inactive-value="false"
              ></el-switch>
            </el-form-item>
            <el-form-item label="是否热门城市" v-if="form.depth == 2">
              <el-switch
                v-model="form.isHot"
                :active-value="true"
                :inactive-value="false"
              ></el-switch>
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
import {
  getRegionById,
  getRegionListByLevel,
  getRegionListByParentId,
  updateRegionInfo,
  addRegionInfo
} from "@/api/region";
export default {
  components: {},
  data() {
    let checkParentId = (rule, value, callback) => {
      if (this.form.depth != 1) {
        if (!this.form.provinceId) {
          callback(new Error("请选择省份"));
        }
        if (this.form.depth == 3) {
          if (!this.form.cityId) {
            callback(new Error("请选择城市"));
          }
        }
      }
      callback();
    };
    return {
      provinceList: [],
      cityList: [],
      form: {
        id: null,
        status: 1,
        name: null,
        depth: 1,
        parentId: 0,
        provinceId: null,
        cityId: null,
        zipCode: null,
        hasDeveloped: false,
        isHot: false
      },
      rules: {
        id: [{ required: true, message: "请输入区域ID", trigger: "blur" }],
        name: [{ required: true, message: "请输入区域名称", trigger: "blur" }],
        depth: [{ required: true, message: "请选择级别", trigger: "blur" }],
        parentId: [{ required: true, message: "", trigger: "blur", validator: checkParentId }],
        zipCode: [
          {
            pattern: /^[1-9][0-9]{5}$/,
            message: "请输入正确的邮编"
          }
        ]
      }
    };
  },
  created() {
    this.getProvinceList();
    this.id = this.$route.query.id;
    if (this.id) {
      this.getRegionById();
    }
  },
  mounted() {},
  methods: {
    async getRegionById() {
      var req = {
        id: this.id
      };
      let res = await getRegionById(req);
      this.form = res.d.data || {};
      if (this.form.depth == 3) {
        // 如果是区，则查询城市列表
        this.getCityList(this.form.provinceId);
      }
    },
    async getProvinceList() {
      let res = await getRegionListByLevel({ level: 1 });
      let result = res.d || {};
      let { bizCode, data, msg } = result || {};
      this.provinceList = data;
    },
    selectProvice(provinceId) {
      if (provinceId) {
        this.form.cityId = null;
        this.getCityList(provinceId);
      } else {
        this.form.cityId = null;
        this.cityList = [];
      }
    },
    selectDepth(depth) {
      if (depth == 1) {
        this.form.provinceId = null;
        this.form.cityId = null;
        this.form.hasDeveloped = false;
        this.form.isHot = false;
      } else if (depth == 2) {
        this.form.cityId = null;
      } else {
        this.form.hasDeveloped = false;
        this.form.isHot = false;
      }
    },
    async getCityList(provinceId) {
      let res = await getRegionListByParentId({ parentId: provinceId });
      let result = res.d || {};
      let { bizCode, data, msg } = result || {};
      this.cityList = data;
    },
    // 提交工单
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.form.depth == 1) {
          this.form.parentId = 0;
        } else if (this.form.depth == 2) {
          this.form.parentId = this.form.provinceId;
        } else if (this.form.depth == 3) {
          this.form.parentId = this.form.cityId;
        }

        if (this.id) {
          let res = await updateRegionInfo(this.form);
          this.resultCallback(res);
        } else {
          let res = await addRegionInfo(this.form);
          this.resultCallback(res);
        }
      });
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
        this.$router.go(-1);
      } else {
        this.$message.error(msg);
      }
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