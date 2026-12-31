/*
 * @Author: phil
 * @Date: 2025-08-25 15:09:03
 */
const productionAppList = [
	// { name: 'GiftApp', path: 'gift' },
	{ name: 'DocsApp', path: 'mdocs' },
	// { name: 'PayApp', path: 'pay' },
	{ name: 'HomeApp', path: 'home' },
	{ name: 'PmsnApp', path: 'pmsn' },
	{ name: 'FunApp', path: 'fun' },

	{ name: 'PmsApp', path: 'pms' },
	{ name: 'MsgApp', path: 'msg2' },
	{ name: 'CougethubApp', path: 'cougethub' },
	// { name: 'MarketingApp', path: 'marketing' },
	{ name: 'InvoicecenterApp', path: 'invoicecenter' },
	{ name: 'OpApp', path: 'opapp' },
	{ name: 'Crmrisk3App', path: 'crmrisk3' },
	{ name: 'OpenApp', path: 'open2' },
	{ name: 'Crm3App', path: 'crm3' },
	{ name: 'EmailApp', path: 'email' },
	{ name: 'MemberightApp', path: 'memberight' },
	{ name: 'CustomtoolsApp', path: 'customtools' }
	// { name: 'HuiApp', path: 'hui1', entry: 'https://mp-t.mallcoo.cn/a/hui/hui/' },
	// { name: 'HuiApp1', path: 'hui/Activity/SignList', entry: 'https://mp-t.mallcoo.cn/a/hui/Activity/SignList' }
];

const developmentAppList = [
	// { name: 'HuiApp', path: 'hui', entry: 'https://mp-t.mallcoo.cn/a/hui/Promotion/ActivityList/?mallID=10008&groupID=1' },
	// { name: 'GiftApp', path: 'gift', entry: 'https://f.mp-t.mallcoo.cn:8080/a/gift' },
	// { name: 'PayApp', path: 'pay', entry: 'http://f.mp-t.mallcoo.cn:8001/pay/offlineorder' },
	// { name: 'ShopApp', path: 'shop', entry: 'http://10.9.239.11:5041/shopping/' },
	// { name: 'HomeApp', path: 'home', entry: 'http://f.mp-t.mallcoo.cn:8088/a/home/' }
	// { name: 'PmsnApp', path: 'pmsn', entry: 'https://f.mp-t.mallcoo.cn:8081/a/pmsn/' },
	// { name: 'FunApp', path: 'fun', entry: 'https://fun1.mp-t.mallcoo.cn:8082/a/fun/' },
	// { name: 'PmsApp', path: 'pms', entry: 'https://f.mp-t.mallcoo.cn:8080/a/pms/' },
	{ name: 'DocsApp', path: 'mdocs', entry: 'http://f.mp-t.mallcoo.cn:8001/a/mdocs/ ' },
	// { name: 'MsgApp', path: 'msg2', entry: 'https://fun1.mp-t.mallcoo.cn:8085/a/msg2/' },
	// { name: 'MarketingApp', path: 'marketing', entry: 'https://f.mp-t.mallcoo.cn:8001/a/marketing/' },
	// { name: 'CougethubApp', path: 'cougethub', entry: 'https://cougethub.mp-t.mallcoo.cn:8085/a/cougethub/' },
	// { name: 'MemberightApp', path: 'memberight', entry: 'https://f.mp-t.mallcoo.cn:8080/a/memberight/' }
	// { name: 'OpApp', path: 'opapp', entry: 'https://f.mp-t.mallcoo.cn:1024/a/opapp/' },
	// { name: 'InvoicecenterApp', path: 'invoicecenter', entry: 'http://f.mp-t.mallcoo.cn:8080/a/invoicecenter/' },
	// { name: 'Crmrisk3App', path: 'crmrisk3', entry: 'https://f.mp-t.mallcoo.cn:8081/a/crmrisk3/' },
	{ name: 'OpenApp', path: 'open2', entry: 'http://f.mp-t.mallcoo.cn:8086/a/open2/' },
	{ name: 'Crm3App', path: 'crm3', entry: 'https://f.mp-t.mallcoo.cn:8099/a/crm3/' }
	// { name: 'CustomtoolsApp', path: 'customtools', entry: 'http://f.mp-t.mallcoo.cn:8083/a/customtools/' }
	// { name: 'emailApp', path: 'email', entry: 'https://f.mp-t.mallcoo.cn:8001/a/email/' }
	// { name: 'ActivityApp', path: 'Activity', entry: 'https://10.9.238.124:7076/home/index' }
	// { name: 'ActivityApp', path: 'Promotion', entry: 'https://10.9.238.124:7076/Promotion/MallPromList?mallID=10008&groupID=1' }
];

const mode = import.meta.env.VITE_MODE;
export const AppConfigList = (['production', 'test'].includes(mode) ? productionAppList : developmentAppList) as {
	name: string;
	path: string;
	entry?: string;
}[];

// [
// { name: 'HbciApp', path: 'hbcia/hbci', entry: 'https://f.mp-t.mallcoo.cn:8080/hbcia/hbci' }
// { name: 'GiftApp', path: 'gift', entry: 'https://f.mp-t.mallcoo.cn:8081/a/gift' }
// { name: 'DocsApp', path: 'mdocs', entry: 'https://f.mp-t.mallcoo.cn:8083/a/mdocs' }
// { name: 'ccApp', path: 'cc', entry: 'http://localhost:5173/' }
// ];
