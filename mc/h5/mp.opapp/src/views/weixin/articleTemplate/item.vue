<template>
  <div class="weixinItem" :id="'temp-' + item.id" :class="{ showshadow: item?.id === selectedItem?.id }" @click="selectItem">
    <div class="picks_container">
      <ul class="editList">
        <li v-for="(articleItem, index) in item.articleList">
          <div :class="['first', index == 0 ? '' : 'editModel']">
            <div class="photo">
              <img :src="articleItem.thumbFull" />
            </div>
            <h4 data-category="1" data-type="1" data-id="0" class="photo_bottom">{{ articleItem.title }}</h4>
            <input type="hidden" name="hidWebImg" value="" autocomplete="off" />
          </div>
        </li>
      </ul>
      <div class="btns-control" v-if="!props.isview">
        <div class="publish-status-info"></div>
        <el-button :icon="Delete" type="info" @click="onDel()">删除</el-button>
      </div>
    </div>
    <template v-if="props.ismask">
      <div class="mask" @click="selectItem()"></div>
      <span class="selectedRight"></span>
    </template>
  </div>
</template>

<script setup lang="ts">
import { defineEmits, computed, ref } from 'vue'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh } from '@element-plus/icons-vue'
import { del } from '@/api/weixin/articleTemplate'

const props = defineProps(['ismask', 'isview', 'item', 'selectedItem'])
const item = props.item
const selectedItem = computed(() => props.selectedItem)

const emit = defineEmits(['selectItem', 'refreshFromSub'])
const selectItem = () => {
  emit('selectItem', item)
}

const onDel = async () => {
  ElMessageBox.confirm(`确定删除该记录吗？`, '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(doDel)
    .catch(() => {})
}
const doDel = async () => {
  del(item.mallId, item.id)
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success(`删除成功`)
      } else {
        ElMessage.error(`删除失败，详情：` + res.msg)
      }
    })
    .catch((err) => {
      ElMessage.error(`删除失败，详情：` + err)
    })
    .finally(() => {
      emit('refreshFromSub')
    })
}
</script>

<style lang="scss">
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
// .tooltips {
// }
// .editList li {
// }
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
.selectedRight {
  display: none;
  position: absolute;
  top: 50%;
  left: 50%;
  z-index: 9999;
  width: 100px;
  height: 100px;
  margin: -50px 0 0 -50px;
  background: url('https://mp-t.mallcoo.cn/assets/img/selectedRight.png') no-repeat;
  cursor: pointer;
}
.mask {
  display: none;
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  filter: alpha(opacity = 75);
  -moz-opacity: 0.75;
  -khtml-opacity: 0.75;
  opacity: 0.75;
  background-color: #000;
  z-index: 9998;
}
.weixinItem {
  position: relative;
}
.weixinItem:hover {
  .selectedRight,
  .mask {
    display: block;
  }
}
.showshadow {
  .selectedRight,
  .mask {
    display: block;
  }
}
</style>
