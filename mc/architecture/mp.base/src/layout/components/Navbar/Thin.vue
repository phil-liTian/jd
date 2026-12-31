<!--
 * @Author: phil
 * @Date: 2025-07-14 16:19:42
-->
<template>
	<div class="inform-container right-menu-item hover-effect">
		<div class="avatar-wrapper align_center" v-if="total">
			<span class="tips_font">我的待办事项</span>
			<span class="tips_num">{{ total }}</span>
			<el-icon class="tips_icon"><ArrowDown /></el-icon>
		</div>
		<div class="things_propper" v-if="list?.length">
			<div class="t_list">
				<div class="t_item" v-for="(item, index) in list" :key="index">
					<div class="t_body" :class="{ is_b_open: item.isOpen }" @click="triggerHandle(index)">
						<el-icon class="tips_i"><ArrowDown /></el-icon>
						<span class="tips_title">{{ item.name }}</span>
						<span class="tips_num">{{ item.totalCount }}</span>
					</div>
					<transition name="things">
						<div class="t_children" v-show="item.isOpen">
							<div class="t_item" v-for="(c, i) in item.children" :key="i">
								<div class="t_body" :class="{ is_b_open: c.isOpen }" @click="triggerHandle(i, index)">
									<el-icon class="tips_i"><ArrowDown /></el-icon>
									<span class="tips_title">{{ c.name }}</span>
									<span class="tips_num">{{ c.totalCount }}</span>
								</div>
								<transition name="things">
									<div class="t_children" v-show="c.isOpen">
										<div class="t_c" v-for="(_c, _i) in c.children" :key="_i" @click="openLink(_c.url)">
											<span class="t_p">{{ _c.name }}</span>
											<span class="t_link" v-show="_c.url">去处理></span>
										</div>
									</div>
								</transition>
							</div>
						</div>
					</transition>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { ElIcon } from 'element-plus';
import { ArrowDown } from '@element-plus/icons-vue';
import authReq from '@a/auth';
import { useAppStoreWithOut } from '@s/modules/app';

defineOptions({ name: 'NavThin' });

interface ToDoItem {
	isOpen: boolean;
	children: ToDoItem[];
	name: string;
	totalCount: number;
	url: string;
}

const total = ref(0);
const list = ref<ToDoItem[]>([]);
const getToDoList = async () => {
	const { getUserInfo } = useAppStoreWithOut();
	const id = getUserInfo?.ID || getUserInfo?.UserID
	if ( !id ) return

	const res = await authReq.requestGetTodoList({ id });

	if (res.data) {
		list.value = (res.data?.children || []).map((item) => ({
			isOpen: false,
			...item,
			children: item.children.map((c) => ({
				isOpen: false,
				...c
			}))
		}));
		total.value = res?.data?.totalCount;
	}
};

const openLink = (url: string) => {
	if (!url) return;
	window.open(url);
};

const triggerHandle = (i: number, index?: number) => {
	if (index === undefined) {
		list.value[i].isOpen = !list.value[i].isOpen;
	} else {
		list.value[index].children[i].isOpen = !list.value[index].children[i].isOpen;
	}
};

setTimeout(() => {
	getToDoList();
}, 1000);
</script>

<style scoped lang="scss">
.tips_font {
	font-size: 14px;
	color: $header-font-color;
	margin-right: 5px;
}
.tips_num {
	height: 16px;
	line-height: 16px;
	font-size: 12px;
	color: #fff;
	background-color: #f56b6c;
	border-radius: 12px;
	padding: 0 5px;
	margin-right: 5px;
}
.align_center {
	align-items: center;
	display: flex;
}
.tips_icon {
	transform: rotate(180deg);
	transition: all 0.15s linear;
}
.hover-effect {
	.things_propper {
		position: absolute;
		z-index: 1;
		background-color: #fff;
		box-shadow: 0px 2px 4px 0px rgba(0, 0, 0, 0.5);
		padding: 10px;
		top: 48px;
		right: 0;
		width: 300px;
		display: none;
		max-height: 80vh;
		overflow-y: scroll;
		.t_body {
			height: 33px;
			display: flex;
			align-items: center;
			color: #303133;
			.tips_i {
				transform: rotate(180deg);
				transition: all 0.15s linear;
			}
			.tips_title {
				font-size: 14px;
				font-weight: 600;
				margin: 0 10px;
				line-height: 1;
			}
			.tips_num {
				line-height: 14px;
				height: 14px;
			}
			&.is_b_open {
				.tips_i {
					transform: rotate(0);
				}
			}
		}
		.t_children {
			padding-left: 28px;
			overflow: hidden;
			.tips_title {
				font-size: 12px;
				line-height: 1;
			}
			.tips_num {
				line-height: 12px;
				height: 12px;
			}
			.t_c {
				height: 33px;
				line-height: 33px;
				font-size: 12px;
				display: flex;
				justify-content: space-between;
				align-items: center;
				color: #606266;
				.t_link {
					color: #3399ff;
				}
				.t_p {
					display: inline-block;
					width: 150px;
					flex: none;
					text-overflow: ellipsis;
					overflow: hidden;
					white-space: nowrap;
				}
			}
		}
	}
	&:hover {
		.tips_icon {
			transform: rotate(0deg);
		}
		.things_propper {
			display: block;
		}
	}
}
.things-enter-active,
.things-leave-active {
	transition: 0.15s max-height ease-in-out;
}

.things-enter-from,
.things-leave-to {
	max-height: 0px;
}
</style>
