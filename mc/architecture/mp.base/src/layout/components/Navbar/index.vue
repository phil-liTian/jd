<!--
 * @Author: phil
 * @Date: 2025-07-10 21:13:40
-->
<template>
	<div class="jd-nav-bar">
		<div class="right-menu">
			<!-- 消息 -->
			<NavThin />

			<!-- 咨询 -->
			<a class="service-container right-menu-item hover-effect" v-if="showService" title="咨询客服" :href="''" target="_blank">
				<i class="iconfont icon-consulting"></i>
				<span class="message-service">咨询</span>
			</a>

			<!-- 帮助 -->
			<a class="service-container right-menu-item hover-effect" v-if="showService && isShowHelp" @click="isShowHandle">
				<i class="iconfont icon-question-circle"></i>
				<span class="message-service">帮助</span>
			</a>

			<!-- 头像 -->
			<div
				v-if="curSysInfo.sysMenuType != 2 || (curSysInfo.sysMenuType == 2 && isShowAvatar)"
				class="avatar-container right-menu-item hover-effect"
			>
				<div class="avatar-wrapper">
					<img :src="userInfo.Avatar" class="user-avatar" v-if="userInfo.Avatar" />
					<img src="../../../assets/avatar.png" class="user-avatar" v-else />
					<span class="username">{{ userInfo.NickName || userInfo.Name }}</span>
					<!-- <svg-icon icon-class="icon-jiantou"></svg-icon> -->
					<span class="iconfont icon-jiantou"></span>
				</div>
				<div class="pop">
					<div class="item2">
						<ul>
							<li>
								<a :href="accountInfo">个人信息</a>
							</li>
							<li>
								<a :href="password">修改密码</a>
							</li>
						</ul>
					</div>
					<div class="sign-out">
						<a :href="signout">退出登录</a>
					</div>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import { useAppStoreWithOut } from '@s/modules/app';
import { computed } from 'vue';
// import authReq from '@a/auth';
import { propTypes } from '@/utils/propTypes';
import NavThin from './Thin.vue';
defineOptions({ name: 'JdNavBar' });
defineProps({
	isShowHelp: propTypes.bool.def(true),
	isShowAvatar: propTypes.bool.def(true),
	userInfo: propTypes.object.def({})
});
const { getOptions } = useAppStoreWithOut();
// const userInfo = ref({});
const curSysInfo = computed(() => {
	const { getSysInfo } = useAppStoreWithOut();
	return getSysInfo;
});

const showService = computed(() => {
	return curSysInfo.value.sysMenuType === 2;
});

const password = computed(() => `${getOptions.passwordUrl}/Account/Password`);
const accountInfo = computed(() => `${getOptions.passwordUrl}/Account/Info`);

const signout = computed(() => `${getOptions.signoutUrl}/loginOut?callbackUrl=${location.href}`);
</script>

<style scoped lang="scss">
@use '../../../styles/mixin.scss' as mixin;
.jd-nav-bar {
	height: 60px;
	line-height: 60px;
	margin-left: 55px;
	position: relative;
	background: $header-color;
	min-width: 500px;
	.hamburger-container {
		line-height: 46px;
		height: 100%;
		float: left;
		cursor: pointer;
		transition: background 0.3s;
		-webkit-tap-highlight-color: transparent;

		&:hover {
			background: rgba(0, 0, 0, 0.025);
		}
	}

	.firstNav {
		float: left;
		line-height: 60px;
		font-size: 16px;
		margin-left: 30px;
		li {
			display: inline-block;
			a {
				display: block;
				color: blue;

				@include mixin.w1920 {
					padding: 0 22px;
				}
				@include mixin.w1440 {
					padding: 0 14px;
				}
				@include mixin.w1280 {
					padding: 0 10px;
				}
				span {
					position: relative;
					display: block;
					&::before {
						content: '';
						position: absolute;
						bottom: 6px;
						left: 50%;
						height: 2px;
						width: 0;
						background: #fff;
						transition: all 0.3s;
					}
				}
				&:hover {
					color: blue;
					span::before {
						width: 100%;
						left: 0%;
					}
				}
			}
			&.active {
				span::before {
					width: 100%;
					left: 0%;
				}
			}
		}
	}
	.right-menu {
		float: right;
		height: 100%;

		&:focus {
			outline: none;
		}

		.right-menu-item {
			display: inline-block;
			padding: 0 12px;
			height: 100%;
			font-size: 18px;
			color: #5a5e66;
			vertical-align: text-bottom;

			&.hover-effect {
				cursor: pointer;
				transition: background 0.3s;

				&:hover {
					background: rgba(0, 0, 0, 0.08);
				}
			}
		}

		// 客服
		.service-container {
			line-height: 60px;
			color: $header-font-color;
			// &:hover {
			// 	color: #606266;
			// }
		}

		.message-service {
			margin-left: 5px;
			font-size: 14px;
			color: $header-font-color;
		}

		// 通知红点
		.inform-container {
			line-height: 60px;
			// &:hover {
			// 	color: #606266;
			// }
			position: relative;
			color: #606266;
			.point {
				position: absolute;
				top: 22px;
				right: 10px;
				width: 4px;
				height: 4px;
				border-radius: 2px;
				background: rgb(255, 106, 0);
			}
			.total-count {
				background-color: #f56b6c;
				color: #fff;
				border-radius: 12px;
				font-size: 12px;
				padding: 1px 5px;
				margin-left: 5px;
			}

			// 用户信息
			.pop {
				cursor: default;
				width: 240px;
				transform: translate(0px, -10px);
				z-index: 10;
				top: 100%;
				right: 0px;
				display: block;
				position: absolute;
				visibility: hidden;
				opacity: 0;
				box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
				box-sizing: border-box;
				background-color: rgb(255, 255, 255);
				min-width: 120px;
				font-size: 14px;
				color: #666;
				border-width: 1px;
				border-style: solid;
				border-color: rgba(0, 0, 0, 0.1);
				transition: all 360ms ease 0s;
				line-height: 40px;
				header {
					background: #f4f4f4;
					padding-left: 12px;
					color: #303133;
				}
				ul,
				li {
					list-style: none;
					margin: 0px;
					padding: 0px;
				}
				.list {
					a {
						display: block;
						padding-left: 12px;
						&:hover {
							background: #eee;
						}
					}
					.label {
						float: left;
					}
					.label-name {
						font-weight: normal;
					}
					.peading-tag {
						float: right;
						font-style: normal;
						height: 18px;
						line-height: 18px;
						margin: 12px 10px 0 0;
						text-align: center;
						border-radius: 12px;
						background: rgba(255, 98, 98, 0.1);
						color: #ff6262;
						font-size: 14px;
						padding: 0 7px;
						white-space: nowrap;
						overflow: hidden;
						text-overflow: ellipsis;
					}
				}
			}
			&:hover .pop {
				visibility: visible;
				opacity: 1;
			}
		}

		.avatar-container {
			line-height: 30px;
			margin-right: 10px;
			.avatar-wrapper {
				position: relative;
				line-height: 60px;
				color: $header-font-color;

				.user-avatar {
					cursor: pointer;
					width: 30px;
					height: 30px;
					vertical-align: middle;
					border-radius: 15px;
				}

				.jd-icon-caret-bottom {
					cursor: pointer;
					position: absolute;
					right: -20px;
					top: 20px;
					font-size: 12px;
				}
				.username {
					margin-left: 6px;
					margin-right: 6px;
					font-size: 14px;
				}
				.iconfont {
					font-size: 12px;
				}
			}
			// 用户信息
			.pop {
				cursor: default;
				width: 240px;
				transform: translate(0px, -10px);
				z-index: 10;
				top: 100%;
				right: 0px;
				display: block;
				position: absolute;
				visibility: hidden;
				opacity: 0;
				box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
				box-sizing: border-box;
				background-color: rgb(255, 255, 255);
				min-width: 120px;
				font-size: 14px;
				color: rgb(51, 51, 51);
				border-width: 1px;
				border-style: solid;
				border-color: rgba(0, 0, 0, 0.1);
				transition: all 360ms ease 0s;
				ul,
				li {
					list-style: none;
					margin: 0px;
					padding: 0px;
				}
				.item2 {
					padding: 15px 0;
					a {
						display: block;
						padding-left: 12px;
						&:hover {
							background: #f5f5f5;
						}
					}
				}
				.sign-out {
					box-sizing: border-box;
					cursor: pointer;
					text-align: center;
					color: #ff6a00;
					display: block;
					width: 100%;
					text-overflow: ellipsis;
					white-space: nowrap;
					height: 36px;
					line-height: 34px;
					outline: medium;
					text-decoration: none;
					transition: all 0.3s ease-out 0s;
					border-width: 1px;
					border-style: solid;
					border-color: transparent;
					background: #f5f5f5;
					padding: 0px 12px;
				}
			}
			&:hover {
				.pop {
					visibility: visible;
					opacity: 1;
				}
				.svg-icon {
					transform: rotate(-180deg);
				}
			}
		}
	}
}
</style>
