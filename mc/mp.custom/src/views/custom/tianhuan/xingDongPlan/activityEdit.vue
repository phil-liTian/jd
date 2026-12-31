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
                :recommended-size="{ width: 750, height: 750 }"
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

              <el-table :data="formData.Categories" style="width: 90%; margin-top: 10px">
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
                      style="margin-bottom: 0px"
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
                      style="margin-bottom: 0px"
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
            <el-form-item label="分享标题：" prop="ShareTitle" class="wd-600">
              <el-input v-model="formData.ShareTitle" placeholder="请填写分享标题"></el-input>
            </el-form-item>

            <el-form-item label="分享图片：" prop="ShareImage" class="wd-700">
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
            <el-form-item
              label="等级部分："
              :rules="[{ required: true, message: '请配置等级', trigger: 'blur' }]"
              prop="Levels"
            >
              <el-button type="primary" size="small" @click="addLevel">增加等级</el-button>
            </el-form-item>
            <el-form-item label="" class="level-section">
              <div v-for="(level, index) in formData.Levels" :key="index" class="level-item">
                <div class="level-header">
                  <h3>等级{{ index + 1 }}</h3>
                  <el-button
                    type="text"
                    size="small"
                    @click="removeLevel(index)"
                    v-if="formData.Levels.length > 1 && !isEditMode"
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

                <el-form-item label="关联勋章：" :prop="`Levels.${index}.MedalId`"  :rules="[{ required: true, message: '请选择勋章', trigger: 'blur' }]">
                  <el-select v-model="level.MedalId" placeholder="请选择勋章" :disabled="isEditMode&&!level.IsEdit">
                    <el-option
                      v-for="item in medalList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    ></el-option>
                  </el-select>
                </el-form-item>

                <el-form-item label="模板选择：" :prop="`Levels.${index}.SkinIndex`" :rules="[{ required: true, message: '请选择模板', trigger: 'blur' }]">
                  <el-select v-model="level.SkinIndex" placeholder="请选择">
                    <el-tooltip
                      v-for="i in 9"
                      :key="i"
                      placement="right"
                      effect="light"
                      :open-delay="300"
                    >
                      <div slot="content" class="template-tooltip-content">
                        <div class="template-images">
                          <div class="template-image-item">
                            <p class="image-label">预览图：</p>
                            <el-image
                              v-if="getTemplateImage(i, 'preview')"
                              :src="getTemplateImage(i, 'preview')"
                              style="width: 150px; height: 400px;"
                              fit="contain"
                            ></el-image>
                            <div v-else class="no-image">暂无预览图</div>
                          </div>
                          <div class="template-image-item">
                            <p class="image-label">详情图：</p>
                            <el-image
                              v-if="getTemplateImage(i, 'detail')"
                              :src="getTemplateImage(i, 'detail')"
                              style="width: 150px; height: 400px;"
                              fit="contain"
                            ></el-image>
                            <div v-else class="no-image">暂无详情图</div>
                          </div>
                        </div>
                      </div>
                      <el-option
                        :label="'模板'+i"
                        :value="i"
                      >
                        <span>模板 {{ i }}</span>
                      </el-option>
                    </el-tooltip>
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
        Categories: [],
        ShareTitle: "",
        ShareImage: "",
        Levels: [],
        StartTime: "",
        EndTime: "",
        IsCardTypeLimit: false,
        CardTypeIds: [],
        Banners:[]
      },
      medalList: [],
      // 模板图片映射
      templateImages: {
        1: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8b63ncf0-da23-47ae-9e25-5ee547a61e06.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8961n8e9-a86c-42da-9375-cec49f46cc76.png'
        },
        2: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8369nc0c-6f08-4f4e-8c9f-e037632330f0.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8a60n187-86d5-4b66-8306-013bc2701e70.png'
        },
        3: {
          preview: 'https://i1.mallcoo.cn/sp_mall/876en637-2516-4d2c-bdbf-aab22a206e30.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8e62na48-095d-44e4-8dde-386614598b35.png'
        },
        4: {
          preview: 'https://i1.mallcoo.cn/sp_mall/826bn3fd-8161-452a-8f81-188a9785d654.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8168n9c5-bd26-4341-a102-cc495c11c262.png'
        },
        5: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8a63n3f2-927f-455d-ae27-5d52792bc34f.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8669n5e9-8c86-4b13-9c53-815cabce4d4d.png'
        },
        6: {
          preview: 'https://i1.mallcoo.cn/sp_mall/826fneae-5656-4b13-a292-f2d313e4a493.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/806en006-0b83-426c-9d78-2db865e03c4f.png'
        },
        7: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8f6en342-9cda-4b04-bf3e-5061f2b5fbe2.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8767n6e0-5879-4905-bfb7-3d3b34b7c8df.png'
        },
        8: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8a61nb88-9f25-4a7c-8824-e080d1550abf.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/8a60ncba-d3d4-47fd-9ef5-2da11bdb8cb0.png'
        },
        9: {
          preview: 'https://i1.mallcoo.cn/sp_mall/8569nb0a-ce56-46a0-a94d-0cb687ddbaed.png',
          detail: 'https://i1.mallcoo.cn/sp_mall/826cne7a-6d38-40fc-9b5b-ce39311c3bd5.png'
        }
      },
      categorys:[],
      filterCategorys:[],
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
    }
    getMedalListByMallID({ mallID: this.mallId, status: 1, type: 1 }).then(response => {
      this.medalList = response.d || [];
    });
    console.log(this.medalList);
    this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"]),
    isEditMode() {
      return !!this.formData.Id;
    }
  },
  methods: {
    // 获取模板图片
    getTemplateImage(templateId, type) {
      const template = this.templateImages[templateId];
      return template ? template[type] : '';
    },
    
    loadData() {
      getXingdongActivity({ id: this.formData.Id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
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
              this.$message.error(response.d.msg);
            }
          } else {
            this.$message.error(response.e);
          }
        })
        .catch(() => {});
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
        if (!existingIds.includes(item.id)) {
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
      this.categorys=this.formData.Categories.map(item=>{return item.Id})
      console.log(this.categorys,"2323232323232323232323232323232323")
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
        SkinIndex: "",
        IsEdit:true
      });
    },

    // 删除等级
    removeLevel(index) {
      if (this.isEditMode) {
        this.$message.warning("编辑状态下不可删除等级");
        return;
      }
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
            ...this.formData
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

/* 模板预览样式 */
.template-tooltip-content {
  padding: 10px;
}

.template-images {
  display: flex;
  justify-content: space-between;
  gap: 15px;
}

.template-image-item {
  flex: 1;
  text-align: center;
}

.image-label {
  margin: 0 0 8px 0;
  font-size: 14px;
  color: #909399;
  font-weight: 500;
}

.no-image {
  width: 180px;
  height: 135px;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: #f5f7fa;
  color: #909399;
  font-size: 12px;
  border: 1px dashed #dcdfe6;
  border-radius: 4px;
}

/* 确保tooltip正确显示 */
.el-tooltip__popper {
  max-width: 450px;
}
</style>
