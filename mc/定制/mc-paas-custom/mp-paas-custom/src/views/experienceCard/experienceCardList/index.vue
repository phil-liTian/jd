<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box content" v-if="!loading">
            <div class="head_title">会员体验卡发放活动</div>
            <el-tabs v-model="activeName" @tab-click="handleClick">
                <el-tab-pane label="活动管理" name="activity">
                    <activity-list></activity-list>
                </el-tab-pane>
                <el-tab-pane label="兑换记录" name="history" v-if="checkPermission('experienceCardExchangeView')">
                    <history-list ref="historyRef"></history-list>
                </el-tab-pane>
            </el-tabs>
        </div>
    </div>
</template>
<script setup lang="ts">
import activityList from '../components/list/index.vue'
import historyList from '../components/history/index.vue'
import  { ref } from 'vue'
const loading = ref(false)
const activeName = ref('activity')
const historyRef = ref<any>(null)
const handleClick = (v)=>{
    const {index} = v
    if(index ==='1'){
        historyRef.value.getData()
    }
}
</script>
<style scoped lang="scss">
.app-container {
    margin-left: 0;
}

.head_title {
    font-size: 18px;
    margin-bottom: 10px;
    // color: rgb(102, 102, 102);
    // font-weight: 600;
}
.content{
    padding: 20px;
}
</style>