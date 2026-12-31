/*
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
 */

const isProd = import.meta.env.VITE_APP_MODE === 'production';

export const defaultAvatar = 'https://i1.mallcoo.cn/sp_mall/852bj59d-af48-4ef3-8e56-7fed47bb1d2b.png';

// 登录链接
export const loginPath = `http${!isProd ? '' : 's'}://passport.jd.com/new/login.aspx`;

export const logoutPath = `http${!isProd ? '' : 's'}://passport.jd.com/uc/login`;

// 注册链接
export const registerPath = 'https://reg.jd.com/p/regPage?ignore=1';

// 个人实名
export const realNamePath = 'https://authpay.jd.com/auth/toAuthPage.action?businessType=2068&directReturnUrl=';

// 企业实名
export const enterpriseNamePath = !isProd
	? 'http://qyrz-pc-new.jd.com/detail?channel=00006&source=RAS_TEST&scene=SMRZ&bussCode=REAL_NAME'
	: // ? 'http://qyrz-pc-new.jd.com/detail?channel=00006&source=RAS_TEST&scene=SMRZ&bussCode=REAL_NAME'
	  'https://eauth.jd.com/?channel=00006&source=JYYYPT&bussCode=REAL_NAME&scene=SMRZ';

export const primaryColor = '#E2261C';

// 企业实名状态
export const enterpriseNameStatus = {
	'0': '未实名',
	'10': '实名中',
	'20': '已实名',
	'30': '已过期'
};

export const protocolVersion = 1;
