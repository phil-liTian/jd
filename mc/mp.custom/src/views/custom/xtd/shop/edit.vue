<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>编辑商户扩展信息</h1>
      </div>
      <div class="mg-con-box">
        <el-form v-if="loaded" ref="form" :model="formData" :rules="rules" label-width="150px" size="large">

          <!-- 标准字段（只读） -->
          <el-divider content-position="left">基本信息</el-divider>
          <div class="standard-tip">以下信息不可直接编辑，如需修改请前往<a :href="shopDetailUrl" target="_blank">商户详情</a>操作</div>
          <el-row>
            <el-col :span="12">
              <el-form-item label="商户名称">
                <span>{{ formData.ShopName || '-' }}</span>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="商户编号">
                <span>{{ formData.ShopCode || '-' }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="12">
              <el-form-item label="街区">
                <span>{{ formData.BlockName || '-' }}</span>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="楼层">
                <span>{{ formData.FloorName || '-' }}</span>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="12">
              <el-form-item label="一级业态">
                <span>{{ formData.CommercialTypeName || '-' }}</span>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item label="二级业态">
                <span>{{ formData.SubCommercialTypeName || '-' }}</span>
              </el-form-item>
            </el-col>
          </el-row>

          <!-- 定制字段 -->
          <el-divider content-position="left">扩展信息</el-divider>
          <el-row>
            <el-col :span="12">
              <el-form-item label="开业时间" prop="OpeningTime">
                <el-date-picker
                  v-model="formData.OpeningTime"
                  type="datetime"
                  placeholder="请选择开业时间"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  style="width: 100%"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>

          <!-- 非餐饮 -->
          <template v-if="!isCatering">
            <el-form-item label="品牌配置Banner">
    <custom-batch-upload
                v-model="formData"
                fieldKey="BrandBannerImages"
                :width="200"
                :height="120"
                :showStyWidth="200"
                :showStyHeight="120"
                :noLimit="true"
              ></custom-batch-upload>
              <div class="tips">最多上传10张图片，可拖拽调整顺序（不限制图片尺寸）</div>
            </el-form-item>

            <el-form-item label="品牌简介" prop="BrandIntroduction">
              <quill-editor
                id="BrandIntroduction"
                ref="BrandIntroduction"
                v-model="formData.BrandIntroduction"
                class="myQuillEditor"
                :height="220"
              ></quill-editor>
            </el-form-item>
          </template>

          <!-- 餐饮 -->
          <template v-if="isCatering">
            <el-form-item label="是否含包厢预定">
              <el-radio-group v-model="formData.HasPrivateRoom">
                <el-radio :label="true">有</el-radio>
                <el-radio :label="false">无</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item v-if="formData.HasPrivateRoom" label="企业微信二维码">
              <custom-upload
                v-model="formData"
                fKey="WechatQrCodeUrl"
                :width="150"
                :height="150"
                :check="false"
              ></custom-upload>
            </el-form-item>

            <el-form-item label="餐饮标签">
              <custom-batch-upload
                v-model="formData"
                fieldKey="CateringTags"
                :width="200"
                :height="120"
                :showStyWidth="200"
                :showStyHeight="120"
                :noLimit="true"
              ></custom-batch-upload>
              <div class="tips">最多上传10张图片，可拖拽调整顺序（不限制图片尺寸）</div>
            </el-form-item>

            <el-form-item label="推荐菜">
              <el-button size="small" type="primary" @click="addDish">新建推荐菜</el-button>
              <el-table :data="formData.RecommendDishes" border style="width: 100%; margin-top: 10px;">
                <el-table-column label="缩略图" width="100" align="center">
                  <template slot-scope="{ row }">
                    <img
                      v-if="row.ThumbnailUrl"
                      :src="formatImgUrl(row.ThumbnailUrl, 0, 0)"
                      style="width: 80px; height: 80px; object-fit: cover; display: block; margin: 0 auto;"
                    />
                    <span v-else>-</span>
                  </template>
                </el-table-column>
                <el-table-column prop="DishName" label="推荐菜名称" min-width="150"></el-table-column>
                <el-table-column label="位置顺序" width="120">
                  <template slot-scope="{ $index }">
                    <el-button
                      type="primary"
                      icon="el-icon-top"
                      circle
                      size="mini"
                      :disabled="$index == 0"
                      @click="moveUpDish($index)"
                    ></el-button>
                    <el-button
                      type="primary"
                      icon="el-icon-bottom"
                      circle
                      size="mini"
                      :disabled="$index == formData.RecommendDishes.length - 1"
                      @click="moveDownDish($index)"
                    ></el-button>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="150">
                  <template slot-scope="scope">
                    <el-button type="text" size="small" @click="editDish(scope.$index)">编辑</el-button>
                    <el-button type="text" size="small" style="color: #F56C6C" @click="deleteDish(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

          </template>

          <!-- 操作按钮 -->
          <el-form-item>
            <el-button type="primary" @click="submitForm">保存</el-button>
            <el-button @click="goBack">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <!-- 推荐菜编辑弹窗 -->
    <el-dialog :title="dishDialogTitle" :visible.sync="dishDialogVisible" width="500px">
      <el-form ref="dishForm" :model="currentDish" :rules="dishRules" label-width="100px">
        <el-form-item label="菜名" prop="DishName">
          <el-input v-model="currentDish.DishName" placeholder="请输入推荐菜名称" :maxlength="20" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="缩略图">
          <custom-upload
            v-model="currentDish"
            fKey="ThumbnailUrl"
            :multiple="false"
            :width="120"
            :height="120"
            :check="false"
          ></custom-upload>
          <div class="tips">请上传120x120的图片</div>
        </el-form-item>

      </el-form>
      <span slot="footer">
        <el-button @click="dishDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmDish">确定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import customBatchUpload from "@/components/customBatchUpload";
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { getShopExtraField, updateShopExtraField } from "@/api/xtd-api";
import { formatImgUrl } from "@/utils";

export default {
  components: {
    customUpload,
    customBatchUpload,
    QuillEditor
  },
  data() {
    return {
      loaded: false,
      id: null,
      formData: {
        Id: 0,
        ShopID: 0,
        ShopName: '',
        ShopCode: '',
        BlockName: '',
        FloorName: '',
        CommercialTypeName: '',
        SubCommercialTypeName: '',
        ShopType: 0,
        OpeningTime: null,
        BrandBannerImages: [],
        BrandIntroduction: '',
        HasPrivateRoom: false,
        WechatQrCodeUrl: '',
        CateringTags: [],
        RecommendDishes: []
      },
      rules: {},
      dishDialogVisible: false,
      dishDialogTitle: '新建推荐菜',
      currentDish: { DishName: '', ThumbnailUrl: '' },
      editingDishIndex: -1,
      dishRules: {
        DishName: [
          { required: true, message: '请输入推荐菜名称', trigger: 'blur' },
          { max: 20, message: '推荐菜名称不超过20字', trigger: 'blur' }
        ]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    isCatering() {
      return this.formData.ShopType === 2;
    },
    shopDetailUrl() {
      return `${process.env.VUE_APP_MPHost}/Shop/EditV2?mallID=${this.mallId}&shopID=${this.formData.ShopID}&groupID=4`;
    }
  },
  created() {
    this.id = this.$route.query.id;
    if (this.id) {
      this.loadDetail();
    }
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    loadDetail() {
      getShopExtraField({ Id: this.id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data) {
          const data = response.d.data;
          this.formData = {
            Id: data.Id,
            ShopID: data.ShopID || 0,
            ShopName: data.ShopName || '',
            ShopCode: data.ShopCode || '',
            BlockName: data.BlockName || '',
            FloorName: data.FloorName || '',
            CommercialTypeName: data.CommercialTypeName || '',
            SubCommercialTypeName: data.SubCommercialTypeName || '',
            ShopType: data.ShopType || 0,
            OpeningTime: data.OpeningTime || null,
            BrandBannerImages: data.BrandBannerImages || [],
            BrandIntroduction: data.BrandIntroduction || '',
            HasPrivateRoom: data.HasPrivateRoom || false,
            WechatQrCodeUrl: data.WechatQrCodeUrl || '',
            CateringTags: data.CateringTags || [],
            RecommendDishes: data.RecommendDishes || []
          };
        }
        this.loaded = true;
      });
    },
    submitForm() {
      this.$refs.form.validate(valid => {
        if (!valid) return;
        const params = {
          MallID: this.mallId,
          Id: this.formData.Id || 0,
          OpeningTime: this.formData.OpeningTime,
          BrandBannerImages: this.formData.BrandBannerImages,
          BrandIntroduction: this.formData.BrandIntroduction,
          HasPrivateRoom: this.formData.HasPrivateRoom,
          WechatQrCodeUrl: this.formData.WechatQrCodeUrl,
          CateringTags: this.formData.CateringTags,
          RecommendDishes: this.formData.RecommendDishes
        };
        updateShopExtraField(params).then(response => {
          if (response.m == 1 && response.d.bizCode == 1) {
            this.$message.success('保存成功');
            this.goBack();
          } else {
            this.$message.error(response.d.msg || '保存失败');
          }
        });
      });
    },
    goBack() {
      this.$router.push('/a/custom/xtd/shop/list?mallID=' + this.mallId);
    },
    addDish() {
      this.dishDialogTitle = '新建推荐菜';
      this.currentDish = { DishName: '', ThumbnailUrl: '' };
      this.editingDishIndex = -1;
      this.dishDialogVisible = true;
    },
    editDish(index) {
      this.dishDialogTitle = '编辑推荐菜';
      this.currentDish = { ...this.formData.RecommendDishes[index] };
      this.editingDishIndex = index;
      this.dishDialogVisible = true;
    },
    deleteDish(index) {
      this.$confirm('确定删除该推荐菜吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.formData.RecommendDishes.splice(index, 1);
        this.formData.RecommendDishes.forEach((item, i) => {
          item.No = i + 1;
        });
      }).catch(() => {});
    },
    moveUpDish(index) {
      const list = this.formData.RecommendDishes;
      list[index] = list.splice(index - 1, 1, list[index])[0];
      list.forEach((item, i) => { item.No = i + 1; });
    },
    moveDownDish(index) {
      const list = this.formData.RecommendDishes;
      list[index] = list.splice(index + 1, 1, list[index])[0];
      list.forEach((item, i) => { item.No = i + 1; });
    },
    confirmDish() {
      this.$refs.dishForm.validate(valid => {
        if (!valid) return;
        if (this.editingDishIndex >= 0) {
          this.$set(this.formData.RecommendDishes, this.editingDishIndex, { ...this.currentDish });
        } else {
          this.currentDish.No = this.formData.RecommendDishes.length + 1;
          this.formData.RecommendDishes.push({ ...this.currentDish });
        }
        this.dishDialogVisible = false;
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.tips {
  color: #999;
  font-size: 12px;
  line-height: 1.5;
}
.standard-tip {
  color: #999;
  font-size: 13px;
  margin-bottom: 15px;
  padding-left: 150px;
  a {
    color: #409EFF;
    text-decoration: none;
    &:hover {
      text-decoration: underline;
    }
  }
}
</style>