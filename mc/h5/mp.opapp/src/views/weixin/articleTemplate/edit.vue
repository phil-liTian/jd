<template>
  <div class="a_mian">
    <div class="a_l">
      <div class="picks_container" id="pickslist">
        <ul class="editList">
          <li v-for="(item, index) in form.articleList">
            <div class="first editModel">
              <div class="photo">
                <img :src="item.fullPath" />
              </div>
              <h4 class="photo_bottom">{{ item.title }}</h4>
              <div class="item_mask">
                <el-button type="info" :icon="Edit" @click="onEditItem(index)">编辑</el-button>
                <el-button type="info" :icon="Delete" v-if="index > 0" @click="onDelItem(index)">删除</el-button>
              </div>
            </div>
          </li>
        </ul>
        <div class="add-btn" @click="onAddItem">+</div>
      </div>
    </div>

    <div class="a_r" v-for="(item, i) in form.articleList" :key="i" v-show="i === index">
      <el-form ref="ruleFormRef" :model="form.articleList[i]" :rules="rules" label-width="120px">
        <el-form-item label="标题" prop="title">
          <el-input v-model="form.articleList[i].title" />
        </el-form-item>
        <el-form-item label="摘要" prop="abstract" v-if="index == 0">
          <el-input v-model="form.articleList[i].abstract" type="textarea" />
        </el-form-item>
        <el-form-item label="封面" prop="thumb">
          <el-upload
            class="upload-demo"
            action="#"
            :limit="1"
            :before-upload="hanldeBeforeContractFiles"
            :http-request="handleSuccessContractFiles"
            :show-file-list="false"
          >
            <div>
              <img class="up_img" :src="form.articleList[i].fullPath" alt="" />
            </div>
            <el-button type="primary" size="default">上传</el-button>
            <template #tip>
              <div class="row_list">
                <div class="row_list_tip">请上传不超过 900PX*383PX，大小在 2MB 以内的图片。建议尺寸900PX*383PX。 仅支持png/jpg/jpeg/gif格式</div>
              </div>
            </template>
          </el-upload>
        </el-form-item>
        <Mpsys :mallId="mallId" ref="mpsysRef" v-model:sysData="form.articleList[i].sysData" @change="sysChange($event, i)" />
      </el-form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import type, { ElMessage, ElMessageBox, ElLoading, UploadProps } from 'element-plus'
import { Edit, Delete } from '@element-plus/icons-vue'
import { uploadSuccess } from '@/utils/img'
import Mpsys from '@/components/mpsys/index.vue'
import noImage from '@/assets/images/noimage.jpg'

const route = useRoute()
const mallId = route.query.mallID
const form: any = ref({
  mallId: mallId,
  articleList: [{ title: '', thumb: '', abstract: '', fullPath: noImage, type: '1', link: '', sysyFunc: '', sysData: {} }],
})
const index: any = ref(0)
const ruleFormRef = ref('')
const rules = {
  title: [{ required: true, message: '请输入标题', trigger: 'blur' }],
  thumb: [{ required: true, message: '请上传图片', trigger: 'blur' }],
}
const mpsysRef = ref(null)
const getNewForm = () => {
  console.log(form.value.articleList)
  // mpsysRef.value.getFormData()
  return form.value
}
const sysChange = (val, i) => {
  if (val.type === '1' && val.listType && val.listType3) {
    form.value.articleList[i].fullPath = val.listType3ImgPreview
    form.value.articleList[i].thumb = val.listType3Img
    form.value.articleList[i].title = val.listType3
  }
}
defineExpose({ getNewForm })

const onAddItem = () => {
  form.value.articleList.push({ title: '编辑', thumb: '', fullPath: noImage })
  index.value = form.value.articleList.length - 1
}
const onEditItem = (i: any) => {
  index.value = i
}
const onDelItem = (i: any) => {
  ElMessageBox.confirm('确认要删除吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(() => {
      doDelItem(i)
    })
    .catch(() => {})
}
const doDelItem = (i: any) => {
  form.value.articleList.splice(i, 1)
  if (index.value >= form.value.articleList.length) {
    index.value = form.value.articleList.length - 1
  }
}

const hanldeBeforeContractFiles = () => {}
const handleSuccessContractFiles = async (obj: any) => {
  try {
    let res = await uploadSuccess(obj, { size: 2 })
    console.log(res)
    let item = form.value.articleList[index.value]
    item.thumb = res.path
    item.fullPath = res.fullPath || noImage
  } catch (err) {
    ElMessageBox.alert(err)
  }
  return false
}
</script>

<style lang="scss">
h4 {
  font-weight: 300;
}
.a_mian {
  display: flex;
}
.a_r {
  width: 500px;
  .row_list_tip {
    font-size: 13px;
    line-height: 1;
    font-weight: 400;
  }
  .up_img {
    width: 240px;
  }
}
.picks_container {
  display: inline-block;
  width: 320px;
  border: 1px #35aa47 solid;
  margin: 5px 8px;
  vertical-align: top;
  position: relative;
}
.picks_container .first {
  margin: 10px;
  position: relative;
}
.picks_container .photo {
  width: 300px;
  height: 160px;
  overflow: hidden;
}
.picks_container .photo img {
  width: 300px;
}
.picks_container .first h4 {
  width: 100%;
  height: 30px;
  bottom: 0;
  position: absolute;
  font-size: 14px;
  line-height: 18px;
  padding: 5px;
  background-color: #000;
  opacity: 0.4;
  color: #fff;
  margin-bottom: 0;
}
.picks_container .item_mask {
  background-color: #d3d3d3;
  opacity: 0.8;
  width: 100%;
  height: 100%;
  top: 0;
  left: 0;
  text-align: center;
  vertical-align: middle;
  position: absolute;
  line-height: 160px;
  display: none;
}
.picks_container .item_mask a {
  overflow: hidden;
  vertical-align: middle;
}
.picks_container .item_add {
  border-top: 1px solid #35aa47;
  padding: 10px;
  width: 100%;
  height: 100px;
  text-align: center;
  line-height: 72px;
}
.picks_container .item_add a {
  display: block;
  border-radius: 5px;
  -moz-border-radius: 5px;
  -webkit-border-radius: 5px;
  border: 3px dotted #b8b8b8;
  height: 72px;
}
.picks_container .item_container {
  border-top: 1px solid #35aa47;
  padding: 10px;
  width: 100%;
  height: 100px;
  position: relative;
}
.picks_container .item_container .item_mask {
  line-height: 90px;
}
.picks_container h4 {
  padding: 5px;
  margin-top: 0;
}
.picks_container .img_right {
  float: right;
  width: 80px;
  height: 80px;
  overflow: hidden;
}
.picks_container .img_right img {
  width: 80px;
}
.tooltips {
}

.editList li {
}
.editList li:first-child .editModel .photo {
  width: 300px;
  height: 160px;
  overflow: hidden;
}
.editList li:first-child .editModel h4 {
  width: 100%;
  height: 30px;
  bottom: 0px;
  position: absolute;
  font-size: 14px;
  line-height: 18px;
  padding: 5px;
  background-color: black;
  opacity: 0.4;
  color: #ffffff;
  margin-bottom: 0px;
}
.editModel {
  overflow: hidden;
  zoom: 1;
}
.editModel .photo {
  float: right;
  width: 78px;
  height: 78px;
  overflow: hidden;
}
.editModel .photo img {
  width: 100%;
  height: 100%;
}
.editModel h4.photo_bottom {
  height: 78px;
  line-height: 50px;
  background: none;
  color: #333;
  opacity: 1;
}
.editModel .item_mask {
  line-height: 78px;
  cursor: pointer;
}
.editModel:hover .item_mask {
  display: block;
}
ul,
li {
  list-style: none;
  padding: 0;
  margin: 0;
}
.editList {
  border-top: 1px solid #ccc;
}
.editList li {
  border-bottom: 1px solid #ccc;
}
.add-btn {
  display: block;
  height: 60px;
  line-height: 54px;
  border: 2px dotted #d9dadc;
  font-size: 40px;
  font-weight: 900;
  text-align: center;
  margin: 20px 14px;
  color: #ccc;
}
.add-btn:hover {
  border-color: #999;
  text-decoration: none;
  color: #333;
  cursor: pointer;
}

.weixinItem {
  display: inline-block;
}
.btns-control {
  padding: 10px;
  text-align: center;
}
.btns-control a {
  margin: 0 10px;
}
.select2 {
  cursor: pointer;
}
.badge-success {
  border-radius: 0 !important;
  background: #3cc051;
}
.badge-default,
.badge-danger,
.badge-warning {
  border-radius: 0 !important;
}

.picks_container .item_mask {
  background: rgba(0, 0, 0, 0.8);
}
.picks_container .item_mask a {
  color: #fff;
  display: inline-block;
  padding: 5px 10px;
  border: 1px solid #eee;
}
.picks_container .item_mask a:hover {
  background-color: rgba(255, 255, 255, 0.3);
}
</style>
