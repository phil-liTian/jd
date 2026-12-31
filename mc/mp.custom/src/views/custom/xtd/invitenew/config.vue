<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="mg-con-box">
          <div class="mg-edit-box" v-if="!loading">
                <el-form ref="formData" :model="formData" label-width="100px">
                  <h2 id="unicode-">首页配置</h2>
            <hr />
                  <el-form-item label="气泡功能位：" prop="BubbleList">
                    <el-button type="primary" @click="addImage(1)" v-if="formData.BubbleList.length<4">添加气泡</el-button>
                    <el-button type="primary" @click="addImage(1)" v-else disabled>添加气泡</el-button>
                  </el-form-item>
                  <el-form-item label="" prop="BubbleList">
                    <el-table :data="formData.BubbleList">
                      <el-table-column prop="Title" label="标题"></el-table-column>
                      <el-table-column prop="SubTitle" label="副标题"></el-table-column>
                      <el-table-column prop="Url" label="打开内容"></el-table-column>
                      <el-table-column label="位置顺序">
                        <template slot-scope="{ $index }">
                          <el-button
                            type="primary"
                            icon="el-icon-top"
                            circle
                            :disabled="$index == 0"
                            @click="moveUpFuncItem($index, formData.BubbleList)"
                          >
                          </el-button>
                          <el-button
                            type="primary"
                            icon="el-icon-bottom"
                            circle
                            :disabled="$index == formData.BubbleList.length - 1"
                            @click="moveDownFuncItem($index, formData.BubbleList)"
                          >
                          </el-button>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作">
                        <template slot-scope="{ row, $index }">
                          <el-button type="text" size="small" @click="editImage(1, $index, row)">
                            编辑</el-button
                          >
                          <el-button
                            type="text"
                            size="small"
                            @click="formData.BubbleList.splice($index, 1)"
                            >删除
                          </el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-form-item>
                  <el-form-item
                    label="轮播图："
                    prop="BannerList"
                    :rules="[{ validator: validateFourIcon, trigger: 'change' }]"
                  >
                    <el-button type="primary" @click="addImage(2)">添加图片</el-button>
                  </el-form-item>
                  <el-form-item label="" prop="BannerList">
                    <el-table :data="formData.BannerList">
                      <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                      <el-table-column prop="Picture" label="缩略图">
                        <template slot-scope="{ row }">
                          <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 80px" />
                        </template>
                      </el-table-column>
                      <el-table-column prop="Url" label="打开内容">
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
                            @click="moveUpFuncItem($index, formData.BannerList)"
                          >
                          </el-button>
                          <el-button
                            type="primary"
                            icon="el-icon-bottom"
                            circle
                            :disabled="$index == formData.BannerList.length - 1"
                            @click="moveDownFuncItem($index, formData.BannerList)"
                          ></el-button>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作">
                        <template slot-scope="{ row, $index }">
                          <el-button type="text" size="small" @click="editImage(2, $index, row)">
                            编辑</el-button
                          >
                          <el-button
                            type="text"
                            size="small"
                            @click="formData.BannerList.splice($index, 1)"
                            >删除
                          </el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-form-item>
                  <el-form-item
                    label="底部Icon："
                    prop="IconList"
                    :rules="[{ validator: validateTwoIcon, trigger: 'change' }]"
                  >
                    <el-button type="primary" @click="addImage(3)">添加图片</el-button>
                  </el-form-item>
                  <el-form-item label="" prop="IconList">
                    <el-table :data="formData.IconList">
                      <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                      <el-table-column prop="Photo" label="缩略图">
                        <template slot-scope="{ row }">
                          <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 25px" />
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
                            @click="moveUpFuncItem($index, formData.IconList)"
                          >
                          </el-button>
                          <el-button
                            type="primary"
                            icon="el-icon-bottom"
                            circle
                            :disabled="$index == formData.IconList.length - 1"
                            @click="moveDownFuncItem($index,formData.IconList)"
                          >
                          </el-button>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作">
                        <template slot-scope="{ row, $index }">
                          <el-button type="text" size="small" @click="editImage(3, $index, row)">
                            编辑</el-button
                          >
                          <el-button
                            type="text"
                            size="small"
                            @click="formData.IconList.splice($index, 1)"
                            >删除
                          </el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-form-item>
                  <h2 id="unicode-">列表页配置</h2>
            <hr />
                 <el-form-item label="背景图：" prop="InviteNewBackground">
                    <custom-upload
                      :height="1624"
                      :width="750"
                      :check="false"
                      :ShowSty="{
                        width: 187,
                        height:406
                      }"
                      fKey="InviteNewBackground"
                      v-model="formData"
                    ></custom-upload>
                    <span
                      class="el-upload__tip"
                      style="
                      color: #f56c6c;
                        background-color: #fef0f0;
                        padding: 10px;
                        border-radius: 4px;
                      "
                      >建议上传图片尺寸为750PX*1624Px的图片</span
                    >
                  </el-form-item>
                  <h2 id="unicode-">商户页配置</h2>
            <hr />
            <el-form-item
                    label="轮播图："
                    prop="BannerList"
                    :rules="[{ validator: validateFourIcon, trigger: 'change' }]"
                  >
                    <el-button type="primary" @click="addImage(4)">添加图片</el-button>
                  </el-form-item>
            <el-form-item label="" prop="ShopBannerList">
                    <el-table :data="formData.ShopBannerList">
                      <!-- <el-table-column prop="title" label="标题"></el-table-column> -->
                      <el-table-column prop="Picture" label="缩略图">
                        <template slot-scope="{ row }">
                          <img :src="formatImgUrl(row.Picture, 0, 0)" style="width: 80px" />
                        </template>
                      </el-table-column>
                      <el-table-column prop="Url" label="打开内容">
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
                            @click="moveUpFuncItem($index, formData.ShopBannerList)"
                          >
                          </el-button>
                          <el-button
                            type="primary"
                            icon="el-icon-bottom"
                            circle
                            :disabled="$index == formData.ShopBannerList.length - 1"
                            @click="moveDownFuncItem($index, formData.ShopBannerList)"
                          ></el-button>
                        </template>
                      </el-table-column>
                      <el-table-column label="操作">
                        <template slot-scope="{ row, $index }">
                          <el-button type="text" size="small" @click="editImage(4, $index, row)">
                            编辑</el-button
                          >
                          <el-button
                            type="text"
                            size="small"
                            @click="formData.ShopBannerList.splice($index, 1)"
                            >删除
                          </el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-form-item>
                  <el-form-item style="margin-top: 20px">
                    <el-button
                      size="medium"
                      type="primary"
                      @click="submitFormData()"
                      >保存
                    </el-button>
                    <el-button
                      size="medium"
                      type="primary"
                      @click="cancelData()"
                      >取消
                    </el-button>
                  </el-form-item> 
                </el-form>
          </div>
        </div>
      </div>
      <el-dialog :visible.sync="dialogVisible" :title="editItemData.dialogTile" v-if="dialogVisible">
        <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">
          <el-form-item label="标题：" prop="Title" style="width: 85%"
                      :rules="[{ required: true, message: '请输入标题', trigger: 'blur' }]"
                       v-if="editItemData.type == 1">
                      <el-input v-model="editItemData.Title"></el-input>
                  </el-form-item>
          <el-form-item label="标题：" prop="Title" style="width: 85%"
                       v-if="editItemData.type == 3">
                      <el-input v-model="editItemData.Title"></el-input>
                  </el-form-item>
                  <el-form-item label="副标题：" prop="SubTitle" style="width: 85%"
                      :rules="[{ required: true, message: '请输入副标题', trigger: 'blur' }]"
                       v-if="editItemData.type == 1">
                      <el-input v-model="editItemData.SubTitle"></el-input>
                  </el-form-item>
  
          <el-form-item
            :label="editItemData.name + '：'"
            prop="Picture"
            :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]"
            v-if="editItemData.type != 1"
          >
            <custom-upload
              :height="editItemData.pictureHeight"
              :width="editItemData.pictureWidth"
              :check="false"
              :ShowSty="{
                width: editItemData.showPictureWidth,
                height: editItemData.showPictureHeight
              }"
              fKey="Picture"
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
            >
            </custom-system>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
            <el-button size="small" @click="dialogVisible = false">取消</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>
    </div>
  </template>
  <script>
  import customUpload from "@/components/customUpload";
  import customSystem from "@/components/custom-system";
  import { formatImgUrl, uploadSuccess } from "@/utils";
  import { mapGetters } from "vuex";
  
  import { getInviteNewConfig, updateInviteNewConfig } from "@/api/xtd-api";
  
  export default {
    components: {
      customUpload,
      customSystem
    },
    data() {
      return {
        formData: {
          BubbleList: [],
          BannerList: [],
          IconList: [],
          ShopBannerList:[],
          InviteNewBackground: "",
        },
        editItemData: {},
        dialogVisible: false,
        loading: true,
      };
    },
    mounted() {
      this.getFormData();
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    methods: {
      moveUpFuncItem(index, data) {
        data[index] = data.splice(index - 1, 1, data[index])[0];
      },
      moveDownFuncItem(index, data) {
        data[index] = data.splice(index + 1, 1, data[index])[0];
      },
      lowerBuoyPictureChange(url) {
        debugger;
        if (!url) {
          this.lowerBuoyImageInfo = {
            width: 164,
            height: 114
          };
        }
        this.getImgSize(this.formatImgUrl(url)).then(res => {
          if (res) {
            this.lowerBuoyImageInfo = res;
          }
        });
      },
      upperBuoyPictureChange(url) {
        if (!url) {
          this.upperBuoyImageInfo = {
            width: 164,
            height: 114
          };
          return;
        }
        this.getImgSize(this.formatImgUrl(url)).then(res => {
          if (res) {
            this.upperBuoyImageInfo = res;
          }
        });
      },
      handleClick(tab, event) {
        var name = tab._props.name;
        this.getFormData(name);
      },
      formatImgUrl(path, width, height) {
        return formatImgUrl(path, width, height);
      },
      validateFourIcon(rule, value, callback) {
        if (value && value.length != 0 && value.length != 3) {
          callback(new Error("只能添加四个图标"));
        } else {
          callback();
        }
      },
      validateTwoIcon(rule, value, callback) {
        if (value && value.length != 0 && value.length != 3) {
          callback(new Error("只能添加四个图标"));
        } else {
          callback();
        }
      },
      addImage(type) {
        var showPictureHeight = 0;
          var showPictureWidth = 0;
          var pictureHeight = 0;
          var pictureWidth = 0;
        if (type == 1) {
           
        } else if (type == 2) {
          var showPictureHeight = 128;
          var showPictureWidth = 375;
          var pictureHeight = 256;
          var pictureWidth = 750;
        } else if (type == 3) {
          var showPictureHeight = 80;
          var showPictureWidth = 80;
          var pictureHeight = 80;
          var pictureWidth = 80;
        }
        else if (type == 4) {
          var showPictureHeight = 193;
          var showPictureWidth = 341;
          var pictureHeight = 387;
          var pictureWidth = 683;
        }
        this.editItemData = _.cloneDeep({
          Title: "",
          SubTitle:"",
          name: "图片",
          Picture: "",
          SystemId: "",
          type: type,
          showPictureHeight: showPictureHeight,
          showPictureWidth: showPictureWidth,
          pictureHeight: pictureHeight,
          pictureWidth: pictureWidth,
          dialogTile: "添加图片",
          index: null
        });
        this.dialogVisible = true;
      },
      editImage(type, index, row) {
        if (type == 1) {
          var showPictureHeight = 0;
          var showPictureWidth = 0;
          var pictureHeight = 0;
          var pictureWidth = 0;
        } else if (type == 2) {
          var showPictureHeight = 128;
          var showPictureWidth = 375;
          var pictureHeight = 256;
          var pictureWidth = 750;
        } else if (type == 3) {
          var showPictureHeight = 80;
          var showPictureWidth = 80;
          var pictureHeight = 80;
          var pictureWidth = 80;
        }
        else if (type == 4) {
          var showPictureHeight = 193;
          var showPictureWidth = 341;
          var pictureHeight = 387;
          var pictureWidth = 683;
        }
        this.editItemData = _.cloneDeep({
          ...row,
          name: "图片",
          type: type,
          showPictureHeight: showPictureHeight,
          showPictureWidth: showPictureWidth,
          pictureHeight: pictureHeight,
          pictureWidth: pictureWidth,
          dialogTile: "添加图片",
          index: index
        });
        this.dialogVisible = true;
      },
      saveEdit() {
        this.$refs.editItemData.validate(async valid => {
          if (valid) {
            debugger
            var sysData = await this.$refs.editSys.getSysfunctionData();
            this.editItemData.Url = sysData.Url || "";
            this.editItemData.SystemId = sysData.SysId;
            this.editItemData.SystemDesc = sysData.ResDesc;
            var icon = {
              Url: this.editItemData.Url,
              Title: this.editItemData.Title,
              SubTitle: this.editItemData.SubTitle,
              SystemId: this.editItemData.SystemId,
              Picture: this.editItemData.Picture,
              SystemDesc: this.editItemData.SystemDesc
            };
            if (this.editItemData.type == 1) {
              var bubbleList = this.formData.BubbleList;
              if (this.editItemData.index != null) {
                bubbleList[this.editItemData.index] = icon;
              } else {
                bubbleList.push(icon);
              }
              this.formData.BubbleList = _.cloneDeep(bubbleList);
              console.log( this.formData.BubbleList)
            } else if (this.editItemData.type == 2) {
              var bannerList = this.formData.BannerList;
              if (this.editItemData.index != null) {
                bannerList[this.editItemData.index] = icon;
              } else {
                bannerList.push(icon);
              }
              this.formData.fourIcon = _.cloneDeep(bannerList);
            } else if (this.editItemData.type == 3) {
              var iconList = this.formData.IconList;
              if (this.editItemData.index != null) {
                iconList[this.editItemData.index] = icon;
              } else {
                iconList.push(icon);
              }
              this.formData.IconList = _.cloneDeep(iconList);
            }
            else if (this.editItemData.type == 4) {
              var shopBannerList = this.formData.ShopBannerList;
              if (this.editItemData.index != null) {
                shopBannerList[this.editItemData.index] = icon;
              } else {
                shopBannerList.push(icon);
              }
              this.formData.ShopBannerList = _.cloneDeep(shopBannerList);
            }
            this.dialogVisible = false;
          }
        });
      },
      async submitFormData() {
        updateInviteNewConfig({...this.formData}).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.getFormData();
                }
              });
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        });
      },
      getFormData() {
        var formData = {
          MallID: this.mallId
        };
        this.loading = true;
        getInviteNewConfig(formData).then(res => {
          if (res.m == 1) {
            this.loading = false;
            if (res.d.bizCode == 1) {
              if (res.d.data ) {
                 this.formData=res.d.data
              }
            } else {
              this.$message.error(res.d.msg);
            }
          } else {
            this.$message.error(res.m);
          }
        });
      },
      getImgSize(url) {
        return new Promise((resolve, reject) => {
          if (url) {
            let imgObj = new Image();
            imgObj.src = url;
            imgObj.onload = () => {
              resolve({
                width: imgObj.width,
                height: imgObj.height
              });
            };
          } else {
            resolve(null);
          }
        });
      }
    }
  };
  </script>
  <style scoped>
  hr {
    height: 1px;
    border: 0;
    background: #e9e9e9;
    margin: 16px 0;
    clear: both;
  }
  </style>
  