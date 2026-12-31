<template>
	<div class="point-box">
		<div class="top">
			<div class="list-box">
				<div class="list" ref="listRef">
					<template v-for="(i, idx) in posList" :key="i.id">
						<div class="item">
							<div class="left">
								<div
									class="circle"
									:style="{ 'background-color': listIconColor(idx) }"
								>
									<span
										v-show="posList.length >= 4 && idx < posList.length - 1"
									>
										{{ idx }}
									</span>
								</div>
							</div>
							<div class="right">
								<jt-input
									v-model:value="i.text"
									allowClear
									:placeholder="placeholderText(idx)"
									plain
									@clear="clearInput(idx)"
									@change="(val) => inputChange(val, idx)"
									@enter="(val) => inputEnter(val, idx)"
									@compositionstart="compositionstart(idx)"
									@compositionend="(val) => compositionend(val, idx)"
								/>
								<jt-icon name="icon-a-15pxbeifen1" class="draggable-icon" color="#D8D8D8" />
							</div>
						</div>
					</template>
				</div>
				<div class="icons">
					<template v-for="(i, idx) in posList" :key="idx">
						<div
							class="item-icon flexCenter"
							v-if="posList.length > 2"
							@click="posList.splice(idx, 1)"
						>
							<jt-icon name="icon-guanbibeifen" color="#5b5b5b" />
						</div>
					</template>
				</div>
			</div>
			<div class="bottom">
				<div class="left">
					<div class="left-add-icon" @click="addList">
						<jt-icon name="icon-mianbeifen" color="#1C58A2" />
					</div>
					<div class="texts">
						<div @click="addList">添加途经点</div>
						<div>
							可再添加<span>{{ remaining }}</span
							>个
						</div>
					</div>
				</div>
				<div class="right">
					<jt-btn isround @click="onSuccess"> 完成 </jt-btn>
				</div>
			</div>
		</div>
		<!-- 联想部分 -->
		<div class="associate" v-show="associateList.length > 0">
			<template v-for="i in associateList" :key="i.id">
				<div class="item-address" @click="selectedItem(i)">
					<div class="icon">
						<jt-icon name="icon-huaban" color="#D8D8D8" />
					</div>
					<div class="address">
						<div class="title">{{ i.title }}</div>
						<div class="info">{{ i.address }}</div>
					</div>
				</div>
			</template>
		</div>
	</div>
</template>

<script setup>
import { computed, reactive, toRefs, useTemplateRef } from 'vue';
import { useDraggable } from 'vue-draggable-plus';
import showToast from '@h/components/JtToast/showToast';
import { useAppStoreWithOut } from '@s/modules/app';
import { debounce } from '@u/index';
import http from '@a/routePlan';
import { onBeforeRouteLeave } from 'vue-router';
import { useGo } from '@h/web/usePage';
defineOptions({
	name: 'passingPoint'
});
let composition = false; // 输入法状态
let retention = false; //时候触发挽留
const store = useAppStoreWithOut();
const listRef = useTemplateRef('listRef');
const remaining = computed(() => {
	return 17 - posList.value.length;
});
const { go } = useGo();

const state = reactive({
	posList: [],
	associateList: []
});
const { posList, associateList } = toRefs(state);
let currentInputIndex = null;
posList.value = JSON.parse(JSON.stringify(store.getWayPoint));
if (posList.value.length > 0) {
	const idx = posList.value.length - 1;
	if (!posList.value[idx].lat && !posList.value[idx].lng)
		posList.value[idx].text = '';
	if (!posList.value[0].lat && !posList.value[0].lng)
		posList.value[0].text = '';
}
//添加途经点
const addList = () => {
	if (posList.value.length >= 17) return;
	const leg = posList.value.length - 1;
	const id = Math.round(Math.random() * 100);
	posList.value.splice(leg, 0, {
		text: '',
		id: id,
		lng: '', //经度
		lat: '' //纬度
	});
};
//处理input框的placeholder内容
const placeholderText = (idx) => {
	let text = '';
	if (idx === 0) {
		text = '输入起点';
	} else if (idx === posList.value.length - 1) {
		text = '输入终点';
	} else {
		text = '输入途径点 ' + idx;
	}
	return text;
};
//处理 颜色 色值
const listIconColor = (idx) => {
	let color = '#1C58A2'; //深蓝
	if (idx === posList.value.length - 1) {
		color = '#FF3B30'; //橘色
	} else if (idx > 0 && idx !== posList.value.length - 1) {
		color = '#E4E4E6'; //灰色
	}
	return color;
};
//清除输入框
const clearInput = (idx) => {
	posList.value[idx].text = '';
	posList.value[idx].lng = '';
	posList.value[idx].lat = '';
	associateList.value.length = 0;
	currentInputIndex = null;
};
//拖拽移动
useDraggable(listRef, posList, {
	animation: 150,
	ghostClass: 'ghost',
	handle:'.draggable-icon'
});

//请求联想数据
const getFilterData = async (value, idx) => {
	if (composition) return;
	const data = await http.requestGetSuggestionList({ keyword: value });
	associateList.value = data;
	currentInputIndex = idx;
};
//输入事件
const inputChange = debounce((value, idx) => {
	if (value === '') {
		associateList.value.length = 0;
		return;
	}
	posList.value[idx].lng = '';
	posList.value[idx].lat = '';
	getFilterData(value, idx);
});
//输入完成 回车事件
const inputEnter = (value) => {
	if (value === '') {
		associateList.value.length = 0;
		return;
	}
	// if(associateList.value.length>0){
	// 	selectedItem(associateList.value[0])
	// }
};

const compositionstart = () => {
	composition = true;
};
const compositionend = () => {
	composition = false;
};
//选择某一条
const selectedItem = (i) => {
	if (currentInputIndex == null) return;
	const isRepeat = posList.value.find((item) => {
		return item.lng === i.location.lng && item.lat === i.location.lat;
	});
	if (isRepeat) {
		if (
			i.title === isRepeat.text ||
			(!posList.value[currentInputIndex].lng &&
				!posList.value[currentInputIndex].lat)
		) {
			return showToast(`地点:${i.title}已存在`);
		}
	}
	posList.value[currentInputIndex] = {
		id: i.id,
		text: i.title,
		lng: i.location.lng,
		lat: i.location.lat
	};
	currentInputIndex = null;
	associateList.value.length = 0;
};

// 比较 还原 数据
const contrastData = () => {
	const list = store.getWayPoint;
	list.forEach((item) => {
		const res = posList.value.find(
			(child) => item.lat === child.lat && item.lng === child.lng
		);
		if (res) {
			res.text = item.text;
		}
	});
};
//完成
const onSuccess = () => {
	//检查途径点 数据完整性
	let index = '';
	let text = '';
	//先注释 
	// if(currentInputIndex!==null && associateList.value.length>0){
	// 	const itemData = associateList.value[0] || {}
	// 	const isRepeat = posList.value.find((item)=>{
	// 		return item.lng === itemData.location.lng && item.lat ===itemData.location.lat && item.text === itemData.title
	// 	})
	// 	if(!isRepeat){
	// 		posList.value[currentInputIndex] = {
	// 			id: itemData.id,
	// 			text: itemData.title,
	// 			lng: itemData.location.lng,
	// 			lat: itemData.location.lat
	// 		};
	// 		associateList.value.length = 0;
	// 	} else {
	// 		// 默认 途径点 重复
	// 		return showToast('不能添加重复的位置');
	// 	}
	// }
	const isHas = posList.value.every((i, idx) => {
		if (i.lat && i.lng && i.text) {
			return true;
		}
		index = idx;
		return false;
	});
	if (!isHas) {
		const inputs = document.querySelectorAll('input');
		inputs[index].focus();
		if (index == 0) {
			text = '请选择起点';
		} else if (index === posList.value.length - 1) {
			text = '请选择终点';
		} else {
			text = `请选择第${index}个途径点`;
		}
		//  清提示
		showToast(text);
		return;
	}
	contrastData();
	retention = true;
	store.setWayPoint(posList.value);
	go(
		{
			name: 'routerPlanner'
		},
		'replace'
	);
};
onBeforeRouteLeave(() => {
	if (retention) return;
	// 默认 放弃
	const data = store.getWayPoint;
	store.setWayPoint(data);
});
</script>

<style lang="less" scoped>
.ghost {
	opacity: 0.5;
	background: #c8ebfb;
}

.point-box {
	height: 100%;
	width: 100%;
	overflow-y: auto;

	.top {
		background: #ffffff;
		box-shadow: 0 4px 16px 0 rgba(0, 0, 0, 0.06);
		border-radius: 0 0 16px 16px;

		.list-box {
			padding: 32px 0 0 32px;
			display: flex;

			.list {
				flex: 1;
				background: #f7f7f7;
				border: 1px solid #e4e4e6;
				border-radius: 10px;

				.item {
					height: 80px;
					display: flex;
					align-items: center;
					position: relative;
					.left {
						width: 60px;
						height: 80px;
						position: relative;

						.circle {
							width: 14px;
							height: 14px;
							border-radius: 50%;
							position: absolute;
							inset: 0;
							margin: auto;
							// background-color: #FF3B30;
							font-size: 16px;
							line-height: 12px;
							text-align: center;
						}
					}

					.right {
						flex: 1;
						font-size: 26px;
						color: #191919;
						text-align: left;
						line-height: 38px;
						font-weight: 500;
						overflow: hidden;
						white-space: nowrap;
						text-overflow: ellipsis;
						display: flex;
						align-items: center;

						span {
							margin: 12px;
						}
					}
				}

				.item:not(:last-child)::after {
					content: '';
					position: absolute;
					bottom: 0;
					right: 0;
					width: calc(100% - 60px);
					height: 1px;
					background-color: #e4e4e6;
				}
			}

			.icons {
				width: 70px;

				.item-icon {
					height: 80px;
				}
			}
		}

		.bottom {
			display: flex;
			justify-content: space-between;
			padding: 22px 32px 24px 48px;

			.left {
				display: flex;
				align-items: center;

				&-add-icon {
				}

				.texts {
					margin-left: 12px;

					div:nth-child(1) {
						font-size: 26px;
						color: #576b95;
						text-align: left;
						line-height: 38px;
						font-weight: 500;
					}

					div:nth-child(2) {
						font-size: 22px;
						color: #b2b2b2;
						font-weight: 400;

						span {
							color: #576b95;
							margin: 0 2px;
						}
					}
				}
			}

			.right {
			}
		}
	}

	.associate {
		width: 100%;
		margin-top: 45px;

		.item-address {
			display: flex;
			align-items: center;
			.icon {
				width: 92px;
				height: 32px;
				flex-shrink: 0;
				display: flex;
				justify-content: center;
				align-items: center;
			}

			.address {
				padding: 18px 0;
				flex: 1;
				font-weight: 400;
				border-bottom: 1px solid #e4e4e6;

				.title {
					font-size: 26px;
					color: #191919;
					text-align: left;
					line-height: 38px;
				}

				.info {
					font-size: 22px;
					color: #b2b2b2;
				}
			}
		}
	}
}
</style>
