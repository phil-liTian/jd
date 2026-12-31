/**
 * TrustDevice 统一适配层
 *
 * 支持平台：App（Android/iOS）、H5/Web、微信、支付宝、字节、百度、京东、小红书
 *
 * 统一 API：
 *   TrustDevice.init(options)                企业版初始化（全端）
 *   TrustDevice.initSe(options)             标准版初始化（全端）
 *   TrustDevice.getBlackBox(options?)        同步获取 blackBox（App 真同步，其他端返回缓存值）
 *   TrustDevice.getBlackBoxAsync(options)    异步获取 blackBox（回调，全端支持）
 *   TrustDevice.getBlackBoxPromise(options?) 异步获取 blackBox（Promise，全端支持）
 *   TrustDevice.getDeviceInfo(options)       标准版获取设备信息（全端，回调）
 *   TrustDevice.getDeviceInfoPromise()       标准版获取设备信息（Promise，全端）
 *   TrustDevice.getSDKVersion()              获取 SDK 版本号（App 端）
 *   TrustDevice.initPage()                  企业版页面级初始化（字节/百度/京东/小红书，onLoad 调用）
 *   TrustDevice.initPageSe()                标准版页面级初始化（字节/百度/京东/小红书，onLoad 调用）
 *
 * init(options) 参数结构：
 * {
 *   partner: 'xxx',          // 必填，全端共用
 *   android: {               // Android APP
 *     appKey:    'xxx',      // 必填
 *     dataCenter:   'cn',    // 必填，cn/sg/us/fra/idna
 *     appName:   'xxx',      // 可选
 *     debug:     false,      // 可选，开发阶段建议 true
 *     timeLimit: 15,         // 可选，超时秒数
 *   },
 *   ios: {                   // iOS APP
 *     appKey:    'xxx',      // 必填
 * 	   dataCenter:'cn',       // 必填
 *     appName:   'xxx',      // 可选
 *     debug:     false,      // 可选
 *     timeLimit: 15,         // 可选
 *   },
 *   harmony: {               // 鸿蒙 APP（企业版 init / 标准版 initSe 共用）
 *     appKey:    'xxx',      // 必填
 * 	   dataCenter:   'cn',       // 必填，cn/sg/us/fra/idna
 *     appName:   'xxx',      // 可选
 *     timeLimit: 15,         // 可选，超时秒数
 *   },
 *   web: {                   // H5/Web（企业版）
 *     h5fmUrl:    'xxx',     // 必填，联系运营获取 SDK 脚本地址
 *     channel:    '',        // 可选，渠道标识
 *     timeout:    2000,      // 可选，采集超时 ms，默认 2000
 *     strictMode: false,     // 可选，降级时 true=返回当前降级box，false=返回上次正常box
 *     geolocation: false,    // 可选，是否采集地理位置
 *   },
 *   'mp-weixin': {           // 微信小程序
 *     appName:   'xxx',      // 可选
 *     channel:   '',         // 可选
 *   },
 *   'mp-alipay': {           // 支付宝小程序
 *     appName:   'xxx',      // 必填
 *     channel:   '',         // 可选
 *   },
 *   'mp-toutiao': {          // 字节小程序
 *     appName:   'xxx',      // 可选
 *     env: 'PRODUCTION',     // 可选，默认 PRODUCTION
 *   },
 *   'mp-baidu': {            // 百度小程序
 *     appName:   'xxx',      // 可选
 *     env: 'PRODUCTION',     // 可选
 *   },
 *   'mp-jd': {               // 京东小程序
 *     appName:   'xxx',      // 可选
 *     env: 'PRODUCTION',     // 可选
 *   },
 *   'mp-xhs': {              // 小红书小程序
 *     channel:   '',         // 可选
 *   },
 * }
 *
 * getBlackBoxAsync / getBlackBoxPromise 额外 options：
 *   page              {Object}  当前页面对象（小程序端不传则自动取栈顶页面）
 *   openid            {string}  加密后 openid（微信/支付宝/百度/小红书建议传）
 *   unionid           {string}  加密后 unionid（微信/支付宝/字节/百度/京东建议传）
 *   getInfoType       {string}  '1'缓存优先/'2'实时/'3'未过期优先（默认'1'）
 *   timeout           {number}  超时 ms（小程序端）
 *   noClipboard       {boolean} 是否不采集剪切板（微信/字节）
 *   getLocationAllowed {boolean} 是否采集位置信息（微信，默认 false，需提前获取授权）
 */

// ─── 模块顶层声明（各平台限制）──────────────────────────────────────────────
// 微信/支付宝：requirePlugin 必须在顶层调用
// #ifdef MP-WEIXIN
const _wxPlugin = requirePlugin('tdfp-plugin')
// #endif
// #ifdef MP-ALIPAY
const _alipayPlugin = requirePlugin('tdfp-plugin')
// #endif
// 字节/百度/京东/小红书：SDK 文件已内置于 fmsdk/ 目录，顶层 import
// #ifdef MP-TOUTIAO
import _FMAgentTT from './fmsdk/fm-tt-2.0.1-es.saas.js'
// #endif
// #ifdef MP-BAIDU
import _FMAgentBaidu from './fmsdk/fm-bd-2.0.1-es.min.js'
// #endif
// #ifdef MP-JD
import _FMAgentJD from './fmsdk/fm-jd-2.0.1-es.min.js'
// #endif
// #ifdef MP-XHS
import _FMAgentXHS from './fmsdk/fm-xhs-2.0.1-es.min.js'
// #endif

let _initialized = false
let _initOptions = null

// H5：缓存 blackbox、待处理回调队列、加载错误标志
// #ifdef H5
let _h5BlackBox = null
let _h5Callbacks = []   // { resolve, reject, timer } 列表
let _h5LoadError = null // 脚本加载失败时存储错误，后续调用直接 reject
let _h5SeLoadOpts = {} // 标准版 load() 配置（channel/timeout/geolocation）
// #endif

// App：原生插件实例（企业版）
// #ifdef APP-PLUS
let _nativePlugin = null
// #endif

// App：原生插件实例（标准版）
// #ifdef APP-PLUS
let _nativePluginSe = null
// #endif

// 鸿蒙：原生插件实例
// #ifdef APP-HARMONY
let _harmonyPlugin = null
// #endif

// 微信/支付宝：全局 FMAgent（企业版）
// #ifdef MP-WEIXIN || MP-ALIPAY
let _mpFmagent = null
// #endif

// 微信：全局 FMAgent（标准版，调用 init() 后单例）
// #ifdef MP-WEIXIN
let _mpFmagentSe = null
// #endif

// 支付宝：标准版配置（每次 getDeviceInfo 时按需实例化）
// #ifdef MP-ALIPAY
let _mpOptsSe = null
// #endif

// 字节/百度/京东/小红书：页面级 FMAgent（企业版）
// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
let _localFmagent = null
// #endif

// 字节/百度/京东/小红书：页面级 FMAgent（标准版）
// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
let _localFmagentSe = null
// #endif

function _currentPage() {
	if (typeof getCurrentPages === 'function') {
		const pages = getCurrentPages()
		return pages[pages.length - 1] || null
	}
	return null
}

const TrustDevice = {

	/**
	 * 初始化 SDK
	 * 各平台参数通过子对象传入，互不干扰，请参考顶部注释
	 */
	init(options) {
		_initOptions = options

		// ── Android ──────────────────────────────────────────────────
		// #ifdef APP-PLUS
		_nativePlugin = uni.requireNativePlugin('TrustDecision-TrustDeviceUniPlugin')
		if (!_nativePlugin) {
			console.error('[TrustDevice] Native plugin load failed')
			return
		}
		const sysInfo = uni.getSystemInfoSync()
		const _appOpts = sysInfo.platform === 'android'
			? (options.android || {})
			: (options.ios || {})
		if (!_appOpts.appKey) {
			console.error('[TrustDevice] Android/iOS 端需在 android/ios.appKey 中提供应用标识')
			return
		}
		const nativeOpts = {
			partner:   options.partner,
			..._appOpts
		}
		_nativePlugin.initWithOptions(nativeOpts)
		_initialized = true
		// #endif

		// ── H5 / Web ─────────────────────────────────────────────────
		// #ifdef H5
		const _webOpts = options.web || {}
		if (!_webOpts.h5fmUrl) {
			console.error('[TrustDevice] H5 端需在 web.h5fmUrl 中提供 SDK 脚本地址')
			return
		}
		_h5BlackBox = null
		_h5Callbacks = []
		_h5LoadError = null
		window._fmOpt = {
			partner: options.partner,
			..._webOpts,
			success(data) {
				_h5BlackBox = data
				_h5Callbacks.splice(0).forEach(({ resolve, timer }) => {
					clearTimeout(timer)
					resolve(data)
				})
			}
		}
		const fm = document.createElement('script')
		fm.type = 'text/javascript'
		fm.async = true
		fm.src = _webOpts.h5fmUrl + '?t=' + (new Date().getTime() / 3600000).toFixed(0)
		fm.onerror = () => {
			_h5LoadError = { code: -2, msg: 'H5 SDK 脚本加载失败，请检查 web.h5fmUrl 或网络' }
			_h5Callbacks.splice(0).forEach(({ reject, timer }) => {
				clearTimeout(timer)
				reject(_h5LoadError)
			})
		}
		const s = document.getElementsByTagName('script')[0]
		s.parentNode.insertBefore(fm, s)
		_initialized = true
		// #endif

		// ── 微信小程序 ────────────────────────────────────────────────
		// #ifdef MP-WEIXIN
		const _wxOpts = options['mp-weixin'] || {}
		_mpFmagent = new _wxPlugin.FMAgent({
			partnerCode: options.partner,
			..._wxOpts
		})
		
		_initialized = true
		// #endif

		// ── 支付宝小程序 ──────────────────────────────────────────────
		// #ifdef MP-ALIPAY
		const _alipayOpts = options['mp-alipay'] || {}
		_mpFmagent = new _alipayPlugin.FMAgent({
			partnerCode: options.partner,
			..._alipayOpts
		})
		
		_initialized = true
		// #endif

		// ── 鸿蒙 ──────────────────────────────────────────────────────
		// #ifdef APP-HARMONY
		_harmonyPlugin = uni.requireNativePlugin('TrustDecision-MobRisk')
		if (!_harmonyPlugin) {
			console.error('[TrustDevice] Harmony plugin bridge not found')
			return
		}
		const _harmonyAppOpts = options.harmony || {}
		_harmonyPlugin.initWithOptions({
			partner:   options.partner,
			..._harmonyAppOpts
		}).then(() => { _initialized = true })
		  .catch(e => console.error('[TrustDevice] Harmony initWithOptions failed:', e ? JSON.stringify(e) : e))
		// #endif

		// ── 字节/百度/京东/小红书：仅存配置，等待页面 onLoad 时调用 initPage() ──
		// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
		_initialized = true
		// #endif
	},

	/**
	 * 页面级初始化（字节/百度/京东/小红书）
	 * 在每个需要采集的页面 onLoad 中调用，无需传参
	 * 其他端调用此方法会自动忽略，无副作用
	 */
	initPage() {
		if (!_initOptions) {
			console.error('[TrustDevice] 请先调用 TrustDevice.init(options)')
			return
		}

		// #ifdef MP-TOUTIAO
		const _ttOpts = _initOptions['mp-toutiao'] || {}
		_localFmagent = new _FMAgentTT({
			partnerCode: _initOptions.partner,
			..._ttOpts
		})
		// #endif

		// #ifdef MP-BAIDU
		const _bdOpts = _initOptions['mp-baidu'] || {}
		_localFmagent = new _FMAgentBaidu({
			partnerCode: _initOptions.partner,
			..._bdOpts,
		})
		// #endif

		// #ifdef MP-JD
		const _jdOpts = _initOptions['mp-jd'] || {}
		_localFmagent = new _FMAgentJD({
			partnerCode: _initOptions.partner,
			..._jdOpts
		})
		// #endif

		// #ifdef MP-XHS
		const _xhsOpts = _initOptions['mp-xhs'] || {}
		_localFmagent = new _FMAgentXHS({
			partnerCode: _initOptions.partner,
			..._xhsOpts
		})
		// #endif
	},

	/**
	 * 标准版页面级初始化（字节/百度/京东/小红书）
	 * 在每个需要采集的页面 onLoad 中调用，无需传参
	 * 其他端调用此方法会自动忽略，无副作用
	 */
	initPageSe() {
		if (!_initOptions) {
			console.error('[TrustDevice] 请先调用 TrustDevice.initSe(options)')
			return
		}

		// #ifdef MP-TOUTIAO
		const _ttOpts = _initOptions['mp-toutiao'] || {}
		_localFmagentSe = new _FMAgentTT({
			partnerCode: _initOptions.partner,
			..._ttOpts
		})
		// #endif

		// #ifdef MP-BAIDU
		const _bdOpts = _initOptions['mp-baidu'] || {}
		_localFmagentSe = new _FMAgentBaidu({
			partnerCode: _initOptions.partner,
			..._bdOpts
		})
		// #endif

		// #ifdef MP-JD
		const _jdOpts = _initOptions['mp-jd'] || {}
		_localFmagentSe = new _FMAgentJD({
			partnerCode: _initOptions.partner,
			..._jdOpts
		})
		// #endif

		// #ifdef MP-XHS
		const _xhsOpts = _initOptions['mp-xhs'] || {}
		_localFmagentSe = new _FMAgentXHS({
			partnerCode: _initOptions.partner,
			..._xhsOpts
		})
		// #endif
	},

	/**
	 * 同步获取 BlackBox
	 * - App 端：原生同步调用
	 * - 微信小程序：调用 getInfoSync（openid/unionid 建议传入）
	 * - H5：返回已缓存的值
	 * - 其他端：不支持同步，返回空字符串，请使用 getBlackBoxAsync
	 * @param {Object} [options]  微信端可传 { openid, unionid }
	 */
	getBlackBox(options = {}) {
		// #ifdef APP-PLUS
		if (!_nativePlugin) return ''
		return _nativePlugin.getBlackBox() || ''
		// #endif

		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) return ''
		return _harmonyPlugin.getBlackBox() || ''
		// #endif

		// #ifdef H5
		return _h5BlackBox ? _h5BlackBox : (window._fmOpt && window._fmOpt.getinfo())
		// #endif

		// #ifdef MP-WEIXIN
		if (!_mpFmagent) return ''
		return _mpFmagent.getInfoSync({
			openid:  options.openid  || '',
			unionid: options.unionid || ''
		}) || ''
		// #endif

		// #ifdef MP-ALIPAY || MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
		return ''
		// #endif
	},

	/**
	 * 异步获取 BlackBox（回调风格）
	 * @param {Object|Function} options  可直接传 success 回调函数
	 */
	getBlackBoxAsync(options) {
		if (typeof options === 'function') {
			options = { success: options }
		}
		const success  = options.success  || function() {}
		const fail     = options.fail     || function() {}
		const complete = options.complete || function() {}

		if (!_initialized) {
			const err = { code: -1, msg: 'SDK 未初始化，请先调用 TrustDevice.init()' }
			fail(err); complete(err); return
		}

		// ── App ──────────────────────────────────────────────────────
		// #ifdef APP-PLUS
		if (!_nativePlugin) {
			const err = { code: -1, msg: '原生插件未加载' }
			fail(err); complete(err); return
		}
		_nativePlugin.getBlackBoxAsync((result) => {
			success(result); complete(result)
		})
		return
		// #endif

		// ── 鸿蒙 ──────────────────────────────────────────────────────
		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) {
			const err = { code: -1, msg: '原生插件未加载' }
			fail(err); complete(err); return
		}
		_harmonyPlugin.getBlackBoxAsync(false).then(result => {
			success(result); complete(result)
		}).catch(e => {
			const err = { code: -1, msg: e instanceof Error ? e.message : (e && typeof e === 'object' ? JSON.stringify(e) : String(e)) }
			fail(err); complete(err)
		})
		return
		// #endif

		// ── H5 ───────────────────────────────────────────────────────
		// #ifdef H5
		if (_h5LoadError) {
			fail(_h5LoadError); complete(_h5LoadError); return
		}
		if (_h5BlackBox) {
			success(_h5BlackBox); complete(_h5BlackBox); return
		}
		const _h5Timeout = options.timeout || 10000
		const timer = setTimeout(() => {
			const idx = _h5Callbacks.findIndex(c => c.timer === timer)
			if (idx !== -1) _h5Callbacks.splice(idx, 1)
			const err = { code: -3, msg: `H5 SDK 获取 blackbox 超时（${_h5Timeout}ms）` }
			fail(err); complete(err)
		}, _h5Timeout)
		_h5Callbacks.push({
			resolve(data) { success(data); complete(data) },
			reject(err)  { fail(err);     complete(err)  },
			timer
		})
		return
		// #endif

		// ── 微信小程序 ────────────────────────────────────────────────
		// #ifdef MP-WEIXIN
		if (!_mpFmagent) {
			const err = { code: -1, msg: 'SDK 未初始化' }; fail(err); complete(err); return
		}
		const wxOpt = {
			page:        options.page || _currentPage(),
			mode:        'plugin',
			openid:      options.openid  || '',
			unionid:     options.unionid || '',
			getInfoType: options.getInfoType || '1',
			noClipboard: options.noClipboard,
			success, fail, complete
		}
		if (options.timeout != null) wxOpt.timeout = options.timeout
		if (options.getLocationAllowed != null) wxOpt.getLocationAllowed = options.getLocationAllowed
		_mpFmagent.getInfo(wxOpt)
		return
		// #endif

		// ── 支付宝小程序 ──────────────────────────────────────────────
		// #ifdef MP-ALIPAY
		if (!_mpFmagent) {
			const err = { code: -1, msg: 'SDK 未初始化' }; fail(err); complete(err); return
		}
		_mpFmagent.getInfo({
			page:        options.page || _currentPage(),
			mode:        'plugin',
			unionid:     options.unionid || '',
			getInfoType: options.getInfoType || '1',
			getcliallowed: options.getcliallowed,
			timeout:     options.timeout,
			success, fail, complete
		})
		return
		// #endif

		// ── 字节小程序 ────────────────────────────────────────────────
		// #ifdef MP-TOUTIAO
		if (!_localFmagent) {
			const err = { code: -1, msg: '请先在页面 onLoad 中调用 TrustDevice.initPage()' }
			fail(err); complete(err); return
		}
		_localFmagent.getInfo({
			page:        options.page || _currentPage(),
			unionid:     options.unionid || '',
			getInfoType: options.getInfoType || '1',
			timeout:     options.timeout,
			noClipboard: options.noClipboard,
			success, fail, complete
		})
		return
		// #endif

		// ── 百度小程序 ────────────────────────────────────────────────
		// #ifdef MP-BAIDU
		if (!_localFmagent) {
			const err = { code: -1, msg: '请先在页面 onLoad 中调用 TrustDevice.initPage()' }
			fail(err); complete(err); return
		}
		_localFmagent.getInfo({
			page:        options.page || _currentPage(),
			openid:      options.openid  || '',
			unionid:     options.unionid || '',
			getInfoType: options.getInfoType || '1',
			timeout:     options.timeout,
			success, fail, complete
		})
		return
		// #endif

		// ── 京东小程序 ────────────────────────────────────────────────
		// #ifdef MP-JD
		if (!_localFmagent) {
			const err = { code: -1, msg: '请先在页面 onLoad 中调用 TrustDevice.initPage()' }
			fail(err); complete(err); return
		}
		_localFmagent.getInfo({
			page:        options.page || _currentPage(),
			unionid:     options.unionid || '',
			getInfoType: options.getInfoType || '1',
			timeout:     options.timeout,
			success, fail, complete
		})
		return
		// #endif

		// ── 小红书小程序 ──────────────────────────────────────────────
		// #ifdef MP-XHS
		if (!_localFmagent) {
			const err = { code: -1, msg: '请先在页面 onLoad 中调用 TrustDevice.initPage()' }
			fail(err); complete(err); return
		}
		_localFmagent.getInfo({
			page:        options.page || _currentPage(),
			openid:      options.openid || '',
			getInfoType: options.getInfoType || '1',
			timeout:     options.timeout,
			success, fail, complete
		})
		return
		// #endif
	},

	/**
	 * 标准版初始化（Android/iOS/H5/微信/支付宝/鸿蒙）
	 * 与 init() 参数结构相同，各端从对应子对象读取配置
	 */
	initSe(options) {
		_initOptions = options

		// ── Android / iOS 标准版 ──────────────────────────────────────
		// #ifdef APP-PLUS
		_nativePluginSe = uni.requireNativePlugin('TrustDecision-TrustDeviceUniPlugin-Se')
		if (!_nativePluginSe) {
			console.error('[TrustDevice] Se native plugin load failed')
			return
		}
		const _seSysInfo = uni.getSystemInfoSync()
		const _seAppOpts = _seSysInfo.platform === 'android'
			? (options.android || {})
			: (options.ios || {})
		const _seOpts = {
			partner: options.partner,
			..._seAppOpts
		}
		_nativePluginSe.initWithOptions(_seOpts)
		_initialized = true
		// #endif

		// ── H5 标准版 ────────────────────────────────────────────────
		// #ifdef H5
		const _seWebOpts = options.web || {}
		if (!_seWebOpts.h5fmUrl) {
			console.error('[TrustDevice] H5 端需在 web.h5fmUrl 中提供 SDK 脚本地址')
			return
		}
		_h5LoadError = null
		_h5SeLoadOpts = {
			channel:     _seWebOpts.channel     || '',
			timeout:     _seWebOpts.timeout     || 10000,
			geolocation: _seWebOpts.geolocation || false,
		}
		const _seFm = document.createElement('script')
		_seFm.type = 'text/javascript'
		_seFm.async = true
		_seFm.src = _seWebOpts.h5fmUrl + '?t=' + (new Date().getTime() / 3600000).toFixed(0)
		_seFm.onerror = () => {
			_h5LoadError = { code: -2, msg: 'H5 SDK 脚本加载失败，请检查 web.h5fmUrl 或网络' }
		}
		const _seS = document.getElementsByTagName('script')[0]
		_seS.parentNode.insertBefore(_seFm, _seS)
		_initialized = true
		// #endif

		// ── 微信小程序标准版 ──────────────────────────────────────────
		// #ifdef MP-WEIXIN
		const _seWxOpts = options['mp-weixin'] || {}
		_mpFmagentSe = new _wxPlugin.FMAgent({
			partnerCode: options.partner,
			..._seWxOpts
		})
		_mpFmagentSe.init()
		_initialized = true
		// #endif

		// ── 支付宝小程序标准版 ────────────────────────────────────────
		// #ifdef MP-ALIPAY
		const _seAlipayOpts = options['mp-alipay'] || {}
		_mpOptsSe = {
			partnerCode: options.partner,
			..._seAlipayOpts
		}
		_initialized = true
		// #endif

		// ── 鸿蒙标准版 ───────────────────────────────────────────────
		// #ifdef APP-HARMONY
		_harmonyPlugin = _harmonyPlugin || uni.requireNativePlugin('TrustDecision-MobRisk')
		if (!_harmonyPlugin) {
			console.error('[TrustDevice] Harmony plugin bridge not found')
			return
		}
		const _hOpts = options.harmony || {}
		_harmonyPlugin.initSe({
			partner:   options.partner,
			..._hOpts
		}).then(() => { _initialized = true })
		  .catch(e => console.error('[TrustDevice] Harmony initSe failed:', e ? JSON.stringify(e) : e))
		// #endif

		// ── 字节/百度/京东/小红书：仅存配置，等待页面 onLoad 时调用 initPageSe() ──
		// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
		_initialized = true
		// #endif
	},

	/**
	 * 标准版获取设备信息（全端，回调风格）
	 * success 回调参数：{ code, blackBox, anonymousId, fpVersion, deviceRiskScore, sealedResult }
	 */
	getDeviceInfo(options = {}) {
		const success  = options.success  || function() {}
		const fail     = options.fail     || function() {}
		const complete = options.complete || function() {}

		// ── H5 标准版 ─────────────────────────────────────────────────
		// #ifdef H5
		if (_h5LoadError) {
			fail(_h5LoadError); complete(_h5LoadError); return
		}
		if (!window.__fpjs_td) {
			const err = { code: -1, msg: 'H5 标准版 SDK 未加载，请先调用 TrustDevice.initSe()' }
			fail(err); complete(err); return
		}
		window.__fpjs_td.load(_h5SeLoadOpts)
			.then(fp => fp.getDeviceInfo())
			.then(result => {
				const apiStatus = result.apiStatus || {}
				if (apiStatus.code === 0) {
					const data = {
						code:            apiStatus.code,
						anonymousId:     result.anonymousId    || '',
						blackBox:        result.blackBox       || '',
						fpVersion:       result.fpVersion      || '',
						deviceRiskScore: result.deviceRiskScore || 0,
						sealedResult:    result.sealedResult   || '',
					}
					success(data); complete(data)
				} else {
					const err = { code: apiStatus.code, msg: apiStatus.message }
					fail(err); complete(err)
				}
			})
			.catch(e => {
				const err = { code: -1, msg: (e instanceof Error ? e.message : (typeof e === "object" && e ? JSON.stringify(e) : String(e))) }
				fail(err); complete(err)
			})
		return
		// #endif

		// ── Android / iOS 标准版 ──────────────────────────────────────
		// #ifdef APP-PLUS
		if (!_nativePluginSe) {
			const err = { code: -1, msg: '请先调用 TrustDevice.initSe()' }
			fail(err); complete(err); return
		}
		_nativePluginSe.getDeviceInfo((result) => {
			if (result && result.code === 0) {
				success(result); complete(result)
			} else {
				fail(result); complete(result)
			}
		})
		return
		// #endif

		// ── 微信小程序标准版 ──────────────────────────────────────────
		// #ifdef MP-WEIXIN
		if (!_mpFmagentSe) {
			const err = { code: -1, msg: '请先调用 TrustDevice.initSe()' }
			fail(err); complete(err); return
		}
		_mpFmagentSe.getDeviceInfo({
			openid:  options.openid  || '',
			unionid: options.unionid || '',
			mode:    'plugin',
		}).then(result => {
			const apiStatus = result.apiStatus || {}
			if (apiStatus.code === 0) {
				const data = {
					code:            apiStatus.code,
					anonymousId:     result.anonymousId     || '',
					blackBox:        result.blackBox        || '',
					fpVersion:       result.fpVersion       || '',
					deviceRiskScore: result.deviceRiskScore || 0,
					sealedResult:    result.sealedResult    || '',
				}
				success(data); complete(data)
			} else {
				const err = { code: apiStatus.code, msg: apiStatus.message }
				fail(err); complete(err)
			}
		}).catch(e => {
			const err = { code: -1, msg: (e instanceof Error ? e.message : (typeof e === "object" && e ? JSON.stringify(e) : String(e))) }
			fail(err); complete(err)
		})
		return
		// #endif

		// ── 支付宝小程序标准版 ────────────────────────────────────────
		// #ifdef MP-ALIPAY
		if (!_mpOptsSe) {
			const err = { code: -1, msg: '请先调用 TrustDevice.initSe()' }
			fail(err); complete(err); return
		}
		const _seAlipayAgent = new _alipayPlugin.FMAgent(_mpOptsSe)
		_seAlipayAgent.getDeviceInfo({
			page:    options.page || _currentPage(),
			unionid: options.unionid || '',
			mode:    'plugin',
		}).then(result => {
			const apiStatus = result.apiStatus || {}
			if (apiStatus.code === 0) {
				const data = {
					code:            apiStatus.code,
					anonymousId:     result.anonymousId     || '',
					blackBox:        result.blackBox        || '',
					fpVersion:       result.fpVersion       || '',
					deviceRiskScore: result.deviceRiskScore || 0,
					sealedResult:    result.sealedResult    || '',
				}
				success(data); complete(data)
			} else {
				const err = { code: apiStatus.code, msg: apiStatus.message }
				fail(err); complete(err)
			}
		}).catch(e => {
			const err = { code: -1, msg: (e instanceof Error ? e.message : (typeof e === "object" && e ? JSON.stringify(e) : String(e))) }
			fail(err); complete(err)
		})
		return
		// #endif

		// ── 字节/百度/京东/小红书标准版 ──────────────────────────────
		// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD || MP-XHS
		if (!_localFmagentSe) {
			const err = { code: -1, msg: '请先在页面 onLoad 中调用 TrustDevice.initPageSe()' }
			fail(err); complete(err); return
		}
		const _seLocalOpt = { page: options.page || _currentPage() }
		// #ifdef MP-TOUTIAO || MP-BAIDU || MP-JD
		_seLocalOpt.unionid = options.unionid || ''
		// #endif
		// #ifdef MP-BAIDU || MP-XHS
		_seLocalOpt.openid = options.openid || ''
		// #endif
		_localFmagentSe.getDeviceInfo(_seLocalOpt).then(result => {
			const apiStatus = result.apiStatus || {}
			if (apiStatus.code === 0) {
				const data = {
					code:            apiStatus.code,
					anonymousId:     result.anonymousId     || '',
					blackBox:        result.blackBox        || '',
					fpVersion:       result.fpVersion       || '',
					deviceRiskScore: result.deviceRiskScore || 0,
					sealedResult:    result.sealedResult    || '',
				}
				success(data); complete(data)
			} else {
				const err = { code: apiStatus.code, msg: apiStatus.message }
				fail(err); complete(err)
			}
		}).catch(e => {
			const err = { code: -1, msg: (e instanceof Error ? e.message : (typeof e === "object" && e ? JSON.stringify(e) : String(e))) }
			fail(err); complete(err)
		})
		return
		// #endif

		// ── 鸿蒙标准版 ───────────────────────────────────────────────
		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) {
			const err = { code: -1, msg: '请先调用 TrustDevice.initSe()' }
			fail(err); complete(err); return
		}
		_harmonyPlugin.getDeviceInfo().then(res => {
			try {
				const data = typeof res === 'string' ? JSON.parse(res) : res
				success(data); complete(data)
			} catch (e) {
				const err = { code: -1, msg: (e instanceof Error ? e.message : (typeof e === "object" && e ? JSON.stringify(e) : String(e))) }
				fail(err); complete(err)
			}
		}).catch(errStr => {
			try {
				const err = typeof errStr === 'string' ? JSON.parse(errStr) : { code: -1, msg: String(errStr) }
				fail(err); complete(err)
			} catch (_) {
				const err = { code: -1, msg: String(errStr) }
				fail(err); complete(err)
			}
		})
		// #endif
	},

	/**
	 * 标准版获取设备信息 Promise 方式（Android/iOS/鸿蒙）
	 * @returns {Promise<{blackBox,anonymousId,fpVersion,deviceRiskScore,sealedResult}>}
	 */
	getDeviceInfoPromise() {
		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) return Promise.reject({ code: -1, msg: '原生插件未加载' })
		if (!_initialized)   return Promise.reject({ code: -1, msg: 'SDK 未初始化，请先调用 TrustDevice.initSe()' })
		return new Promise((resolve, reject) => {
			_harmonyPlugin.getDeviceInfo().then(res => {
				try {
					const data = typeof res === 'string' ? JSON.parse(res) : res
					resolve(data)
				} catch (e) {
					reject({ code: -1, msg: e instanceof Error ? e.message : String(e) })
				}
			}).catch(e => {
				reject({ code: -1, msg: e instanceof Error ? e.message : (e && typeof e === 'object' ? JSON.stringify(e) : String(e)) })
			})
		})
		// #endif
		return new Promise((resolve, reject) => {
			this.getDeviceInfo({ success: resolve, fail: reject })
		})
	},

	/**
	 * Promise 方式获取 BlackBox（全端支持）
	 * @param {Object} [options]
	 * @returns {Promise<string>}
	 */
	getBlackBoxPromise(options = {}) {
		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) return Promise.reject({ code: -1, msg: '原生插件未加载' })
		if (!_initialized)   return Promise.reject({ code: -1, msg: 'SDK 未初始化，请先调用 TrustDevice.init()' })
		return new Promise((resolve, reject) => {
			_harmonyPlugin.getBlackBoxAsync(false).then(result => {
				resolve(result)
			}).catch(e => {
				reject({ code: -1, msg: e instanceof Error ? e.message : (e && typeof e === 'object' ? JSON.stringify(e) : String(e)) })
			})
		})
		// #endif
		return new Promise((resolve, reject) => {
			this.getBlackBoxAsync(Object.assign({}, options, {
				success: resolve,
				fail:    reject
			}))
		})
	},

	/**
	 * 获取 SDK 版本号（App 端）
	 */
	getSDKVersion() {
		// #ifdef APP-PLUS
		if (_nativePlugin) return _nativePlugin.getSDKVersion() || ''
		if (_nativePluginSe) return _nativePluginSe.getSDKVersion() || ''
		return ''
		// #endif

		// #ifdef APP-HARMONY
		if (!_harmonyPlugin) return ''
		return _harmonyPlugin.getSDKVersion() || ''
		// #endif

		return ''
	}
}

export default TrustDevice
