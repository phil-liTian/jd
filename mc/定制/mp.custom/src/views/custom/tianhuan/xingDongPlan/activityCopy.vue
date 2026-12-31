<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <!-- 基础部分 -->
            <el-form-item
              label="活动名称："
              prop="Name"
              class="wd-600"
              :rules="[{ required: true, message: '请填写活动名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.Name" placeholder="请填写活动名称"></el-input>
            </el-form-item>

            <el-form-item
              label="活动时间："
              prop="StartTime"
              class="wd-600"
              :rules="[{ required: true, message: '请选择活动时间', trigger: 'change' }]"
            >
              <!-- <el-date-picker
                v-model="formData.ActivityTime"
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                format="yyyy-MM-dd HH:mm:ss"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker> -->
              <custom-date-time
                    ref="custombeginEnd"
                    v-model="formData"
                    beginKey="StartTime"
                    endKey="EndTime"
                  ></custom-date-time>
            </el-form-item>

            <!-- <el-form-item label="banner图：" prop="Banner" class="wd-700"
              :rules="[{ required: true, message: '请上传banner图', trigger: 'blur' }]">
              <customUpload :ShowSty="{ width: 150, height: 150 }" :height="750" :width="750" :check="true"
                fKey="Banner" v-model="formData">
              </customUpload>
              <div class="help-block">图片尺寸：750px*750px；图片格式支持：PNG、JPG、JPEG；最大支持4M</div>
            </el-form-item> -->

            <el-form-item
              label="活动规则："
              :rules="[{ required: true, message: '请输入活动规则', trigger: 'blur' }]"
              prop="Rule"
            >
              <quill-editor
                id="ruleEditor"
                ref="ruleEditor"
                maxlength="15000"
                :value="formData.Rule"
                v-model="formData.Rule"
                class="myQuillEditor wd-700"
              />
            </el-form-item>

            <!-- 轮播图管理 -->
            <el-form-item label="活动轮播图：" prop="Banners">
              <custom-banner-manager
                v-model="formData.Banners"
                :recommended-size="{ width: 750, height: 1020 }"
                @change="handleBannerChange"
              />
              <div class="help-block">建议上传750×1020px尺寸的图片，最多可添加10张轮播图</div>
            </el-form-item>

            <!-- 等级限制 -->
            <el-form-item label="等级限制：" prop="IsCardTypeLimit">
              <el-switch v-model="formData.IsCardTypeLimit"> </el-switch>
              <div class="help-block">开启后仅限指定卡等级可参与活动</div>
            </el-form-item>
            <el-form-item prop="CardTypeIds" v-if="formData.IsCardTypeLimit">
              <el-checkbox-group v-model="formData.CardTypeIds">
                <el-checkbox v-for="item in memberCardConfigData" :key="item.ID" :label="item.ID">
                  {{ item.Title }}
                </el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <!-- 参与商户 -->
            <el-form-item label="参与商户：" prop="Categories">
              <el-button type="primary" size="small" @click="selectCategorys()">添加业态</el-button>
              <select-category
                @OK="selectCategoryOk"
                v-model="categorys"
                @Close="selectCategoryClose"
                v-if="showSelectCategory"
                :filterValue="filterCategorys"
              ></select-category>

              <el-table :data="formData.Categories" style="width: 90%; margin-top: 10px;">
                <el-table-column prop="Name" label="业态名称" width="300">
                  <template slot-scope="scope">
                    {{ scope.row.Name }}【{{ scope.row.Id }}】
                  </template>
                </el-table-column>
                <el-table-column prop="DisplayName" label="展示名称">
                  <template slot-scope="scope">
                    <el-form-item
                      label=""
                      label-width="0px"
                      :prop="`Categories.${scope.$index}.DisplayName`"
                      :rules="[{ required: true, message: '请填写展示名称', trigger: 'blur' }]"
                      style="margin-bottom:0px;"
                    >
                      <el-input
                        v-model="scope.row.DisplayName"
                        placeholder="请填写展示名称"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column prop="Sort" label="排序" width="300">
                  <template slot-scope="scope">
                    <el-form-item
                      label=""
                      label-width="0px"
                      :prop="`Categories.${scope.$index}.Sort`"
                      :rules="[{ required: true, message: '请填写排序', trigger: 'blur' }]"
                      style="margin-bottom:0px;"
                    >
                      <el-input-number
                        v-model="scope.row.Sort"
                        :min="0"
                        :step="1"
                      ></el-input-number>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="100">
                  <template slot-scope="scope">
                    <el-button type="text" size="small" @click="removeCategory(scope.$index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <!-- 分享设置 -->
            <el-form-item
              label="分享标题："
              prop="ShareTitle"
              class="wd-600"
            >
              <el-input v-model="formData.ShareTitle" placeholder="请填写分享标题"></el-input>
            </el-form-item>

            <el-form-item
              label="分享图片："
              prop="ShareImage"
              class="wd-700"
            >
              <customUpload
                :ShowSty="{ width: 150, height: 150 }"
                :height="400"
                :width="500"
                :check="true"
                fKey="ShareImage"
                v-model="formData"
              >
              </customUpload>
              <!-- <div class="help-block">
                图片尺寸：750px*750px；图片格式支持：PNG、JPG、JPEG；最大支持4M
              </div> -->
            </el-form-item>

            <!-- 等级部分 -->
            <el-form-item label="等级部分：" :rules="[{ required: true, message: '请配置等级', trigger: 'blur' }]" prop="Levels">
              <el-button type="primary" size="small" @click="addLevel"
                >增加等级</el-button
              >
            </el-form-item>
            <el-form-item label="" class="level-section">
              <div v-for="(level, index) in formData.Levels" :key="index" class="level-item">
                <div class="level-header">
                  <h3>等级{{ index + 1 }}</h3>
                  <el-button
                    type="text"
                    size="small"
                    @click="removeLevel(index)"
                    v-if="formData.Levels.length > 1"
                  >
                    删除
                  </el-button>
                </div>

                <el-form-item
                  label="等级名称："
                  :prop="`Levels.${index}.Name`"
                  :rules="[{ required: true, message: '请填写等级名称', trigger: 'blur' }]"
                >
                  <el-input v-model="level.Name" placeholder="请填写等级名称"></el-input>
                </el-form-item>

                <el-form-item
                  label="等级图片："
                  :prop="`Levels.${index}.Image`"
                  :rules="[{ required: true, message: '请上传等级图片', trigger: 'blur' }]"
                >
                  <customUpload
                    :ShowSty="{ width: 150, height: 150 }"
                    :height="312"
                    :width="312"
                    :check="true"
                    fKey="Image"
                    v-model="formData.Levels[index]"
                  >
                  </customUpload>
                </el-form-item>

                <el-form-item label="关联勋章：" :prop="`Levels.${index}.MedalId`">
                  <el-select v-model="level.MedalId" placeholder="请选择勋章">
                    <el-option
                      v-for="item in medalList"
                      :key='item.id'
                      :label="item.name"
                      :value='item.id'
                    ></el-option>
                  </el-select>
                </el-form-item>

                <el-form-item
                  label="背景图片："
                  :prop="`Levels.${index}.BackgroundImage`"
                >
                  <customUpload
                    :ShowSty="{ width: 75, height: 200 }"
                    :height="2000"
                    :width="750"
                    :check="true"
                    fKey="BackgroundImage"
                    v-model="formData.Levels[index]"
                  >
                  </customUpload>
                </el-form-item>
              </div>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload/customCropper";
import selectCategory from "@/components/selectCategoryV2/index.vue";
import customBannerManager from "@/components/customBannerManager/index.vue";
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";
import {
  updateXingdongActivity,
  getXingdongActivity,
  getMedalListByMallID
} from "@/api/tianhuan-api";
import { MemberCardConfig } from "@/api/common";

export default {
  components: {
    QuillEditor,
    customUpload,
    selectCategory,
    customDateTime,
    customBannerManager
  },
  data() {
    return {
      loading: false,
      showSelectCategory: false,
      formData: {
        Id: 0,
        Name: "",
        ActivityTime: [],
        Banner: "",
        Rule: "",
        Banners: [], // 新增轮播图数据字段
        Categories: [],
        ShareTitle: "",
        ShareImage: "",
        Levels: [],
        StartTime:'',
        EndTime:'',
        IsCardTypeLimit: false,
        CardTypeIds: []
      },
      medalList: [],
      categorys: [],
      filterCategorys: [],
      memberCardConfigData: []
    };
  },
  mounted() {
    this.formData.Id = this.$route.query.id || 0;
    // 初始化轮播图数据
    if (!this.formData.Banners) {
      this.formData.Banners = [];
    }
    if (this.formData.Id > 0) {
      this.loadData();
    } else {
      // 如果没有ID，显示参数异常弹框
      this.showParameterError();
    }
    getMedalListByMallID({ mallID: this.mallId, status: 1, type: 1 }).then(response => {
      this.medalList = response.d || [];
    });
    console.log(this.medalList);
    this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    loadData() {
      getXingdongActivity({ id: this.formData.Id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              response.d.data.Id=0
              this.formData = response.d.data;
              // 初始化等级限制字段
              if (!this.formData.IsCardTypeLimit) {
                this.formData.IsCardTypeLimit = false;
              }
              if (!this.formData.CardTypeIds) {
                this.formData.CardTypeIds = [];
              }
              // 初始化轮播图数据
              if (!this.formData.Banners) {
                this.formData.Banners = [];
              }
              // // 格式化时间范围
              // if (this.formData.StartTime && this.formData.EndTime) {
              //   this.formData.ActivityTime = [this.formData.StartTime, this.formData.EndTime];
              // }
            } else {
              // 如果通过ID获取不到活动数据，显示参数异常弹框
              this.showParameterError();
            }
          } else {
            this.showParameterError();
          }
        })
        .catch(() => {
          // 请求失败时也显示参数异常弹框
          this.showParameterError();
        });
    },

    // 显示参数异常弹框
    showParameterError() {
      this.$alert('参数异常', '提示', {
        confirmButtonText: '知道了',
        callback: action => {
          // 点击知道了后跳转到上一个页面
          this.$router.go(-1);
        }
      });
    },

    selectCategoryOk(categorys) {
      console.log(categorys);

      // 处理ID字段映射（可能存在Id或ID的情况）
      const newCategories = categorys.map(item => ({
        Id: item.id || item.ID || item.Id,
        Name: item.Name
      }));

      // 获取现有商户的ID
      const existingIds = this.formData.Categories.map(merchant => merchant.Id);

      // 获取新选中商户的ID
      const newIds = newCategories.map(item => item.Id);

      // 删除已存在但新选中不存在的商户
      this.formData.Categories = this.formData.Categories.filter(merchant =>
        newIds.includes(merchant.Id)
      );

      // 添加新选中但现有不存在的商户
      newCategories.forEach(item => {
        if (!existingIds.includes(item.Id)) {
          console.log(item, "2323232323232323232323232323232323");
          this.formData.Categories.push({
            Id: item.Id,
            Name: item.Name,
            DisplayName: item.Name,
            Sort: 0
          });
        }
      });
      console.log(this.formData.Categories, "2323232323232323232323232323232323");
      this.showSelectCategory = false;
    },
    selectCategoryClose() {
      this.showSelectCategory = false;
    },
    selectCategorys() {
      this.categorys = this.formData.Categories.map(item => item.Id);
      this.showSelectCategory = true;
    },
    removeCategory(index) {
      this.formData.Categories.splice(index, 1);
    },

    handleSortChange(row) {
      // 可以在这里处理排序变化的逻辑
    },

    // 轮播图变更处理
    handleBannerChange(newBannerList) {
      console.log('轮播图数据变更:', newBannerList)
      this.formData.Banners = newBannerList
    },

    // 添加等级
    addLevel() {
      if (!this.formData.Levels) {
        this.formData.Levels = [];
      }
      this.formData.Levels.push({
        name: "",
        image: "",
        medalId: "",
        SkinIndex: ""
      });
    },

    // 删除等级
    removeLevel(index) {
      this.formData.Levels.splice(index, 1);
    },
    // 获取会员卡等级配置
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },

    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          // 处理时间范围数据
          const submitData = {
            ...this.formData,
          };

          // 删除不需要提交的字段
          delete submitData.ActivityTime;

          // 处理等级限制
          if (!submitData.IsCardTypeLimit) {
            submitData.CardTypeIds = [];
          }

          // 确保轮播图数据存在
          if (!submitData.Banners) {
            submitData.Banners = [];
          }

          submitData.MallID = this.mallId;

          updateXingdongActivity(submitData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.help-block {
  font-size: 14px;
  color: #999;
  margin-left: 10px;
  display: inline-block;
}

.el-table {
  margin-top: 10px;
  width: 100%;
}

.level-item {
  border: 1px solid #e4e7ed;
  border-radius: 6px;
  padding: 15px;
  margin-bottom: 15px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.05);
}

.level-header {
  margin-bottom: 15px;
  padding-bottom: 10px;
  border-bottom: 1px dashed #e4e7ed;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.level-header h3 {
  margin: 0;
  font-size: 16px;
  color: #303133;
}
</style>