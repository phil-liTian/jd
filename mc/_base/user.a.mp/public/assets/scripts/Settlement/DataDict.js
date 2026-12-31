//下拉列表默认值数组
var DefaultListArray = [{ txt: "请选择", val: "" }];

//CMS用户类型
var IdentityTypeArray = [];
IdentityTypeArray["1"] = "内部用户";
IdentityTypeArray["2"] = "单项目用户";
IdentityTypeArray["3"] = "单商户用户";
IdentityTypeArray["4"] = "连锁项目用户";
IdentityTypeArray["5"] = "连锁商户用户";

//状态
var StatusArray = [];
StatusArray["-1"] = "删除";
StatusArray["0"] = "冻结";
StatusArray["1"] = "正常";

//营业状态
var OpStatusArray = [];
OpStatusArray["1"] = "营业中";
OpStatusArray["2"] = "停止营业";
OpStatusArray["3"] = "装修中";
OpStatusArray["4"] = "即将开业";

//商户类型
var ShopTypeArray = [];
ShopTypeArray["1"] = "普通";
ShopTypeArray["2"] = "餐饮";
ShopTypeArray["3"] = "影院";
ShopTypeArray["4"] = "KTV";

//座位类别
var SitTypeArray = [];
SitTypeArray["1"] = "小台";
SitTypeArray["2"] = "中台";
SitTypeArray["3"] = "大台";
SitTypeArray["4"] = "小包";
SitTypeArray["5"] = "中包";
SitTypeArray["6"] = "大包";
SitTypeArray["7"] = "Vip包间";

//促销参与对象
var AllowedTypeArray = [];
AllowedTypeArray["1"] = "所有人";
AllowedTypeArray["2"] = "项目会员";
AllowedTypeArray["3"] = "商户会员";

//活动等级
var ActivityGradArray = [];
ActivityGradArray["1"] = "一般";
ActivityGradArray["2"] = "优先";
ActivityGradArray["3"] = "置顶";

//var CityArray = [];
//var District = [];
//$.ajax({
//    type: "POST",
//    data: null,
//    url: "/api/user/Service/GetRegionList",
//    async: false,
//    success: function (res) {
//        if (res != null && res != "") {
//            CityArray = res.CityArray;
//            District = res.District;
//        }
//    },
//    error: function (res) {

//    }
//});
//城市
var CityArray = [];
CityArray["11"] = "上海";
CityArray["12"] = "北京";
CityArray["13"] = "合肥";
CityArray["14"] = "杭州";
CityArray["15"] = "南京";
CityArray["16"] = "西宁";
CityArray["17"] = "长沙";
CityArray["18"] = "成都";
CityArray["19"] = "太原";
CityArray["20"] = "包头";
CityArray["21"] = "乌鲁木齐";
CityArray["22"] = "广州";
CityArray["23"] = "兰州";
CityArray["24"] = "重庆";
CityArray["25"] = "昆明";
CityArray["26"] = "株洲";
CityArray["27"] = "鄂尔多斯";
CityArray["28"] = "南宁";
CityArray["29"] = "湛江";
CityArray["30"] = "武汉";
CityArray["31"] = "福州";
CityArray["32"] = "呼和浩特";
CityArray["33"] = "郑州";
CityArray["34"] = "洛阳";
CityArray["35"] = "抚顺";
CityArray["36"] = "天津";
CityArray["37"] = "深圳";
CityArray["38"] = "无锡";
CityArray["39"] = "赣州";
CityArray["40"] = "焦作";
CityArray["41"] = "马鞍山";
CityArray["42"] = "营口";
CityArray["43"] = "常州";
CityArray["44"] = "济南";
CityArray["45"] = "延安";
CityArray["46"] = "西安";
CityArray["47"] = "汉中";
CityArray["48"] = "青岛";
CityArray["49"] = "沈阳";
CityArray["50"] = "苏州";
CityArray["51"] = "宁波";
CityArray["52"] = "金华";
CityArray["53"] = "厦门";
CityArray["54"] = "庆阳";
CityArray["55"] = "大连";


//区域
var District = [];
//上海区县
District['1101'] = '浦东区';
District['1102'] = '闵行区';
District['1103'] = '徐汇区';
District['1104'] = '普陀区';
District['1105'] = '长宁区';
District['1106'] = '静安区';
District['1107'] = '黄浦区';
District['1108'] = '卢湾区';
District['1109'] = '虹口区';
District['1110'] = '闸北区';
District['1111'] = '杨浦区';
District['1112'] = '宝山区';
District['1113'] = '松江区';
District['1114'] = '南汇区';
District['1115'] = '嘉定区';
District['1116'] = '青浦区';
District['1117'] = '奉贤区';
District['1118'] = '金山区';
District['1119'] = '崇明县';

//北京区县
District['1201'] = '东城区';
District['1202'] = '西城区';
District['1203'] = '海淀区';
District['1204'] = '朝阳区';
District['1205'] = '丰台区';
District['1206'] = '石景山';
District['1207'] = '通州区';
District['1208'] = '顺义区';
District['1209'] = '房山区';
District['1210'] = '大兴区';
District['1211'] = '昌平区';
District['1212'] = '怀柔区';
District['1213'] = '平谷区';
District['1214'] = '门头沟区';
District['1215'] = '密云县';
District['1216'] = '延庆县';

//合肥区县
District['1301'] = '庐阳区';
District['1302'] = '瑶海区';
District['1303'] = '蜀山区';
District['1304'] = '包河区';
District['1305'] = '长丰县';
District['1306'] = '肥东县';
District['1307'] = '肥西县';

//杭州区县
District['1401'] = '淳安县';
District['1402'] = '富阳市';
District['1403'] = '临安市';
District['1404'] = '建德市';
District['1405'] = '桐庐县';
District['1406'] = '滨江区';
District['1407'] = '下沙区';
District['1408'] = '西湖区';
District['1409'] = '余杭区';
District['1410'] = '江干区';
District['1411'] = '拱墅区';
District['1412'] = '萧山区';
District['1413'] = '下城区';
District['1414'] = '上城区';


//南京区县
District['1501'] = '玄武区';
District['1502'] = '白下区';
District['1503'] = '秦淮区';
District['1504'] = '建邺区';
District['1505'] = '鼓楼区';
District['1506'] = '下关区';
District['1507'] = '浦口区';
District['1508'] = '六合区';
District['1509'] = '栖霞区';
District['1510'] = '雨花台区';
District['1511'] = '江宁区';
District['1512'] = '溧水县';
District['1513'] = '高淳县';

//西宁区县
District['1601'] = '城东区';
District['1602'] = '城中区';
District['1603'] = '城西区';
District['1604'] = '城北区';
District['1605'] = '海湖新区';
District['1606'] = '湟中县';
District['1607'] = '湟源县';
District['1608'] = '大通回族土族自治县';

//长沙区县
District['1701'] = '芙蓉区';
District['1702'] = '天心区';
District['1703'] = '岳麓区';
District['1704'] = '开福区';
District['1705'] = '雨花区';
District['1706'] = '高新区';
District['1707'] = '望城区';
District['1708'] = '浏阳市';
District['1709'] = '长沙县';
District['1710'] = '宁乡县';

//成都区县
District['1801'] = '青白江区';
District['1802'] = '成华区';
District['1803'] = '武侯区';
District['1804'] = '新都区';
District['1805'] = '青羊区';
District['1806'] = '温江区';
District['1807'] = '锦江区';
District['1808'] = '龙泉驿区';
District['1809'] = '金牛区';
District['1810'] = '新津县';
District['1811'] = '郫县';
District['1812'] = '蒲江县';
District['1813'] = '双流县';
District['1814'] = '大邑县';
District['1815'] = '金堂县';
District['1816'] = '邛崃市';
District['1817'] = '崇州市';
District['1818'] = '彭州市';
District['1819'] = '都江堰市';

//太原区县
District['1901'] = '小店区';
District['1902'] = '迎泽区';
District['1903'] = '杏花岭区';
District['1904'] = '尖草坪区';
District['1905'] = '万柏林区';
District['1906'] = '晋源区';
District['1907'] = '古交市';
District['1908'] = '清徐县';
District['1909'] = '阳曲县';
District['1910'] = '娄烦县';

//包头区县
District['2001'] = '白云鄂博矿区';
District['2002'] = '达尔罕茂明安联合旗';
District['2003'] = '东河区';
District['2004'] = '固阳县';
District['2005'] = '九原区';
District['2006'] = '昆都仑区';
District['2007'] = '青山区';
District['2008'] = '石拐区';
District['2009'] = '土默特右旗';

//新疆区县
District['2101'] = '天山区';
District['2102'] = '沙依巴克区';
District['2103'] = '高新区';
District['2104'] = '水磨沟区';
District['2105'] = '经济技术开发区';
District['2106'] = '达坂城区';
District['2107'] = '米东区';
District['2108'] = '乌鲁木齐县';

//广州区县
District['2201'] = '越秀区';
District['2202'] = '荔湾区';
District['2203'] = '海珠区';
District['2204'] = '天河区';
District['2205'] = '白云区';
District['2206'] = '黄埔区';
District['2207'] = '番禺区';
District['2208'] = '花都区';
District['2209'] = '南沙区';
District['2210'] = '萝岗区';
District['2211'] = '增城市';
District['2212'] = '从化市';

//兰州区县
District['2301'] = '城关区';
District['2302'] = '七里河区';
District['2303'] = '西固区';
District['2304'] = '安宁区';
District['2305'] = '红古区';
District['2306'] = '永登县';
District['2307'] = '皋兰县';
District['2308'] = '榆中县';

//重庆区县
District['2401'] = '万州区';
District['2402'] = '黔江区';
District['2403'] = '涪陵区';
District['2404'] = '渝中区';
District['2405'] = '大渡口区';
District['2406'] = '江北区';
District['2407'] = '沙坪坝区';
District['2408'] = '九龙坡区';
District['2409'] = '南岸区';
District['2410'] = '北碚区';
District['2411'] = '渝北区';
District['2412'] = '巴南区';
District['2413'] = '长寿区';
District['2414'] = '江津区';
District['2415'] = '合川区';
District['2416'] = '永川区';
District['2417'] = '南川区';
District['2418'] = '綦江区';
District['2419'] = '大足区';
District['2420'] = '潼南县';
District['2421'] = '铜梁县';
District['2422'] = '荣昌县';
District['2423'] = '璧山县';
District['2424'] = '梁平县';
District['2425'] = '城口县';
District['2426'] = '丰都县';
District['2427'] = '垫江县';
District['2428'] = '武隆县';
District['2429'] = '忠县';
District['2430'] = '开县';
District['2431'] = '元阳县';
District['2432'] = '奉节县';
District['2433'] = '巫山县';
District['2434'] = '巫溪县';
District['2435'] = '石柱土家族自治县';
District['2436'] = '秀山土家族苗族自治县';
District['2437'] = '酉阳土家族苗族自治县';
District['2438'] = '彭水苗族土家族自治县';
District['2439'] = '两江新区';

//昆明区县
District['2501'] = '五华区';
District['2502'] = '西山区';
District['2503'] = '官渡区';
District['2504'] = '盘龙区';
District['2505'] = '高新区';
District['2506'] = '滇池旅游度假区';
District['2507'] = '呈贡区';
District['2508'] = '经济技术开发区';
District['2509'] = '东川区';
District['2510'] = '安宁市';

//株洲区县
District['2601'] = '天元区';
District['2602'] = '荷塘区';
District['2603'] = '芦淞区';
District['2604'] = '石峰区';
District['2605'] = '云龙示范区';
District['2606'] = '醴陵市';
District['2607'] = '攸县';
District['2608'] = '株洲县';
District['2609'] = '茶陵县';
District['2610'] = '炎陵县';

//鄂尔多斯区县
District['2701'] = '东胜区';
District['2702'] = '达拉特旗';
District['2703'] = '准格尔旗';
District['2704'] = '伊金霍洛旗';
District['2705'] = '乌审旗';
District['2706'] = '杭锦旗';
District['2707'] = '鄂托克旗';
District['2708'] = '鄂托克前旗';

//南宁区县
District['2801'] = '宾阳县';
District['2802'] = '横县';
District['2803'] = '江南区';
District['2804'] = '良庆区';
District['2805'] = '隆安县';
District['2806'] = '马山县';
District['2807'] = '青秀区';
District['2808'] = '上林县';
District['2809'] = '武鸣县';
District['2810'] = '西乡塘区';
District['2811'] = '兴宁区';
District['2812'] = '邕宁区';

//湛江区县
District['2901'] = '赤坎区';
District['2902'] = '雷州市';
District['2903'] = '廉江市';
District['2904'] = '麻章区';
District['2905'] = '坡头区';
District['2906'] = '遂溪县';
District['2907'] = '吴川市';
District['2908'] = '霞山区';
District['2909'] = '徐闻县';

//武汉区县
District['3001'] = '江岸区';
District['3002'] = '江汉区';
District['3003'] = '硚口区';
District['3004'] = '汉阳区';
District['3005'] = '武昌区';
District['3006'] = '青山区';
District['3007'] = '洪山区';
District['3008'] = '东西湖区';
District['3009'] = '汉南区';
District['3010'] = '蔡甸区';
District['3011'] = '江夏区';
District['3012'] = '黄陂区';
District['3013'] = '新洲区';

//福州区县
District['3101'] = '鼓楼区';
District['3102'] = '台江区';
District['3103'] = '仓山区';
District['3104'] = '晋安区';
District['3105'] = '马尾区';
District['3106'] = '福清市';
District['3107'] = '长乐市';
District['3108'] = '闽侯县';
District['3109'] = '连江县';
District['3110'] = '罗源县';
District['3111'] = '闽清县';
District['3112'] = '永泰县';
District['3113'] = '平潭县';

//呼和浩特区县
District['3201'] = '新城区';
District['3202'] = '赛罕区';
District['3203'] = '回民区';
District['3204'] = '玉泉区';
District['3205'] = '武川县';
District['3206'] = '托克托县';
District['3207'] = '清水河县';
District['3208'] = '和林格尔县';
District['3209'] = '土默特左旗';

//郑州区县
District['3301'] = '登封市';
District['3302'] = '二七区';
District['3303'] = '巩义市';
District['3304'] = '管城回族区';
District['3305'] = '惠济区';
District['3306'] = '金水区';
District['3307'] = '上街区';
District['3308'] = '新密市';
District['3309'] = '新郑市';
District['3310'] = '荥阳市';
District['3311'] = '中牟县';
District['3312'] = '中原区';

//洛阳区县
District['3401'] = '瀍河回族区';
District['3402'] = '吉利区';
District['3403'] = '涧西区';
District['3404'] = '老城区';
District['3405'] = '栾川县';
District['3406'] = '洛龙区';
District['3407'] = '洛宁县';
District['3408'] = '孟津县';
District['3409'] = '汝阳县';
District['3410'] = '嵩县';
District['3411'] = '西工区';
District['3412'] = '新安县';
District['3413'] = '偃师县';
District['3414'] = '伊川县';
District['3415'] = '宜阳县';

//抚顺区县
District['3501'] = '顺城区';
District['3502'] = '新抚区';
District['3503'] = '东洲区';
District['3504'] = '望花区';
District['3505'] = '抚顺县';
District['3506'] = '新宾满族自治县';
District['3507'] = '清原满族自治县';

//天津区县
District['3601'] = '河西区';
District['3602'] = '河东区';
District['3603'] = '河北区';
District['3604'] = '和平区';
District['3605'] = '东丽区';
District['3606'] = '塘沽区';
District['3607'] = '西青区';
District['3608'] = '武清区';
District['3609'] = '津南区';
District['3610'] = '红桥区';
District['3611'] = '蓟县';
District['3612'] = '静海县';
District['3613'] = '南开区';
District['3614'] = '宁河县';
District['3615'] = '汉沽区';
District['3616'] = '大港区';
District['3617'] = '北辰区';
District['3618'] = '宝坻区';

//深圳区县
District['3701'] = '福田区';
District['3702'] = '罗湖区';
District['3703'] = '南山区';
District['3704'] = '盐田区';
District['3705'] = '宝安区';
District['3706'] = '龙岗区';
District['3707'] = '光明新区';
District['3708'] = '龙华新区';
District['3709'] = '坪山新区';
District['3710'] = '大鹏新区';

//无锡区县
District['3801'] = '崇安区';
District['3802'] = '南长区';
District['3803'] = '北塘区';
District['3804'] = '滨湖区';
District['3805'] = '无锡新区';
District['3806'] = '惠山区';
District['3807'] = '锡山区';

//赣州区县
District['3901'] = '章贡区';
District['3902'] = '南康区';
District['3903'] = '赣县';
District['3904'] = '信丰县';
District['3905'] = '大余县';
District['3906'] = '上犹县';
District['3907'] = '崇义县';
District['3908'] = '安远县';
District['3909'] = '龙南县';
District['3910'] = '定南县';
District['3911'] = '全南县';
District['3912'] = '宁都县';
District['3913'] = '于都县';
District['3914'] = '兴国县';
District['3915'] = '会昌县';
District['3916'] = '寻乌县';
District['3917'] = '石城县';
District['3918'] = '瑞金市';

//焦作
District['4001'] = '沁阳市';
District['4002'] = '孟州市';
District['4003'] = '修武县';
District['4004'] = '温县';
District['4005'] = '武陟县';
District['4006'] = '博爱县';
District['4007'] = '山阳区';
District['4008'] = '解放区';
District['4009'] = '马村区';
District['4010'] = '中站区';

//马鞍山
District['4101'] = '花山区';
District['4102'] = '雨山区';
District['4103'] = '博望区';
District['4104'] = '含山县';
District['4105'] = '和县';
District['4106'] = '当涂县';

//营口
District['4201'] = '站前区';
District['4202'] = '西市区';
District['4203'] = '老边区';
District['4204'] = '鲅鱼圈区';
District['4205'] = '大石桥市';
District['4206'] = '盖州市';

//常州
District['4301'] = '天宁区';
District['4302'] = '钟楼区';
District['4303'] = '戚墅堰区';
District['4304'] = '新北区';
District['4305'] = '武进区';
District['4306'] = '溧阳市';
District['4307'] = '金坛市';

//济南
District['4401'] = '长清区';
District['4402'] = '平阴县';
District['4403'] = '济阳县';
District['4404'] = '商河县';
District['4405'] = '高新区';
District['4406'] = '历城区';
District['4407'] = '天桥区';
District['4408'] = '槐荫区';
District['4409'] = '历下区';
District['4410'] = '市中区';
District['4411'] = '章丘市';

//延安
District['4501'] = '宝塔区';
District['4502'] = '吴起县';
District['4503'] = '延川县';
District['4504'] = '宜川县';
District['4505'] = '延长县';
District['4506'] = '黄陵县';
District['4507'] = '黄龙县';
District['4508'] = '志丹县';
District['4509'] = '富县';
District['4510'] = '甘泉县';
District['4511'] = '安塞县';
District['4512'] = '子长县';
District['4513'] = '洛川县';

//西安
District['4601'] = '户县';
District['4602'] = '周至县';
District['4603'] = '高陵县';
District['4604'] = '蓝田县';
District['4605'] = '长安区';
District['4606'] = '未央区';
District['4607'] = '雁塔区';
District['4608'] = '杨凌农业示范区';
District['4609'] = '新城区';
District['4610'] = '临潼区';
District['4611'] = '莲湖区';
District['4612'] = '碑林区';
District['4613'] = '灞桥区';
District['4614'] = '阎良区';

//汉中
District['4701'] = '汉台区';
District['4702'] = '南郑县';
District['4703'] = '留坝县';
District['4704'] = '佛坪县';
District['4705'] = '洋县';
District['4706'] = '城固县';
District['4707'] = '勉县';
District['4708'] = '略阳县';
District['4709'] = '镇巴县';
District['4710'] = '西乡县';
District['4711'] = '宁强县';

//青岛
District['4801'] = '平度市';
District['4802'] = '黄岛区';
District['4803'] = '市南区';
District['4804'] = '市北区';
District['4805'] = '李沧区';
District['4806'] = '即墨市';
District['4807'] = '城阳区';
District['4808'] = '莱西市';
District['4809'] = '崂山区';
District['4810'] = '胶州市';
District['4811'] = '四方区';

//沈阳
District['4901'] = '苏家屯区';
District['4902'] = '新民市';
District['4903'] = '法库县';
District['4904'] = '辽中县';
District['4905'] = '康平县';
District['4906'] = '皇姑区';
District['4907'] = '铁西区';
District['4908'] = '大东区';
District['4909'] = '东陵区';
District['4910'] = '于洪区';
District['4911'] = '和平区';
District['4912'] = '浑南新区';
District['4913'] = '沈北新区';
District['4914'] = '道义开发区';

//苏州
District['5001'] = '沧浪区';
District['5002'] = '高新区';
District['5003'] = '相城区';
District['5004'] = '金阊区';
District['5005'] = '太仓市';
District['5006'] = '虎丘区';
District['5007'] = '吴中区';
District['5008'] = '平江区';
District['5009'] = '常熟市';
District['5010'] = '工业园区';
District['5011'] = '张家港市';
District['5012'] = '吴江区';
District['5013'] = '昆山市'; 
District['5014'] = '姑苏区';

//宁波
District['5101'] = '北仑区';
District['5102'] = '高新科技开发区';
District['5103'] = '鄞州区';
District['5104'] = '镇海区';
District['5105'] = '余姚市';
District['5106'] = '江北区';
District['5107'] = '象山县';
District['5108'] = '江东区';
District['5109'] = '海曙区';
District['5110'] = '慈溪市';
District['5111'] = '宁海县';
District['5112'] = '奉化市';

//金华
District['5201'] = '浦江县';
District['5202'] = '磐安县';
District['5203'] = '永康市';
District['5204'] = '武义县';
District['5205'] = '义乌市';
District['5206'] = '东阳市';
District['5207'] = '兰溪市';
District['5208'] = '婺城区';
District['5209'] = '金东区';


//厦门
District['5301'] = '集美区';
District['5302'] = '翔安区';
District['5303'] = '同安区';
District['5304'] = '海沧区';
District['5305'] = '湖里区';
District['5306'] = '思明区';

//庆阳
District['5401'] = '西峰区';
District['5402'] = '庆城县';
District['5403'] = '正宁县';
District['5404'] = '宁县';
District['5405'] = '合水县';
District['5406'] = '镇原县';
District['5407'] = '环县';
District['5408'] = '华池县';

//大连
District['5501'] = '普兰店市';
District['5502'] = '瓦房店市';
District['5503'] = '庄河市';
District['5504'] = '长海县';
District['5505'] = '沙河口区';
District['5506'] = '西岗区';
District['5507'] = '中山区';
District['5508'] = '甘井子区';
District['5509'] = '高新园区';
District['5510'] = '大连开发区';
District['5511'] = '金州区';
District['5512'] = '旅顺口区';


//小时
var HoursArray = [];
HoursArray["1"] = "00";
HoursArray["2"] = "01";
HoursArray["3"] = "02";
HoursArray["4"] = "03";
HoursArray["5"] = "04";
HoursArray["6"] = "05";
HoursArray["7"] = "06";
HoursArray["8"] = "07";
HoursArray["9"] = "08";
HoursArray["10"] = "09";
HoursArray["11"] = "10";
HoursArray["12"] = "11";
HoursArray["13"] = "12";
HoursArray["14"] = "13";
HoursArray["15"] = "14";
HoursArray["16"] = "15";
HoursArray["17"] = "16";
HoursArray["18"] = "17";
HoursArray["19"] = "18";
HoursArray["20"] = "19";
HoursArray["21"] = "20";
HoursArray["22"] = "21";
HoursArray["23"] = "22";
HoursArray["24"] = "23";

//午餐时间
var BookLunchHoursArray = [];
BookLunchHoursArray["1"] = "9:00";
BookLunchHoursArray["2"] = "9:30";
BookLunchHoursArray["3"] = "10:00";
BookLunchHoursArray["4"] = "10:30";
BookLunchHoursArray["5"] = "11:00";
BookLunchHoursArray["6"] = "11:30";
BookLunchHoursArray["7"] = "12:00";
BookLunchHoursArray["8"] = "12:30";
BookLunchHoursArray["9"] = "13:00";
BookLunchHoursArray["10"] = "13:30";
BookLunchHoursArray["11"] = "14:00";
BookLunchHoursArray["12"] = "14:30";
BookLunchHoursArray["13"] = "15:00";

//晚餐时间
var BookDinnerHoursArray = [];
BookDinnerHoursArray["1"] = "16:00";
BookDinnerHoursArray["2"] = "16:30";
BookDinnerHoursArray["3"] = "17:00";
BookDinnerHoursArray["4"] = "17:30";
BookDinnerHoursArray["5"] = "18:00";
BookDinnerHoursArray["6"] = "18:30";
BookDinnerHoursArray["7"] = "19:00";
BookDinnerHoursArray["8"] = "19:30";
BookDinnerHoursArray["9"] = "20:00";
BookDinnerHoursArray["10"] = "20:30";
BookDinnerHoursArray["11"] = "21:00";
BookDinnerHoursArray["12"] = "21:30";
BookDinnerHoursArray["13"] = "22:00";

//午餐时间
var LunchHoursArray = [];
LunchHoursArray["1"] = "9:00";
LunchHoursArray["2"] = "9:30";
LunchHoursArray["3"] = "10:00";
LunchHoursArray["4"] = "10:30";
LunchHoursArray["5"] = "11:00";
LunchHoursArray["6"] = "11:30";
LunchHoursArray["7"] = "12:00";
LunchHoursArray["8"] = "12:30";
LunchHoursArray["9"] = "13:00";
LunchHoursArray["10"] = "13:30";
LunchHoursArray["11"] = "14:00";
LunchHoursArray["12"] = "14:30";
LunchHoursArray["13"] = "15:00";
LunchHoursArray["14"] = "15:30";
LunchHoursArray["15"] = "16:00";
LunchHoursArray["16"] = "16:30";
LunchHoursArray["17"] = "17:00";
LunchHoursArray["18"] = "17:30";
LunchHoursArray["19"] = "18:00";
LunchHoursArray["20"] = "18:30";
LunchHoursArray["21"] = "19:00";
LunchHoursArray["22"] = "19:30";
LunchHoursArray["23"] = "20:00";
LunchHoursArray["24"] = "20:30";
LunchHoursArray["25"] = "21:00";
LunchHoursArray["26"] = "21:30";
LunchHoursArray["27"] = "22:00";
LunchHoursArray["28"] = "22:30";
LunchHoursArray["29"] = "23:00";

//晚餐时间
var DinnerHoursArray = [];
var DinnerHoursArray = [];
DinnerHoursArray["1"] = "9:30";
DinnerHoursArray["2"] = "10:00";
DinnerHoursArray["3"] = "10:30";
DinnerHoursArray["4"] = "11:00";
DinnerHoursArray["5"] = "11:30";
DinnerHoursArray["6"] = "12:00";
DinnerHoursArray["7"] = "12:30";
DinnerHoursArray["8"] = "13:00";
DinnerHoursArray["9"] = "13:30";
DinnerHoursArray["10"] = "14:00";
DinnerHoursArray["11"] = "14:30";
DinnerHoursArray["12"] = "15:00";
DinnerHoursArray["13"] = "15:30";
DinnerHoursArray["14"] = "16:00";
DinnerHoursArray["15"] = "16:30";
DinnerHoursArray["16"] = "17:00";
DinnerHoursArray["17"] = "17:30";
DinnerHoursArray["18"] = "18:00";
DinnerHoursArray["19"] = "18:30";
DinnerHoursArray["20"] = "19:00";
DinnerHoursArray["21"] = "19:30";
DinnerHoursArray["22"] = "20:00";
DinnerHoursArray["23"] = "20:30";
DinnerHoursArray["24"] = "21:00";
DinnerHoursArray["25"] = "21:30";
DinnerHoursArray["26"] = "22:00";
DinnerHoursArray["27"] = "22:30";
DinnerHoursArray["28"] = "23:00";
DinnerHoursArray["29"] = "23:30";

//分
var MinutesArray = [];
MinutesArray["1"] = "00";
MinutesArray["2"] = "05";
MinutesArray["3"] = "10";
MinutesArray["4"] = "15";
MinutesArray["5"] = "20";
MinutesArray["6"] = "25";
MinutesArray["7"] = "30";
MinutesArray["8"] = "35";
MinutesArray["9"] = "40";
MinutesArray["10"] = "45";
MinutesArray["11"] = "50";
MinutesArray["12"] = "55";

//分秒
var MinutesSecondsArray = [];
MinutesSecondsArray["1"] = "00";
MinutesSecondsArray["2"] = "01";
MinutesSecondsArray["3"] = "02";
MinutesSecondsArray["4"] = "03";
MinutesSecondsArray["5"] = "04";
MinutesSecondsArray["6"] = "05";
MinutesSecondsArray["7"] = "06";
MinutesSecondsArray["8"] = "07";
MinutesSecondsArray["9"] = "08";
MinutesSecondsArray["10"] = "09";
MinutesSecondsArray["11"] = "10";
MinutesSecondsArray["12"] = "11";
MinutesSecondsArray["13"] = "12";
MinutesSecondsArray["14"] = "13";
MinutesSecondsArray["15"] = "14";
MinutesSecondsArray["16"] = "15";
MinutesSecondsArray["17"] = "16";
MinutesSecondsArray["18"] = "17";
MinutesSecondsArray["19"] = "18";
MinutesSecondsArray["20"] = "19";
MinutesSecondsArray["21"] = "20";
MinutesSecondsArray["22"] = "21";
MinutesSecondsArray["23"] = "22";
MinutesSecondsArray["24"] = "23";
MinutesSecondsArray["25"] = "24";
MinutesSecondsArray["26"] = "25";
MinutesSecondsArray["27"] = "26";
MinutesSecondsArray["28"] = "27";
MinutesSecondsArray["29"] = "28";
MinutesSecondsArray["30"] = "29";
MinutesSecondsArray["31"] = "30";
MinutesSecondsArray["32"] = "31";
MinutesSecondsArray["33"] = "32";
MinutesSecondsArray["34"] = "33";
MinutesSecondsArray["35"] = "34";
MinutesSecondsArray["36"] = "35";
MinutesSecondsArray["37"] = "36";
MinutesSecondsArray["38"] = "37";
MinutesSecondsArray["39"] = "38";
MinutesSecondsArray["40"] = "39";
MinutesSecondsArray["41"] = "40";
MinutesSecondsArray["42"] = "41";
MinutesSecondsArray["43"] = "42";
MinutesSecondsArray["44"] = "43";
MinutesSecondsArray["45"] = "44";
MinutesSecondsArray["46"] = "45";
MinutesSecondsArray["47"] = "46";
MinutesSecondsArray["48"] = "47";
MinutesSecondsArray["49"] = "48";
MinutesSecondsArray["50"] = "49";
MinutesSecondsArray["51"] = "50";
MinutesSecondsArray["52"] = "51";
MinutesSecondsArray["53"] = "52";
MinutesSecondsArray["54"] = "53";
MinutesSecondsArray["55"] = "54";
MinutesSecondsArray["56"] = "55";
MinutesSecondsArray["57"] = "56";
MinutesSecondsArray["58"] = "57";
MinutesSecondsArray["59"] = "58";
MinutesSecondsArray["60"] = "59";



//项目管理员搜索类型
var MUSType = [];
MUSType["1"] = "商户";
MUSType["2"] = "活动";
MUSType["3"] = "会员";
MUSType["4"] = "积分兑换";

//商户管理员搜索类型
var SUSType = [];
SUSType["1"] = "优惠";
SUSType["2"] = "会员";

//字母编号
var letterArray = [];
letterArray["1"] = "A";
letterArray["2"] = "B";
letterArray["3"] = "C";
letterArray["4"] = "D";
letterArray["5"] = "E";
letterArray["6"] = "F";
letterArray["7"] = "G";
letterArray["8"] = "H";
letterArray["9"] = "I";
letterArray["10"] = "J";
letterArray["11"] = "K";
letterArray["12"] = "L";
letterArray["13"] = "M";
letterArray["14"] = "N";
letterArray["15"] = "O";
letterArray["16"] = "P";
letterArray["17"] = "Q";
letterArray["18"] = "R";
letterArray["19"] = "S";
letterArray["20"] = "T";
letterArray["21"] = "U";
letterArray["22"] = "V";
letterArray["23"] = "W";
letterArray["24"] = "X";
letterArray["25"] = "Y";
letterArray["26"] = "Z";

//电商使用省份或直辖市信息
var province = [
    [110000, "北京"], [120000, "天津"], [130000, "河北省"], [140000, "山西省"], [150000, "内蒙古自治区"], [210000, "辽宁省"], [220000, "吉林省"], [230000, "黑龙江省"], [310000, "上海"],
    [320000, "江苏省"], [330000, "浙江省"], [340000, "安徽省"], [350000, "福建省"], [360000, "江西省"], [370000, "山东省"], [410000, "河南省"], [440000, "广东省"], 
    [420000, "湖北省"], [430000, "湖南省"], [450000, "广西壮族自治区"], [460000, "海南省"], [500000, "重庆"], [510000, "四川省"], [520000, "贵州省"], [530000, "云南省"], 
    [540000, "西藏自治区"], [610000, "陕西省"], [620000, "甘肃省"], [630000, "青海省"], [640000, "宁夏回族自治区"], [650000, "新疆维吾尔自治区"], [710000, "台湾省"], 
    [810000, "香港特别行政区"], [820000, "澳门特别行政区"], [990000, "海外"]
]

//电商使用城市信息
var city = {
    "110000": [[110100, "北京市"]],
    "120000": [[120100, "天津市"]],
    "130000": [[130100, " 石家庄市"], [130200, "唐山市"], [130300, "秦皇岛市"], [130400, "邯郸市"], [130500, "邢台市"], [130600, "保定市"], [130700, "张家口市"], [130800, "承德市"], [130900, "沧州市"], [131000, "廊坊 市"], [131100, "衡水市"]],
    '140000': [[140100, "太原市"], [140200, "大同市"], [140300, "阳泉市"], [140400, "长治市"], [140500, "晋城市"], [140600, "朔州市"], [140700, "晋中市"], [140800, "运城市"], [140900, "忻州市"], [141000, "临汾市"], [141100, "吕梁市"]],
    '150000': [[150100, "呼和浩特市"], [150200, "包头市"], [150300, "乌海市"], [150400, "赤峰市"], [150500, "通辽市"], [150600, "鄂尔多斯市"], [150700, "呼伦贝尔市"], [150800, "巴彦淖尔市"], [150900, "乌兰察布市"], [152200, "兴安盟"], [152500, "锡林郭勒盟"], [152900, "阿拉善盟"]],
    "210000": [[210100, "沈阳市"], [210200, "大连市"], [210300, "鞍山市"], [210400, "抚顺市"], [210500, "本溪市"], [210600, "丹东市"], [210700, "锦州市"], [210800, "营口市"], [210900, "阜新市"], [211000, "辽阳市"], [211100, "盘锦市"], [211200, "铁岭市"], [211300, "朝阳市"], [211400, "葫芦岛市"]],
    "220000":[[220100," 长春市"],[220200,"吉林市"],[220300,"四平市"],[220400,"辽源市"],[220500,"通化市"], [220600,"白山市"],[220700,"松原市"],[220800,"白城市"],[222400,"延边朝鲜族自治州"]],
    "230000":[[230100," 哈尔滨市"],[230200,"齐齐哈尔市"],[230300,"鸡西市"],[230400,"鹤岗市"],[230500,"双鸭山市"], [230600,"大庆市"],[230700,"伊春市"],[230800,"佳木斯市"],[230900,"七台河市"],[231000,"牡 丹江市"],[231100,"黑河市"],[231200,"绥化市"],[232700,"大兴安岭地区"]],
    "310000": [[310100, "上海市"]],
    "320000":[[320100," 南京市"],[320200,"无锡市"],[320300,"徐州市"],[320400,"常州市"],[320500,"苏州市"], [320600,"南通市"],[320700,"连云港市"],[320800,"淮安市"],[320900,"盐城市"],[321000,"扬州 市"],[321100,"镇江市"],[321200,"泰州市"],[321300,"宿迁市"]],
    "330000":[[330100," 杭州市"],[330200,"宁波市"],[330300,"温州市"],[330400,"嘉兴市"],[330500,"湖州市"], [330600,"绍兴市"],[330700,"金华市"],[330800,"衢州市"],[330900,"舟山市"],[331000,"台州 市"],[331100,"丽水市"]],
    "340000":[[340100," 合肥市"],[340200,"芜湖市"],[340300,"蚌埠市"],[340400,"淮南市"],[340500,"马鞍山市"], [340600,"淮北市"],[340700,"铜陵市"],[340800,"安庆市"],[341000,"黄山市"],[341100,"滁州 市"],[341200,"阜阳市"],[341300,"宿州市"],[341500,"六安市"],[341600,"亳州市"], [341700,"池州市"],[341800,"宣城市"]],
    "350000":[[350100," 福州市"],[350200,"厦门市"],[350300,"莆田市"],[350400,"三明市"],[350500,"泉州市"], [350600,"漳州市"],[350700,"南平市"],[350800,"龙岩市"],[350900,"宁德市"]],
    "360000":[[360100," 南昌市"],[360200,"景德镇市"],[360300,"萍乡市"],[360400,"九江市"],[360500,"新余市"], [360600,"鹰潭市"],[360700,"赣州市"],[360800,"吉安市"],[360900,"宜春市"],[361000,"抚州 市"],[361100,"上饶市"]],
    "370000":[[370100," 济南市"],[370200,"青岛市"],[370300,"淄博市"],[370400,"枣庄市"],[370500,"东营市"], [370600,"烟台市"],[370700,"潍坊市"],[370800,"济宁市"],[370900,"泰安市"],[371000,"威海 市"],[371100,"日照市"],[371200,"莱芜市"],[371300,"临沂市"],[371400,"德州市"], [371500,"聊城市"],[371600,"滨州市"],[371700,"菏泽市"]],
    "410000":[[410100," 郑州市"],[410200,"开封市"],[410300,"洛阳市"],[410400,"平顶山市"],[410500,"安阳市"], [410600,"鹤壁市"],[410700,"新乡市"],[410800,"焦作市"],[410881,"济源市"],[410900,"濮阳 市"],[411000,"许昌市"],[411100,"漯河市"],[411200,"三门峡市"],[411300,"南阳市"], [411400,"商丘市"],[411500,"信阳市"],[411600,"周口市"],[411700,"驻马店市"]],
    "440000":[[440100," 广州市"],[440200,"韶关市"],[440300,"深圳市"],[440400,"珠海市"],[440500,"汕头市"], [440600,"佛山市"],[440700,"江门市"],[440800,"湛江市"],[440900,"茂名市"],[441200,"肇庆 市"],[441300,"惠州市"],[441400,"梅州市"],[441500,"汕尾市"],[441600,"河源市"], [441700,"阳江市"],[441800,"清远市"],[441900,"东莞市"],[442000,"中山市"],[445100,"潮州 市"],[445200,"揭阳市"],[445300,"云浮市"]],
    "420000":[[420100," 武汉市"],[420200,"黄石市"],[420300,"十堰市"],[420500,"宜昌市"],[420600,"襄阳市"], [420700,"鄂州市"],[420800,"荆门市"],[420900,"孝感市"],[421000,"荆州市"],[421100,"黄冈 市"],[421200,"咸宁市"],[421300,"随州市"],[422800,"恩施土家族苗族自治州"],[429004,"仙桃市"], [429005,"潜江市"],[429006,"天门市"],[429021,"神农架林区"]],
    "430000":[[431200," 怀化市"],[431300,"娄底市"],[433100,"湘西土家族苗族自治州"],[430100,"长沙市"],[430200,"株洲 市"],[430300,"湘潭市"],[430400,"衡阳市"],[430500,"邵阳市"],[430600,"岳阳市"], [430700,"常德市"],[430800,"张家界市"],[430900,"益阳市"],[431000,"郴州市"],[431100,"永州 市"]],
    '450000':[[450100," 南宁市"],[450200,"柳州市"],[450300,"桂林市"],[450400,"梧州市"],[450500,"北海市"], [450600,"防城港市"],[450700,"钦州市"],[450800,"贵港市"],[450900,"玉林市"],[451000,"百色 市"],[451100,"贺州市"],[451200,"河池市"],[451300,"来宾市"],[451400,"崇左市"]],
    "460000":[[460100," 海口市"],[460200,"三亚市"],[469001,"五指山市"],[469002,"琼海市"],[469003,"儋州市"], [469005,"文昌市"],[469006,"万宁市"],[469007,"东方市"],[469025,"定安县"],[469026,"屯昌 县"],[469027,"澄迈县"],[469028,"临高县"],[469030,"白沙黎族自治县"],[469031,"昌江黎族自治县"], [469033,"乐东黎族自治县"],[469034,"陵水黎族自治县"],[469035,"保亭黎族苗族自治县"],[469036,"琼中黎族 苗族自治县"],[469037,"西沙群岛"],[469038,"南沙群岛"],[469039,"中沙群岛的岛礁及其海域"]],
    "500000": [[500100, "重庆市"]],
    "510000":[[510100," 成都市"],[510300,"自贡市"],[510400,"攀枝花市"],[510500,"泸州市"],[510600,"德阳市"], [510700,"绵阳市"],[510800,"广元市"],[510900,"遂宁市"],[511000,"内江市"],[511100,"乐山 市"],[511300,"南充市"],[511400,"眉山市"],[511500,"宜宾市"],[511600,"广安市"], [511700,"达州市"],[511800,"雅安市"],[511900,"巴中市"],[512000,"资阳市"],[513200,"阿坝藏 族羌族自治州"],[513300,"甘孜藏族自治州"],[513400,"凉山彝族自治州"]],
    "520000":[[520100," 贵阳市"],[520200,"六盘水市"],[520300,"遵义市"],[520400,"安顺市"],[522200,"铜仁地区"], [522300,"黔西南布依族苗族自治州"],[522400,"毕节地区"],[522600,"黔东南苗族侗族自治州"],[522700,"黔南 布依族苗族自治州"]],
    "530000":[[530100," 昆明市"],[530300,"曲靖市"],[530400,"玉溪市"],[530500,"保山市"],[530600,"昭通市"], [530700,"丽江市"],[530800,"普洱市"],[530900,"临沧市"],[532300,"楚雄彝族自治州"], [532500,"红河哈尼族彝族自治州"],[532600,"文山壮族苗族自治州"],[532800,"西双版纳傣族自治州"], [532900,"大理白族自治州"],[533100,"德宏傣族景颇族自治州"],[533300,"怒江傈僳族自治州"],[533400,"迪庆 藏族自治州"]],
    "540000":[[540100,"拉萨市"],[542100,"昌都地区"],[542200,"山南地区"],[542300,"日喀则地区"],[542400,"那曲地区"],[542500,"阿里地区"],[542600,"林芝地区"]],
    "610000":[[610100," 西安市"],[610200,"铜川市"],[610300,"宝鸡市"],[610400,"咸阳市"],[610500,"渭南市"], [610600,"延安市"],[610700,"汉中市"],[610800,"榆林市"],[610900,"安康市"],[611000,"商洛 市"]],
    "620000":[[620100," 兰州市"],[620200,"嘉峪关市"],[620300,"金昌市"],[620400,"白银市"],[620500,"天水市"], [620600,"武威市"],[620700,"张掖市"],[620800,"平凉市"],[620900,"酒泉市"],[621000,"庆阳 市"],[621100,"定西市"],[621200,"陇南市"],[622900,"临夏回族自治州"],[623000,"甘南藏族自治州"]],
    "630000":[[630100," 西宁市"],[632100,"海东地区"],[632200,"海北藏族自治州"],[632300,"黄南藏族自治州"],[632500,"海南藏 族自治州"],[632600,"果洛藏族自治州"],[632700,"玉树藏族自治州"],[632800,"海西蒙古族藏族自治州"]],
    "640000":[[640100,"银川市"],[640200,"石嘴山市"],[640300,"吴忠市"],[640400,"固原市"],[640500,"中卫市"]],
    "650000":[[650100," 乌鲁木齐市"],[650200,"克拉玛依市"],[652100,"吐鲁番地区"],[652200,"哈密地区"],[652300,"昌吉回族自 治州"],[652700,"博尔塔拉蒙古自治州"],[652800,"巴音郭楞蒙古自治州"],[652900,"阿克苏地区"], [653000,"克孜勒苏柯尔克孜自治州"],[653100,"喀什地区"],[653200,"和田地区"],[654000,"伊犁哈萨克自治 州"],[654200,"塔城地区"],[654300,"阿勒泰地区"],[659001,"石河子市"],[659002,"阿拉尔市"], [659003,"图木舒克市"],[659004,"五家渠市"]],
    "710000":[[710100," 台北市"],[710200,"高雄市"],[710300,"台南市"],[710400,"台中市"],[710500,"金门县"], [710600,"南投县"],[710700,"基隆市"],[710800,"新竹市"],[710900,"嘉义市"],[711100,"新北 市"],[711200,"宜兰县"],[711300,"新竹县"],[711400,"桃园县"],[711500,"苗栗县"], [711700,"彰化县"],[711900,"嘉义县"],[712100,"云林县"],[712400,"屏东县"],[712500,"台东 县"],[712600,"花莲县"],[712700,"澎湖县"]],
    "810000":[[810100,"香港岛"],[810200,"九龙"],[810300,"新界"]],
    "820000":[[820100,"澳门半岛"],[820200,"离岛"]],
    "990000": [[990100, "海外"]]
}
