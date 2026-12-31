<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form :model="formData" label-width="150px" ref="formData">
          <el-form-item
            label="首页分类轮播图："
            prop="combinedBanners"
            :rules="[
              { validator: validateCombinedBanners, trigger: 'change' }
            ]"
          >
            <el-button
              type="primary"
              @click="addCombinedBanner(1)"
              v-if="formData.combinedBanners.length < 3"
              >添加轮播图</el-button
            >
            <el-button type="primary" @click="addCombinedBanner(1)" v-else disabled
              >添加轮播图</el-button
            >
          </el-form-item>
          <el-form-item style="width: 1200px">
            <el-card
              class="box-card"
              v-for="(item, i) in formData.combinedBanners"
              :key="i"
              style="margin-bottom: 10px"
            >
              <div slot="header" class="clearfix">
                <div style="float: right">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="i == 0"
                    @click="moveUpFuncItem(1, i, null)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="i == formData.combinedBanners.length - 1"
                    @click="moveDownFuncItem(1, i, null)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-delete"
                    circle
                    @click="formData.combinedBanners.splice(i, 1)"
                  ></el-button>
                </div>
              </div>
              <el-form-item
                label="分类名称"
                :prop="'combinedBanners.' + i + '.name'"
                label-width="80px"
                :rules="[{ required: true, message: '请输入分类名称', trigger: 'blur' }]"
              >
                <el-input v-model="item.name" placeholder="请输入分类名称"></el-input>
              </el-form-item>
              <el-form-item
                label="轮播图"
                :prop="'combinedBanners.' + i + '.banners'"
                label-width="80px"
                :rules="[
                  { validator: validateBanners, trigger: 'change' }
                ]"
              >
                <el-button type="primary" @click="addBanners(i)" v-if="item.banners.length < 10"
                  >添加图片</el-button
                >
                <el-button type="primary" @click="addBanners(i)" v-else disabled
                  >添加图片</el-button
                >
              </el-form-item>
              <el-form-item label="" :prop="'combinedBanners.' + i + '.banners'" label-width="80px">
                <el-table :data="item.banners">
                  <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                  <el-table-column prop="Photo" label="缩略图">
                    <template slot-scope="{ row }">
                      <img :src="formatImgUrl(row.picture, 0, 0)" style="width: 80px" />
                    </template>
                  </el-table-column>
                  <el-table-column prop="systemDesc" label="打开内容">
                    <template slot-scope="{ row }">
                      {{ row.url }}
                    </template>
                  </el-table-column>
                  <el-table-column label="位置顺序">
                    <template slot-scope="{ $index }">
                      <el-button
                        type="primary"
                        icon="el-icon-top"
                        circle
                        :disabled="$index == 0"
                        @click="moveUpFuncItem(1, i, $index)"
                      ></el-button>
                      <el-button
                        type="primary"
                        icon="el-icon-bottom"
                        circle
                        :disabled="$index == item.banners.length - 1"
                        @click="moveDownFuncItem(1, i, $index)"
                      ></el-button>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作">
                    <template slot-scope="{ row, $index }">
                      <el-button type="text" size="small" @click="editBanners(row, i, $index)"
                        >编辑</el-button
                      >
                      <el-button type="text" size="small" @click="item.banners.splice($index, 1)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </el-card>
          </el-form-item>
          <el-form-item label="个人中心图标" prop="icons"  :rules="[
                  { validator: validateIcons, trigger: 'change' }
                ]">
            <el-button type="primary" @click="addIcons()" v-if="formData.icons.length < 3"
              >添加图标</el-button
            >
            <el-button type="primary" @click="addIcons()" v-else disabled>添加图标</el-button>
          </el-form-item>
          <el-form-item label="" prop="icons" style="width: 1200px">
            <el-table :data="formData.icons" style="width: 100%">
              <el-table-column prop="title" label="标题"> </el-table-column>
              <el-table-column prop="picture" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.picture, 0, 0)" style="width: 80px" />
                </template>
              </el-table-column>
              <el-table-column prop="systemDesc" label="打开内容">
                <template slot-scope="{ row }">
                  {{ row.url }}
                </template>
              </el-table-column>
              <el-table-column label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem(2, $index)"
                  ></el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.icons.length - 1"
                    @click="moveDownFuncItem(2, $index)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button type="text" size="small" @click="editIcon(row, $index)"
                    >编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.icons.splice($index, 1)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="getConfig()">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
      <el-dialog
        :visible.sync="dialogVisible"
        :title="editItemData.dialogTile"
        v-if="dialogVisible"
      >
        <el-form
          :model="editItemData"
          label-position="right"
          label-width="180px"
          ref="editItemData"
        >
          <el-form-item
            label="标题："
            prop="title"
            style="width: 85%"
            :rules="[{ required: true, message: '请输入标题', trigger: 'blur' }]"
            v-if="editItemData.type == 2"
          >
            <el-input v-model="editItemData.title"></el-input>
          </el-form-item>

          <el-form-item
            :label="editItemData.name + '：'"
            prop="picture"
            :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
          >
            <custom-upload
              :height="editItemData.pictureHeight"
              :width="editItemData.pictureWidth"
              :check="false"
              :ShowSty="{
                width: editItemData.showPictureHeight,
                height: editItemData.showPictureWidth
              }"
              fKey="picture"
              v-model="editItemData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传图片尺寸为{{ editItemData.pictureWidth }}PX*{{
                editItemData.pictureHeight
              }}Px的图片</span
            >
          </el-form-item>

          <el-form-item label="打开内容：" prop="systemId">
            <custom-system
              ref="editSys"
              :sysId="editItemData.systemId"
              v-model="editItemData.systemId"
            ></custom-system>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
            <el-button size="small" @click="dialogVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getComponentConfig, updateComponentConfig } from "@/api/renheng-api";

export default {
  components: {
    QuillEditor,
    customSystem,
    customUpload
  },
  data() {
    return {
      fileList: [],
      formData: {
        ID: 0,
        combinedBanners: [],
        officialAccountGuidePicture: "",
        icons: []
      },
      editItemData: {},
      loading: false,
      dialogVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
  },
  methods: {
    moveUpFuncItem(type, index, subIndex) {
      if (type == 1) {
        var combinedBanners = this.formData.combinedBanners;
        if (subIndex != null) {
          combinedBanners[index].banners[subIndex] = combinedBanners[index].banners.splice(
            subIndex - 1,
            1,
            combinedBanners[index].banners[subIndex]
          )[0];
        } else {
          combinedBanners[index] = combinedBanners.splice(index - 1, 1, combinedBanners[index])[0];
        }
        this.formData.combinedBanners = _.cloneDeep(combinedBanners);
      } else if (type == 2) {
        var icons = this.formData.icons;
        icons[index] = icons.splice(index - 1, 1, icons[index])[0];
        this.formData.icons = _.cloneDeep(icons);
      }
    },
    moveDownFuncItem(type, index, subIndex) {
      if (type == 1) {
       var combinedBanners = this.formData.combinedBanners;
        if (subIndex != null) {
          combinedBanners[index].banners[subIndex] = combinedBanners[index].banners.splice(
            subIndex + 1,
            1,
            combinedBanners[index].banners[subIndex]
          )[0];
        } else {
          combinedBanners[index] = combinedBanners.splice(index + 1, 1, combinedBanners[index])[0];
        }
        this.formData.combinedBanners = _.cloneDeep(combinedBanners);
      } else if (type == 2) {
        var icons = this.formData.icons;
        icons[index] = icons.splice(index + 1, 1, icons[index])[0];
        this.formData.icons = _.cloneDeep(icons);
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    saveEdit() {
      this.$refs.editItemData.validate(async valid => {
        if (valid) {
          var sysData = await this.$refs.editSys.getSysfunctionData();
          this.editItemData.url = sysData.Url;
          this.editItemData.systemId = sysData.SysId;
          this.editItemData.systemDesc = sysData.ResDesc;
          var icon = {
            url: this.editItemData.url,
            title: this.editItemData.title,
            systemId: this.editItemData.systemId,
            picture: this.editItemData.picture,
            systemDesc: this.editItemData.systemDesc
          };
          debugger;
          if (this.editItemData.type == 1) {
            var combinedBanners = this.formData.combinedBanners;
            if (this.editItemData.subIndex != null) {
              combinedBanners[this.editItemData.index].banners[this.editItemData.subIndex] = icon;
            } else {
              combinedBanners[this.editItemData.index].banners.push(icon);
            }
            this.formData.combinedBanners = _.cloneDeep(combinedBanners);
          } else if (this.editItemData.type == 2) {
            var icons = this.formData.icons;
            if (this.editItemData.index != null) {
              icons[this.editItemData.index] = icon;
            } else {
              icons.push(icon);
            }
            this.formData.icons = _.cloneDeep(icons);
          }
          this.dialogVisible = false;
        }
      });
    },
    addCombinedBanner() {
      this.formData.combinedBanners.push({
        name: "",
        banners: []
      });
    },
    editIcon(row, index) {
      this.editItemData = _.cloneDeep({
        ...row,
        type: 2,
        index: index,
        subIndex: null,
        name: "图片",
        showPictureHeight: 90,
        showPictureWidth: 90,
        pictureHeight: 90,
        pictureWidth: 90
      });
      this.dialogVisible = true;
    },
    editBanners(row, index, subIndex) {
      debugger;
      this.editItemData = _.cloneDeep({
        ...row,
        type: 1,
        index: index,
        subIndex: subIndex,
        name: "图片",
        showPictureHeight: 161,
        showPictureWidth: 119,
        pictureHeight: 644,
        pictureWidth: 476
      });
      this.dialogVisible = true;
    },
    addIcons() {
      this.editItemData = _.cloneDeep({
        title: "",
        name: "图片",
        picture: "",
        systemId: "",
        type: 2,
       showPictureHeight: 90,
        showPictureWidth: 90,
        pictureHeight: 90,
        pictureWidth: 90,
        dialogTile: "添加图标",
        index: null,
        subIndex: null
      });
      this.dialogVisible = true;
    },
    addBanners(index) {
      this.editItemData = _.cloneDeep({
        title: "",
        name: "图片",
        picture: "",
        systemId: "",
        type: 1,
       showPictureHeight: 161,
        showPictureWidth: 119,
        pictureHeight: 644,
        pictureWidth: 476,
        dialogTile: "添加图片",
        index: index,
        subIndex: null
      });
      this.dialogVisible = true;
    },
    validateCategories(rule, value, callback) {
      if (!this.formData.Categories || this.formData.Categories.length <= 0) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateCombinedBanners(rule, value, callback) {
      if (value && value.length != 3) {
        callback(new Error("只能添加三个分类"));
      } else {
        callback();
      }
    },
    validateIcons(rule, value, callback){
   if (value && value.length != 3) {
        callback(new Error("只能添加三个图标"));
      } else {
        callback();
      }
    },
    validateBanners(rule, value, callback) {
      if (value == null || value.length <= 0) {
        callback(new Error("请选择轮播图"));
      } else if (value.length >= 10) {
        callback(new Error("最多只能选择10张轮播图"));
      } else {
        callback();
      }
    },
    delCategory(index) {
      var categories = this.formData.Categories || [];
      categories.splice(index, 1);
      this.formData.Categories = categories;
    },
    addCategory() {
      var categories = this.formData.Categories || [];
      categories.push({
        ID: "",
        Name: ""
      });
      this.formData.Categories = categories;
    },
    getConfig() {
      this.loading = true;
      getComponentConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.formData = _.cloneDeep(res.d.data);
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    async submitForm() {
      this.$refs.formData.validate(async valid => {
        if (valid) {
          updateComponentConfig(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
</style>