<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :model="formData" label-width="100px">
          <span style="color: #666666; font-size: 20px">首页组件内容配置</span>
          <el-divider></el-divider>
          <!-- <el-form-item label="礼品分类ID：" prop="GiftCategoryId" class="wd-600">
            <el-select v-model="formData.GiftCategoryId" placeholder="请选择">
              <el-option
                v-for="item in giftCategory"
                :key="item.ID"
                :label="`${item.n}[${item.ID}]`"
                :value="item.ID"
              >
              </el-option>
            </el-select>
          </el-form-item> -->
          <el-form-item label="轮播图：" prop="Banner">
            <el-button type="primary" @click="editImage('添加轮播图', 'Banner', 1, -1)"
              >添加轮播图</el-button
            >
          </el-form-item>
          <el-form-item label="" prop="Banner">
            <el-table :data="formData.Banner">
              <el-table-column prop="title" label="标题"></el-table-column>
              <el-table-column prop="Photo" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Photo, 0, 0)" style="width: 80px" />
                </template>
              </el-table-column>
              <el-table-column prop="SystemDesc" label="打开内容">
                <template slot-scope="{ row }">
                  {{ row.Url }}
                </template>
              </el-table-column>
              <el-table-column label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.Banner)"
                  >
                  </el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.Banner.length - 1"
                    @click="moveDownFuncItem($index, formData.Banner)"
                  >
                  </el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button
                    type="text"
                    size="small"
                    @click="editImage('编辑轮播图', 'Banner', 1, $index, row)"
                  >
                    编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.Banner.splice($index, 1)"
                    >删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label="首页数据流：" prop="DataList">
            <el-button type="primary" @click="editData()">添加类型</el-button>
          </el-form-item>
          <el-form-item>
            <el-table :data="formData.DataList">
              <el-table-column prop="CategoryId" label="数据流类型" label-width="0px">
                <template slot-scope="{ row, $index }">
                  <el-form-item
                    label=""
                    :rules="[{ required: true, message: '请选择数据流类型', trigger: 'blur' }]"
                    :prop="'DataList[' + $index + '].CategoryId'"
                  >
                    <el-select
                      v-model="row.CategoryId"
                      placeholder="请选择"
                      @change="categoryChange($event, $index)"
                    >
                      <el-option
                        v-for="(value, key) in dataTypeEnum"
                        :key="key"
                        :label="value"
                        :value="parseInt(key)"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="数据来源">
                <template slot-scope="{ row }">
                  <el-form-item
                    label="电商分类ID："
                    prop="ShoppingCategoryId"
                    v-if="row.CategoryId == 3"
                  >
                    <el-select
                      v-model="row.ShoppingCategoryId"
                      placeholder="请选择"
                      style="width: 100px;"
                      filterable
                    >
                      <el-option
                        v-for="item in shoppingCategory"
                        :key="item.ID"
                        :label="`${item.Name}[${item.ID}]`"
                        :value="item.ID"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item
                    label="团购&拼团："
                    prop="TuanCategoryId"
                    v-else-if="row.CategoryId == 5"
                  >
                    <el-select
                      v-model="row.TuanCategoryId"
                      placeholder="请选择"
                      style="width: 100px;"
                      filterable
                      clearable
                    >
                      <el-option
                        v-for="item in tuanCategory"
                        :key="item.Id"
                        :label="`${item.Name}[${item.Id}]`"
                        :value="item.Id"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                  <span v-else>{{ row.CategoryId ? dataSources[row.CategoryId] : "" }}</span>
                </template>
              </el-table-column>
              <el-table-column label="标题">
                <template slot-scope="{ row }">
                  <el-form-item label="" prop="CategoryName" class="wd-150">
                    <el-input v-model="row.CategoryName" placeholder="请输入标题"></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="副标题">
                <template slot-scope="{ row }">
                  <el-form-item label="" prop="CategoryEnglishName" class="wd-150">
                    <el-input
                      v-model="row.CategoryEnglishName"
                      placeholder="请输入副标题"
                    ></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="图片">
                <template slot-scope="{ row , $index }">
                <el-form-item>
                  <custom-cropper
              :height="200"
              :width="750"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 40
              }"
              fKey="Photo"
              :value="row"
              @input="$set(formData.DataList,$index,$event)"
            ></custom-cropper>
         
                </el-form-item>
                   </template>
              </el-table-column>
              <el-table-column label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.DataList)"
                  >
                  </el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.DataList.length - 1"
                    @click="moveDownFuncItem($index, formData.DataList)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ $index }">
                  <el-button type="text" size="small" @click="formData.DataList.splice($index, 1)"
                    >删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item
            label="口碑榜单："
            prop="Top"
            v-if="formData.DataList && formData.DataList.some(x => x.CategoryId == 1)"
          >
            <el-button type="primary" @click="editImage('添加榜单', 'Top', 2, -1)"
              >添加榜单</el-button
            >
          </el-form-item>
          <el-form-item
            label=""
            prop="Top"
            v-if="formData.DataList && formData.DataList.some(x => x.CategoryId == 1)"
          >
            <el-table :data="formData.Top">
              <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
              <el-table-column prop="Photo" label="缩略图">
                <template slot-scope="{ row }">
                  <img :src="formatImgUrl(row.Photo, 0, 0)" style="width: 80px" />
                </template>
              </el-table-column>
              <el-table-column prop="systemDesc" label="打开内容">
                <template slot-scope="{ row }">
                  {{ row.Url }}
                </template>
              </el-table-column>
              <el-table-column label="位置顺序">
                <template slot-scope="{ $index }">
                  <el-button
                    type="primary"
                    icon="el-icon-top"
                    circle
                    :disabled="$index == 0"
                    @click="moveUpFuncItem($index, formData.Top)"
                  >
                  </el-button>
                  <el-button
                    type="primary"
                    icon="el-icon-bottom"
                    circle
                    :disabled="$index == formData.Top.length - 1"
                    @click="moveDownFuncItem($index, formData.Top)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="{ row, $index }">
                  <el-button
                    type="text"
                    size="small"
                    @click="editImage('编辑榜单', 'Top', 2, $index, row)"
                  >
                    编辑</el-button
                  >
                  <el-button type="text" size="small" @click="formData.Top.splice($index, 1)"
                    >删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <!-- <span style="color: #666666; font-size: 20px">个人中心</span>
          <el-divider></el-divider>
          <el-form-item label="是否展示付款码：" prop="HasShowPaymentCode" label-width="150px">
            <el-switch v-model="formData.HasShowPaymentCode"> </el-switch>
          </el-form-item>
          <el-form-item label="是否展示绑卡：" prop="HasShowBindCard" label-width="150px">
            <el-switch v-model="formData.HasShowBindCard"> </el-switch>
          </el-form-item>
          <el-form-item label="是否展示我的卡包：" prop="HasShowMyCardBag" label-width="150px">
            <el-switch v-model="formData.HasShowMyCardBag"> </el-switch>
          </el-form-item> -->
          <el-form-item style="margin-top: 20px">
            <el-button size="medium" type="primary" @click="submitForm()">保存 </el-button>
            <el-button size="medium" type="primary" @click="getConfig()">取消 </el-button>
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
            :label="editItemData.name + '：'"
            prop="Photo"
            :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
          >
            <custom-upload
              :height="editItemData.pictureHeight"
              :width="editItemData.pictureWidth"
              :check="false"
              :ShowSty="{
                width: editItemData.showPictureWidth,
                height: editItemData.showPictureHeight
              }"
              fKey="Photo"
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

          <el-form-item label="打开内容：" prop="SystemId">
            <custom-system
              ref="editSys"
              :sysId="editItemData.SystemId"
              v-model="editItemData.SystemId"
            ></custom-system>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveImage()">保存</el-button>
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
import customCropper from "@/components/customUpload/customCropper";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getHomePageConfig, updateHomePageConfig } from "@/api/xinghe-api";
import { getShoppingParentCategoryList, getTuanCategorys } from "@/api/common";

export default {
  components: {
    QuillEditor,
    customSystem,
    customUpload,
    customCropper
  },
  data() {
    return {
      fileList: [],
      formData: {
        Banner: [],
        Top: [],
        // GiftCategoryId: "",
        // HasShowPaymentCode: false,
        // HasShowBindCard: false,
        // HasShowMyCardBag: false,
        DataList: []
      },
      editItemData: {},
      loading: false,
      dialogVisible: false,
      giftCategory: [],
      uploadImgSize: {
        1: {
          showPictureHeight: Math.round(1020 / 4),
          showPictureWidth: Math.round(750 / 4),
          pictureHeight: 1020,
          pictureWidth: 750
        },
        2: {
          showPictureHeight: Math.round(368 / 2),
          showPictureWidth: Math.round(304 / 2),
          pictureHeight: 368,
          pictureWidth: 304
        }
      },
      dataTypeEnum: {
        1: "口碑榜单",
        2: "限时秒杀",
        3: "大牌试用",
        4: "幸运星兑礼",
        5: "好物团购",
        6: "种草",
        7: "商场活动"
      },
      englishNameEnum: {
        1: "Top List",
        2: "Hot Buy",
        3: "Beauty",
        4: "Points",
        5: "Group Buy",
        6: "Recommend",
        7: "What's New"
      },
      dataSources: {
        1: "",
        2: "秒杀",
        3: "礼品分类:",
        4: "积分换礼",
        5: "团购&拼团",
        6: "社群",
        7: "活动"
      },
      editStreamItemData: {
        CategoryId: "",
        CategoryName: "",
        ShoppingCategoryId: "",
        TuanCategoryId:""
      },
      shoppingCategory: [],
      tuanCategory: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getConfig();
    this.getShoppingParentCategoryList();
    getTuanCategorys({ MallId: this.mallId }).then(res => {
      if (res.m == 1 && res.d) {
        this.tuanCategory = res.d.filter(item => item.Id > 0);
      } else {
        this.tuanCategory = [];
      }
    });
  },
  methods: {
    categoryChange(value, index) {
      this.$set(this.formData.DataList[index], "CategoryName", this.dataTypeEnum[value]);
      this.$set(this.formData.DataList[index], "CategoryEnglishName", this.englishNameEnum[value]);
      console.log(this.formData.DataList);
    },
    getShoppingParentCategoryList() {
      getShoppingParentCategoryList({ MallId: this.mallId })
        .then(res => {
          if (res.m == 1 && res.d) {
            this.shoppingCategory = res.d.filter(item => item.ID > 0);
          } else {
            this.shoppingCategory = [];
          }
        })
        .catch(err => {
          this.shoppingCategory = [];
        });
    },
    moveUpFuncItem(index, data) {
      data[index] = data.splice(index - 1, 1, data[index])[0];
    },
    moveDownFuncItem(index, data) {
      data[index] = data.splice(index + 1, 1, data[index])[0];
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    saveImage() {
      this.$refs.editItemData.validate(async valid => {
        if (valid) {
          debugger;
          var sysData = await this.$refs.editSys.getSysfunctionData();
          debugger;
          this.editItemData.Url = sysData.Url;
          this.editItemData.SystemId = sysData.SysId;
          this.editItemData.SystemDesc = sysData.ResDesc;
          var image = {
            Url: this.editItemData.Url,
            Title: this.editItemData.Title,
            SystemId: this.editItemData.SystemId,
            Photo: this.editItemData.Photo,
            SystemDesc: this.editItemData.SystemDesc
          };
          var data = this.formData[this.editItemData.File] || [];
          if (this.editItemData.Index > -1) {
            this.$set(this.formData[this.editItemData.File], `${this.editItemData.Index}`, image);
          } else {
            data.push(image);
            this.formData[this.editItemData.File] = data;
          }
          this.dialogVisible = false;
        }
      });
    },
    editData() {
      var dataList = this.formData.DataList || [];
      var item = _.cloneDeep(this.editStreamItemData);
      dataList.push(item);
      this.$set(this.formData, "DataList", dataList);
      console.log(this.formData.DataList);
    },
    editImage(dialogTile, file, type, index, row) {
      if (index < 0) {
        row = {
          Title: "",
          name: "图片",
          Photo: "",
          Url: "",
          SystemId: ""
        };
      }
      this.editItemData = _.cloneDeep({
        ...row,
        ...this.uploadImgSize[type],
        dialogTile: dialogTile,
        Index: index,
        File: file,
        name: "图片"
      });
      this.dialogVisible = true;
    },
    getConfig() {
      this.loading = true;
      getHomePageConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              var content = JSON.parse(res.d.data);
              var dataList = content.DataList || [];
              dataList = dataList.map(item => {
                console.log(item, "dataList");
                if (!item.CategoryEnglishName) {
                  try {
                    item.CategoryEnglishName = this.englishNameEnum[parseInt(item.CategoryId)];
                  } catch (error) {}
                }
                return item;
              });
              this.formData = _.cloneDeep({
                Banner: content.Banner || [],
                Top: content.Top || [],
                ShoppingCategoryId: content.ShoppingCategoryId || "",
                TuanCategoryId: content.TuanCategoryId || "",
                DataList: dataList
              });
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
          const categoryIdSet = new Set();
          var categoryName = "";
          var isNameDuplicate = false;
          var dataList = this.formData.DataList;
          for (let i = 0; i < dataList.length; i++) {
            const categoryId = dataList[i].CategoryId;
            if (categoryIdSet.has(categoryId)) {
              isNameDuplicate = true; // 名称重复
              categoryName = dataList[i].CategoryName;
            }
            if (dataList[i].CategoryId == 3) {
              this.formData.ShoppingCategoryId = dataList[i].ShoppingCategoryId;
            }
            if (dataList[i].CategoryId == 5) {
              this.formData.TuanCategoryId = dataList[i].TuanCategoryId;
            }
            categoryIdSet.add(categoryId);
          }
          // if (isNameDuplicate) {
          //   this.$message.error(`数据流类型【${categoryName}】重复`);
          //   return;
          // }
          if (!this.formData.DataList.some(x => x.CategoryId == 1)) {
            this.formData.Top = [];
          }
          updateHomePageConfig({ ComponentContent: JSON.stringify(this.formData) }).then(res => {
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
<style lang="scss" scoped></style>
