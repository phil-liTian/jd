<template>
    <div class="jt-popup" v-if="mountState">
        <transition name="popup-fade">
            <div v-if="show" class="overlay" @click="closeOnClickOverlay"></div>
        </transition>
        <transition :name="`popup-slide-${position}`">
            <div
                v-if="show"
                :class="['content', position, round ? position + '-radius' : '']"
                :style="{ background: props.backgroundColor, ...style }"
            >
				<div class="header">
					<div class="title" v-if="title">{{ title }}</div>
					<jt-icon customClass="icon" name="icon-guanbibeifen" color="#1A1A1A" size="xl" @click="show=false"></jt-icon>
				</div>
                <slot></slot>
            </div>
        </transition>
    </div>
</template>

<script setup>
import { ref, nextTick } from 'vue';
import { onBeforeRouteLeave } from 'vue-router';

defineOptions({ name: 'JtPopup' });
const show = defineModel('show');
const mountState = ref(true);
const props = defineProps({
    position: { 
		type: String, 
		default: 'top' 
	},
    duration: { 
		type: String, 
		default: '.5s' 
	},
    round: { 
		type: Boolean, 
		default: false 
	},
    closeOnClickOverlay: { 
		type: Boolean, 
		default: true 
	},
    style: { 
		type: Object, 
		default: () => ({}) 
	},
    backgroundColor: { 
		type: String, 
		default: '#F2F2F2' 
	},
	title:{
		type: String, 
		default: '' 
	},
	close:{
		type: Boolean, 
		default: true 
	},
	
});

const closeOnClickOverlay = () => {
    if (props.closeOnClickOverlay) show.value = false;
};

onBeforeRouteLeave(async () => {
    mountState.value = false;
    await nextTick();
});
</script>

<style scoped lang="less">
.jt-popup {
    overflow: hidden !important;
    .overlay {
        background: rgba(0, 0, 0, 0.75);
        width: 100vw;
        height: 100vh;
        position: fixed;
        top: 0;
        left: 0;
        z-index: 1000;
    }
    .content {
        position: fixed;
        background: v-bind('props.backgroundColor');
        padding: 32px;
        transition: v-bind('props.duration');
        overflow-y: auto;
        z-index: 1001;
		.header{
			position: relative;
			.title{
				font-size: 30px;
				color: #191919;
				text-align: center;
				font-weight: 500;
			}
			.icon{
				position: absolute;
				left: 0;
				top: 0;
			}
		}
    }
    .top {
        top: 0; 
        left: 0; 
        width: 100vw;
        max-height: 90vh;
    }
    .top-radius { border-radius: 0 0 16px 16px; }
    .bottom {
        bottom: 0; 
        left: 0; 
        width: 100vw;
        max-height: 90vh;
    }
    .bottom-radius { border-radius: 16px 16px 0 0; }
    .left {
        top: 0; 
        left: 0; 
        height: 100vh;
        max-width: 90vw;
    }
    .left-radius { border-radius: 0 16px 16px 0; }
    .right {
        top: 0; 
        right: 0; 
        height: 100vh;
        max-width: 90vw;
    }
    .right-radius { border-radius: 16px 0 0 16px; }
}

/* 遮罩淡入淡出 */
.popup-fade-enter-active,
.popup-fade-leave-active {
    transition: opacity 0.5s;
}
.popup-fade-enter-from,
.popup-fade-leave-to {
    opacity: 0;
}
.popup-fade-enter-to,
.popup-fade-leave-from {
    opacity: 1;
}

/* 内容滑动动画 */
.popup-slide-top-enter-active,
.popup-slide-top-leave-active {
    transition: transform 0.5s;
}
.popup-slide-top-enter-from,
.popup-slide-top-leave-to {
    transform: translateY(-100%);
}
.popup-slide-top-enter-to,
.popup-slide-top-leave-from {
    transform: translateY(0);
}



.popup-slide-bottom-enter-active,
.popup-slide-bottom-leave-active {
    transition: transform 0.5s;
}
.popup-slide-bottom-enter-from,
.popup-slide-bottom-leave-to {
    transform: translateY(100%);
}
.popup-slide-bottom-enter-to,
.popup-slide-bottom-leave-from {
    transform: translateY(0);
}



.popup-slide-left-enter-active,
.popup-slide-left-leave-active {
    transition: transform 0.5s;
}
.popup-slide-left-enter-from,
.popup-slide-left-leave-to {
    transform: translateX(-100%);
}
.popup-slide-left-enter-to,
.popup-slide-left-leave-from {
    transform: translateX(0);
}



.popup-slide-right-enter-active,
.popup-slide-right-leave-active {
    transition: transform 0.5s;
}
.popup-slide-right-enter-from,
.popup-slide-right-leave-to {
    transform: translateX(100%);
}
.popup-slide-right-enter-to,
.popup-slide-right-leave-from {
    transform: translateX(0);
}
</style>