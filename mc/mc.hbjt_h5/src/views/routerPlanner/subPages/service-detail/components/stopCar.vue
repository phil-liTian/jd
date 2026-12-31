<template>

    <div class="stop">
        <title-sm title="停车" :id="ServiceFacilities.STOPCAR"/>
        <div class="content">
            <div class="title">共<span>{{ info.totalPark }}</span>个</div>
            <div class="list">
                <template v-for="(item,idx) in stopCarData" :key="idx">
                    <div class="item" v-if="item.isShow(info)"
                    :style="{'background-image': `linear-gradient(270deg, ${item.bgColor[0]} 0%, ${item.bgColor[1]} 100%`} ">
                        <div class="left" :style="{'background-image': `linear-gradient(90deg, ${item.btnColor[0]} 0%, ${item.btnColor[1]} 100%)`}">{{ item.name }}</div>
                        <div class="right">
                            <template  v-for="(child,index) in item.children" :key="index">
                                <div class="right-item" v-if="info[child.value] > 0">
                                    <span>{{ child.label}}</span>
                                    <jt-tag color="white" border borderColor="#D8D8D8" background="transparent">{{info[child.value]}}个</jt-tag>
                                </div>
                            </template>
                        </div>
                    </div>
                </template>

            </div>
        </div>
    </div>
</template>

<script setup>
import titleSm from './title-sm.vue'
import { ref } from 'vue'
import {isEmpty} from '@u/index'
import {ServiceFacilities} from '../data.config'
defineOptions({
    name: 'stop-car'
});
defineProps({
    info: {
        type: Object,
        default: () => {}
    }
})
const stopCarData = ref(
    [
        {
            name: '乘用',
            btnColor: ['#2DC8AD', '#049C82'],
            bgColor: ['rgba(226,250,246,0.00)', '#E2FAF6'],
            isShow:(info)=>{
                return !isEmpty(info.smallCarPark)
            },
            children: [{
                label: '小车停车位',
                subLabel:'有小车位',
                value: 'smallCarPark'
            }]
        },
        {
            name: '货车',
            btnColor: ['#5B8ED5', '#1160CE'],
            bgColor: ['rgba(233,241,252,0.00)', '#E9F1FC'],
            isShow:(info)=>{
                return !(isEmpty(info.smallTruckPark) && isEmpty(info.bigTruckPark) && isEmpty(info.overlengthTruckPark) && isEmpty(info.dangerousChemicalPark))
            },
            children: [{
                label: '小货车停车位',
                subLabel:'有小货车位',
                value: 'smallTruckPark'
            },
            {
                label: '大货车停车位',
                subLabel:'有大货车位',
                value: 'bigTruckPark'
            },
            {
                label: '超长货车停车位',
                subLabel:'有超长货车位',
                value: 'overlengthTruckPark'
            },
            {
                label: '危化品停车位',
                subLabel:'有危险品车位',
                value: 'dangerousChemicalPark'
            }]
        },
        {
            name: '客车',
            btnColor: ['#9F69CC', '#8149C1'],
            bgColor: ['rgba(255,255,255,0.00)', '#F8EFFF'],
            isShow:(info)=>{
                return !(isEmpty(info.coachPark) && isEmpty(info.rvCampPark))
            },
            children: [{
                label: '客车停车位',
                subLabel:'有客车位',
                value: 'coachPark'
            },
            {
                label: '房车营地停车位',
                subLabel:'有房车营地车位',
                value: 'rvCampPark'
            }]
        },
        {
            name: '特殊',
            btnColor: ['#A1B0C4', '#53657C'],
            bgColor: ['rgba(235,235,235,0.00)', '#F5F5F5'],
            isShow:(info)=>{
                return !(isEmpty(info.livestockPark) && isEmpty(info.accessPark))
            },
            children: [{
                label: '牲畜停车位',
                subLabel:'有牲畜车位',
                value: 'livestockPark'
            },
            {
                label: '无障碍停车位',
                subLabel:'有无障碍车位',
                value: 'accessPark'
            }]
        }
    ]
)
</script>
<style lang="less" scoped>
.stop {
    width: 100%;
    margin-top: 32px;
}

.content {
    padding: 32px;
    background-color: #fff;
    .title{
        font-size: 32px;
        color: #191919;
        text-align: left;
        line-height: 46px;
        font-weight: 500;
        span{
            margin: 0 10px;
        }
    }
    .list {
        margin-top: 24px;
        gap: 16px;
        display: flex;
        flex-direction: column;

        .item {
            border-radius: 10px;
            padding: 18px;
            display: flex;
            align-items: center;

            .left {

                border-radius: 8px;
                padding: 4px;
                flex-shrink: 0;
                font-size: 24px;
                color: #fff;
            }

            .right {
                flex: 1;
                margin-left: 18px;
                display: flex;
                justify-content: space-between;
                flex-wrap: wrap;
                gap: 24px;

                .right-item {
                    display: flex;
                    align-items: center;
                    font-size: 26px;
                    color: #191919;
                    font-weight: 400;

                    span:nth-child(1) {
                        margin-right: 6px;
                    }
                }
            }
        }
    }
}
</style>