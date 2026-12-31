<!--
 * @Author: phil
 * @Date: 2025-05-26 17:10:57
-->
<template>
  <div class="location">
    <el-input v-model="lng" :formatter="formatterLng" placeholder="请输入经度 (-180 到 180)" />
    <el-input v-model="lat" :formatter="formatterLat" placeholder="请输入纬度 (-90 到 90)" />

    <jt-button type="primary" @click="showMap = true"> 设置地图坐标 </jt-button>
  </div>

  <jt-dialog v-model:show="showMap" title="设置地图坐标" @ok="handleConfirm">
    <div class="input-view">
      <el-autocomplete v-model="keyword" placeholder="请输入地点" :fetch-suggestions="getDataList" @select="handleSelect" />
      <jt-button type="primary" @click="handleSelect"> 搜索 </jt-button>
    </div>
    <div class="control-view">
      <jt-button v-for="btn in controlBtns" :key="btn.value" round size="small" @click="setZoom(btn.value)">
        {{ btn.label }}
      </jt-button>
    </div>
    <div id="map-container" style="width: 100%; height: 500px" />
  </jt-dialog>
</template>

<script setup>
import { ref, watch } from 'vue'
import hbjtRequest from '@/api/hbjt'
/*  global TMap */
const emits = defineEmits(['update:latitude', 'update:longitude', 'confirm'])
const props = defineProps({
  latitude: {
    type: String,
    default: '',
  },
  longitude: {
    type: String,
    default: '',
  },
})
const showMap = ref(false)
const keyword = ref('')
const addressList = ref([])

let map, markerLayer
let prevKeyword = ''

const ZoomObj = {
  minZoom: 1,
  maxZoom: 16,
  defaultZoom: 10,
}
const lat = defineModel('latitude')
const lng = defineModel('longitude')

const controlBtns = [
  { label: '缩小至最小', value: 'minZoom' },
  { label: '还原', value: 'defaultZoom' },
  { label: '放大至最大', value: 'maxZoom' },
]

const getDataList = async (str, cb) => {
  if (str === prevKeyword) {
    cb(addressList.value)
    return
  }

  const res = await hbjtRequest.requestGetLbsMapSuggestion({
    keyword: str,
  })
  prevKeyword = str
  addressList.value = res.map((item) => {
    return {
      value: item.title,
      label: item.title,
      location: item.location,
    }
  })
  cb(addressList.value)
}

const setZoom = (zoom) => {
  map.setZoom(ZoomObj[zoom])
}

const handleSelect = (item) => {
  const { lat: latitude, lng: longitude } = item.location
  lat.value = latitude.toFixed(6)
  lng.value = longitude.toFixed(6)

  let position = new TMap.LatLng(latitude, longitude)

  markerLayer.updateGeometries([
    {
      id: 'marker-layer',
      position,
    },
  ])

  map.setCenter(position)
}

const initMap = () => {
  const center = new TMap.LatLng(props.latitude || 30.593098, props.longitude || 114.305392) // 设置中心点坐标
  lat.value = center.getLat().toFixed(6)
  lng.value = center.getLng().toFixed(6)
  keyword.value = '武汉市'
  map = new TMap.Map('map-container', {
    center: center,
    zoom: ZoomObj.defaultZoom,
    // scaleControl: true,
    // scaleControlOptions: {
    //   //设置控件位置相对右下角对齐，向左排列
    //   position: qq.maps.ControlPosition.BOTTOM_RIGHT,
    // },
  })

  map.removeControl(TMap.constants.DEFAULT_CONTROL_ID.ZOOM)
  map.removeControl(TMap.constants.DEFAULT_CONTROL_ID.ROTATION)

  let control = map.getControl(TMap.constants.DEFAULT_CONTROL_ID.SCALE)
  control.setPosition(TMap.constants.CONTROL_POSITION.TOP_LEFT)
  map.addControl(control)
  markerLayer = new TMap.MultiMarker({
    id: 'marker-layer',
    map: map,
  })

  markerLayer.add([
    {
      id: 'marker-layer',
      position: center,
    },
  ])

  map.on('click', function (evt) {
    lat.value = evt.latLng.getLat().toFixed(6)
    lng.value = evt.latLng.getLng().toFixed(6)
    keyword.value = evt?.poi?.name || ''
    markerLayer.updateGeometries([
      {
        id: 'marker-layer',
        position: evt.latLng,
      },
    ])
  })
}

watch(
  () => showMap.value,
  (newVal) => {
    if (newVal && !map) {
      setTimeout(() => {
        initMap()
      }, 200)
    }
  }
)

const handleConfirm = () => {
  showMap.value = false
  emits('confirm', { lat: lat.value, lng: lng.value, keyword: keyword.value })
}

const formatterLng = (val) => {
  let res = val.replace(/[^\d.-]/g, '').replace(/(\..*)\./g, '$1')

  return res > 180 ? 180 : res < -180 ? -180 : res
}

const formatterLat = (val) => {
  let res = val.replace(/[^\d.-]/g, '').replace(/(\..*)\./g, '$1')
  return res > 90 ? 90 : res < -90 ? -90 : res
}
</script>

<style scoped lang="scss">
.location {
  display: flex;

  .el-input {
    width: 200px;
    margin-right: 10px;
  }
}

.jt-dialog {
  position: relative;
  .control-view {
    position: absolute;
    top: 50px;
    right: 10px;
    z-index: 9999;
  }
  .input-view {
    display: flex;
    margin-bottom: 10px;
    width: 500px;

    .jt-button {
      margin-left: 10px;
    }
  }
}
</style>
