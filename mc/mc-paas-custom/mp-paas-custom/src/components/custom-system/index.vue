<template>
  <system ref="editSys" :sysRes="linkConfig" :isEdit="false" :mallID="mallId" :isSelect="false" :rType="rType" :picUrl="picUrl" v-bind="$attrs"></system>
</template>

<script setup>
import { ref, onMounted, defineExpose } from 'vue'
import { GetSysfunctionResList, GetSysfunctionUrlByObj, UpdateSysfunctionRes } from '@/api/sysfunction'
import System from '@/components/System/index.vue'
import store from '@/stores'
const route = useRoute()
const editSys = ref(null)
let mallId = store.getters.mallId
let linkConfig = ref({
  CmsType: 0,
})
let rType = ref()
let picUrl = ref('')
const props = defineProps({
  sysId: {
    type: String,
    default: '',
  },
  rType: {
    type: [Number, String],
    default: 0,
  },
  picUrl: {
    type: String,
    default: '',
  }
})
onMounted(() => {
  if (props.sysId) {
    getSysfunctionResList()
  }
  rType.value = props.rType
  picUrl.value = props.picUrl
})
const getSysfunctionResList = async () => {
  const res = await GetSysfunctionResList({ resIDList: [props.sysId] })
  if (res.data && res.data.length > 0) {
    linkConfig.value = res.data[0]
  }
}
const getSysfunctionUrlByObj = (postdata) => {
  return new Promise((reslove, reject) => {
    //let postdata = this.$refs.editSys.getData();
    GetSysfunctionUrlByObj(postdata)
      .then((res) => {
        if (postdata.CmsType == 0) {
          reslove(res.data || '')
        }
        if (!res.success) {
          reject(res.err)
        }
        reslove(res.data)
      })
      .catch((res) => {
        reject('操作失败')
      })
  })
}
const updateSysfunctionRes = (postdata) => {
  return new Promise((reslove, reject) => {
    // let postdata = this.$refs.editSys.getData();
    UpdateSysfunctionRes({ updateList: [postdata] })
      .then((res) => {
        if (!res.success) {
          reject(res.err)
        }
        reslove(res.data)
      })
      .catch((res) => {
        reject('操作失败')
      })
  })
}
const getData = () => {
  return editSys.value.getData()
}
const getSysfunctionData = () => {
  let postdata = editSys.value.getData()
  postdata.MallID = mallId
  if (postdata.CmsType == 4) {
    return {
      image: postdata.image,
      CmsType: postdata.CmsType,
    }
  }
  return Promise.all([getSysfunctionUrlByObj(postdata), updateSysfunctionRes(postdata)])
    .then((res) => {
      var data1 = res[0],
        data2 = res[1]
      return {
        Url: data1.Url,
        SysId: String(data2[0]),
        ResDesc: postdata.ResDesc,
        CmsType: postdata.CmsType,
      }
    })
    .catch((res) => {
      ElMessage({
        type: 'error',
        message: '获取链接失败',
      })
    })
}
const getSysfunctionDataUrl = async () => {
  let postdata = editSys.value.getData()
  postdata.MallID = mallId
  if (postdata.CmsType == 4) {
    return {
      image: postdata.image,
      CmsType: postdata.CmsType,
    }
  }
  let res = await GetSysfunctionUrlByObj(postdata)
  let sysData = { ResDesc: postdata.ResDesc, CmsType: postdata.CmsType }
  sysData.Url = res.data ? res.data.Url : ''
  return sysData
}

defineExpose({
  getSysfunctionDataUrl,
  getSysfunctionData,
  getData,
  editSys
})
</script>
<style scoped>
.el-date-editor--datetimerange.el-input,
.el-date-editor--datetimerange.el-input__inner {
  width: 370px;
}
</style>
