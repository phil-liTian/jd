<template>
    <transition name="slide-up">
        <div class="del-point" v-if="show">
            <div class="head">
                <div class="tag">途径{{ info.index }}</div>
                <div class="texts">
                    <div class="title">{{ title }}</div>
                    <div class="sub-title">
                        <span>距起点 {{ info.distance /1000 }} km</span>
                        <span>{{ transfromTime }}</span>
                    </div>
                </div>
                <jt-icon class="icon" name="icon-guanbibeifen" color="#191919" @click="cancel"/>
            </div>
            <view class="active">
                <jt-btn color="#FF3B30" backgroundColor="#F2F2F2" isround class="btn" @click="delPoint">删除途径点</jt-btn>
            </view>
        </div>
    </transition>
</template>

<script setup>
import { onBeforeUnmount, ref,computed} from 'vue'
import eventBus from '@u/eventBus'
import { useAppStoreWithOut } from '@s/modules/app';
const emits = defineEmits(['delPoint'])
const store = useAppStoreWithOut();

const show = ref(false)
const info = ref({})
const title = ref('')
const subscribeEvent = ()=>{
    eventBus.on('infoWindow',infoCB)
}
const transfromTime = computed(()=>{
    return formatMinutes(info.value.duration)
})
const infoCB = (res)=>{
    show.value = true
    info.value = res
    title.value = store.getWayPoint[res.index]?.text || ''
}
// 时间转换
const formatMinutes = (minute)=>{
  const h = Math.floor(minute / 60)
  const m = minute % 60
  if (h > 0) {
    return `${h}小时${m}分`
  }
  return `${m}分`
}
const cancel = ()=>{
    show.value = false
}
const delPoint = ()=>{
    eventBus.emit('del-point',info.value.index) // 通知 组件删除对应数据
    emits('delPoint')
    cancel()
}
subscribeEvent()
onBeforeUnmount(()=>{
    eventBus.off('infoWindow',infoCB)
})
</script>

<style lang="less">

.del-point{
    background: #FFFFFF;
    border-radius: 24px 24px 0 0;
    height: 350px;
    width: 100%;
    padding: 40px 32px 0 32px;
    position: fixed;
    bottom: 0;
    left: 0;
    z-index:9999;

    .head{
        display: flex;
        align-items: flex-start;
        .tag{
            background: #1C58A2;
            border-radius: 8.8px;
            padding: 3px 10px;
            font-size: 24px;
            color: #FFFFFF;
            text-align: left;
            line-height: 34px;
            font-weight: 500;
            flex-shrink: 0;
        }
        .icon{
            flex-shrink: 0;
        }
        .texts{
            flex: 1;
            margin: 0 24px;
            .title{
                font-size: 34px;
                color: #191919;
                font-weight: 600;
            }
            .sub-title{
                margin-top: 8px;
                span{
                    font-size: 26px;
                    color: #191919;
                    text-align: left;
                    line-height: 38px;
                    font-weight: 400;
                }
                span:nth-child(2):before{
                    content: '';
                    width: 2px;
                    height: 24px;
                    background: #E4E4E6;
                    margin: 0 16px;
                    display: inline-block;
                }
            }
        }
    }
    .active{
        display: flex;
        justify-content: center;
        margin-top: 40px;
    }
    .btn{
        padding: 20px 48px;
        margin: auto 0;
    }
}
.slide-up-enter-active, .slide-up-leave-active {
    transition: transform 0.3s cubic-bezier(.4,0,.2,1), opacity 0.3s;
}
.slide-up-enter-from, .slide-up-leave-to {
    transform: translateY(100%);
    opacity: 0;
}
.slide-up-enter-to, .slide-up-leave-from {
    transform: translateY(0);
    opacity: 1;
}
</style>